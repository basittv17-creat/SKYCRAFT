using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool Flying=>riding=="club";
        Transform propeller;
        Vector3 runway;
        string FinishKey=>"sky.finish."+Slot;
        void LaunchClub()
        {
            runway=walker.transform.position;
            riding="club";
            walkingTo=false;
            ride=new GameObject("Skycraft trainer");
            var root=ride.transform;
            root.SetParent(walker.transform,false);
            walker.enabled=false;
            walker.transform.position=new Vector3(0,19,0);
            walker.enabled=true;
            walker.GetComponent<Actors.ActorRig>().enabled=false;
            foreach(var renderer in walker.GetComponentsInChildren<MeshRenderer>()) renderer.enabled=false;
            Paint trim=new[]{Paint.Sea,Paint.Copper,Paint.Gold}[PlayerPrefs.GetInt(FinishKey)%3];
            Piece(root,"Body",Vector3.zero,new Vector3(.54f,.6f,2.6f),Paint.Cream,true);
            Piece(root,"Canopy",new Vector3(0,.46f,.4f),new Vector3(.4f,.4f,.87f),Paint.Ink,true);
            Piece(root,"Wing",new Vector3(0,0,.24f),new Vector3(4,.12f,.73f),trim,true);
            Piece(root,"Tail",new Vector3(0,.12f,-2.12f),new Vector3(1.4f,.085f,.45f),trim,true);
            Piece(root,"Fin",new Vector3(0,.52f,-2.05f),new Vector3(.09f,.74f,.4f),trim,true);
            propeller=Piece(root,"Propeller",new Vector3(0,0,2.63f),new Vector3(.095f,1,.055f),Paint.Ink,true);
            for(int i=-1;i<=1;i+=2)
            {
                Piece(root,"Stripe",new Vector3(i*2.58f,.095f,.24f),new Vector3(.24f,.03f,1),Paint.Snow);
                Piece(root,"Wheel",new Vector3(i*.44f,-.62f,.31f),new Vector3(.09f,.21f,.21f),Paint.Ink,true);
            }
        }
        void LandClub()
        {
            walker.enabled=false;
            walker.transform.position=runway;
            walker.transform.rotation=Heading;
            walker.enabled=true;
            walker.GetComponent<Actors.ActorRig>().enabled=true;
            foreach(var renderer in walker.GetComponentsInChildren<MeshRenderer>()) renderer.enabled=true;
            Mount("");
            vertical=0;
        }
        void ClubStep(float dt)
        {
            bearing+=movement.x*62*dt;
            Vector3 point=walker.transform.position;
            if(point.x*point.x+point.z*point.z>36*36)
                bearing=Mathf.MoveTowardsAngle(bearing,Mathf.Atan2(-point.x,-point.z)*Mathf.Rad2Deg,dt*160);
            var offset=Heading*Vector3.forward*(dt*8);
            offset.y=Mathf.Clamp(point.y+movement.y*dt*5,17,32)-point.y;
            walker.Move(offset);
            walker.transform.rotation=Heading*Quaternion.Euler(-movement.y*14,0,-movement.x*22);
            if(!Option("reduce")) propeller.Rotate(0,0,dt*680);
        }
    }
}