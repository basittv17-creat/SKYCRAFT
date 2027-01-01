using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        int comparison=-1;
        float compareStart,compareFrame;
        bool comparePaused,showCause,causeRead;

        void OpenComparison(int topic)
        {
            comparison=topic;
            comparePaused=Option("reduce");
            compareStart=Time.unscaledTime;
            compareFrame=comparePaused?1:0;
            showCause=causeRead=false;
            bookScroll=Vector2.zero;
        }

        string ComparisonTitle(int topic)=>topic switch {
            0=>Say("سہارا اور جھکاؤ","Support and bending"),
            1=>Say("پر کا پھیلاؤ","Wingspan"),
            2=>Say("جھکاؤ اور سمت","Roll and yaw"),
            3=>Say("پہیے اور رگڑ","Wheels and friction"),
            4=>Say("پنکھا اور ہوا","Fan and airflow"),
            5=>Say("توانائی کا ذخیرہ","Stored energy"),
            6=>Say("سمت کا آلہ","Heading indicator"),
            7=>Say("روشنی اور کھڑکی","Light and glazing"),
            _=>Say("ترسیل کا بجٹ","Delivery budget")
        };

        string ComparisonReason(int topic)=>topic switch {
            0=>Say("درمیانی سہارا بوجھ بانٹتا ہے۔ اسی وزن سے تختہ کم جھکتا ہے۔",
                "The middle support shares the same load and shortens the unsupported span. The board bends less."),
            1=>Say("چوڑائی برابر ہے۔ لمبے پر میں اسی چوڑائی کے زیادہ خانے ہیں، اس لیے رقبہ بڑھتا ہے۔",
                "Each tile has the same area. Adding tiles extends the span and increases the area of this rectangular wing."),
            2=>Say("رول میں ایک پر اوپر جاتا ہے۔ یا میں ناک دائیں یا بائیں مڑتی ہے۔",
                "Roll tilts the wings about the nose-to-tail axis. Yaw swings the nose sideways about the vertical axis."),
            3=>Say("دونوں کھلونوں کی ابتدائی رفتار برابر ہے۔ نرم قالین پہیوں کے نیچے دبتا ہے۔ لڑھکنے کی مزاحمت بڑھنے سے کھلونا پہلے رک جاتا ہے۔",
                "Both runs start at the same speed. The carpet deforms under the wheels. Greater rolling resistance dissipates the toy’s energy sooner. This differs from the grip that prevents slipping."),
            4=>Say("گھومتے بلیڈ ہوا کو دھکیلتے ہیں۔ اسی لیے ہلکے فیتے ہلتے ہیں۔",
                "The spinning blades push air. The moving air bends the loose ribbons."),
            5=>Say("شروع میں دونوں کے پاس پانچ اکائیاں ہیں۔ ہر بلب دو اکائیاں لیتا ہے۔ دو بلب دوگنی توانائی لیتے ہیں۔",
                "Both start with five tokens. One lamp uses two tokens in this interval. Two identical lamps use four, leaving one."),
            6=>Say("شمال اوپر ہے۔ مشرق کی طرف مڑنے پر سوئی دائیں جاتی ہے۔ آلہ سمت دکھاتا ہے۔",
                "North stays at the top of this dial. Turning east moves the pointer right. The instrument reports the turn."),
            7=>Say("صاف شیشہ روشنی گزرنے دیتا ہے۔ موٹا پردہ روشنی روکتا ہے اس لیے منظر چھپ جاتا ہے۔",
                "Light from the scene passes through clear glass. An opaque curtain blocks that light and hides the view."),
            _=>Say("تین صندوقوں کا خرچ دونوں میں برابر ہے۔ ایک ساتھ بھیجنے سے ایک سفر کی فیس بچتی ہے۔",
                "Both plans carry the same three crates. A shared trip removes one fixed fare while the per-crate cost stays the same.")
        };

        void CompareLesson(GUIStyle s)
        {
            if(ActionButton(Say("واپس","Back"),s))
            {
                comparison=-1;
                bookScroll=Vector2.zero;
                return;
            }
            Readout(ComparisonTitle(comparison),s);
            string pair=comparison switch {
                0=>Say("دو سہارے   |   تین سہارے","Two supports   |   Three supports"),
                1=>Say("چار خانے   |   چھ خانے","Four tiles   |   Six tiles"),
                2=>Say("سامنے سے رول   |   اوپر سے یا","Roll from front   |   Yaw from above"),
                3=>Say("ہموار فرش   |   نرم قالین","Smooth floor   |   Soft carpet"),
                4=>Say("بند   |   چلتا پنکھا","Fan off   |   Fan on"),
                5=>Say("ایک بلب   |   دو بلب","One lamp   |   Two lamps"),
                6=>Say("شمال   |   مشرق کی طرف","North   |   Turning east"),
                7=>Say("شیشہ   |   پردہ","Glass   |   Curtain"),
                _=>Say("دو سفر   |   مشترکہ سفر","Two trips   |   Shared trip")
            };
            Readout(pair,s);
            if(Option("reduce")) comparePaused=true;
            if(!comparePaused)
            {
                compareFrame=Mathf.Clamp01((Time.unscaledTime-compareStart)/4);
                if(compareFrame>=1) comparePaused=true;
            }
            Rect board=GUILayoutUtility.GetRect(120,Mathf.Clamp(Screen.height*.35f,108,340),GUILayout.ExpandWidth(true));
            if(Event.current.type==EventType.Repaint)
            {
                Fill(board,Paint.Ink);
                for(int i=0;i<2;i++)
                    DrawComparison(new Rect(board.x+i*board.width*.5f,board.y,board.width*.5f,board.height),i==1);
            }
            float next=GUILayout.HorizontalSlider(compareFrame,0,1);
            if(!Mathf.Approximately(next,compareFrame)) { comparePaused=true; compareFrame=next; }
            if(Option("reduce"))
            {
                if(ActionButton(Say("اگلا منظر","Step"),s)) compareFrame=compareFrame>=1?0:Mathf.Min(1,compareFrame+.2f);
            }
            else if(ActionButton(!comparePaused?Say("روکیں","Pause"):compareFrame>=1?Say("دوبارہ","Replay"):Say("جاری","Play"),s))
            {
                if(compareFrame>=1) compareFrame=0;
                comparePaused=!comparePaused;
                compareStart=Time.unscaledTime-4*compareFrame;
            }
            if(comparison==8)
            {
                int fare=fares[2],cargo=3*15;
                Readout(Say("صرف مثال، فی صندوق ۱۵۔ کوئی رقم خرچ نہیں ہوگی۔","Estimate only · 15 SC per crate. No credits spent."),s);
                Readout("2 × "+Number(fare)+" + "+Number(cargo)+" = "+Number(2*fare+cargo)+" SC",s);
                Readout("1 × "+Number(fare)+" + "+Number(cargo)+" = "+Number(fare+cargo)+" SC",s);
                Readout(Say("بچت","Saving")+" · "+Number(fare)+" SC",s);
            }
            if(ActionButton(Say("ایسا کیوں ہوا؟","Why did this happen?"),s)) showCause=!showCause;
            if(showCause)
            {
                causeRead=true;
                Readout(ComparisonReason(comparison),s);
            }
            if(ActionButton(Say("نئی مثال پر مشق","Practise with a new example"),s))
            {
                comparePaused=true;
                OpenPractice(comparison,causeRead);
            }
        }

        void DrawComparison(Rect r,bool second)
        {
            MapInk.Frame(r);
            float unit=Mathf.Min(r.width/20,r.height/12);
            Vector2 P(float x,float y)=>r.center+new Vector2(x,y)*unit;
            void L(float x,float y,float a,float b,Paint ink,float w=.23f)=>
                MapInk.Line(P(x,y),P(a,b),Mathf.Max(1,w*unit),ink);
            void Box(float x,float y,float w,float h,Paint ink)=>
                Fill(new Rect(P(x-w/2,y-h/2),new Vector2(w,h)*unit),ink);
            void Circle(float x,float y,float radius,Paint ink)
            {
                for(int j=0;j<20;j++)
                {
                    float a=j*Mathf.PI/10,b=a+Mathf.PI/10;
                    L(x+radius*Mathf.Cos(a),y+radius*Mathf.Sin(a),x+radius*Mathf.Cos(b),y+radius*Mathf.Sin(b),ink);
                }
            }
            float t=compareFrame;
            switch(comparison)
            {
                case 0:
                    float sag=second?0:t*2;
                    for(int i=-1;i<=1;i+=2) Box(i*7,2,1,4,Paint.Slate);
                    if(second) Box(0,2,1,4,Paint.Slate);
                    for(int i=-7;i<7;i++) L(i,sag*(1-i*i/49f),i+1,sag*(1-(i+1)*(i+1)/49f),Paint.Sky,.4f);
                    Box(0,sag-1,2,2,Paint.Gold);
                    break;
                case 1:
                    int tiles=second?3:2;
                    for(int i=-tiles;i<tiles;i++) Box((i+.5f)*2.5f,0,2.35f,3,(i+tiles)<t*tiles*2?Paint.Gold:Paint.Sky);
                    break;
                case 2:
                    float tilt=t*.76f;
                    if(second)
                    {
                        Vector2 nose=new Vector2(Mathf.Sin(tilt),-Mathf.Cos(tilt));
                        Vector2 wing=new Vector2(-nose.y,nose.x);
                        MapInk.Line(r.center-nose*4*unit,r.center+nose*4*unit,unit,Paint.Snow);
                        MapInk.Line(r.center-wing*5*unit,r.center+wing*5*unit,unit*.6f,Paint.Sky);
                        Box(nose.x*4,nose.y*4,1,1,Paint.Gold);
                    }
                    else
                    {
                        L(-6*Mathf.Cos(tilt),-6*Mathf.Sin(tilt),6*Mathf.Cos(tilt),6*Mathf.Sin(tilt),Paint.Sky,.65f);
                        Circle(0,0,1,Paint.Gold);
                    }
                    break;
                case 3:
                    L(-9,2,9,2,Paint.Snow);
                    if(second) for(int i=-17;i<18;i++) L(i*.5f,2,i*.5f-.3f,3,Paint.Copper);
                    // Equal starting speeds, two constant decelerations, no reversal.
                    float stop=second?.5f:1,elapsed=Mathf.Min(t,stop);
                    float distance=24*elapsed*(1-elapsed/(2*stop));
                    float x=-6+distance;
                    Box(x,0,4,1.25f,Paint.Sky);
                    for(int i=-1;i<=1;i+=2)
                    {
                        float hub=x+i*1.3f;
                        Circle(hub,1.2f,.8f,Paint.Gold);
                        L(hub,1.2f,hub+.65f*Mathf.Cos(distance/.8f),1.2f+.65f*Mathf.Sin(distance/.8f),Paint.Snow);
                    }
                    L(-6,4,x,4,Paint.Gold,.36f);
                    break;
                case 4:
                    Circle(-4,0,3,Paint.Slate);
                    for(int i=0;i<3;i++)
                    {
                        float a=i*2*Mathf.PI/3+(second?t*16:0);
                        L(-4,0,-4+2.6f*Mathf.Cos(a),2.6f*Mathf.Sin(a),Paint.Sky,.65f);
                        float bend=second?Mathf.Min(1,t*4):0;
                        L(1,i*2-3,1+6*bend,i*2-1-bend*(2+Mathf.Sin(t*22+i)),Paint.Gold);
                    }
                    break;
                case 5:
                    int lamps=second?2:1;
                    for(int i=0;i<5;i++) Box((i-2)*2.6f,-2,2,2,i<5-lamps*Mathf.FloorToInt(t*2)?Paint.Gold:Paint.Slate);
                    for(int i=0;i<lamps;i++) Circle((2*i-lamps+1)*2,2,1.3f,Paint.Snow);
                    break;
                case 6:
                    Circle(0,0,4,Paint.Snow);
                    float heading=second?t*Mathf.PI/2:0;
                    L(0,0,3.6f*Mathf.Sin(heading),-3.6f*Mathf.Cos(heading),Paint.Gold,.5f);
                    Box(0,-4.6f,.6f,.7f,Paint.Sky);
                    break;
                case 7:
                    Box(0,0,14,9,Paint.Slate);
                    Box(0,0,13,8,Paint.Sky);
                    MapInk.Plane(P(-4+8*t,0),unit*2,Paint.Ink);
                    if(second) Box(0,0,13,8,Paint.Copper);
                    break;
                case 8:
                    for(int i=0;i<(second?1:2);i++)
                    {
                        float y=second?0:i*5-2.5f;
                        float cart=-4+8*t;
                        L(-8,y+1,8,y+1,Paint.Slate);
                        Box(cart,y+.5f,8,.5f,Paint.Sky);
                        for(int j=0;j<(second?3:i+1);j++) Box(cart-2+j*2,y-.7f,1.8f,1.8f,Paint.Gold);
                    }
                    break;
            }
        }
    }
}
