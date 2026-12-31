using UnityEngine;
namespace Skycraft.Actors
{
    public sealed partial class ActorRig
    {
        public enum Mood { Calm, Happy, Curious, Surprised, Thinking }
        public Mood Expression { get; set; }
        public Transform Focus { get; set; }
        public bool Speaking { get; set; }
        public bool ReduceMotion { get; set; }
        float phase, motion, life;
        Vector3 last;
        void OnEnable() => last=transform.position;
        void LateUpdate()
        {
            float dt=Time.deltaTime;
            if(dt<=0) return;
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
                legs[i].localRotation=Quaternion.Euler(29*sign*sway,0,0);
                float gesture=Speaking && !ReduceMotion && i==1 ? 21+9*Mathf.Sin(life*5):0;
                arms[i].localRotation=Quaternion.Euler(Mathf.Lerp(-23*sign*sway-gesture,-62,grip),0,sign*10);
                Hold(i,grip);
                eyes[i].localScale=new Vector3(1,blink*eyeSize,1);
            }
            mouth.localScale=new Vector3(Expression==Mood.Happy?.08f:.054f,
                Speaking&&!ReduceMotion?.024f+.012f*Mathf.Sin(life*22):Expression==Mood.Surprised?.03f:.012f,.012f);
            Vector3 look=Focus?transform.InverseTransformDirection(Focus.position-head.position):Vector3.forward;
            float yaw=Mathf.Clamp(Mathf.Atan2(look.x,look.z)*Mathf.Rad2Deg,-48,48);
            float pitch=-Mathf.Clamp(Mathf.Atan2(look.y,new Vector2(look.x,look.z).magnitude)*Mathf.Rad2Deg,-23,23);
            float tilt=Expression==Mood.Curious?10:Expression==Mood.Thinking?-8:0;
            head.localRotation=Quaternion.RotateTowards(head.localRotation,Quaternion.Euler(pitch,yaw,tilt),dt*150);
        }
    }
}
