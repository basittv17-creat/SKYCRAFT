using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        readonly string[] offers={"Study","Delivery","Science fair","Vault of patterns"};
        void JobBoard(GUIStyle s)
        {
            Readout(Say("مہر: کام ابھی یا بعد میں کر لو۔","Mehr: Choose a task or come back later."),s);
            if(string.IsNullOrEmpty(State.activeJob))
            {
                foreach(var id in offers)
                {
                    if(State.receipts.Contains("job."+id)) { Readout("✓ "+id); continue; }
                    if(ActionButton((State.pausedJobs.Contains(id)?"▶ ":"+ ")+id,s))
                    {
                        RecordChange(()=>
                        {
                            State.activeJob=id;
                            State.pausedJobs.Remove(id);
                            if(State.receipts.Contains("mehr") && !State.discoveries.Contains("contract.route"))
                                State.discoveries.Add("contract.route");
                        });
                        return;
                    }
                }
                return;
            }
            string job=State.activeJob;
            Readout(job,s);
            int n=System.Array.IndexOf(offers,job);
            if(n<0) { RecordChange(()=>State.activeJob=""); return; }
            string[] questions={"Which creates lift?","1 + 2 boxes. Smallest service that fits?",
                "Mirror ◀ ● from right to left","● ▲ ▲ ● ▲ ?"};
            string[,] options={{"Wheel","Wing","Cabin"},{"Train · 4","Bus · 2","Shuttle · 1"},
                {"◀ ●","● ◀","● ▶"},{"●","▲","■"}};
            int[] answers={1,0,2,1}, prizes={80,160,200,200};
            Readout(questions[n]+"  +"+Number(prizes[n]),s);
            for(int i=0;i<3;i++)
                if(ActionButton(options[n,i],s))
                {
                    if(i==answers[n]) PayOnce("job."+job,prizes[n],()=>State.activeJob="");
                    else Caption(new[]{"Air flows around the wing","Look for at least three places",
                        "Reverse order and direction","One circle, two triangles"}[n],3);
                    return;
                }
            if(ActionButton(Say("اشارہ","Hint"),s)) Caption(Say("شکل، ترتیب اور گنجائش پر غور کریں۔","Compare shapes, sequence and capacity."),3);
            if(ActionButton(Say("بعد میں","Pause"),s))
                RecordChange(()=>{if(!State.pausedJobs.Contains(job))State.pausedJobs.Add(job); State.activeJob="";});
            else if(ActionButton(Say("چھوڑ دیں","Cancel"),s))
                RecordChange(()=>{State.activeJob=""; State.pausedJobs.Remove(job);});
        }
    }
}