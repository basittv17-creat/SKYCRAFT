using UnityEngine;
namespace Skycraft.Actors
{
    public sealed partial class ActorRig
    {
        public enum Mood { Calm, Happy, Curious, Surprised, Thinking }
        public enum Gesture { Rest, Wave, Point, Explain, Reflect, Inspect }
        public Gesture Pose { get; set; }
        public Mood Expression { get; set; }
        public Transform Focus { get; set; }
        public bool Speaking { get; set; }
        public bool ReduceMotion { get; set; }
        public bool Distant { get; set; }
        float deferred;
        float phase, motion, life;
        Vector3 last;
        void OnEnable() => last=transform.position;
        void LateUpdate()
        {
            float dt=Time.deltaTime;
            if(dt<=0 || (SkySession.Current && SkySession.Current.PhotoPaused)) return;
            if(Distant && !Speaking && SkySession.Current && SkySession.Current.DistantAnimationBudget)
            {
                deferred+=dt;
                if(deferred<.095f) return;
                dt=deferred;
            }
            deferred=0;
            Vector3 delta=transform.position-last;
            last=transform.position;
            delta.y=0;
            float speed=delta.magnitude/dt;
            motion=Mathf.MoveTowards(motion,speed>12?0:Mathf.Clamp01(speed/2.5f),dt*7);
            phase=Mathf.Repeat(phase+dt*motion*10,2*Mathf.PI);
            life=Mathf.Repeat(life+dt,12);
            grip=Mathf.MoveTowards(grip,HoldingBar?1:0,ReduceMotion?1:dt*7);
            float sway=ReduceMotion?0:motion*Mathf.Sin(phase)*(1-grip);
            chest.localPosition=Vector3.up*(.62f+.036f*Mathf.Abs(sway));
            float blink=ReduceMotion?1:Mathf.Clamp((Mathf.Abs(life%4-3.5f))/.092f,.08f,1);
            float eyeSize=Expression==Mood.Surprised?1.18f:Expression==Mood.Happy?.83f:1f;
            for(int i=0;i<2;i++)
            {
                float sign=i*2-1;
                float crank=Cycling && !ReduceMotion ? sign*Mathf.Sin(CrankAngle):0;
                float hip=29*sign*sway-grip*(Cycling?44+23*crank:76);
                float bend=grip*(Cycling?56+37*crank:68);
                legs[i].localRotation=Quaternion.Euler(hip,0,sign*12*grip);
                knees[i].localRotation=Quaternion.Euler(bend,0,0);
                feet[i].localRotation=Quaternion.Euler(-bend-hip*grip,0,0);
                float gesture=Speaking && !ReduceMotion && i==1 ? 21+9*Mathf.Sin(life*5):0;
                arms[i].localRotation=Quaternion.Euler(Mathf.Lerp(-23*sign*sway-gesture,-62,grip),0,sign*10);
                Hold(i,grip);
                if(grip<=0 && i==1)
                {
                    float beat=ReduceMotion?0:Mathf.Sin(life*6);
                    switch(Pose)
                    {
                        case Gesture.Wave:
                            arms[i].localRotation=Quaternion.Euler(-36,0,86);
                            elbows[i].localRotation=Quaternion.Euler(0,0,82+beat*17);
                            break;
                        case Gesture.Point:
                            arms[i].localRotation=Quaternion.Euler(-84,0,13);
                            for(int j=1;j<4;j++) fingers[i,j].localRotation=Quaternion.Euler(-72,0,0);
                            break;
                        case Gesture.Explain:
                            arms[i].localRotation=Quaternion.Euler(-36+beat*5,0,25);
                            elbows[i].localRotation=Quaternion.Euler(-56,0,0);
                            hands[i].localRotation=Quaternion.Euler(0,85,0);
                            break;
                        case Gesture.Reflect:
                            arms[i].localRotation=Quaternion.Euler(-24,0,6);
                            elbows[i].localRotation=Quaternion.Euler(-142,25,-20);
                            break;
                        case Gesture.Inspect:
                            arms[i].localRotation=Quaternion.Euler(-56,0,0);
                            elbows[i].localRotation=Quaternion.Euler(-77,18,0);
                            hands[i].localRotation=Quaternion.Euler(0,beat*30,0);
                            break;
                    }
                }
                eyes[i].localScale=new Vector3(1,blink*eyeSize,1);
            }
            mouth.localScale=new Vector3(Expression==Mood.Happy?.08f:.054f,
                Speaking&&!ReduceMotion?.024f+.012f*Mathf.Sin(life*22):Expression==Mood.Surprised?.03f:.012f,.012f);
            Vector3 look=Focus?transform.InverseTransformDirection(Focus.position+Vector3.up*1.26f-head.position):Vector3.forward;
            float yaw=Mathf.Clamp(Mathf.Atan2(look.x,look.z)*Mathf.Rad2Deg,-48,48);
            float pitch=-Mathf.Clamp(Mathf.Atan2(look.y,new Vector2(look.x,look.z).magnitude)*Mathf.Rad2Deg,-23,23);
            float tilt=Expression==Mood.Curious?10:Expression==Mood.Thinking?-8:0;
            head.localRotation=Quaternion.RotateTowards(head.localRotation,Quaternion.Euler(pitch,yaw,tilt),dt*150);
        }
    }
}
