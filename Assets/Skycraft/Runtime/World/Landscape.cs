using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        Mesh roundMesh,nearRound,farRound;
        readonly Vector3[] photoPoints=new Vector3[3], flags=new Vector3[3];
        Paint GroundTint => currentPlace=="W4"?Paint.Sand:currentPlace=="W6"?Paint.Snow:
            currentPlace=="W2"?Paint.Slate:currentPlace=="W5"?Paint.Sky:Paint.Pine;
        void BuildDistrict()
        {
            EnsureCamera();
            var generator=new System.Random(SceneSeed);
            roundMesh=Surfaces.Oval(Vector3.one,9+DetailTier*2);
            farRound=Surfaces.Oval(Vector3.one,7);
            nearRound=DetailTier<=1?roundMesh:Surfaces.Oval(Vector3.one,15+DetailTier*3);
            switch(currentPlace) { case "W6": District6(); break;  case "W5": District5(); break;  case "W4": District4(); break;  case "W3": District3(); break;  case "W2": District2(); break;  case "W1": District1(); break; }
            for(int i=0;i<4+2*DetailTier;i++)
                Piece(yard.transform,"Cloud",new Vector3(generator.Next(-42,43),generator.Next(23,31),
                    generator.Next(37,58)),new Vector3(4+generator.Next(6),1.5f,3),Paint.Cream,true);
        }
        Transform Box(string title,float x,float y,float z,float w,float h,float d,Paint color)
        {
            Block(new Vector3(x,y,z),new Vector3(w,h,d),color);
            var t=yard.transform.GetChild(yard.transform.childCount-1);
            t.name=title;
            if(title=="House" || title=="Carriage" || title=="Market stall" || title=="Bark")
                Detail(t,block,block,w*.73f,d*.73f);
            return t;
        }
        void Detail(Transform t,Mesh near,Mesh far,float w,float d)
        {
            if(MemoryGuard)
            {
                t.GetComponent<MeshFilter>().sharedMesh=far;
                return;
            }
            float range=DetailRange;
            t.gameObject.AddComponent<ScenicForm>().Configure(follow,yardPaint,near,far,
                farRound,new Vector2(w,d),range,0);
        }
        void Round(string title,float x,float y,float z,float a,float b,float c,Paint color)
        {
            var t=Box(title,x,y,z,a,b,c,color);
            Detail(t,nearRound,farRound,y-b<=.2f || title=="Crown"?a:0,c);
            t.GetComponent<BoxCollider>().size=Vector3.one*1.45f;
        }
        void Peak(float x,float z,float height,Paint cap=Paint.Snow)
        {
            Box("Ridge",x,0,z,height,height,7,Paint.Slate).localRotation=Quaternion.Euler(0,0,45);
            Box("Peak",x,height*.49f,z,height*.32f,height*.32f,7.15f,cap).localRotation=Quaternion.Euler(0,0,45);
        }
        void Tree(float x,float z)
        {
            Box("Bark",x,1,z,.4f,2,.4f,Paint.Copper);
            Round("Crown",x,2.7f,z,1.2f,1.8f,1.2f,Paint.Pine);
        }
        void House(float x,float z,Paint wall,Paint roof)
        {
            Box("House",x,1.5f,z,4,3,4,wall);
            for(int s=-1;s<=1;s+=2)
            {
                Box("Workshop",x+s*1.05f,3.42f,z,2.7f,.26f,4.5f,roof).localRotation=Quaternion.Euler(0,0,-s*24);
                Box("Window",x+s,1.65f,z-2.03f,1,1,.08f,Paint.Sky);
            }
        }
        void Bridge()
        {
            Box("Stream",0,.012f,13,38,.02f,3,Paint.Sea);
            Box("Bridge",0,.1f,13,5,.2f,5,Paint.Sand);
            for(int s=-1;s<=1;s+=2) Box("Rail",s*2.4f,.7f,13,.15f,.12f,5,Paint.Copper);
        }
        void Water()=>Box("Sea",0,-.32f,0,106,.1f,106,Paint.Sea);
        void Beacon(int i,float x,float z,Paint tint)
        {
            flags[i]=new Vector3(x,0,z);
            Box("Pole",x,1,z,.08f,2,.08f,Paint.Ink);
            Box("Flag",x+.45f,1.8f,z,.9f,.5f,.12f,tint);
        }
        void PhotoTargets(params string[] names)
        {
            int start=0;
            for(int i=0;i<names.Length;i++)
            {
                if(i==0 || names[i]!=names[i-1]) start=0;
                for(int j=start;j<yard.transform.childCount;j++)
                {
                    var t=yard.transform.GetChild(j);
                    if(t.name!=names[i]) continue;
                    photoPoints[i]=t.position;
                    start=j+1;
                    break;
                }
            }
        }
    }
}