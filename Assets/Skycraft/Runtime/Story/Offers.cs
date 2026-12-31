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
            int n=System.Array.IndexOf(offers,job);
            if(n<0) { RecordChange(()=>State.activeJob=""); return; }
            string[] questions={"Which creates lift?","1 + 2 boxes. Smallest service that fits?",
                "Mirror ◀ ● from right to left","● ▲ ▲ ● ▲ ?"};
            string[,] options={{"Wheel","Wing","Cabin"},{"Train · 4","Bus · 2","Shuttle · 1"},
                {"◀ ●","● ◀","● ▶"},{"●","▲","■"}};
            int[] answers={1,0,2,1}, prizes={80,160,200,200};
            GUILayout.Label(questions[n]+"  +"+Number(prizes[n]),s);
            for(int i=0;i<3;i++)
                if(GUILayout.Button(options[n,i],s))
                {
                    if(i==answers[n]) PayOnce("job."+job,prizes[n],()=>State.activeJob="");
                    else Caption(new[]{"Air flows around the wing","Look for at least three places",
                        "Reverse order and direction","One circle, two triangles"}[n],3);
                    return;
                }
            if(GUILayout.Button(Say("اشارہ","Hint"),s)) Caption(Say("شکل، ترتیب اور گنجائش پر غور کریں۔","Compare shapes, sequence and capacity."),3);
            if(GUILayout.Button(Say("بعد میں","Pause"),s))
                RecordChange(()=>{if(!State.pausedJobs.Contains(job))State.pausedJobs.Add(job); State.activeJob="";});
            else if(GUILayout.Button(Say("چھوڑ دیں","Cancel"),s))
                RecordChange(()=>{State.activeJob=""; State.pausedJobs.Remove(job);});
        }
    }
}