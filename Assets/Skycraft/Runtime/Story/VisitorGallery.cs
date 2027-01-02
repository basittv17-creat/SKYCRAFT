using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        string visitingPart;
        int visitorSlot;
        float tourStart;
        bool tourPaused;
        float tourPosition;

        static int WorkshopSite(string id)=>id=="B06"?0:id=="H04"?5:id[0]-'A';

        string VisitorTitle(int site)=>site switch {
            0=>Say("حنا • شمالی دھات گھر","Hina · North Metal Works"),
            1=>Say("زارا • ہوا گھر","Zara · Aero Factory"),
            2=>Say("رحیم • ہوا گھر کی بالکونی","Rahim · Wind balcony"),
            4=>Say("رحیم • توانائی میوزیم","Rahim · Powerplant Museum"),
            5=>Say("حنا • سرکٹ مرکز","Hina · Circuit Center"),
            6=>Say("زارا • آلات کی لیب","Zara · Avionics Lab"),
            _=>Say("بلال • پہیہ گھر","Bilal · Gear & Wheel Works")
        };

        string ExhibitTitle(string id,int site)=>id switch {
            "A05"=>Say("ورکشاپ کا گودام","Workshop supply depot"),
            "A04"=>Say("مواد کی تجربہ گاہ","Materials Lab"),
            _=>site==7?CabinSite(id):VisitorTitle(site)
        };

        string StrutObservation()=>Say("دونوں سنہری لکیروں کو جسم سے پر تک دیکھیں۔",
            "Follow both gold braces from the lower body to the underside of the wing.");

        void StrutDiagram(int symbol,float progress)
        {
            bool trainer=symbol<0;
            float height=trainer?Mathf.Clamp(Screen.height*.25f,112,240):66;
            Rect board=GUILayoutUtility.GetRect(100,height,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(board,Paint.Ink);
            float unit=Mathf.Min(board.width/12,height/5);
            Vector2 Point(float x,float y)=>board.center+new Vector2(x,y)*unit;
            if(trainer)
            {
                MapInk.Line(Point(-5,-1.3f),Point(5,-1.3f),unit*.52f,Paint.Sky);
                MapInk.Line(Point(0,-1.3f),Point(0,1.6f),unit*1.7f,Paint.Cream);
            }
            for(int side=-1;side<=1;side+=2)
            {
                Vector2 foot=Point(side*.8f,1.2f);
                Vector2 tip=Point(side*3.4f,-1.1f);
                if(symbol==1) foot.y=tip.y;
                if(symbol==2) foot.x=tip.x;
                if(symbol==3) { foot.y=tip.y; tip.y=Point(0,1.2f).y; }
                Vector2 end=Vector2.Lerp(foot,tip,Mathf.SmoothStep(0,1,progress));
                MapInk.Line(foot,end,unit*.28f,Paint.Gold);
                Vector2 radius=Vector2.right*unit*.21f;
                MapInk.Line(foot-radius,foot+radius,unit*.42f,Paint.Sea);
                MapInk.Line(end-radius,end+radius,unit*.42f,Paint.Sea);
            }
            MapInk.Frame(board);
        }

        static float SkinArch(float u)=>4*u*(1-u);

        string WingSkinObservation()=>Say("نیلی تہہ سنہری سانچے کے خم پر بیٹھتی ہے۔ درمیان میں خلا دیکھیں۔",
            "Watch the gap between the blue skin and the gold form as the skin settles onto the curve.");

        void WingSkinDiagram(int option,float progress,float height)
        {
            Rect board=GUILayoutUtility.GetRect(100,height,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(board,Paint.Ink);
            float span=Mathf.Min(board.width*.84f,height*4);
            bool demo=option<0;
            float lift=demo? .34f*(1-Mathf.SmoothStep(0,1,progress)):0;
            Vector2 Profile(float u,int shape,float offset)
            {
                float middle=Mathf.Max(0,1-6*Mathf.Abs(u-.5f));
                float bend=shape==1? .22f*middle:shape==2?-.27f*middle:0;
                return board.center+new Vector2((u-.5f)*span,
                    height*((demo? .35f:.18f)-.36f*SkinArch(u)-bend-offset));
            }
            for(int i=0;i<36;i++)
            {
                float a=i/36f,b=(i+1)/36f;
                if(demo) MapInk.Line(Profile(a,0,0),Profile(b,0,0),8,Paint.Gold);
                if(option==3 && i>=15 && i<21) continue;
                MapInk.Line(Profile(a,option,lift),Profile(b,option,lift),4,
                    option==4?Paint.Gold:Paint.Sky);
            }
            MapInk.Frame(board);
        }

        string RibObservation()=>Say("تین پسلیوں کے اگلے کنارے ایک لکیر پر ہیں۔ ان کی لمبائی کا موازنہ کریں۔",
            "The three ribs start at the same line. Compare how far each reaches.");

        void RibDiagram(float progress,bool puzzle)
        {
            Rect board=GUILayoutUtility.GetRect(100,Mathf.Clamp(Screen.height*.36f,136,320),GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(board,Paint.Ink);
            float scale=Mathf.Min(board.width/20,board.height/12);
            Vector2 start=board.center-new Vector2(6,0)*scale;
            MapInk.Line(start-Vector2.up*5*scale,start+Vector2.up*5*scale,2,Paint.Slate);
            for(int row=0;row<3;row++)
            {
                int rank=puzzle?(row+2)%3:row;
                float length=(6+4*rank)*scale;
                Vector2 origin=start+Vector2.up*((row-1)*3.75f+.5f)*scale;
                if(puzzle) GUI.Label(new Rect(origin.x-3*scale,origin.y-12,28,24),((char)('A'+row)).ToString());
                Vector2 Point(float u,float side)=>origin+new Vector2(u,Mathf.Sqrt(u)*(1-u)*side)*length;
                for(int i=0;i<18;i++)
                {
                    float a=i/18f,b=(i+1)/18f;
                    MapInk.Line(Point(a,-.36f),Point(b,-.36f),2,Paint.Gold);
                    MapInk.Line(Point(a,.12f),Point(b,.12f),2,Paint.Sky);
                }
                if(!puzzle && progress*3>=row)
                {
                    float reach=length*Mathf.SmoothStep(0,1,progress*3-row);
                    Vector2 baseline=origin+Vector2.up*.99f*scale;
                    MapInk.Line(baseline,baseline+Vector2.right*reach,3,Paint.Cream);
                }
            }
            MapInk.Frame(board);
        }

        string SparObservation()=>Say("تیر کے ساتھ لمبے سنہری سہارے کو دیکھیں۔ یہ کئی چھوٹی پسلیوں کے پار جاتا ہے۔",
            "Follow the arrow along the gold beam. It passes several short ribs across the wing.");

        string RightCarrierObservation()=>Say("درمیانی لکیر کے دونوں طرف پٹیوں کا فاصلہ دیکھیں۔ دائیں پر بائیں پر کا عکس ہے۔",
            "Compare the bands on either side of the centre line. The right carrier mirrors the left.");

        void CarrierMirror(int option,float progress,float height)
        {
            Rect board=GUILayoutUtility.GetRect(100,height,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(board,Paint.Ink);
            float scale=Mathf.Min(board.width/22,board.height/9);
            Vector2 P(float x,float y)=>board.center+new Vector2(x,y)*scale;
            void Line(float x,float y,float u,float v,float width,Paint color)=>
                MapInk.Line(P(x,y),P(u,v),width*scale,color);
            Line(0,-3.5f,0,3.5f,1.2f,Paint.Slate);
            Line(0,-4,-.85f,-2.8f,.3f,Paint.Snow);
            Line(0,-4,.85f,-2.8f,.3f,Paint.Snow);
            Line(-2,3,2,3,.5f,Paint.Sky);
            for(int side=-1;side<=1;side+=2)
            {
                float offset=side<0?0:Mathf.SmoothStep(1.5f,0,progress);
                float X(float distance)=>side*(distance+offset);
                Line(X(.6f),0,X(9),0,2.4f,side<0?Paint.Sea:Paint.Sky);
                for(int end=0;end<2;end++)
                {
                    bool pair=side<0 ? end==1 : option switch {
                        0=>end==1, 1=>end==0, 2=>false, _=>true
                    };
                    float distance=end==0?2:7.6f;
                    for(int band=0;band<(pair?2:1);band++)
                    {
                        float x=X(distance+(pair?band-.5f:0));
                        Line(x,-1.35f,x,1.35f,.48f,Paint.Cream);
                    }
                }
            }
            MapInk.Frame(board);
        }

        string LeftCarrierObservation()=>Say("تیر ناک کا رخ دکھاتا ہے۔ جہاز گھومتے وقت پائلٹ کے بائیں پر کا نشان دیکھیں۔",
            "The arrow points toward the nose. Follow the marked left wing as the plane turns.");

        void LeftCarrierDiagram(float angle,int mark,float height)
        {
            Rect board=GUILayoutUtility.GetRect(100,height,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(board,Paint.Ink);
            float unit=Mathf.Min(board.width,board.height)/12;
            Vector2 right=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            Vector2 aft=new Vector2(-right.y,right.x);
            Vector2 Point(float x,float y)=>board.center+(right*x+aft*y)*unit;
            void Stroke(float x,float y,float a,float b,float width,Paint color)=>
                MapInk.Line(Point(x,y),Point(a,b),unit*width,color);
            Stroke(0,-3.8f,0,4,1,Paint.Cream);
            Stroke(-2,3.6f,2,3.6f,.65f,Paint.Sky);
            for(int side=-1;side<=1;side+=2)
            {
                bool selected=mark==(side<0?0:1);
                Stroke(side*.4f,-.8f,side*5,-.4f,1.25f,selected?Paint.Gold:Paint.Sky);
                if(selected) Stroke(side*4.6f,-1.6f,side*4.6f,.7f,.45f,Paint.Copper);
                Stroke(0,-5,side*1.1f,-3.4f,.4f,Paint.Snow);
            }
            if(mark>=2)
            {
                float y=mark==2?3.6f:-3.4f;
                TraceOpening(Point(0,y),unit,unit,Paint.Gold,unit*.4f);
            }
            MapInk.Frame(board);
        }

        string OpeningObservation()=>Say("سنہری فریم کے چاروں کونے دروازے کے کناروں سے ملائیں۔ چھوٹی کھڑکی الگ ہے۔",
            "Watch all four corners of the gold frame meet the doorway. The smaller window has its own frame.");

        string FloorObservation()=>Say("ہر خانہ ایک فرضی اکائی ہے۔ فرش کے دونوں حصوں پر اکائیاں گنیں۔",
            "Each square is one pretend weight unit. Count the units on each side of the cabin floor.");

        void StartTour(string part)
        {
            SelectStock(part);
            storeOpen=true;
            visitingPart=part;
            visitorSlot=Slot;
            tourStart=Time.unscaledTime;
            tourPosition=Option("reduce")?1f:0f;
            tourPaused=Option("reduce");
        }

        void VisitorDirectory(GUIStyle s)
        {
            for(int i=0;i<7;i++)
            {
                string group=((char)('A'+i)).ToString();
                string id=group+"01";
                for(int j=1;j<=6;j++)
                {
                    string candidate=group+"0"+j;
                    if(WorkshopSite(candidate)!=i || State.lessons.Contains(candidate)) continue;
                    id=candidate;
                    break;
                }
                if(i==5 && State.lessons.Contains(id) && !State.lessons.Contains("H04")) id="H04";
                if(ActionButton(ExhibitTitle(id,i)+" · "+id+" · 0 SC",s)) StartTour(id);
            }
            void Cabinet(string id)
            {
                if(ActionButton(CabinSite(id)+" · "+id+" · 0 SC",s)) StartTour(id);
            }
            Cabinet("H01");
            Cabinet(!State.lessons.Contains("H02")?"H02":!State.lessons.Contains("H03")?"H03":"H05");
            Cabinet("H06");
        }

        string PanelObservation()=>Say("بائیں ایلومینیم اور دائیں فولاد کا حجم برابر ہے۔ نیچے الگ نمونے میں ریشوں کی تہیں بوجھ بانٹتی ہیں۔",
            "Equal volumes of aluminum (left) and steel (right) sit on the balance. Below, the separate composite sample has layers that share loads.");

        string StringerObservation()=>Say("پٹیاں جہاز کی لمبائی کے رخ ہیں۔ اوپر سے نیچے ان کی لمبائی کا نمونہ دیکھیں۔",
            "The rails run along the body. Compare their lengths from top to bottom.");

        string BulkheadObservation()=>Say("نیلے حصے کا کنارہ سنہری دائرے کے ساتھ ملائیں۔",
            "Watch the blue partition slide into the gold circular guide.");

        void VisitorPanel(string part,GUIStyle s)
        {
            int site=WorkshopSite(part);
            if(site<0 || site>7) return;
            string title=ExhibitTitle(part,site);
            string stamp="visit."+part;
            bool inspected=State.discoveries.Contains(stamp);
            if(visitingPart!=part || visitorSlot!=Slot)
            {
                if(ActionButton((inspected?"✓ ":"")+title+" · "+
                    Say("نمائش دیکھیں","Visit exhibit")+" · 0 SC",s)) StartTour(part);
                return;
            }
            Readout(title+" · "+part,s);
            Readout(Functions[IndexOfPart(part)],s);
            if(ActionButton(Say("نمائش چھوڑیں","Skip exhibit"),s))
            {
                string seen="seen."+part;
                if(State.discoveries.Contains("match."+part) && !inspected &&
                    !State.discoveries.Contains(seen) && !RecordChange(()=>State.discoveries.Add(seen))) return;
                visitingPart=null;
                return;
            }
            if(!tourPaused) tourPosition=Mathf.Clamp01((Time.unscaledTime-tourStart)/6f);
            if(Option("reduce") || tourPosition>=1) tourPaused=true;
            DrawWorkshop(part,site,tourPosition);
            if(site==5)
            {
                int remaining=tourPosition<.25f?5:tourPosition<.5f?4:tourPosition<.9f?3:4;
                Readout(Say("ذخیرہ","Reserve")+" · "+Number(remaining)+"/5",s);
            }
            if(site==6) Readout(tourPosition<.45f?Say("سمت بدل رہی ہے","Direction changing"):
                tourPosition<.85f?Say("پیغام روانہ","Message in transit"):Say("پیغام موصول","Message received"),s);
            float position=GUILayout.HorizontalSlider(tourPosition,0f,1f);
            if(!Mathf.Approximately(position,tourPosition))
            {
                tourPosition=position;
                tourPaused=true;
            }
            if(Option("reduce"))
            {
                if(ActionButton(Say("اگلا منظر","Step through exhibit"),s))
                    tourPosition=tourPosition>=1?0:Mathf.Min(1,tourPosition+.25f);
            }
            else if(ActionButton(!tourPaused?Say("روکیں","Pause"):
                tourPosition>=1?Say("دوبارہ","Replay"):Say("جاری رکھیں","Resume"),s))
            {
                if(tourPosition>=1) tourPosition=0;
                tourPaused=!tourPaused;
                tourStart=Time.unscaledTime-6f*tourPosition;
            }
            Readout(part=="A02" ? BulkheadObservation() : part=="A01" ? Say("سفید وزن کو دیکھیں۔ نیلی پٹی ہٹنے پر بھی سنہری ڈھانچہ اسے سہارا دیتا ہے۔",
                "Watch the white weight. The gold frame supports it even when the blue trim slides away.") : site switch {
                0 when part=="B06"=>StrutObservation(),
                1 when part=="B05"=>WingSkinObservation(),
                1 when part=="B04"=>RibObservation(),
                1 when part=="B03"=>SparObservation(),
                1 when part=="B02"=>RightCarrierObservation(),
                1 when part=="B01"=>LeftCarrierObservation(),
                0 when part=="A06"=>OpeningObservation(),
                0 when part=="A05"=>FloorObservation(),
                0 when part=="A04"=>PanelObservation(),
                0 when part=="A03"=>StringerObservation(),
                7=>CabinObservation(part),
                0=>Say("شیٹ کا کنارہ مڑتا ہے۔ سنہری لکیر سے اس کی شکل ملاؤ۔","A sheet takes a fold. Compare its outline with the gold guide."),
                1=>Say("ہلکی تہہ سانچے پر بیٹھتی ہے۔ سنہری نشان خلا دکھاتا ہے۔","A light skin settles on the form. The gold marker checks for gaps."),
                2=>Say("نمونے کا رخ بدلنے پر کپڑے کی پٹی اور ہوا کے تیر دیکھو۔","Follow the ribbon and airflow arrows as the model turns."),
                4=>Say("بند ماڈل میں توانائی سے پہیہ گھومتا ہے۔ تانبے کے رنگ کے تیر حرارت کو باہر جاتے دکھاتے ہیں۔",
                    "Energy turns the wheel inside the sealed model. Copper arrows show heat moving out."),
                5=>Say("پانچ میں سے دو ٹوکن روشنی کے لیے استعمال ہوئے۔ سینسر نے تبدیلی دکھائی۔ ایک ٹوکن واپس آیا۔",
                    "Two of five tokens power the lamp. The sensor shows the change. One token returns."),
                6=>Say("شمال اوپر ہے۔ سمت کا پیغام دائرے سے سکرین تک پہنچے تو دونوں تیر ملاؤ۔",
                    "North is up. Follow the direction message from the dial to the screen, then compare the arrows."),
                _=>Say("سانچہ ہٹنے پر کھلونا پہیہ گھومتا ہے۔ ربڑ نیچے دبتا ہے، دھاتی مرکز گول رہتا ہے۔",
                    "The mould opens and the toy wheel rolls. The rubber flattens at contact while the metal hub stays round.")
            },s);
            if(inspected) { Readout("✓ "+Say("معائنہ مکمل","Inspection recorded"),s); return; }
            string question=part=="A02" ? Say("نیلا حصہ کہاں رکا؟","Where did the blue section stop?") : part=="A01" ? Say("آخر میں کیا ہٹا؟","What moved away at the end?") : site switch {
                0 when part=="A03"=>Say("پٹیاں کس رخ پر ہیں؟","Which way do the rails run?"),
                0 when part=="A04"=>Say("نیچے والے نمونے میں کیا نظر آتا ہے؟","What can you see in the sample below the balance?"),
                0 when part=="A05"=>Say("آخر میں ہر طرف کتنی اکائیاں ہیں؟","How many units finish on each side?"),
                0 when part=="A06"=>Say("سنہری فریم کس کے گرد لگا؟","Which opening did the gold frame surround?"),
                1 when part=="B01"=>Say("جہاز گھومنے کے بعد نشان پائلٹ کی کس طرف ہے؟","After the turn, which side of the pilot has the stripe?"),
                1 when part=="B02"=>Say("دونوں پروں پر دو پٹیاں کہاں ہیں؟","Where are the paired bands on both wings?"),
                1 when part=="B03"=>Say("تیر نے کس کا راستہ دکھایا؟","Which path did the arrow trace?"),
                1 when part=="B04"=>Say("سب سے چھوٹی پسلی کہاں ہے؟","Where is the shortest rib?"),
                0 when part=="B06"=>Say("سنہری سہارے کہاں ختم ہوتے ہیں؟","Where do the gold braces end?"),
                1 when part=="B05"=>Say("آخر میں خلا کا کیا ہوتا ہے؟","What happens to the gap at the end?"),
                7=>CabinQuestion(part),
                0=>Say("کون سی شکل سنہری لکیر سے ملتی ہے؟","Which outline matches the gold guide?"),
                1=>Say("کون سی تہہ سانچے سے ملتی ہے؟","Which skin follows the form?"),
                2=>Say("پٹی کے بعد ہوا کا رخ کون دکھاتا ہے؟","What shows the flow beyond the ribbon?"),
                4=>Say("باہر کی طرف تیر کیا دکھاتے ہیں؟","What do the outward arrows represent?"),
                5=>Say("آخر میں کتنے ٹوکن باقی ہیں؟","How many tokens remain at the end?"),
                6=>Say("آخری پیغام میں تیر کس طرف ہے؟","Which direction does the final message show?"),
                _=>Say("زمین کو چھونے پر کون سا حصہ دبتا ہے؟","Which part compresses against the ground?")
            };
            Readout(question,s);
            string correct=part=="A02" ? Say("دائرے کے اندر","Inside the guide") : part=="A01" ? Say("نیلی آرائشی پٹی","Blue decorative strip") : site switch {
                0 when part=="A03"=>Say("لمبائی کے رخ","Lengthwise"),
                0 when part=="A04"=>Say("کئی تہیں","Several layers"),
                0 when part=="A05"=>Number(3),
                0 when part=="A06"=>Say("دروازہ","Door"),
                1 when part=="B01"=>Say("بائیں","Left"),
                1 when part=="B02"=>Say("بیرونی سروں پر","Near the tips"),
                1 when part=="B03"=>Say("پر کی جڑ سے سرے تک","From wing root toward the tip"),
                1 when part=="B04"=>Say("اوپر","At the top"),
                0 when part=="B06"=>Say("پر کے نیچے","Under the wing"),
                1 when part=="B05"=>Say("خلا بند ہو جاتا ہے","It closes"),
                7=>CabinChoice(part,true),
                0=>Say("مڑی ہوئی شیٹ","Folded sheet"),1=>Say("ہموار خم","Smooth curve"),
                4=>Say("حرارت","Heat"),5=>Number(4),6=>Say("مشرق","East"),
                2=>Say("تیر","Arrows"),_=>Say("ربڑ کا کنارہ","Rubber tread")
            };
            string other=part=="A02" ? Say("دائرے سے باہر","Outside the guide") : part=="A01" ? Say("سنہری ڈھانچہ","Gold frame") : site switch {
                0 when part=="A03"=>Say("چوڑائی کے رخ","Crosswise"),
                0 when part=="A04"=>Say("ایک ٹھوس ٹکڑا","One solid block"),
                0 when part=="A05"=>Number(6),
                0 when part=="A06"=>Say("کھڑکی","Window"),
                1 when part=="B01"=>Say("دائیں","Right"),
                1 when part=="B02"=>Say("درمیانی لکیر کے پاس","Near the centre line"),
                1 when part=="B03"=>Say("اگلے کنارے سے پچھلے کنارے تک","From the leading to the trailing edge"),
                1 when part=="B04"=>Say("نیچے","At the bottom"),
                0 when part=="B06"=>Say("دم پر","At the tail"),
                1 when part=="B05"=>Say("خلا بڑھ جاتا ہے","It widens"),
                7=>CabinChoice(part,false),
                0=>Say("سیدھی شیٹ","Flat sheet"),1=>Say("خلا والی تہہ","Skin with a gap"),
                4=>Say("پہیے کی گردش","Wheel rotation"),5=>Number(3),6=>Say("شمال","North"),
                2=>Say("نمونے کا محور","Model pivot"),_=>Say("دھاتی مرکز","Metal hub")
            };
            for(int i=0;i<2;i++)
            {
                bool match=i==IndexOfPart(part)%2;
                if(!ActionButton(match?correct:other,s)) continue;
                if(!match) Mistake(stamp,Say("آخری منظر دوبارہ دیکھو۔","Review the final frame.")+" · "+correct);
                else if(RecordChange(()=>State.discoveries.Add(stamp)))
                {
                    retryFor=null;
                    visitingPart=null;
                    Caption("✓ "+title,3);
                }
                return;
            }
        }

        static void TraceOpening(Vector2 center,float halfWidth,float halfHeight,Paint ink,float stroke)
        {
            for(int side=-1;side<=1;side+=2)
            {
                MapInk.Line(center+new Vector2(side*halfWidth,-halfHeight),
                    center+new Vector2(side*halfWidth,halfHeight),stroke,ink);
                MapInk.Line(center+new Vector2(-halfWidth,side*halfHeight),
                    center+new Vector2(halfWidth,side*halfHeight),stroke,ink);
            }
        }

        void OpeningTile(int option,Paint ink,float size)
        {
            Rect tile=GUILayoutUtility.GetRect(size,size,GUILayout.ExpandWidth(false));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(tile,Paint.Ink);
            if(option==2) TraceBulkhead(tile.center,size*.4f,0,ink,3);
            else TraceOpening(tile.center,size*(option==0 ? .2f : .4f),size*(option==1 ? .2f : .4f),ink,3);
        }

        static void TraceBulkhead(Vector2 center,float radius,int shape,Paint ink,float width)
        {
            int sides=shape==1?4:shape==3?3:32;
            Vector2 Point(int i)
            {
                float angle=i*2*Mathf.PI/sides+(shape==1?Mathf.PI*.25f:-Mathf.PI*.5f);
                return center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle)*(shape==2 ? .62f : 1))*radius;
            }
            for(int i=0;i<sides;i++) MapInk.Line(Point(i),Point(i+1),width,ink);
        }

        void DrawBulkheadOutline(int shape,Paint ink,float size)
        {
            Rect tile=GUILayoutUtility.GetRect(size,size,GUILayout.ExpandWidth(false));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(tile,Paint.Ink);
            TraceBulkhead(tile.center,size*.41f,shape,ink,3);
        }

        void DrawWorkshop(string part,int site,float t,int floorMask=-1)
        {
            if(part=="B06") { StrutDiagram(-1,t); return; }
            if(part=="B05") { WingSkinDiagram(-1,t,Mathf.Clamp(Screen.height*.32f,112,310)); return; }
            if(part=="B04") { RibDiagram(t,false); return; }
            if(part=="B02")
            {
                CarrierMirror(0,t,Mathf.Clamp(Screen.height*.32f,112,310));
                return;
            }
            if(part=="B01")
            {
                LeftCarrierDiagram(Mathf.SmoothStep(0,Mathf.PI,t),0,Mathf.Clamp(Screen.height*.32f,112,310));
                return;
            }
            var r=GUILayoutUtility.GetRect(100,Mathf.Clamp(Screen.height*.32f,112,310),GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(r,Paint.Ink);
            MapInk.Frame(r);
            float scale=Mathf.Min(r.width/22f,r.height/10f);
            Vector2 P(float x,float y)=>r.center+new Vector2(x,y)*scale;
            void Line(float x,float y,float u,float v,Paint ink,float width=.18f)=>
                MapInk.Line(P(x,y),P(u,v),Mathf.Max(1,width*scale),ink);
            if(part=="B03")
            {
                Line(-9,-3.6f,-9,3.6f,Paint.Cream,.8f);
                for(int n=0;n<=6;n++)
                {
                    float x=-8+2.75f*n;
                    float half=3-.22f*n;
                    Line(x,-half,x,half,Paint.Sky,.32f);
                }
                Line(-9,1,8.5f,1,Paint.Sea,.43f);
                Line(-9,-1,8.5f,-1,Paint.Gold,.64f);
                float cursor=Mathf.SmoothStep(-8.5f,8.5f,t);
                Line(cursor,-4,cursor,-1.55f,Paint.Snow,.26f);
                for(int side=-1;side<=1;side+=2)
                    Line(cursor,-1.55f,cursor+side*.72f,-2.45f,Paint.Snow,.26f);
                return;
            }
            if(part=="A06")
            {
                TraceOpening(P(0,0),1.8f*scale,3.6f*scale,Paint.Snow,.56f*scale);
                TraceOpening(P(6,-1.5f),2.1f*scale,1.45f*scale,Paint.Sky,.34f*scale);
                float shift=Mathf.SmoothStep(-7,0,t*1.4f);
                TraceOpening(P(shift,0),1.8f*scale,3.6f*scale,Paint.Gold,.32f*scale);
                return;
            }
            if(part=="A05")
            {
                Line(-9,3,9,3,Paint.Sky,.6f);
                Line(0,-4,0,3,Paint.Slate,.24f);
                for(int i=-1;i<=1;i++) Line(i*7,3.3f,i*7,4.2f,Paint.Gold,.5f);
                for(int weight=3;weight>=1;weight--)
                {
                    bool right=floorMask<0?weight<3:(floorMask&(1<<weight))!=0;
                    float x=(right?4.5f:-4.5f)+(2-weight)*2.25f;
                    float y=1.8f;
                    if(floorMask<0) y-=2*(1-Mathf.SmoothStep(0,1,t*3-(3-weight)));
                    for(int unit=0;unit<weight;unit++)
                    {
                        float h=y-unit*1.85f;
                        Line(x-.8f,h,x+.8f,h,weight==3?Paint.Copper:weight==2?Paint.Cream:Paint.Gold,1.6f);
                    }
                }
                return;
            }
            if(part=="A04")
            {
                float tilt=.24f*Mathf.SmoothStep(0,1,t*1.6f);
                float reach=6*Mathf.Cos(tilt),drop=6*Mathf.Sin(tilt);
                Line(-1.3f,2,0,0,Paint.Slate,.44f);
                Line(0,0,1.3f,2,Paint.Slate,.44f);
                Line(-reach,-drop,reach,drop,Paint.Gold,.32f);
                for(int side=-1;side<=1;side+=2)
                {
                    float px=side*reach,py=side*drop;
                    Line(px-1.8f,py,px+1.8f,py,Paint.Snow,.24f);
                    Line(px-1.2f,py-1.2f,px+1.2f,py-1.2f,side<0?Paint.Sky:Paint.Copper,2.16f);
                }
                for(int layer=0;layer<3;layer++)
                {
                    float level=3.1f+layer*.52f;
                    Line(-3,level,3,level,layer==1?Paint.Cream:Paint.Sea,.36f);
                }
                return;
            }
            if(part=="A03")
            {
                for(int post=-1;post<=1;post+=2)
                    Line(post*3,-3.8f,post*3,3.8f,Paint.Slate,.44f);
                for(int row=0;row<4;row++)
                {
                    float y=(row-1.5f)*2;
                    float half=row%2==0?7:4;
                    if(row==3 && t<=.2f)
                    {
                        for(int dash=-6;dash<=6;dash+=2)
                            Line(dash-.45f,y,dash+.45f,y,Paint.Snow,.16f);
                        continue;
                    }
                    float offset=row==3?Mathf.SmoothStep(5,0,(t-.2f)*2):0;
                    Line(offset-half,y,offset+half,y,Paint.Gold,.55f);
                    Line(offset-half,y+.28f,offset+half,y+.28f,Paint.Sky);
                }
                return;
            }
            if(part=="A02")
            {
                float x=Mathf.SmoothStep(-5,5,Mathf.Clamp01(t*1.4f));
                TraceBulkhead(P(5,0),3.4f*scale,0,Paint.Gold,.54f*scale);
                TraceBulkhead(P(x,0),3.21f*scale,0,Paint.Sky,.32f*scale);
                Line(x-3.06f,.86f,x+3.06f,.86f,Paint.Snow,.27f);
                return;
            }
            if(part=="A01")
            {
                float down=Mathf.SmoothStep(0,1,t*2);
                float trim=Mathf.SmoothStep(0,1,(t-.5f)*2)*2.45f;
                Line(-7,2.25f,7,2.25f,Paint.Slate,.5f);
                for(int j=-2;j<=2;j++)
                    Line(j*3,-1,j*3,2,Paint.Gold,.32f);
                Line(-6,-1,6,-1,Paint.Gold,.32f);
                Line(-6,2,6,2,Paint.Gold,.32f);
                Line(-1.6f,-3.25f+1.55f*down,1.6f,-3.25f+1.55f*down,Paint.Snow,1.08f);
                Line(-6,.7f+trim,6,.7f+trim,Paint.Sky,.44f);
                return;
            }
            if(site==7)
            {
                DrawCabin(part,t,r.center,scale);
                return;
            }
            if(site>=4)
            {
                DrawSystemsExhibit(site,t,r.center,scale);
                return;
            }
            float f=Mathf.SmoothStep(0,1,Mathf.Clamp01(t*1.6f));
            if(site==0)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    Line(0,2,side*5,-2,Paint.Gold,.45f);
                    Line(0,2,side*(6.4f-1.4f*f),2-4*f,Paint.Snow);
                    Line(side*7,-3,side*7,-1+2*f,Paint.Copper,.45f);
                }
                Line(-7,3,7,3,Paint.Slate);
            }
            else if(site==1)
            {
                float Curve(float u)=>1.7f-3f*(1-u*u/64f);
                for(int i=-8;i<8;i++)
                {
                    float a=Curve(i),b=Curve(i+1);
                    Line(i,a,i+1,b,Paint.Sea,.6f);
                    Line(i,Mathf.Lerp(-3,a-.4f,f),i+1,Mathf.Lerp(-3,b-.4f,f),Paint.Cream);
                }
                float x=-8+16*Mathf.Clamp01((t-.625f)/.375f);
                Line(x,-4,x,Curve(x)-.6f,Paint.Gold,.3f);
            }
            else if(site==2)
            {
                float turn=Mathf.Sin(t*Mathf.PI*1.5f);
                Line(-4,-turn,1,turn,Paint.Snow,.48f);
                Line(-1.5f,0,-1.5f,3.5f,Paint.Slate,.34f);
                float Ribbon(float u)=>turn*(1+u*.25f)+.26f*Mathf.Sin(u*2-20*t);
                for(int i=0;i<16;i++)
                    Line(1+i*.25f,Ribbon(i*.25f),1+(i+1)*.25f,Ribbon((i+1)*.25f),Paint.Copper,.28f);
                for(int i=0;i<3;i++)
                {
                    float x=5.3f+i*1.4f+Mathf.Repeat(t*6,1);
                    float y=2*turn+(x-5)*turn*.25f;
                    Line(x-1,y-turn*.25f,x,y,Paint.Gold);
                    Line(x,y,x-.43f,y-.36f,Paint.Gold);
                    Line(x,y,x-.43f,y+.36f,Paint.Gold);
                }
            }
            else
            {
                float roll=Mathf.Clamp01((t-.35f)/.65f);
                float x=-4+9*roll, y=1.1f*Mathf.Clamp01(roll*5);
                Line(-9,3.2f,9,3.2f,Paint.Sand,.3f);
                for(int side=-1;side<=1;side+=2)
                {
                    float edge=-4+side*(2.9f+2*Mathf.Clamp01(t/.35f));
                    if(t<.35f) Line(edge,-3,edge,2.6f,Paint.Sea,.6f);
                }
                for(int i=0;i<32;i++)
                {
                    float a=i*Mathf.PI/16,b=(i+1)*Mathf.PI/16;
                    float X(float angle,float radius)=>x+radius*Mathf.Cos(angle);
                    float Y(float angle,float radius)=>Mathf.Min(2.91f,y+radius*Mathf.Sin(angle));
                    Line(X(a,2.2f),Y(a,2.2f),X(b,2.2f),Y(b,2.2f),Paint.Slate,.52f);
                    Line(X(a,1),Y(a,1),X(b,1),Y(b,1),Paint.Cream);
                    if(i%8==0) Line(x,y,X(a+roll*4,1),Y(a+roll*4,1),Paint.Gold);
                }
            }
        }
    }
}
