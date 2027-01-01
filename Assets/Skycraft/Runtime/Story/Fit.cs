using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly string[] Zones={"Fuselage","Wing","Tail and surfaces","Landing gear","Powerplant","Energy systems","Cockpit","Cabin"};
        string RackCounts() => Say("موصول","Received")+" "+Number(State.received.Count)+"/48   "+
            Say("نصب","Fitted")+" "+Number(State.fitted.Count)+"/48";

        void RackSummary(GUIStyle s)
        {
            Readout(RackCounts(),s);
            var r=GUILayoutUtility.GetRect(100,132,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            var c=r.center;
            Art.MapInk.Plane(c,55,Art.Paint.Slate);
            for(int g=0;g<8;g++)
            {
                string group=((char)('A'+g)).ToString();
                var pos=c+new Vector2(new[]{0,36,0,-22,0,20,0,-9}[g],new[]{0,12,42,22,-45,6,-18,10}[g]);
                for(int j=0;j<6;j++)
                {
                    string id=group+"0"+(j+1);
                    var color=State.fitted.Contains(id)?Art.Paint.Gold:
                        State.received.Contains(id)?Art.Paint.Sky:Art.Paint.Ink;
                    Fill(new Rect(pos.x+(j-3)*4,pos.y,3,5),color);
                }
            }
        }
        LessonCard ReviewCard(int group)
        {
            string id=((char)('A'+group))+"01";
            if(Cards.TryGetValue(id,out var card)) return card;
            LessonCard Question(string prompt,string right,string wrong,string why,string example)=>
                new LessonCard(Sites[WorkshopSite(id)],StoreSample(id)==1,prompt,right,wrong,why,example);
            return group switch {
                0=>Question("What does the body frame provide?","Support","Decoration",
                    "The frame holds the body in shape. Paint changes its appearance.","Think about the ribs of an umbrella."),
                1=>Question("Face forward in the pilot's seat. Where is B01?","On your left","On your right",
                    "Left is measured from the pilot's view, even when the plane faces you.","Imagine looking out over the nose."),
                2=>Question("Which tail surface helps steady nose-up and nose-down motion?","Horizontal tail","Vertical fin",
                    "The horizontal surface helps steady pitch. The upright fin helps with direction.","Look for the level pair at the tail."),
                4=>Question("What change does the sealed engine model show?","Energy becomes rotation","Rotation becomes a stored message",
                    "The model turns energy into motion that spins the propeller.","Watch the turning hub."),
                5=>Question("Which symbol describes a tank?","Stored reserve","Message display",
                    "A tank holds a reserve for later use. A display reports information.","Picture a full water bottle."),
                6=>Question("Which picture pairs the pilot's control with a bank?","Tilted stick and tilted wings","Tilted stick and brighter lights",
                    "Banking tilts the wings. A light changes visibility.","Picture one wing rising as the other lowers."),
                _=>Question("Which window sample keeps the view clear?","Transparent glazing","Opaque cloth",
                    "Light passes through clear glazing so you can see outside.","Compare a window with its curtain.")
            };
        }

        int reviewGroup=-1;
        string FirstPending(int group,bool fitting)
        {
            for(int i=0;i<48;i++)
            {
                if(group>=0 && i/6!=group) continue;
                string id=((char)('A'+i/6))+"0"+(i%6+1);
                if(fitting ? !State.fitted.Contains(id) : !State.received.Contains(id)) return id;
            }
            return null;
        }

        void Inspection(GUIStyle s)
        {
            Readout(Say("رحیم کا ورچوئل معائنہ","Rahim’s virtual inspection"),s);
            string missing=FirstPending(-1,false);
            string unfitted=FirstPending(-1,true);
            void Row(string label,string id)
            {
                if(id==null) Readout("✓ "+label,s);
                else if(ActionButton(label+" → "+id+" · "+JournalIndex[id],s)) FocusInspection(id);
            }
            Row(Say("موصول","Received")+" "+Number(State.received.Count)+"/48",missing);
            Row(Say("نصب","Fitted")+" "+Number(State.fitted.Count)+"/48",unfitted);
            int reviews=0;
            for(int g=0;g<8;g++)
            {
                string stamp="review."+g;
                string id=((char)('A'+g))+"01";
                string title=id+" · "+Say("دہرائی","Review")+" · "+Zones[g];
                string pending=FirstPending(g,true);
                if(pending!=null) { Row(title,pending); continue; }
                if(State.lessons.Contains(stamp))
                {
                    reviews++;
                    Readout("✓ "+title,s);
                    continue;
                }
                if(ActionButton(title,s)) reviewGroup=g;
                if(reviewGroup!=g) continue;
                Readout(JournalIndex[id],s);
                CardQuiz(id,ReviewCard(g),s,stamp);
            }
            Readout(Say("دہرائیاں","Reviews")+" · "+Number(reviews)+"/8",s);
            string page=Say("ڈائری کا صفحہ","Recover the journal page");
            if(!State.pageRecovered)
            {
                if(ActionButton(page+" →",s))
                    FocusInspection(State.receipts.Contains("mehr")?missing:null);
                return;
            }
            Readout("✓ "+page,s);
            if(missing!=null || unfitted!=null || reviews!=8) return;
            if(State.receipts.Contains("inspection"))
            {
                Readout("★ "+Say("رحیم کا ورچوئل بیج","Rahim’s virtual badge")+" · 48/48",s);
                if(walker && ActionButton(Say("تربیتی میدان","Training field"),s))
                {
                    journal=false;
                    LaunchClub(true);
                }
                return;
            }
            Readout(Say("غلط لیبل ’پہیے ہوا میں لفٹ بناتے ہیں‘ درست کریں۔",
                "Correct the journal label ‘Wheels generate lift in flight.’ Which part should replace wheels?"),s);
            if(ActionButton(Say("پہیے","Wheels"),s)) Caption(ZonePurpose(3),4);
            if(ActionButton(Say("پر","Wings"),s) && RecordChange(()=>State.receipts.Add("inspection")))
                Caption("★ "+Say("رحیم کا ورچوئل بیج","Rahim’s virtual badge"),4);
        }
        // Callouts identify broad learning groups, never physical attachment points.
        static readonly Vector2[] ZonePoints={
            new Vector2(0,.34f),new Vector2(.73f,.18f),new Vector2(0,.83f),
            new Vector2(-.24f,.29f),new Vector2(0,-.9f),new Vector2(-.48f,0),
            new Vector2(0,-.48f),new Vector2(.04f,-.04f)
        };
        static readonly int[] ZoneRows={4,5,3,2,6,7,1,0};
        string fitAttempt;
        int fitSlot, missedZone=-1;

        string ZonePurpose(int zone)=>zone switch {
            0=>Say("دھڑ جہاز کی بنیادی شکل بناتا ہے۔","The body gives the aircraft its shape."),
            1=>Say("پر ہوا سے اٹھان پیدا کرتے ہیں۔","Wings create lift as air moves past."),
            2=>Say("دم اور متحرک سطحیں توازن اور رخ بدلنے میں مدد دیتی ہیں۔","The tail and moving surfaces help balance and steer."),
            3=>Say("پہیے زمین پر وزن سنبھالتے ہیں۔","Landing gear supports the plane on the ground."),
            4=>Say("انجن اور پروپیلر جہاز کو آگے بڑھاتے ہیں۔","The engine and propeller move the plane forward."),
            5=>Say("یہ نظام توانائی محفوظ اور فراہم کرتے ہیں۔","Energy systems store and supply energy."),
            6=>Say("پائلٹ یہاں آلات پڑھتا اور جہاز چلاتا ہے۔","Pilots read instruments and use controls here."),
            _=>Say("کیبن میں نشستیں، کھڑکیاں اور دیگر سہولتیں ہیں۔","The cabin group includes seats, windows and accessories.")
        };

        static void ZoneSymbol(Vector2 center,float scale,int zone,Art.Paint color)
        {
            void Stroke(float x,float y,float u,float v)=>
                Art.MapInk.Line(center+new Vector2(x,y)*scale,center+new Vector2(u,v)*scale,3,color);
            switch(zone)
            {
                case 0:
                    Stroke(0,-1,-.45f,-.4f); Stroke(0,-1,.45f,-.4f);
                    Stroke(-.45f,-.4f,0,1); Stroke(.45f,-.4f,0,1); break;
                case 1:
                    Stroke(-1,.4f,0,-.4f); Stroke(0,-.4f,1,.4f); Stroke(-1,.4f,1,.4f); break;
                case 2:
                    Stroke(0,-1,0,1); Stroke(-1,-.35f,1,-.35f); Stroke(-.45f,1,.45f,1); break;
                case 3: case 6:
                    for(int i=0;i<16;i++)
                    {
                        float a=i*Mathf.PI/8,b=(i+1)*Mathf.PI/8;
                        Stroke(Mathf.Cos(a),Mathf.Sin(a),Mathf.Cos(b),Mathf.Sin(b));
                    }
                    if(zone==6) Stroke(0,0,.53f,-.56f);
                    else Stroke(-.44f,0,.44f,0);
                    break;
                case 4:
                    Stroke(-.72f,-.72f,.72f,.72f); Stroke(-.72f,.72f,.72f,-.72f); break;
                case 5:
                    Stroke(.35f,-1,-.55f,0); Stroke(-.55f,0,.55f,0); Stroke(.55f,0,-.35f,1); break;
                default:
                    Stroke(-.65f,-1,-.65f,.35f); Stroke(-.65f,.35f,.8f,.35f); Stroke(.55f,.35f,.55f,1); break;
            }
        }

        int ZoneMap(int target,bool fitted)
        {
            Rect board=GUILayoutUtility.GetRect(120,280,GUILayout.ExpandWidth(true));
            bool draw=Event.current.type==EventType.Repaint;
            float size=Mathf.Clamp((board.width-124)*.46f,1,96);
            if(draw)
            {
                Fill(board,Art.Paint.Ink);
                Art.MapInk.Plane(board.center,size,Art.Paint.Snow);
                ZoneSymbol(new Vector2(board.center.x,board.y+19),13,target,Art.Paint.Gold);
            }
            int choice=-1;
            for(int i=0;i<ZoneRows.Length;i++)
            {
                int zone=ZoneRows[i];
                bool left=i<4;
                Rect button=new Rect(left?board.x+3:board.xMax-55,board.y+9+68*(i%4),52,56);
                var tint=zone==missedZone?Art.Paint.Copper:
                    zone==target && (fitted || missedZone>=0 || Difficulty==0)?Art.Paint.Gold:Art.Paint.Sky;
                if(!fitted && GUI.Button(button,GUIContent.none,GUIStyle.none)) choice=zone;
                if(!draw) continue;
                Vector2 point=board.center+ZonePoints[zone]*size;
                Art.MapInk.Line(button.center,point,2,tint);
                Fill(new Rect(point.x-4,point.y-4,8,8),tint);
                Fill(button,Art.Paint.Slate);
                Art.MapInk.Frame(button);
                ZoneSymbol(button.center,15,zone,tint);
            }
            return choice;
        }

        void FitPanel(string part,GUIStyle s)
        {
            if(!State.received.Contains(part)) return;
            if(fitAttempt!=part || fitSlot!=Slot)
            {
                fitAttempt=part;
                fitSlot=Slot;
                missedZone=-1;
            }
            int target=part[0]-'A';
            bool fitted=State.fitted.Contains(part);
            if(!fitted) Readout(Say("اوپر والا سنہری نشان خاکے پر چنیں یا نام دبائیں۔",
                "Match the gold symbol above the plane or choose a zone by name."),s);
            int choice=ZoneMap(target,fitted);
            if(fitted)
            {
                Readout("✓ "+Zones[target]+" · "+ZonePurpose(target),s);
                Readout(RackCounts(),s);
                return;
            }
            if(missedZone>=0)
            {
                Readout("Zara · "+Zones[missedZone]+" · "+ZonePurpose(missedZone),s);
                Readout(part+" · "+Functions[IndexOfPart(part)]+" → "+ZonePurpose(target),s);
            }
            for(int i=0;i<Zones.Length;i++)
                if(ActionButton(Zones[i],s)) choice=i;
            if(choice<0) return;
            if(choice!=target)
            {
                missedZone=choice;
                Caption("Zara · "+ZonePurpose(choice),4);
                return;
            }
            if(RecordChange(()=>
            {
                State.fitted.Add(part);
                if(part=="A01" && !State.discoveries.Contains("blue.chest")) State.discoveries.Add("blue.chest");
            }))
            {
                missedZone=-1;
                if(GroupCount(target,State.fitted)==6) reviewGroup=target;
                installedView=true;
                snapTime=Time.unscaledTime;
                Caption("✓ "+part+" · "+Zones[target]+" · "+Functions[IndexOfPart(part)],4);
            }
        }
    }
}
