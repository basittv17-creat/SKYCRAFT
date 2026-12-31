using UnityEngine;
namespace Skycraft.Actors
{
    public sealed partial class ActorRig
    {
        public Progress.Portrait Portrait()
        {
            var joints=new[]{chest,head,arms[0],arms[1],elbows[0],elbows[1],legs[0],legs[1],
                knees[0],knees[1],hands[0],hands[1]};
            var result=new Progress.Portrait {id=Identity,point=transform.position,rotation=transform.rotation,
                mood=(int)Expression,angles=new Quaternion[joints.Length],smile=mouth.localScale};
            for(int i=0;i<joints.Length;i++) result.angles[i]=joints[i].localRotation;
            return result;
        }

        public void RestorePortrait(Progress.Portrait p)
        {
            transform.SetPositionAndRotation(p.point,p.rotation);
            Expression=(Mood)p.mood;
            mouth.localScale=p.smile;
            var joints=new[]{chest,head,arms[0],arms[1],elbows[0],elbows[1],legs[0],legs[1],
                knees[0],knees[1],hands[0],hands[1]};
            if(p.angles==null || p.angles.Length!=joints.Length) return;
            for(int i=0;i<joints.Length;i++) joints[i].localRotation=p.angles[i];
        }

        public void ReleasePortrait() => last=transform.position;
    }
}
