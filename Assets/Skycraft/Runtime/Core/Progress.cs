using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace Skycraft
{
    [Serializable]
    public sealed class Progress
    {
        public const int Schema = 2;
        public int version, credits, nextGate;
        [Serializable] public sealed class Frame
        {
            public string place, actor;
            public Vector3 eye, subject;
            public Quaternion rotation, pose;
            public int weather, hour;
            public float zoom;
        }
        public List<Frame> album=new List<Frame>();
        public bool ownsVan, companion;
        public List<string> cargo=new List<string>();
        public string region, actor, locale, vehicle, checkpoint, activeJob;
        public bool storyStarted, pageRecovered, firstFlight;
        public List<string> received, fitted, receipts, lessons, pausedJobs, discoveries;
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
            var p = JsonUtility.FromJson<Progress>(json);
            if (p == null || p.version < 1) throw new InvalidDataException("Missing schema");
            if (p.version > Schema) throw new NotSupportedException("Newer save format");
            if (p.version == 1)
            {
                var old = JsonUtility.FromJson<Legacy>(json);
                p.received = p.received ?? old.collected;
                if (string.IsNullOrEmpty(p.locale)) p.locale = old.language;
                p.version = Schema;
            }
            p.Normalize();
            return p;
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
            received = Unique(received, true);
            cargo = Unique(cargo,true);
            cargo.RemoveAll(id=>received.Contains(id));
            fitted = Unique(fitted, true);
            foreach (var id in fitted) if (!received.Contains(id)) received.Add(id);
            receipts = Unique(receipts);
            lessons = Unique(lessons);
            pausedJobs = Unique(pausedJobs);
            discoveries = Unique(discoveries);
            nextGate = Mathf.Clamp(nextGate, 0, 3);
        }
    }

    public sealed partial class SkySession
    {
        public Progress State { get; private set; } = Progress.Fresh();
    }
}
