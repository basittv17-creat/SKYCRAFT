using Skycraft.Actors;
using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        readonly ActorRig[] locals=new ActorRig[4];
        readonly string[] localIds={"rahim","mehr","bilal","hina","sameer"};
        int DayPeriod => PlayerPrefs.GetInt("sky.clock."+Slot,0);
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
            Caption(Catalog.People[from.Identity]+" · "+line,4);
            speechEnds=expires;
        }

        void Talk(Rect safe,float unit,GUIStyle style)
        {
            if(!closest || ride || showTasks || !walker || speaker) return;
            var area=new Rect(safe.center.x-1.6f*unit,Screen.height-safe.yMax+2.3f*unit,3.2f*unit,.84f*unit);
            if(!HudButton(area,Catalog.People[closest.Identity],style)) return;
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
            int count=SystemInfo.systemMemorySize<=2048 ? 1 : 4;
            for(int i=0;i<count;i++)
                locals[i]=ActorRig.Spawn(localIds[(offset+i)%localIds.Length],yard.transform);
            friend=State.companion?ActorRig.Child(State.actor=="zara"?"ayaan":"zara",yard.transform):null;
            if(friend) friend.transform.position=walker.transform.position-Vector3.forward;
            residentsAt=0;
            Residents(true);
        }

        void Residents(bool initial=false)
        {
            if(!initial && Time.time<residentsAt) return;
            residentsAt=Time.time+.12f;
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
                if(!ride) Consider(friend);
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
                Vector3 target=new Vector3(x,0,z);
                bool near=(walker.transform.position-target).sqrMagnitude<144;
                actor.gameObject.SetActive(near);
                if(!near) continue;
                Consider(actor);
                if(actor==speaker) continue;
                var t=actor.transform;
                if(initial || (t.position-target).sqrMagnitude>9) t.position=target;
                bool greeting=(t.position-walker.transform.position).sqrMagnitude<8;
                actor.ReduceMotion=Option("reduce");
                actor.Focus=greeting?walker.transform:null;
                actor.Expression=greeting?ActorRig.Mood.Happy:ActorRig.Mood.Calm;
                Vector3 d=(greeting?walker.transform.position:target)-t.position;
                d.y=0;
                if(d.sqrMagnitude>.001f) t.rotation=Quaternion.RotateTowards(t.rotation,Quaternion.LookRotation(d),30);
                if(!greeting) t.position=Vector3.MoveTowards(t.position,target,.12f);
            }
        }
    }
}