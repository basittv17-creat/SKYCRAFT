using UnityEngine;
using System;
using System.IO;
using System.Text;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        public int Slot { get; private set; } = -1;
        public string SaveError { get; private set; }
        public bool Recovered { get; private set; }
        int latest = -1;
        string migrationSource;
        [Serializable] sealed class SaveHeader { public int version=0; }
        string PathFor(int slot, int copy) =>
            Path.Combine(Application.persistentDataPath, $"sky-{slot}-{copy}.sav");

        void Start()
        {
            OpenProfile(Mathf.Clamp(PlayerPrefs.GetInt("sky.slot", 0), 0, 2));
        }

        public bool OpenProfile(int slot)
        {
            if (slot < 0 || slot > 2) throw new ArgumentOutOfRangeException(nameof(slot));
            if (slot == Slot) return true;
            if (Slot >= 0 && !Save()) return false;
            Progress best = null;
            int selected = -1;
            string legacy=null;
            bool broken = false;
            for (int i = 0; i < 2; i++)
            {
                string file = PathFor(slot, i);
                try
                {
                    if (!File.Exists(file)) continue;
                    var data = File.ReadAllText(file, Encoding.UTF8);
                    if (!data.EndsWith("\nEND", StringComparison.Ordinal))
                        throw new InvalidDataException();
                    var candidate = Progress.Read(data.Substring(0,data.Length-4));
                    if (best == null || candidate.revision > best.revision)
                    {
                        best = candidate;
                        selected = i;
                        legacy=JsonUtility.FromJson<SaveHeader>(data.Substring(0,data.Length-4)).version<Progress.Schema
                            ?file:null;
                    }
                }
                catch (NotSupportedException) { SaveError = "save.newer"; return false; }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                    || ex is ArgumentException || ex is InvalidDataException)
                { broken = true; }
            }
            if (broken && best == null) { SaveError = "save.unreadable"; return false; }
            DiscardParkedView();
            if(Slot>=0)
            {
                if(yard) ClearYard();
                loading=null;
                loadFailed=false;
                retryFor=caption=null;
                journal=storeOpen=contractBoard=ledger=false;
                selectedPart="A01";
                shelf=0;
            }
            State = best ?? Progress.Fresh();
            Slot = slot;
            latest = selected;
            migrationSource=legacy;
            savePending=false;
            pendingRide=null;
            restoreCourse=false;
            Recovered = broken;
            SaveError = null;
            PlayerPrefs.SetInt("sky.slot",slot);
            // Earlier versions required a manual claim. Settle only unclaimed groups.
            for(int g=0;g<8;g++)
                if(GroupDue(g))
                {
                    RecordChange(PostGroupRewards);
                    break;
                }
            return true;
        }

        public bool Save()
        {
            if (Slot < 0) return false;
            int target = latest == 0 ? 1 : 0;
            string file = PathFor(Slot,target);
            string temporary = file + ".tmp";
            RememberArrival();
            CaptureResume();
            long prior = State.revision;
            try
            {
                State.revision = checked(prior + 1);
                var data = Encoding.UTF8.GetBytes(JsonUtility.ToJson(State) + "\nEND");
                long backupBytes=migrationSource==null?0:new FileInfo(migrationSource).Length;
                if(!RoomFor(data.LongLength+backupBytes))
                {
                    State.revision=prior;
                    SaveError="save.space";
                    return false;
                }
                if(migrationSource!=null)
                {
                    string archive=PathFor(Slot,0)+".legacy";
                    if(!File.Exists(archive))
                    {
                        File.Copy(migrationSource,archive+".tmp",true);
                        File.Move(archive+".tmp",archive);
                    }
                    migrationSource=null;
                }
                using (var stream = new FileStream(temporary,FileMode.Create,FileAccess.Write,FileShare.None))
                {
                    stream.Write(data,0,data.Length);
                    stream.Flush(true);
                }
                if (File.Exists(file)) File.Delete(file);
                File.Move(temporary,file);
                // Only the older slot is replaced. A failed move leaves the latest copy intact.
                latest = target;
                savePending=false;
                SaveError = null;
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                || ex is OverflowException)
            {
                State.revision = prior;
                ReadSpace();
                SaveError=StorageTight?"save.space":"save.write";
                try { if(File.Exists(temporary)) File.Delete(temporary); }
                catch(Exception cleanup) when(cleanup is IOException || cleanup is UnauthorizedAccessException)
                { /* A later save reuses this private temporary file. */ }
                return false;
            }
        }

    }
}
