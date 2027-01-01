using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool Flying=>riding=="club";
        const float WingHeight=.78f;
        Transform propeller,tailRudder,tailElevator;
        readonly Transform[] rollTabs=new Transform[2];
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
            Paint shell=trim==Paint.Sky?Paint.Sky:Paint.Cream;
            Paint accent=personal?Paint.Gold:Paint.Snow;
            void Brace(string label,Vector3 a,Vector3 b,float width)
            {
                var bar=Piece(root,label,(a+b)*.5f,new Vector3(width,(b-a).magnitude,width),Paint.Slate);
                bar.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
            }
            Transform Pivot(string label,Vector3 point)
            {
                var joint=new GameObject(label).transform;
                joint.SetParent(root,false);
                joint.localPosition=point;
                return joint;
            }
            void Wheel(Vector3 point,float radius)
            {
                Piece(root,"Tyre",point,new Vector3(.095f,radius,radius),Paint.Ink,true);
                Piece(root,"Hub",point,new Vector3(.105f,radius*.48f,radius*.48f),accent,true);
            }

            Piece(root,"Fuselage",Vector3.zero,new Vector3(.54f,.6f,2.6f),shell,true);
            Piece(root,"Cabin",new Vector3(0,.43f,.36f),new Vector3(.46f,.41f,.91f),Paint.Ink,true);
            Piece(root,"Cowling",new Vector3(0,0,1.81f),new Vector3(.49f,.49f,.75f),trim,true);
            Piece(root,"High wing",new Vector3(0,WingHeight,.24f),new Vector3(4,.12f,.73f),trim,true);
            Piece(root,"Stabilizer",new Vector3(0,.12f,-2.02f),new Vector3(1.4f,.085f,.4f),trim,true);
            Piece(root,"Fin",new Vector3(0,.52f,-2.05f),new Vector3(.09f,.74f,.4f),trim,true);
            tailElevator=Pivot("Pitch",new Vector3(0,.12f,-2.29f));
            Piece(tailElevator,"Elevator",new Vector3(0,0,-.12f),new Vector3(2.15f,.065f,.26f),shell);
            tailRudder=Pivot("Yaw",new Vector3(0,.76f,-2.34f));
            Piece(tailRudder,"Rudder",new Vector3(0,0,-.11f),new Vector3(.075f,.79f,.25f),accent);

            var nose=new Vector3(0,-1.03f,1.48f);
            Brace("Nose leg",new Vector3(0,-.32f,1.4f),nose,.075f);
            Wheel(nose,.17f);
            for(int i=-1;i<=1;i+=2)
            {
                Brace("Wing brace",new Vector3(i*.4f,-.22f,.33f),new Vector3(i*2.09f,WingHeight,.29f),.065f);
                var axle=new Vector3(i*.84f,-.98f,-.19f);
                Brace("Main leg",new Vector3(i*.29f,-.29f,-.13f),axle,.095f);
                Wheel(axle,.22f);
                var hinge=Pivot("Roll",new Vector3(i*2.44f,WingHeight,-.245f));
                rollTabs[(i+1)/2]=hinge;
                Piece(hinge,"Aileron",new Vector3(0,0,-.1f),new Vector3(1.45f,.052f,.22f),shell);
                Piece(root,"Wing light",new Vector3(i*3.93f,WingHeight,.24f),Vector3.one*.074f,
                    i<0?Paint.Copper:Paint.Sea,true);
                if(personal)
                    Piece(root,"Club sash",new Vector3(i*.525f,0,0),new Vector3(.032f,.096f,1.14f),accent,true);
                Markings(root,finish,i);
            }
            propeller=Pivot("Propeller",new Vector3(0,0,2.65f));
            Piece(propeller,"Blades",Vector3.zero,new Vector3(.095f,1,.055f),Paint.Ink,true);
            for(int side=-1;side<=1;side+=2)
                Piece(propeller,"Blade tip",Vector3.up*(side*.9f),new Vector3(.06f,.1f,.04f),accent,true);
            Piece(propeller,"Spinner",Vector3.zero,new Vector3(.19f,.19f,.25f),accent,true);
        }

        void MoveFlightSurfaces(float dt)
        {
            bool reduced=Option("reduce");
            float blend=1-Mathf.Exp(-9*dt);
            float bank=Mathf.Clamp(movement.x,-1,1);
            float pitch=levelAssist?0:Mathf.Clamp(movement.y,-1,1);
            void Deflect(Transform joint,Quaternion target)
            {
                joint.localRotation=Quaternion.Slerp(joint.localRotation,reduced?Quaternion.identity:target,blend);
            }
            Deflect(rollTabs[0],Quaternion.Euler(-bank*23,0,0));
            Deflect(rollTabs[1],Quaternion.Euler(bank*23,0,0));
            Deflect(tailElevator,Quaternion.Euler(pitch*18,0,0));
            Deflect(tailRudder,Quaternion.Euler(0,-bank*16,0));
            if(!reduced) propeller.Rotate(0,0,dt*680);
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
            walker.transform.rotation=Heading*Quaternion.Euler(levelAssist?0:-movement.y*14,0,-movement.x*22);
            MoveFlightSurfaces(dt);
        }
    }
}