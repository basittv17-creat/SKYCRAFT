using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        GameObject ride;
        string riding="";
        readonly Transform[] wheels=new Transform[4];
        float rideSpeed=3.5f;

        Transform Piece(Transform root,string name,Vector3 pos,Vector3 size,Paint color,bool curved=false)
        {
            var obj=new GameObject(name);
            var t=obj.transform;
            t.SetParent(root,false);
            t.localPosition=pos;
            t.localScale=size;
            obj.AddComponent<MeshFilter>().sharedMesh=curved?roundMesh:block;
            obj.AddComponent<MeshRenderer>().sharedMaterial=yardPaint.Shared(color);
            return t;
        }

        void Mount(string id)
        {
            if(ride) Destroy(ride);
            riding=id;
            rideSpeed=3.5f;
            System.Array.Clear(wheels,0,4);
            if(id=="") return;
            ride=new GameObject(id);
            var root=ride.transform;
            root.SetParent(walker.transform,false);
            bool buggy=id=="buggy";
            rideSpeed=buggy?8:5;
            Piece(root,"Frame",new Vector3(0,.52f,0),new Vector3(buggy?1.28f:.13f,.23f,1.45f),Paint.Gold);
            Piece(root,"Bar",new Vector3(0,.89f,.55f),new Vector3(.84f,.08f,.09f),Paint.Ink);
            Piece(root,"Stem",new Vector3(0,.62f,.55f),new Vector3(.09f,.6f,.09f),Paint.Slate);
            if(buggy)
            {
                Piece(root,"Bonnet",new Vector3(0,.75f,.62f),new Vector3(1.22f,.28f,.65f),Paint.Copper);
                Piece(root,"Backrest",new Vector3(0,.8f,-.42f),new Vector3(1,.6f,.2f),Paint.Ink);
            }
            for(int i=0;i<(buggy?4:2);i++)
            {
                float x=buggy?(i<2?-.68f:.68f):0;
                var pos=new Vector3(x,.325f,i%2==0?.68f:-.68f);
                var axle=new GameObject("Axle").transform;
                axle.SetParent(root,false); axle.localPosition=pos;
                wheels[i]=axle;
                Piece(axle,"Wheel",Vector3.zero,new Vector3(buggy?.2f:.07f,.325f,.325f),Paint.Ink,true);
                Piece(axle,"Spoke",Vector3.zero,new Vector3(buggy?.42f:.16f,.45f,.04f),Paint.Cream);
            }
        }
        void RideButtons(Rect safe,float u)
        {
            if(!walker || showTasks) return;
            var r=new Rect(safe.xMax-2.5f*u,Screen.height-safe.yMax+u,2.4f*u,.7f*u);
            if(riding!="")
            {
                if(GUI.Button(r,"Walk")) Mount("");
                return;
            }
            if(GUI.Button(r,"Cycle")) Mount("cycle");
            r.y+=u*.75f;
            if(currentPlace=="W4" && GUI.Button(r,"Buggy")) Mount("buggy");
        }
        void AnimateRide(float dt)
        {
            if(!ride) return;
            float turn=walker.velocity.magnitude*dt*176;
            foreach(var wheel in wheels) if(wheel) wheel.Rotate(turn,0,0);
        }
    }
}