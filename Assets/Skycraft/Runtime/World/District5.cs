using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        readonly Transform[] buoys=new Transform[3];
        void District5()
        {
            Water();
            House(-13,-16,Paint.Cream,Paint.Sea);
            Box("Jetty",-13,.095f,-19,4,.19f,5,Paint.Sand);
            for(int i=-1;i<=1;i+=2)
            {
                Box("Jetty post",-13+i*1.75f,.62f,-19.5f,.21f,1.24f,.21f,Paint.Copper);
                Box("Boathouse rail",-13+i*1.41f,1.85f,-18.14f,.22f,3.7f,.22f,Paint.Sand);
                Round("Cliff",i*4,2,15,2.4f,5,3,Paint.Slate);
                Round("Island",i*15,0,25,7,2,6,Paint.Pine);
                Round("Reef island",i*35,-.34f,-35,4,1.4f,5,Paint.Sand);
                Palm(i*35,-35,1);
                Palm(i*14,25,1.65f);
                Palm(i*14,4,0);
            }
            Round("Arch",0,6,15,5.2f,1.6f,2.5f,Paint.Sand);
            Box("Boat door",-13,1.42f,-18.08f,2.76f,2.84f,.1f,Paint.Ink);
            Piece(yard.transform,"Skiff",new Vector3(-13,.48f,-18.74f),new Vector3(1.36f,.42f,.46f),
                Paint.Copper,true);
            PathStrip(-10,-17,0,0);
            PathStrip(0,0,0,9);
            for(int i=0;i<18;i++)
            {
                float x=22*Mathf.Sin(i*2.3f);
                Piece(yard.transform,"Coral",new Vector3(x,-.27f,-25-i),
                    new Vector3(.45f,.29f,.64f),i%2==0?Paint.Copper:Paint.Sand,true);
            }
            Buoy(0,-14,-31,Paint.Gold);
            Buoy(1,1,-42,Paint.Sky);
            Buoy(2,15,-29,Paint.Copper);
            PhotoTargets("Cliff","Cliff","Arch");
        }

        void Palm(float x,float z,float baseY)
        {
            var root=yard.transform;
            Piece(root,"Palm",new Vector3(x,baseY+2,z),new Vector3(.25f,4,.25f),Paint.Copper)
                .localRotation=Quaternion.Euler(0,0,-7);
            for(int j=0;j<6;j++)
            {
                var rot=Quaternion.Euler(0,j*60,12);
                Piece(root,"Frond",new Vector3(x+.24f,baseY+3.95f,z)+rot*Vector3.right*.85f,
                    new Vector3(1.27f,.14f,.42f),Paint.Pine,true).localRotation=rot;
            }
        }

        void Buoy(int i,float x,float z,Paint tint)
        {
            var t=buoys[i]=new GameObject("Buoy").transform;
            t.SetParent(yard.transform,false);
            flags[i]=t.localPosition=new Vector3(x,0,z);
            Piece(t,"Float",Vector3.zero,new Vector3(.79f,.52f,.79f),tint,true);
            Piece(t,"Staff",Vector3.up*.9f,new Vector3(.12f,1.8f,.12f),Paint.Snow);
            int count=i==0?12:i==1?3:4;
            float step=360f/count;
            float radius=.65f*Mathf.Cos(Mathf.PI/count);
            for(int n=0;n<count;n++)
            {
                var q=Quaternion.Euler(0,0,step*n+(i==1?60:0));
                Piece(t,"Marker",Vector3.up*2.2f+q*Vector3.up*radius,
                    new Vector3(1.3f*Mathf.Sin(Mathf.PI/count)+.06f,.14f,.13f),tint).localRotation=q;
            }
        }

        void FaceBuoys()
        {
            if(currentPlace!="W5" || !follow) return;
            for(int i=0;i<buoys.Length;i++)
            {
                var toward=follow.transform.position-flags[i];
                toward.y=0;
                if(toward.sqrMagnitude>.01f) buoys[i].rotation=Quaternion.LookRotation(toward);
                if(!Option("reduce")) buoys[i].position=flags[i]+Vector3.up*(.07f*Mathf.Sin(i+Time.time*2));
            }
        }
    }
}
