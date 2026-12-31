using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        int taskIndex,stage,visited;
        bool showTasks;
        Vector2 taskScroll;
        string TaskId(int n)=>currentPlace+"."+n;
        void ResetActivities() { ReleaseFraming(); showTasks=false; taskIndex=stage=visited=0; }

        void Activities(Rect safe,float u,GUIStyle style)
        {
            if(!walker || !follow || currentPlace!=State.region || owner!=Slot) return;
            var button=new Rect(safe.xMax-2.5f*u,Screen.height-safe.yMax+5,2.45f*u,u*.8f);
            if(HudButton(button,showTasks?"×":(State.locale=="ur-PK"?"سرگرمیاں":"Tasks"),style))
                showTasks=!showTasks;
            if(!showTasks) { ReleaseFraming(); return; }
            Reticle();
            float w=Mathf.Min(4.6f*u,safe.width*.42f);
            GUILayout.BeginArea(new Rect(safe.xMax-w,button.yMax,w,u*3.9f),GUI.skin.box);
            taskScroll=GUILayout.BeginScrollView(taskScroll);
            if(taskIndex==0)
            {
                for(int i=1;i<=2;i++)
                    if(ActionButton(currentPlace+" · "+Number(i)+(State.discoveries.Contains(TaskId(i))?" ✓":" +50"),style,GUILayout.MinHeight(u)))
                    { taskScroll=Vector2.zero; taskIndex=i; stage=visited=0; }
            }
            else
            {
                if(ActionButton("←")) { ReleaseFraming(); taskIndex=stage=visited=0; }
                else RunTask();
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void RunTask()
        {
            bool a=taskIndex==1;
            switch(currentPlace)
            {
                case "W1":
                    if(a) PhotoTask("Bridge + roof + peak",false);
                    else KiteTable();
                    break;
                case "W2":
                    if(a) Berths();
                    else ClockLane();
                    break;
                case "W3":
                    if(a) Match("Mirror the bridge  ▲ ■ ●  from right to left","●","■","▲");
                    else Trail("Collect flowers + tea together, deliver at station",2);
                    break;
                case "W4":
                    if(a) Trail("Take either track to all three flags",3);
                    else
                    {
                        Readout("Rotate the constellation to face north");
                        Readout(new[]{"★ → ★","★ ↓ ★","★ ← ★","★ ↑ ★"}[stage]);
                        if(ActionButton("Rotate 90°")) stage=(stage+1)%4;
                        if(ActionButton("Confirm")) { if(stage==3) Award(); else Caption("↑",2); }
                    }
                    break;
                case "W5":
                    if(a) PhotoTask("Two cliffs + arch",false);
                    else Trail("Choose your own buoy order",3,true);
                    break;
                case "W6":
                    if(a) PhotoTask("Lamp + northern lights at night",true);
                    else Match("Ice reflection: widest → narrowest","■■■","■■","■");
                    break;
            }
        }
        bool ExploringLane => currentPlace=="W2" && showTasks && taskIndex==2;
        void Berths()
        {
            Readout(Say("کشتی کے دونوں نشان گودی پر ملائیں۔","Match both boat markings to the dock."));
            Readout(stage==0?"▱  ★  ≈":"▱  ✓  ≈");
            string[] choices={"≈ ★","★ ≈","★ ●"};
            if(stage==0)
            {
                for(int i=0;i<choices.Length;i++)
                {
                    if(!ActionButton(choices[i])) continue;
                    if(i==1) stage=1;
                    else Caption(i==0?Say("پہلے ستارہ ہے۔","The star comes first."):
                        Say("دوسرا نشان لہر ہے۔","Look for a wave in second place."),3);
                    return;
                }
            }
            else
            {
                Readout(Say("پہلے نشان کے دائیں کون سا نشان ہے؟","Which sign is right of the first one?"));
                if(ActionButton("★")) Caption("★ → ≈",2);
                if(ActionButton("≈")) Award();
            }
        }

        void ClockLane()
        {
            Readout(Say("بغیر نقشے کے بازار میں ڈھونڈیں۔","Explore the market by sight."));
            string[] places={Say("سنہری گھنٹی","Gold bell"),Say("نیلی چھت","Blue roof"),Say("گھڑی","Clock")};
            Readout(Number(stage+1)+" / 3 · "+places[stage]);
            if(ActionButton(Say("یہاں دیکھیں","Look here")))
            {
                if((walker.transform.position-flags[stage]).sqrMagnitude>9)
                    Caption(Say("دکانوں کے سامنے نشان تلاش کریں۔","Look along the front of the stalls."),3);
                else if(stage==2) Award();
                else { Caption("✓ "+places[stage],2); stage++; }
            }
            if(ActionButton(TextFor("map")))
            {
                // The player may always leave the map-free challenge.
                showTasks=false;
                stage=0;
                localMap=true;
                movement=lookInput=Vector2.zero;
                walkingTo=false;
            }
        }

        void Award()
        {
            var id=TaskId(taskIndex);
            if(!State.discoveries.Contains(id))
            {
                State.discoveries.Add(id);
                State.credits+=50;
                if(!Save())
                {
                    State.credits-=50;
                    State.discoveries.Remove(id);
                    Caption(TextFor(SaveError),4);
                    return;
                }
                Caption("+50 · "+id,3);
            }
            else Caption("✓ "+id,2);
            ResetActivities();
        }
        void PhotoTask(string title,bool night)
        {
            Readout(title);
            int count=0;
            foreach(var p in photoPoints)
            {
                var v=follow.WorldToViewportPoint(p);
                if(v.z>0 && v.x>.025f && v.x<.965f && v.y>.09f && v.y<.91f) count++;
            }
            Readout(Number(count)+" / 3");
            if(ActionButton(aligned?Say("آزاد زاویہ","Free angle"):Say("خودکار سیدھ","Auto frame")))
            {
                FrameTargets();
                return;
            }
            if(ActionButton("◎",GUILayout.MinHeight(38)))
            {
                if(count==3 && (!night || DayPeriod==3))
                {
                    PlayerPrefs.SetString("sky.frame."+Slot+"."+TaskId(taskIndex),
                        JsonUtility.ToJson(new Shot{position=follow.transform.position,rotation=follow.transform.rotation,period=DayPeriod}));
                    Award();
                }
                else Caption(night && DayPeriod!=3?"Map → Night":"Move back and rotate the camera",3);
            }
        }
        [System.Serializable] sealed class Shot { public Vector3 position; public Quaternion rotation; public int period; }

        void Match(string prompt,params string[] items)
        {
            Readout(prompt);
            Readout(Number(stage)+" / "+Number(items.Length));
            GUILayout.BeginHorizontal();
            for(int j=0;j<items.Length;j++)
            {
                int i=(j+1)%items.Length;
                if(!ActionButton(items[i],GUILayout.MinHeight(38))) continue;
                if(i==stage)
                {
                    if(stage+1==items.Length) Award();
                    else stage++;
                }
                else Caption("→ "+items[stage],2);
                break;
            }
            GUILayout.EndHorizontal();
        }

        void Trail(string title,int total,bool any=false)
        {
            Readout(title);
            GUILayout.BeginHorizontal();
            for(int i=0;i<total;i++)
            {
                if((visited&(1<<i))!=0) continue;
                var p=flags[i];
                float distance=Vector3.Distance(walker.transform.position,p);
                if(!ActionButton(Number(i+1)+" · "+Number(Mathf.RoundToInt(distance))+"m",GUILayout.MinHeight(42))) continue;
                if(distance>2.6f)
                {
                    PlayerPrefs.SetInt(PinKey,Mathf.RoundToInt(200+p.z*10)*401+Mathf.RoundToInt(200+p.x*10));
                    Caption("→ "+Number(i+1),2);
                }
                else if(any || i==stage)
                {
                    if(any && currentPlace=="W5" && !State.discoveries.Contains(TaskId(taskIndex)))
                    {
                        string prefix="buoy."+stage+".";
                        State.discoveries.RemoveAll(x=>x.StartsWith(prefix,System.StringComparison.Ordinal));
                        State.discoveries.Add(prefix+i);
                    }
                    if(stage+1==total) Award();
                    else { visited|=1<<i; stage++; }
                }
                else Caption("→ "+Number(stage+1),2);
                break;
            }
            GUILayout.EndHorizontal();
        }
    }
}