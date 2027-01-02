using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace Skycraft
{
    [Serializable]
    public sealed class Progress
    {
        public const int Schema = 3;
        public int version, credits, nextGate, openingLine;
        [Serializable] public sealed class Portrait
        {
            public string id;
            public Vector3 point,smile;
            public Quaternion rotation;
            public int mood;
            public Quaternion[] angles;
        }
        [Serializable] public sealed class Frame
        {
            public string place, actor, ride;
            public List<Portrait> actors;
            public int seed;
            public bool celebrating;
            public Vector3 eye, subject;
            public Quaternion rotation, pose;
            public int weather, hour;
            public float zoom;
        }
        public List<Frame> album=new List<Frame>();
        public SkySession.Finish finish;
        public bool ownsVan, companion;
        public List<string> cargo=new List<string>();
        public string region, actor, locale, vehicle, checkpoint, activeJob;
        // Story milestones are permanent even when the last session was free roam.
        public bool freeRoam;
        public bool storyStarted, pageRecovered, firstFlight;
        public string resumeRegion,resumeCard,resumeRide;
        public bool resumeJournal,resumeCourse;
        public List<string> received, fitted, receipts, lessons, pausedJobs, discoveries;
        public List<string> jobBriefings=new List<string>();
        [Serializable]
        public sealed class WalletEntry
        {
            public string id;
            public int before, delta, after;
        }
        public List<WalletEntry> transactions=new List<WalletEntry>();
        public long revision;
        public List<Arrival> arrivals = new List<Arrival>();
        [Serializable] public sealed class Arrival
        {
            public string region;
            public Vector3 point;
            public float heading;
        }

        [Serializable]
        sealed class Legacy
        {
            public List<string> collected = new List<string>();
            public string language = "";
        }

        public static Progress Fresh()
        {
            var p = new Progress { version = Schema, region = Catalog.Home, actor = Catalog.Pilot };
            p.Normalize();
            return p;
        }

        public static Progress Read(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("Empty profile");
            var p = JsonUtility.FromJson<Progress>(json);
            if (p == null || p.version < 1) throw new InvalidDataException("Missing schema");
            if (p.version > Schema) throw new NotSupportedException("Newer save format");
            if (p.version == 1)
            {
                var old = JsonUtility.FromJson<Legacy>(json);
                p.received ??= new List<string>();
                if (old.collected != null) p.received.AddRange(old.collected);
                if (string.IsNullOrEmpty(p.locale)) p.locale = old.language;
                p.version = 2;
            }
            if (p.version == 2)
            {
                // v2 stored the same crate in several lists. Preserve every
                // earned ID, with fitted > delivered > in transit.
                p.version = Schema;
            }
            else if (p.received == null || p.fitted == null || p.receipts == null ||
                     p.lessons == null || p.discoveries == null || p.cargo == null ||
                     !Catalog.Regions.ContainsKey(p.region ?? "") || !Catalog.Playable(p.actor))
                throw new InvalidDataException("Incomplete profile");
            p.Normalize();
            return p;
        }

        static bool Finite(Vector3 p) => !float.IsNaN(p.sqrMagnitude) && !float.IsInfinity(p.sqrMagnitude);
        static bool Rotation(Quaternion r)
        {
            float length = Quaternion.Dot(r,r);
            return length > .9f && length < 1.1f;
        }

        static List<string> Unique(List<string> list, bool parts = false)
        {
            var result = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            if (list != null)
                foreach (string id in list)
                    if (!string.IsNullOrWhiteSpace(id) && seen.Add(id)
                        && (!parts || Catalog.Parts.ContainsKey(id))) result.Add(id);
            return result;
        }

        void Normalize()
        {
            if (!Catalog.Regions.ContainsKey(region ?? "")) region = Catalog.Home;
            if (!Catalog.Playable(actor)) actor = Catalog.Pilot;
            if (!Catalog.Vehicles.ContainsKey(vehicle ?? "")) vehicle = "";
            if (credits < 0 || revision < 0) throw new InvalidDataException("Invalid ledger");
            album ??= new List<Frame>();
            arrivals ??= new List<Arrival>();
            if(resumeRegion!=region) resumeJournal=resumeCourse=false;
            if(!Catalog.Parts.ContainsKey(resumeCard??"")) resumeCard="";
            if(!Catalog.Vehicles.ContainsKey(resumeRide??"")) resumeRide="";
            received = Unique(received, true);
            cargo = Unique(cargo,true);
            fitted = Unique(fitted, true);
            foreach (var id in fitted) if (!received.Contains(id)) received.Add(id);
            cargo.RemoveAll(id=>received.Contains(id));
            if (cargo.Count > 6 || album.Count > 12)
                throw new InvalidDataException("Profile capacity exceeded");
            album.RemoveAll(f=>f==null || !Catalog.Regions.ContainsKey(f.place ?? "") ||
                !Catalog.Playable(f.actor) || !Finite(f.eye) || !Finite(f.subject) ||
                !Rotation(f.rotation) || !Rotation(f.pose) || f.hour<0 || f.hour>3);
            var regions = new HashSet<string>();
            arrivals.RemoveAll(a=>a==null || !Catalog.Regions.ContainsKey(a.region ?? "") ||
                !Finite(a.point) || float.IsNaN(a.heading) || float.IsInfinity(a.heading) ||
                !regions.Add(a.region));
            receipts = Unique(receipts);
            // Older saves have a balance and receipt keys but no running totals.
            // Start from that balance without paying historical rewards again.
            transactions ??= new List<WalletEntry>();
            var transactionIds = new HashSet<string>(StringComparer.Ordinal);
            int balance = credits;
            for(int i=transactions.Count-1;i>=0;i--)
            {
                var entry=transactions[i];
                if(entry==null || string.IsNullOrWhiteSpace(entry.id) ||
                    !transactionIds.Add(entry.id) || entry.before<0 || entry.after!=balance ||
                    (long)entry.before+entry.delta!=entry.after)
                    throw new InvalidDataException("Invalid wallet history");
                balance=entry.before;
            }
            var knownReceipts=new HashSet<string>(receipts,StringComparer.Ordinal);
            foreach(var entry in transactions)
                if(knownReceipts.Add(entry.id)) receipts.Add(entry.id);
            // A delivered crate can outlive a legacy inventory snapshot. A paid
            // order alone is not proof of delivery or of a completed lesson.
            foreach(var id in Catalog.Parts.Keys)
                if(knownReceipts.Contains("rack."+id) && !received.Contains(id))
                    received.Add(id);
            cargo.RemoveAll(received.Contains);
            lessons = Unique(lessons);
            pausedJobs = Unique(pausedJobs);
            discoveries = Unique(discoveries);
            if(fitted.Contains("A01") && !discoveries.Contains("blue.chest"))
                discoveries.Add("blue.chest");
            pausedJobs.Remove(activeJob);
            jobBriefings = Unique(jobBriefings);
            jobBriefings.RemoveAll(id=>id!=activeJob && !pausedJobs.Contains(id));
            nextGate = Mathf.Clamp(nextGate, 0, 2);
        }
    }

    public sealed partial class SkySession
    {
        public Progress State { get; private set; } = Progress.Fresh();
    }
}
