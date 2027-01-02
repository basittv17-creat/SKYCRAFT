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
        Transform crank;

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
            if(Driving) flagRun=false;
            crank=null;
            walker.GetComponent<Actors.ActorRig>().Cycling=id=="cycle";
            riding=id;
            walker.GetComponent<Actors.ActorRig>().HoldingBar=id=="cycle" || id=="buggy";
            rideSpeed=3.5f;
            System.Array.Clear(wheels,0,4);
            if(id=="") return;
            ride=new GameObject(id);
            var root=ride.transform;
            root.SetParent(walker.transform,false);
            bool buggy=id=="buggy";
            rideSpeed=buggy?8:5;
            Piece(root,"Frame",new Vector3(0,.52f,0),new Vector3(buggy?1.28f:.13f,.23f,1.45f),Paint.Gold);
            Piece(root,"Bar",new Vector3(0,.89f,.43f),new Vector3(.84f,.08f,.09f),Paint.Ink);
            Piece(root,"Stem",new Vector3(0,.62f,.43f),new Vector3(.09f,.6f,.09f),Paint.Slate);
            if(buggy)
            {
                Piece(root,"Bonnet",new Vector3(0,.75f,.62f),new Vector3(1.22f,.28f,.65f),Paint.Copper);
                for(int side=-1;side<=1;side+=2)
                {
                    Piece(root,"Roll bar",new Vector3(side*.52f,1.06f,-.32f),new Vector3(.085f,1.39f,.085f),Paint.Ink);
                    Piece(root,"Headlamp",new Vector3(side*.39f,.79f,.96f),Vector3.one*.125f,Paint.Cream,true);
                }
                Piece(root,"Cross bar",new Vector3(0,1.75f,-.32f),new Vector3(1.13f,.09f,.09f),Paint.Ink);
                Piece(root,"Backrest",new Vector3(0,.8f,-.42f),new Vector3(1,.6f,.2f),Paint.Ink);
            }
            else
            {
                Piece(root,"Saddle",new Vector3(0,.55f,-.09f),new Vector3(.16f,.055f,.21f),Paint.Slate,true);
                crank=new GameObject("Crank").transform;
                crank.SetParent(root,false);
                crank.localPosition=new Vector3(0,.19f,.094f);
                for(int side=-1;side<=1;side+=2)
                {
                    Piece(root,"Fork",new Vector3(side*.082f,.47f,.52f),new Vector3(.042f,.052f,.59f),
                        Paint.Sea).localRotation=Quaternion.Euler(34,0,0);
                    Piece(crank,"Pedal",new Vector3(.164f*side,.092f*side,0),new Vector3(.135f,.04f,.11f),Paint.Ink);
                }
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
        bool OnWater => riding=="boat" || riding=="ferry";
        Material glass;
        bool glassView;
        float DeckHeight => riding=="ferry"?1.77f:.32f;
        Vector3 DockPoint => currentPlace switch
        {
            "W2"=>new Vector3(10,.32f,12),
            "W5"=>new Vector3(-11,.31f,-18),
            _=>new Vector3(0,.09f,-5)
        };

        void Sail(string id)
        {
            bool boarding=id!="";
            if(ride) Destroy(ride);
            riding=id;
            glassView=false;
            PlaceSafely(boarding?new Vector3(DockPoint.x,DeckHeight,-25):DockPoint);
            if(!boarding) Caption(Say("محفوظ گودی","Safe dock")+" · "+PlaceName(currentPlace),2);
            rideSpeed=3.5f;
            if(!boarding) return;
            bool ferry=id=="ferry";
            rideSpeed=ferry?4:7;
            ride=new GameObject(id);
            var t=ride.transform;
            t.SetParent(walker.transform,false);
            t.localPosition=Vector3.down*DeckHeight;
            bool clear=!ferry && currentPlace=="W5";
            if(clear)
            {
                if(!glass) glass=new Material(Resources.Load<Shader>("GlassFloor"));
                var floor=Piece(t,"Glass panel",Vector3.up*.16f,new Vector3(1.24f,.06f,2.74f),Paint.Sea);
                floor.GetComponent<MeshRenderer>().sharedMaterial=glass;
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Piece(t,"Float",new Vector3(sign*.72f,0,0),new Vector3(.18f,.37f,1.74f),Paint.Copper,true);
                    Piece(t,"Cross rail",new Vector3(0,.23f,sign*1.36f),new Vector3(1.61f,.16f,.21f),Paint.Sand);
                }
            }
            else
            {
                Piece(t,"Hull",Vector3.zero,new Vector3(ferry?1.6f:.75f,.42f,ferry?3:1.7f),Paint.Copper,true);
                Piece(t,"Deck",Vector3.up*.19f,new Vector3(ferry?2.7f:1.18f,.19f,ferry?5:2.8f),Paint.Cream);
            }
            if(ferry)
            {
                Piece(t,"Cabin",new Vector3(0,.88f,-.52f),new Vector3(2.2f,1.2f,2.75f),Paint.Sea);
                Piece(t,"Viewing deck",new Vector3(0,1.6f,-.42f),new Vector3(2.42f,.25f,3.14f),Paint.Cream);
                for(int side=-1;side<=1;side+=2)
                    Piece(t,"Guard rail",new Vector3(1.14f*side,2,-.42f),new Vector3(.09f,.66f,3.15f),Paint.Slate);
                var captain=Actors.ActorRig.Spawn("rahim",t);
                captain.transform.localPosition=new Vector3(0,.32f,1.5f);
                Piece(t,"Window",new Vector3(0,1,.88f),new Vector3(1.8f,.56f,.03f),Paint.Sky);
            }
        }
        void SailStep(Vector3 d,float dt)
        {
            Vector3 target=walker.transform.position+d*rideSpeed*dt;
            target.x=Mathf.Clamp(target.x,-45,45);
            target.z=Mathf.Clamp(target.z,-46,-23);
            target.y=DeckHeight;
            walker.Move(target-walker.transform.position);
            if(ride && !Option("reduce")) ride.transform.localPosition=Vector3.up*(.045f*Mathf.Sin(Time.time*2)-DeckHeight);
        }
        void RideButtons(Rect safe,float u)
        {
            if(!walker || showTasks) return;
            var r=new Rect(safe.xMax-2.5f*u,Screen.height-safe.yMax+u,2.4f*u,.7f*u);
            if(ByRail)
            {
                if(HudButton(r,Say("اسٹیشن","Station"))) LeaveTrain();
                return;
            }
            if(Flying)
            {
                if(Option("swap")) r.x=safe.x+.1f*u;
                if(HudButton(r,Say("واپسی","Return"))) { LandClub(); return; }
                r.y+=u*.76f;
                if(Departing)
                {
                    float progress=awaitingLaunch?0:Mathf.Clamp01(departure);
                    var track=new Rect(safe.center.x-2*u,Screen.height-safe.yMax+1.3f*u,4*u,.19f*u);
                    Fill(track,Paint.Slate);
                    Fill(new Rect(track.x,track.y,progress*track.width,track.height),Paint.Gold);
                    HudLabel(new Rect(track.x,track.yMax,track.width,.7f*u),
                        Say("ہینگر کی تیاری","Hangar preparation")+" · "+Number(Mathf.RoundToInt(progress*100))+"%");
                    if(awaitingLaunch)
                    {
                        if(HudButton(r,Say("آغاز","Start"))) awaitingLaunch=false;
                        r.y+=u*.76f;
                        if(Difficulty==2 && State.nextGate==0 &&
                            HudButton(r,(medalRun?"✓ ":"")+Say("۳۰ سیکنڈ کا تمغہ","30s medal")))
                            medalRun=!medalRun;
                    }
                    return;
                }
                if(HudButton(r,cockpit?Say("پیچھے","Chase"):Say("اندر","Cockpit"))) cockpit=!cockpit;
                r.y+=u*.76f;
                if(HudButton(r,levelAssist?Say("دستی","Manual"):Say("توازن","Auto level"))) levelAssist=!levelAssist;
                r.y+=u*.76f;
                if(course && ring)
                {
                    GateCompass(safe,u);
                    if(HudButton(r,Say("رہنمائی","Guide")+" "+Number(State.nextGate+1)+"/3"))
                    {
                        var local=ring.transform.InverseTransformPoint(walker.transform.position);
                        if(Mathf.Abs(local.z)<4 || Mathf.Abs(local.y)>3) RecoverGate(true);
                        else { Approach(); levelAssist=true; }
                    }
                    r.y+=u*.76f;
                    if(HudButton(r,Say("آخری مقام","Checkpoint"))) RecoverGate(false);
                }
                if(medalRun)
                {
                    var clock=new Rect(safe.center.x-u,Screen.height-safe.yMax+u,2*u,.75f*u);
                    if(HudButton(clock,"◷ "+Number(Mathf.CeilToInt(courseSeconds))+" / 30")) medalRun=false;
                }
                return;
            }
            if(riding=="")
            {
                var launch=new Rect(safe.x+u*.15f,Screen.height-safe.yMax+u*1.2f,u*2,.75f*u);
                if(HudButton(launch,Say("پرواز","Fly"))) { LaunchClub(); return; }
                launch.x+=launch.width;
                if(HudButton(launch,Say("ڈیزائن","Design"))) OpenSalon();
            }
            if(riding!="")
            {
                if(riding=="boat" && currentPlace=="W5" && HudButton(new Rect(r.x,r.y+u,r.width,r.height),
                    glassView?Say("افق","Horizon"):Say("شفاف تہہ","Glass floor"))) glassView=!glassView;
                if(HudButton(r,OnWater?Say("گھاٹ پر اتریں","Dock"):Say("پیدل","Walk"))) { if(OnWater) Sail(""); else Mount(""); }
                return;
            }
            if(HudButton(r,RideName("cycle"))) Mount("cycle");
            r.y+=u*.75f;
            if(currentPlace=="W2" || currentPlace=="W5" || currentPlace=="W6")
            {
                if(HudButton(r,RideName("boat"))) Sail("boat");
                r.y+=u*.75f;
                if(HudButton(r,RideName("ferry"))) Sail("ferry");
            }
            if(currentPlace=="W3" && HudButton(r,Say("ریل","Train"))) BoardTrain();
            if(currentPlace=="W4" && HudButton(r,RideName("buggy"))) BeginDrive(1);
        }
        void AnimateRide(float dt)
        {
            if(!ride) return;
            float turn=walker.velocity.magnitude*dt*176;
            foreach(var wheel in wheels) if(wheel) wheel.Rotate(turn,0,0);
            if(crank && !Option("reduce"))
            {
                crank.Rotate(turn*.38f,0,0);
                walker.GetComponent<Actors.ActorRig>().CrankAngle=crank.localEulerAngles.x*Mathf.Deg2Rad;
            }
        }
    }
}