using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        int GroupCount(int i,System.Collections.Generic.List<string> list)
        {
            int n=0;
            foreach(string id in list) if(id.Length==3 && id[0]=='A'+i) n++;
            return n;
        }

        string HarbourClue(int group)=>group switch
        {
            0=>Say("حنا کی رسید کے نیچے سمیر کا نام ہے۔","Sameer’s name appears under Hina’s receipt."),
            1=>Say("زارا کو آدھی پتنگ ملی۔ ہوا گھر کی بالکونی دیکھو۔","Zara found half a kite stamp. Check the wind balcony."),
            2=>Say("رحیم کے بندرگاہ کے ریکارڈ میں صندوق کی تصویر ہے۔","Rahim’s port register shows a chest."),
            3=>Say("مہر کی دوسری رسید ساحل کا دوسرا راستہ دکھاتی ہے۔","Mehr’s second receipt maps another route to the harbour."),
            4=>Say("بارش کی ریکارڈنگ • سمیر کہتا ہے، کاغذ بچاؤ!","Rain recording · Sameer calls out, ‘Save the paper!’"),
            5=>Say("پرانی تصویر میں صندوق پر وہی پتنگ ہے۔ آلات کی لیب دیکھو۔","The lit photograph shows the kite on the chest. Visit the instrument lab."),
            6=>Say("تصویر اور گودام کی رسید دونوں پر خانہ ۳ ہے۔","The photo and warehouse slip both point to locker 3."),
            _=>Say("امانت کی رسید • نیلا صندوق، پر اور تین نقطے۔","Deposit receipt · Blue chest, wing and three dots.")
        };

        void Mystery(GUIStyle s)
        {
            int count=0;
            for(int i=0;i<8;i++)
                if(GroupCount(i,State.received)==6)
                {
                    count++;
                    Readout(((char)('A'+i))+" · "+HarbourClue(i),s);
                }
            if(State.pageRecovered)
            {
                ValleyPage(s);
                string first=null;
                foreach(var person in Catalog.People)
                    if(State.discoveries.Contains("signed.first."+person.Key)) first=person.Key;
                if(first!=null) Readout("★ "+Catalog.People[first],s);
                foreach(var person in Catalog.People)
                    if(person.Key!=first) Readout("✓ "+person.Value,s);
                if(State.region!=Catalog.Home && ActionButton(Say("ورکشاپ واپسی","Return to workshop")+" · 0 SC",s))
                    RideTo(Catalog.Home,0);
                return;
            }
            Readout(Say("مہریں","Seals")+" · "+Number(count)+"/8",s);
            if(count<8) return;
            if(State.region!="W2")
            {
                if(ActionButton(Say("بندرگاہ کی شٹل","Harbour shuttle")+" · 0 SC",s)) RideTo("W2",0);
                return;
            }
            if(!State.discoveries.Contains("harbour.meeting"))
            {
                if(ActionButton(Say("آخری ملاقات","Meet Mehr at locker 3"),s) &&
                    RecordChange(()=>{
                        State.discoveries.Add("harbour.meeting");
                        State.discoveries.Add("harbour.order."+State.revision%3);
                    }))
                    HarbourThunder();
                return;
            }
            if(!State.discoveries.Contains("harbour.open"))
            {
                CompareChests(s);
                return;
            }
            SameerStory(s);
            if(!State.discoveries.Contains("harbour.turned"))
            {
                if(ActionButton(Say("صفحہ پلٹیں","Turn the page"),s))
                    RecordChange(()=>State.discoveries.Add("harbour.turned"));
                return;
            }
            ValleyPage(s);
            if(ActionButton(Say("سمیر پہلے دستخط کرے","Invite Sameer to sign first"),s)) SignPage("sameer");
            else if(ActionButton(Say("پہلے میں دستخط کروں","I’ll sign first"),s)) SignPage(State.actor);
        }

        void SignPage(string first)
        {
            if(RecordChange(()=>{
                State.discoveries.Add("signed.first."+first);
                foreach(var person in Catalog.People) State.discoveries.Add("signed."+person.Key);
                State.pageRecovered=true;
            })) Caption(Say("پوری ٹیم نے دستخط کر دیے۔","The whole team signed the page."),4);
        }

        void CompareChests(GUIStyle s)
        {
            Readout(Say("بادل گرجے۔ مہر • ڈائری کا نشان رسید پر رکھو۔","Thunder rolls. Mehr · Lay the journal stamp over each receipt."),s);
            ChestImage();
            int selected=-1;
            int offset=State.discoveries.Contains("harbour.order.1")?1:
                State.discoveries.Contains("harbour.order.2")?2:0;
            for(int i=0;i<3;i++)
            {
                int kind=(i+offset)%3;
                if(State.discoveries.Contains("harbour.overlay."+kind)) selected=kind;
                string mark=kind==0?Say("پرندہ","Bird"):Say("پر","Wing");
                DrawDepositSeal(kind,selected==kind);
                if(ActionButton("▣ "+mark+(kind==1?" ••":" •••"),s))
                {
                    RecordChange(()=>{
                        State.discoveries.RemoveAll(x=>x.StartsWith("harbour.overlay.",System.StringComparison.Ordinal));
                        State.discoveries.Add("harbour.overlay."+kind);
                    });
                    return;
                }
            }
            if(selected<0) return;
            bool wing=selected!=0, dots=selected!=1;
            Readout((wing?"✓ ":"× ")+Say("پر","Wing")+"   "+(dots?"✓ ":"× ")+"•••",s);
            if(!wing || !dots)
            {
                Readout(wing?Say("ایک نقطہ کم ہے۔","One dot is missing."):
                    Say("پرندہ اور جہاز کا پر مختلف ہیں۔","The bird does not match the aircraft wing."),s);
                return;
            }
            if(ActionButton(Say("مہر سے صندوق کھلوائیں","Ask Mehr to open the chest"),s))
                RecordChange(()=>State.discoveries.Add("harbour.open"));
        }

        void DrawDepositSeal(int kind,bool overlay)
        {
            var r=GUILayoutUtility.GetRect(100,TouchHeight*1.5f,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            float u=Mathf.Min(r.height/2,r.width/5);
            var c=r.center;
            var box=new Rect(c.x-2*u,c.y-u,4*u,2*u);
            Fill(box,Paint.Sea);
            MapInk.Frame(box);
            var p=c-Vector2.right*u;
            if(kind==0)
            {
                MapInk.Line(p-new Vector2(.7f,.4f)*u,p,4,Paint.Cream);
                MapInk.Line(p,p+new Vector2(.7f,-.4f)*u,4,Paint.Cream);
            }
            else MapInk.Plane(p,.65f*u,Paint.Cream);
            for(int i=0;i<(kind==1?2:3);i++)
                Fill(new Rect(c.x+(.2f+i*.53f)*u,c.y-.14f*u,.28f*u,.28f*u),Paint.Cream);
            if(!overlay) return;
            MapInk.Plane(p,.65f*u,Paint.Gold);
            for(int i=0;i<3;i++)
                MapInk.Frame(new Rect(c.x+(.14f+i*.53f)*u,c.y-.2f*u,.4f*u,.4f*u));
        }

        void SameerStory(GUIStyle s)
        {
            var r=GUILayoutUtility.GetRect(100,TouchHeight*1.6f,GUILayout.ExpandWidth(true));
            if(Event.current.type==EventType.Repaint)
            {
                Fill(r,Paint.Slate);
                float u=r.height/10;
                var c=r.center;
                Fill(new Rect(c.x-4*u,c.y+2*u,8*u,3*u),Paint.Ink);
                Fill(new Rect(c.x-2*u,c.y-2*u,4*u,5*u),Paint.Ink);
                Color old=GUI.color;
                GUI.color=new Color(.88f,.12f,.1f);
                GUI.DrawTexture(new Rect(c.x-2*u,c.y-4*u,4*u,2*u),Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(c.x-2*u,c.y-2*u,6*u,u*.6f),Texture2D.whiteTexture);
                GUI.color=old;
            }
            Readout(Say("ایان • رسید پر تمہارا نام تھا۔ مجھے لگا تم نے صفحہ چرایا۔","Ayaan · Your name was on the receipt. I thought you took the page."),s);
            Readout(Say("سمیر • چھت ٹپک رہی تھی۔ صفحہ سکھانے رکھا تو میلے کا صندوق ساحل چلا گیا۔ مجھے پہلے بتانا چاہیے تھا۔",
                "Sameer · The roof leaked. I left the page to dry in the fair chest. It shipped that day. I should have told you."),s);
            Readout(Say("زارا • تو لفافہ تم نے بھیجا تھا؟","Zara · Did you send the envelope?"),s);
            Readout(Say("سمیر • ہاں، میرے پاس صرف رسید کی نقل تھی۔","Sameer · Yes. All I had was a copy of the receipt."),s);
            Readout(Say("رحیم • کاغذ پلٹ کر دیکھو۔","Rahim · Turn the paper over."),s);
        }

        void ValleyPage(GUIStyle s,bool compare=false)
        {
            Readout(Say("ہماری پہلی پرواز • پرانی وادی","Our first flight · The old valley"),s);
            var r=GUILayoutUtility.GetRect(100,TouchHeight*2,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            DrawValley(r,false);
            if(!compare || valleySplit<=0) return;
            float width=r.width*valleySplit;
            GUI.BeginGroup(new Rect(r.x,r.y,width,r.height));
            DrawValley(new Rect(0,0,r.width,r.height),true);
            GUI.EndGroup();
            MapInk.Line(new Vector2(r.x+width,r.y),new Vector2(r.x+width,r.yMax),3,Paint.Gold);
        }

        void DrawValley(Rect r,bool today)
        {
            Fill(r,today?Paint.Sky:Paint.Sand);
            if(today)
            {
                MapInk.Route(new Vector2(r.x+r.width*.26f,r.center.y-r.height*.15f),r.center);
                MapInk.Route(r.center,new Vector2(r.x+r.width*.74f,r.center.y-r.height*.15f));
                MapInk.Plane(r.center,Mathf.Min(r.height*.15f,r.width*.07f),Paint.Ink);
                Fill(new Rect(r.x+r.width*.68f,r.y+r.height*.66f,r.width*.14f,r.height*.22f),Paint.Cream);
                Fill(new Rect(r.x+r.width*.67f,r.y+r.height*.62f,r.width*.16f,r.height*.06f),Paint.Copper);
            }
            MapInk.Line(new Vector2(r.x,r.y),new Vector2(r.center.x,r.yMax-5),8,Paint.Pine);
            MapInk.Line(new Vector2(r.xMax,r.y),new Vector2(r.center.x,r.yMax-5),8,Paint.Pine);
            for(int i=-1;i<=1;i++)
            {
                var c=r.center+new Vector2(i*r.width*.24f,-Mathf.Abs(i)*r.height*.15f);
                float radius=Mathf.Min(r.width*.09f,r.height*.21f);
                Vector2 last=c+Vector2.right*radius;
                for(int k=1;k<=24;k++)
                {
                    float a=k*Mathf.PI/12;
                    var next=c+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius;
                    MapInk.Line(last,next,4,Paint.Gold);
                    last=next;
                }
            }
        }

        void HarbourThunder()
        {
            Caption(Say("بندرگاہ پر ہلکی بارش اور گرج","Soft rain and thunder at the harbour"),4);
            if(AudioListener.pause || AudioListener.volume<=0) return;
            const int rate=16000;
            var samples=new float[rate*2];
            var noise=new System.Random(37);
            float rumble=0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/rate;
                rumble=.96f*rumble+.04f*(float)(noise.NextDouble()*2-1);
                samples[i]=rumble*Mathf.Min(1,t*6)*(1-t*.5f)*.42f;
            }
            var clip=AudioClip.Create("Harbour thunder",samples.Length,1,rate,false);
            clip.SetData(samples,0);
            var source=gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.spatialBlend=0;
            source.PlayOneShot(clip);
            Destroy(source,3);
            Destroy(clip,3);
        }
    }
}
