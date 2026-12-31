using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        readonly string[] offers={"Study","Delivery","Science fair","Vault of patterns"};
        void JobBoard(GUIStyle s)
        {
            GUILayout.Label(Say("مہر: کام ابھی یا بعد میں کر لو۔","Mehr: Choose a task or come back later."),s);
            if(string.IsNullOrEmpty(State.activeJob))
            {
                foreach(var id in offers)
                {
                    if(State.receipts.Contains("job."+id)) { GUILayout.Label("✓ "+id); continue; }
                    if(GUILayout.Button((State.pausedJobs.Contains(id)?"▶ ":"+ ")+id,s))
                    {
                        RecordChange(()=>{ State.activeJob=id; State.pausedJobs.Remove(id); });
                        return;
                    }
                }
                return;
            }
            string job=State.activeJob;
            GUILayout.Label(job,s);
            if(GUILayout.Button(Say("اشارہ","Hint"),s)) Caption(Say("شکل، ترتیب اور گنجائش پر غور کریں۔","Compare shapes, sequence and capacity."),3);
            if(GUILayout.Button(Say("بعد میں","Pause"),s))
                RecordChange(()=>{if(!State.pausedJobs.Contains(job))State.pausedJobs.Add(job); State.activeJob="";});
            else if(GUILayout.Button(Say("چھوڑ دیں","Cancel"),s))
                RecordChange(()=>{State.activeJob=""; State.pausedJobs.Remove(job);});
        }
    }
}