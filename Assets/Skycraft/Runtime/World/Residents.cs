using Skycraft.Actors;
using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        readonly ActorRig[] locals=new ActorRig[4];
        readonly string[] localIds={"rahim","bilal","hina","sameer"};
        static readonly Vector3 StallPoint=new Vector3(6,0,-4);
        static readonly Vector3 CafePoint=new Vector3(-5,0,2);
        Vector3 MehrPoint => DayPeriod<2?StallPoint:CafePoint;
        void ServiceBoard()
        {
            var sign=Piece(yard.transform,"Post stand",StallPoint+new Vector3(1,.61f,-.6f),
                new Vector3(.12f,1.22f,.13f),Art.Paint.Copper);
            var board=Piece(yard.transform,"Mehr",sign.position+Vector3.up*.86f,
                new Vector3(1.12f,.67f,.1f),Art.Paint.Sea);
            for(int i=-1;i<=1;i++)
                Piece(yard.transform,"Postmark",board.position+new Vector3(i*.27f,0,-.07f),
                    Vector3.one*.082f,Art.Paint.Gold,true);
            Piece(yard.transform,"Cafe",CafePoint+new Vector3(0,2.52f,.7f),
                new Vector3(3,.18f,2.3f),Art.Paint.Copper);
            for(int i=-1;i<=1;i+=2)
                Piece(yard.transform,"Cafe column",CafePoint+new Vector3(1.4f*i,1.22f,1.64f),
                    new Vector3(.15f,2.5f,.15f),Art.Paint.Sand);
        }

        void Counter(GUIStyle style)
        {
            Readout(DayPeriod<2?Say("مہر • کاؤنٹر","Mehr · Stall"):Say("مہر • کیفے","Mehr · Café"),style);
            if(ActionButton(Say("مہر کا مقام","Find Mehr"),style)) { Pin(MehrPoint); journal=false; }
            if(ActionButton(Say("سامان اور رسیدیں","Supplies and receipts"),style))
            {
                storeOpen=true;
                ledger=true;
            }
            VisitorDirectory(style);
            if(ActionButton(TextFor("map"),style)) { journal=false; localMap=true; }
        }
        bool atCounter;
        int DayPeriod => viewFrame?.hour ?? Mathf.Clamp(PlayerPrefs.GetInt("sky.clock."+Slot,0),0,3);
        float residentsAt;
        ActorRig friend;
        ActorRig listener, speaker, closest;
        float speechEnds;

        void EndSpeech()
        {
            if(speaker)
            {
                speaker.Speaking=false;
                speaker.Pose=ActorRig.Gesture.Rest;
                speaker.Expression=ActorRig.Mood.Calm;
                speaker.Focus=null;
            }
            if(listener)
            {
                listener.Focus=null;
                listener.Expression=ActorRig.Mood.Calm;
                listener.Pose=ActorRig.Gesture.Rest;
            }
            speaker=listener=null;
        }

        void Speak(ActorRig from,ActorRig to,string line,ActorRig.Gesture pose)
        {
            EndSpeech();
            speaker=from;
            listener=to;
            speaker.Speaking=true;
            speaker.Focus=to.transform;
            speaker.Pose=pose;
            speaker.Expression=ActorRig.Mood.Happy;
            listener.Expression=ActorRig.Mood.Thinking;
            listener.Pose=listener.Identity=="ayaan"?ActorRig.Gesture.Reflect:ActorRig.Gesture.Inspect;
            listener.Focus=from.transform;
            Narrate(line);
            Caption(Catalog.People[from.Identity]+" · "+line,4);
            speechEnds=expires;
        }

        void Talk(Rect safe,float unit,GUIStyle style)
        {
            if(ride || showTasks || !walker || speaker) return;
            var area=new Rect(safe.center.x-1.6f*unit,Screen.height-safe.yMax+2.3f*unit,3.2f*unit,.84f*unit);
            bool nearStall=(walker.transform.position-StallPoint).sqrMagnitude<8;
            if(nearStall && DayPeriod>=2)
            {
                if(HudButton(area,Say("خدمات • مہر کیفے میں ہیں","Services · Mehr is at the café"),style))
                {
                    Pin(MehrPoint);
                    journal=atCounter=true;
                    bookScroll=movement=lookInput=Vector2.zero;
                    walkingTo=false;
                }
                return;
            }
            if(!closest || !HudButton(area,Catalog.People[closest.Identity],style)) return;
            if(closest.Identity=="mehr")
            {
                journal=atCounter=true;
                bookScroll=movement=lookInput=Vector2.zero;
                walkingTo=false;
            }
            string line=closest.Identity switch
            {
                "rahim"=>Say("آزاد سفر کے لیے شٹل مفت ہے۔","The shuttle is free. Choose a place on your map."),
                "mehr"=>Say("رسید پر نقش اور نقطے ملاؤ۔","Look for both the symbol and the dots on a receipt."),
                "bilal"=>Say("پہیے کو دیکھو۔ کہاں جلدی رکے گا؟","Watch the wheel. Where will it stop sooner?"),
                "hina"=>Say("ہر نمونے کی ایک خاصیت پہچانو۔","Find one useful property in each sample."),
                "sameer"=>Say("پتنگ کا نشان یاد رکھنا۔","Remember the kite sign."),
                _=>Say("ڈائری میں مدد ملے گی۔","The journal has clues for us.")
            };
            Speak(closest,walker.GetComponent<ActorRig>(),line,closest.Identity switch
            {
                "rahim"=>ActorRig.Gesture.Point, "sameer"=>ActorRig.Gesture.Wave,
                _=>ActorRig.Gesture.Explain
            });
        }
        void Populate()
        {
            System.Array.Clear(locals,0,locals.Length);
            int offset=System.Array.IndexOf(RegionOrder,currentPlace);
            ServiceBoard();
            locals[0]=ActorRig.Spawn("mehr",yard.transform);
            int count=Mathf.Min(4,2+DetailTier);
            for(int i=1;i<count;i++)
                locals[i]=ActorRig.Spawn(localIds[(offset+i-1)%localIds.Length],yard.transform);
            AddCompanion();
            residentsAt=0;
            Residents(true);
        }

        void Residents(bool initial=false)
        {
            if(!initial && Time.time<residentsAt) return;
            residentsAt=Time.time+(LightEffects?.18f:.12f);
            if(speaker && (Time.unscaledTime>speechEnds || ride ||
                (speaker.transform.position-walker.transform.position).sqrMagnitude>16)) EndSpeech();
            closest=null;
            float nearest=8;
            void Consider(ActorRig other)
            {
                float d=(walker.transform.position-other.transform.position).sqrMagnitude;
                if(d<nearest) { nearest=d; closest=other; }
            }
            if(friend)
            {

                friend.gameObject.SetActive(!ride);
                Vector3 target=walker.transform.position-walker.transform.forward*1.6f;
                var body=friend.transform;
                body.position=Vector3.MoveTowards(body.position,target,.62f);
                body.rotation=Quaternion.RotateTowards(body.rotation,walker.transform.rotation,30);
                friend.ReduceMotion=Option("reduce");
                friend.Focus=walker.transform;
            }
            for(int i=0;i<locals.Length;i++)
            {
                var actor=locals[i];
                if(!actor) continue;
                float x=(i%2==0?1:-1)*(4+i);
                float z=(DayPeriod<2?1:-1)*(2+i)+Mathf.PingPong(Time.time*.52f+i,2);
                Vector3 target=i==0?MehrPoint:new Vector3(x,0,z);
                bool near=(walker.transform.position-target).sqrMagnitude<144;
                actor.gameObject.SetActive(near);
                if(!near) continue;
                if(actor==speaker) continue;
                var t=actor.transform;
                if(initial || (t.position-target).sqrMagnitude>9) t.position=target;
                Consider(actor);
                bool greeting=(t.position-walker.transform.position).sqrMagnitude<8;
                actor.Distant=!greeting && (t.position-walker.transform.position).sqrMagnitude>36;
                actor.ReduceMotion=Option("reduce");
                actor.Focus=greeting?walker.transform:null;
                actor.Expression=greeting?ActorRig.Mood.Happy:ActorRig.Mood.Calm;
                Vector3 d=(greeting?walker.transform.position:target)-t.position;
                d.y=0;
                if(d.sqrMagnitude>.001f) t.rotation=Quaternion.RotateTowards(t.rotation,Quaternion.LookRotation(d),30);
                if(!greeting) t.position=Vector3.MoveTowards(t.position,target,.12f);
            }
            if(!closest && friend && !ride) Consider(friend);
        }
    }
}