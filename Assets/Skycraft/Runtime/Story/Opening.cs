using UnityEngine;
using Skycraft.Actors;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool OpeningDue => State.storyStarted && !State.discoveries.Contains("opening") &&
            !State.lessons.Contains("intro.0") && !State.receipts.Contains("grant");
        bool Opening => View==Page.Story && OpeningDue && currentPlace=="W1";
        bool showHistory;
        readonly string[] introVoices={"rahim","ayaan","zara","rahim","zara","ayaan","rahim"};
        GameObject openingSet;
        ActorRig[] greeting;
        float lineStart;
        int shotNumber=-1;
        string Introduction(int i) => i switch
        {
            0=>Say("ہر بڑی ایجاد ایک سوال سے شروع ہوتی ہے۔ یہ کہانی تم دونوں پوری کرو گے۔",
                "Every invention starts with a question. You two can finish this story."),
            1=>Say("لیکن استاد جی، ہم شروع کہاں سے کریں؟","But where do we start?"),
            2=>Say("یہ پرانی ڈائری کس کی ہے؟","Whose old journal is this?"),
            3=>Say("میرے استاد کی۔ اس میں جہاز کے حصوں کی باتیں ہیں۔","My teacher's. It tells us about the parts of a plane."),
            4=>Say("رکیے، اس کا ایک صفحہ غائب ہے!","Wait, a page is missing!"),
            5=>Say("شاید باقی صفحات میں کوئی اشارہ ہو۔","Maybe the other pages hold a clue."),
            _=>Say("پہلے ان تین نشانوں پر غور کرو۔ مل کر سوچو۔","Look at these three symbols first. Think together.")
        };
        void StageOpening()
        {
            if(!openingSet)
            {
                openingSet=new GameObject("The missing page");
                openingSet.transform.SetParent(yard.transform,false);
                greeting=new[]{ActorRig.Child("ayaan",openingSet.transform),ActorRig.Child("zara",openingSet.transform),
                    ActorRig.Spawn("rahim",openingSet.transform)};
                walker.gameObject.SetActive(false);
                if(friend) friend.gameObject.SetActive(false);
                foreach(var actor in locals) if(actor) actor.gameObject.SetActive(false);
                shotNumber=-1;
            }
            int line=Mathf.Clamp(State.openingLine,0,6);
            if(shotNumber!=line)
            {
                if(line==2) WorldSound(WorldSynth.Event.Creak);
                if(line==4) WorldSound(WorldSynth.Event.Paper);
                shotNumber=line;
                Narrate(Introduction(line));
                lineStart=Time.unscaledTime;
            }
            bool inside=line>=2,still=Option("reduce") || SystemInfo.systemMemorySize<=1536;
            float t=still?1:Mathf.Clamp01((Time.unscaledTime-lineStart)*.28f);
            float advance=line==0?t:1;
            var desk=new Vector3(11,1,14.32f);
            for(int i=0;i<3;i++)
            {
                var actor=greeting[i];
                actor.ReduceMotion=still;
                bool talking=actor.Identity==introVoices[line];
                actor.Speaking=talking;
                actor.Expression=talking?ActorRig.Mood.Happy:ActorRig.Mood.Curious;
                if(line==4) actor.Expression=ActorRig.Mood.Surprised;
                actor.Pose=talking?(line==4?ActorRig.Gesture.Point:ActorRig.Gesture.Explain):ActorRig.Gesture.Rest;
                float side=i==0?-1:i==1?1:0;
                actor.transform.position=inside?
                    new Vector3(11+side*.86f,0,i==2?15.34f:13.21f):
                    new Vector3(11+side*.8f,0,i==2?9.63f:4+advance*3.7f);
                actor.transform.rotation=Quaternion.LookRotation(inside?
                    Vector3.ProjectOnPlane(desk-actor.transform.position,Vector3.up):
                    (i==2?Vector3.back:Vector3.forward));
            }
            var eye=inside?new Vector3(8.48f,2.24f,12.28f+t*.18f):new Vector3(7.6f+t,2.5f,3.2f+t);
            var target=inside?desk+Vector3.up*.24f:new Vector3(11,1.5f,8);
            follow.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(target-eye));
            follow.backgroundColor=inside?Color.gray:skyTones[0];
            Shader.SetGlobalVector(LightKey,inside?daylight[2]:daylight[0]);
        }
        void FinishOpening()
        {
            if(!RecordChange(()=>
            {
                if(!State.discoveries.Contains("opening")) State.discoveries.Add("opening");
                State.checkpoint="desk";
                State.openingLine=0;
            })) return;
            StopVoice();
            if(openingSet) Destroy(openingSet);
            walker.gameObject.SetActive(true);
            PlaceSafely(new Vector3(11,.09f,10.65f));
            walker.transform.rotation=Quaternion.identity;
            bearing=0;
            reach=zoom=2.65f;
            Residents(true);
            journal=false;
            Caption(Say("میز پر ڈائری دیکھیں۔","Walk to the desk and inspect the journal."),4);
        }
        void OpeningPanel(Rect safe,float unit,GUIStyle style)
        {
            int line=Mathf.Clamp(State.openingLine,0,6);
            float top=Screen.height-safe.yMax;
            if(line>=2) RainStrokes(Option("reduce")?0:Time.time*.5f);
            var area=new Rect(safe.x,top+safe.height-2.4f*unit,safe.width,2.4f*unit);
            Fill(area,Paint.Ink);
            HudLabel(new Rect(area.x+12,area.y,area.width-3.1f*unit,area.height),
                Catalog.People[introVoices[line]]+" · "+Introduction(line),style);
            if(HudButton(new Rect(safe.xMax-2.5f*unit,top,2.5f*unit,unit),Say("چھوڑیں","Skip"),style))
            {
                FinishOpening();
                return;
            }
            if(HudButton(new Rect(safe.xMax-2.7f*unit,area.center.y-.5f*unit,2.6f*unit,unit),
                TextFor("continue"),style))
            {
                if(line==6) FinishOpening();
                else RecordChange(()=>State.openingLine=line+1);
            }
        }

        string RoleOf(int i)=>i switch
        {
            0=>Say("ہوا پر کے گرد بہتی ہے اور لفٹ بنتی ہے۔","Air flowing around a wing helps generate lift."),
            1=>Say("پروپیلر ہوا پیچھے دھکیلتا ہے، جہاز آگے بڑھتا ہے۔","The propeller moves air backward for forward thrust."),
            _=>Say("پہیے زمین پر وزن سنبھالتے ہیں۔","The wheels support the plane on the ground.")
        };

        void SymbolSketch(int i)
        {
            var r=GUILayoutUtility.GetRect(120,TouchHeight*1.55f,GUILayout.ExpandWidth(true));
            var c=r.center;
            float size=r.height*.36f;
            float angle=Option("reduce")?30:Time.time*95;
            if(i==0)
            {
                MapInk.Plane(c,size,Paint.Gold);
                for(int j=-1;j<=1;j+=2)
                {
                    var p=c+Vector2.right*size*j*1.45f;
                    MapInk.Line(p+Vector2.up*size,p-Vector2.up*size,2,Paint.Sky);
                    MapInk.Line(p-Vector2.up*size,p+new Vector2(-.23f,-.6f)*size,2,Paint.Sky);
                }
                return;
            }
            var axis=(Vector2)(Quaternion.Euler(0,0,angle)*Vector3.up);
            if(i==1)
            {
                MapInk.Line(c-axis*size,c+axis*size,size*.29f,Paint.Gold);
                MapInk.Line(c,c+Vector2.right,12,Paint.Cream);
                return;
            }
            MapInk.Line(c-Vector2.right*size*2+Vector2.up*size,c+Vector2.right*size*2+Vector2.up*size,3,Paint.Sky);
            MapInk.Line(c-axis*size,c+axis*size,3,Paint.Gold);
            for(int j=0;j<16;j++)
            {
                Vector2 Rim(int k)=>c+(Vector2)(Quaternion.Euler(0,0,k*22.5f)*Vector3.up)*size;
                MapInk.Line(Rim(j),Rim(j+1),4,Paint.Cream);
            }
        }
    }
}
