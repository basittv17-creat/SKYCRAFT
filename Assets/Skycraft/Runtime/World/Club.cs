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
        void LaunchClub(bool personal=false)
        {
            course=personal;
            cockpit=false;
            runway=walker.transform.position;
            riding="club";
            walkingTo=false;
            if(course) { bearing=0; levelAssist=true; ShowGate(); }
            ride=new GameObject(personal?"First Flight":"Skycraft trainer");
            var root=ride.transform;
            root.SetParent(walker.transform,false);
            walker.enabled=false;
            walker.transform.position=new Vector3(0,19,0);
            walker.enabled=true;
            walker.GetComponent<Actors.ActorRig>().enabled=false;
            foreach(var renderer in walker.GetComponentsInChildren<MeshRenderer>()) renderer.enabled=false;
            Airframe(root,personal,Livery);
        }

        void Airframe(Transform root,bool personal,Finish finish)
        {
            Paint trim=Trims[Mathf.Clamp(finish.colour,0,TrustedRegions()>=3?Trims.Length-1:2)];
            Piece(root,"Body",Vector3.zero,new Vector3(.54f,.6f,2.6f),trim==Paint.Sky?Paint.Sky:Paint.Cream,true);
            Piece(root,"Canopy",new Vector3(0,.46f,.4f),new Vector3(.4f,.4f,.87f),Paint.Ink,true);
            Piece(root,"Wing",new Vector3(0,0,.24f),new Vector3(4,.12f,.73f),trim,true);
            Piece(root,"Tail",new Vector3(0,.12f,-2.12f),new Vector3(1.4f,.085f,.45f),trim,true);
            Piece(root,"Fin",new Vector3(0,.52f,-2.05f),new Vector3(.09f,.74f,.4f),trim,true);
            if(personal)
            {
                Piece(root,"Nose wheel",new Vector3(0,-.63f,1.42f),new Vector3(.075f,.18f,.18f),Paint.Ink,true);
                Piece(root,"Engine hood",new Vector3(0,0,1.79f),new Vector3(.49f,.5f,.74f),trim,true);
                Piece(root,"Spinner",new Vector3(0,0,2.64f),Vector3.one*.21f,Paint.Gold,true);
                for(int i=-1;i<=1;i+=2)
                {
                    Piece(root,"Strut",new Vector3(i*.38f,-.44f,.31f),new Vector3(.08f,.54f,.09f),Paint.Slate);
                    Piece(root,"Aileron",new Vector3(i*2.5f,0,-.42f),new Vector3(1.6f,.06f,.21f),Paint.Cream);
                }
            }
            propeller=Piece(root,"Propeller",new Vector3(0,0,2.63f),new Vector3(.095f,1,.055f),Paint.Ink,true);
            for(int i=-1;i<=1;i+=2)
            {
                Markings(root,finish,i);
                Piece(root,"Wheel",new Vector3(i*.44f,-.62f,.31f),new Vector3(.09f,.21f,.21f),Paint.Ink,true);
            }
        }
        void LandClub()
        {
            course=false;
            if(ring) Destroy(ring);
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
            offset.y=Mathf.Clamp(levelAssist?Mathf.MoveTowards(point.y,20,dt*4):point.y+movement.y*dt*5,17,32)-point.y;
            walker.Move(offset);
            if(course) GateStep();
            if(!Flying) return;
            walker.transform.rotation=Heading*Quaternion.Euler(-movement.y*14,0,-movement.x*22);
            if(!Option("reduce")) propeller.Rotate(0,0,dt*680);
        }
    }
}