using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        int taskIndex,stage,visited;
        bool showTasks;
        Vector2 taskScroll;
        string TaskId(int n)=>currentPlace+"."+n;
        void ResetActivities() { routeLength=0; ReleaseFraming(); flagRun=false; showTasks=false; taskIndex=stage=visited=0; }

        string ActivityTitle(int index)=>index switch
        {
            0=>Say("چوٹی کی تصویر","Photograph the peak"),
            1=>Say("پتنگ کا نقش","Kite pattern"),
            2=>Say("گھاٹ کے نشان","Dock markings"),
            3=>Say("بازار کی تلاش","Market search"),
            4=>Say("پل کا عکس","Bridge reflection"),
            5=>Say("ٹوکریاں پہنچائیں","Basket delivery"),
            6=>Say("صحرائی راستہ","Desert circuit"),
            7=>Say("ستاروں کا نقشہ","Star chart"),
            8=>Say("محراب کی تصویر","Photograph the arch"),
            9=>Say("تیرتے نشانوں کا راستہ","Buoy trail"),
            10=>Say("شمالی روشنیوں کی تصویر","Photograph the aurora"),
            _=>Say("برف کے جوڑے","Ice pairs")
        };

        void Activities(Rect safe,float u,GUIStyle style)
        {
            if(!walker || !follow || currentPlace!=State.region || owner!=Slot) return;
            var button=new Rect(safe.xMax-2.5f*u,Screen.height-safe.yMax+5,2.45f*u,u*.8f);
            if(HudButton(button,showTasks?"×":Say("سرگرمیاں","Tasks"),style))
                showTasks=!showTasks;
            if(!showTasks) { ReleaseFraming(); return; }
            Reticle();
            float w=Mathf.Min(4.6f*u,safe.width*.42f);
            GUILayout.BeginArea(new Rect(safe.xMax-w,button.yMax,w,u*3.9f),GUI.skin.box);
            taskScroll=GUILayout.BeginScrollView(taskScroll);
            if(taskIndex==0)
            {
                for(int i=1;i<=2;i++)
                    if(ActionButton(ActivityTitle(RegionNumber(currentPlace)*2+i-1)+
                        (State.discoveries.Contains(TaskId(i))?" ✓":" +50 SC"),style,GUILayout.MinHeight(u)))
                    { taskScroll=Vector2.zero; taskIndex=i; stage=visited=0; }
            }
            else
            {
                if(ActionButton("←")) { ReleaseFraming(); routeLength=0; flagRun=false; taskIndex=stage=visited=0; }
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
                    if(a) PhotoTask(Say("پل + چھت + چوٹی","Bridge + roof + peak"),false);
                    else KiteTable();
                    break;
                case "W2":
                    if(a) Berths();
                    else ClockLane();
                    break;
                case "W3":
                    if(a) ReflectionGame();
                    else Baskets();
                    break;
                case "W4":
                    if(a) DesertTrack();
                    else Constellation();
                    break;
                case "W5":
                    if(a) PhotoTask(Say("دو چٹانیں + محراب","Two cliffs + arch"),false);
                    else BuoyRoute();
                    break;
                case "W6":
                    if(a) PhotoTask(Say("رات میں چراغ + شمالی روشنیاں","Lamp + northern lights at night"),true);
                    else IcePairs();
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
                if(!PayOnce("activity."+id,50,()=>State.discoveries.Add(id))) return;
                int stars=TrustedRegions();
                string prize=StickerName(System.Array.IndexOf(RegionOrder,currentPlace)*2+taskIndex-1);
                if(!State.discoveries.Contains(TaskId(3-taskIndex)))
                {
                    if(stars==3) prize+=Say(" · نیلا جہاز"," · Blue plane");
                    if(stars==6)
                    {
                        prize+=Say(" · یادگاری اسکارف"," · Club scarf");
                        if(walker) walker.GetComponent<Actors.ActorRig>().WearClubScarf();
                    }
                }
                Caption("+50 SC · "+prize,4);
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
            if(night && DayPeriod!=3 && ActionButton(Say("رات چنیں","Choose night")))
            {
                PlayerPrefs.SetInt("sky.clock."+Slot,3);
                NorthernLights(3);
                return;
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
                else Caption(night && DayPeriod!=3?Say("نقشہ → رات","Map → Night"):Say("پیچھے ہٹیں اور کیمرا گھمائیں","Move back and rotate the camera"),3);
            }
        }
        [System.Serializable] sealed class Shot { public Vector3 position; public Quaternion rotation; public int period; }

        void IcePairs()
        {
            Readout(Say("برف کا درست عکس چنیں۔","Match the ice to its reflection.")+" "+Number(stage+1)+"/3");
            float h=TouchHeight*2.35f;
            Rect r=GUILayoutUtility.GetRect(120,h,GUILayout.ExpandWidth(true));
            Fill(new Rect(r.x,r.center.y,r.width,h*.5f),Art.Paint.Sea);
            void Silhouette(int shape,float x,float direction)
            {
                float step=Mathf.Min(r.width*.077f,h*.16f);
                for(int k=0;k<=shape;k++)
                {
                    float cx=x+(k-shape*.5f)*step;
                    float top=r.center.y+direction*(1.28f+k*.45f)*step;
                    Vector2 tip=new Vector2(cx-step*.14f,top);
                    Art.MapInk.Line(new Vector2(cx-step*.52f,r.center.y),tip,4,Art.Paint.Snow);
                    Art.MapInk.Line(tip,new Vector2(cx+step*.52f,r.center.y),4,Art.Paint.Sky);
                }
            }
            Silhouette(stage,r.center.x,-1);
            for(int i=0;i<3;i++)
                Silhouette((i+stage*2+1)%3,r.x+r.width*(i+.5f)/3,1);
            GUILayout.BeginHorizontal();
            for(int i=0;i<3;i++)
            {
                if(!ActionButton(Number(i+1))) continue;
                if((i+stage*2+1)%3!=stage)
                    Caption(Say("چوٹیوں کی تعداد اور لمبائی دیکھیں۔","Count the peaks and compare their heights."),3);
                else if(stage==2) Award();
                else stage++;
                break;
            }
            GUILayout.EndHorizontal();
        }

        static readonly string[] BuoySymbols={"○","△","□"};
        readonly int[] courseBuoys=new int[3];
        int routeLength;
        bool NavigatingBuoys => currentPlace=="W5" && taskIndex==2 && showTasks &&
            routeLength==3 && OnWater;
        void BuoyRoute()
        {
            Readout(Say("تین بوئیوں کی ترتیب چنیں۔","Plan a course through three buoys."));
            string chart="";
            for(int i=0;i<routeLength;i++)
                chart+=(i==stage?"▶ ":" ")+BuoySymbols[courseBuoys[i]]+(i<stage?" ✓":"");
            Readout(chart);
            if(routeLength<3)
            {
                GUILayout.BeginHorizontal();
                for(int i=0;i<3;i++)
                {
                    if(System.Array.IndexOf(courseBuoys,i,0,routeLength)>=0) continue;
                    if(ActionButton(BuoySymbols[i])) { courseBuoys[routeLength++]=i; break; }
                }
                GUILayout.EndHorizontal();
            }
            else if(!OnWater)
            {
                if(riding=="")
                {
                    if(ActionButton(Say("کشتی میں جائیں","Board the boat"))) Sail("boat");
                }
                else Readout(Say("سواری سے اتر کر کشتی لیں۔","Leave the ride to board a boat."));
            }
            else
            {
                int index=courseBuoys[stage];
                float d=Vector3.Distance(walker.transform.position,flags[index]);
                Readout(BuoySymbols[index]+" · "+Number(Mathf.RoundToInt(d))+" "+Say("میٹر","m"));
                if(ActionButton(Say("نشان لیں","Check in")))
                {
                    if(d>3) Caption(Say("کچھ اور قریب جائیں۔","Sail a little closer."),2);
                    else if(stage<2) stage++;
                    else
                    {
                        if(!State.discoveries.Contains(TaskId(2)))
                        {
                            State.discoveries.RemoveAll(v=>v.StartsWith("buoy.",System.StringComparison.Ordinal));
                            for(int i=0;i<3;i++) State.discoveries.Add("buoy."+i+"."+courseBuoys[i]);
                        }
                        Award();
                        return;
                    }
                }
            }
            if(ActionButton("↺")) stage=routeLength=0;
        }
    }
}
