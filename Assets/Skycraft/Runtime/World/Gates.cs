using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool course;
        GameObject ring;
        Transform gateLandmark;
        readonly Vector3[] gates={new Vector3(9,20,18),new Vector3(20,20,-9),new Vector3(-12,20,-15)};
        int gateMisses;
        bool missedGate,gateArmed;
        string GateName(int i)=>i==0?Say("پل","Bridge"):i==1?Say("جھیل","Lake"):Say("ورکشاپ","Workshop");
        Vector3 LastCheckpoint=>State.nextGate==0?Vector3.up*20:gates[State.nextGate-1];

        void GateScenery(int i)
        {
            // A miniature landscape below the active hoop stays clear of the flight band.
            var t=gateLandmark;
            void BlockAt(string name,float x,float y,float z,float w,float h,float d,Paint color)=>
                Piece(t,name,new Vector3(x,y,z),new Vector3(w,h,d),color);
            Piece(t,"Valley",new Vector3(0,-10,0),new Vector3(8,1.7f,6),Paint.Pine,true);
            if(i==0)
            {
                BlockAt("River",0,-8.3f,0,5,.18f,10,Paint.Sea);
                BlockAt("Bridge",0,-6.7f,0,12,.44f,2.6f,Paint.Copper);
                for(int j=-1;j<=1;j+=2)
                {
                    BlockAt("Pier",j*3,-7.9f,0,.7f,2.4f,2,Paint.Slate);
                    BlockAt("Rail",0,-6.1f,j,12,.16f,.14f,Paint.Gold);
                    for(int k=-5;k<=5;k+=2) BlockAt("Post",k,-6.4f,j,.12f,.8f,.12f,Paint.Cream);
                }
            }
            else if(i==1)
            {
                Piece(t,"Lake",new Vector3(0,-8.45f,0),new Vector3(6,.44f,4),Paint.Sea,true);
                for(int j=-2;j<=2;j++) BlockAt("Ripple",j,-8.01f,j*.74f,1.7f,.07f,.12f,Paint.Sky);
                for(int j=-1;j<=1;j+=2)
                    Piece(t,"Reeds",new Vector3(j*6,-7.9f,0),new Vector3(.65f,1.6f,.65f),Paint.Pine,true);
            }
            else
            {
                BlockAt("Workshop",0,-7.2f,0,7,3.2f,4,Paint.Cream);
                BlockAt("Roof",0,-5.5f,0,7.6f,.4f,4.6f,Paint.Copper);
                for(int side=-1;side<=1;side+=2)
                {
                    BlockAt("Door",0,-7.3f,side*2.04f,3,2.6f,.12f,Paint.Sea);
                    for(int j=-1;j<=1;j+=2)
                        BlockAt("Window",j*2.5f,-6.8f,side*2.04f,1,.9f,.12f,Paint.Gold);
                }
            }
        }

        void ShowGate()
        {
            int i=Mathf.Clamp(State.nextGate,0,2);
            bool create=!ring;
            if(create)
            {
                ring=new GameObject("Gate");
                ring.transform.SetParent(yard.transform,false);
            }
            else if(gateLandmark)
            {
                gateLandmark.gameObject.SetActive(false);
                Destroy(gateLandmark.gameObject);
            }
            gateLandmark=new GameObject("Checkpoint landscape").transform;
            gateLandmark.SetParent(ring.transform,false);
            ring.transform.position=gates[i];
            ring.transform.rotation=Quaternion.LookRotation(gates[i]-(i==0?Vector3.up*20:gates[i-1]));
            gateMisses=0;
            missedGate=false;
            gateArmed=true;
            GateScenery(i);
            Signal(i==0?WorldSynth.Cue.Bridge:i==1?WorldSynth.Cue.Lake:WorldSynth.Cue.Workshop);
            Caption(Number(i+1)+" / 3 · "+GateName(i),3);
            if(!create) return;
            for(int j=0;j<20;j++)
            {
                float a=j*18*Mathf.Deg2Rad;
                Piece(ring.transform,"Arc",new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*4,
                    new Vector3(.22f,1.32f,.2f),Paint.Gold).localRotation=Quaternion.Euler(0,0,j*18);
            }
        }
        void Approach()
        {
            Vector3 delta=ring.transform.position-walker.transform.position;
            bearing=Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg;
            flightStick=Vector2.zero;
        }
        void RecoverGate(bool guide)
        {
            if(!course || !ring || Departing) return;
            movement=flightStick=Vector2.zero;
            walker.enabled=false;
            walker.transform.position=LastCheckpoint;
            walker.enabled=true;
            gateArmed=true;
            missedGate=false;
            if(guide) levelAssist=true;
            Approach();
            walker.transform.rotation=Heading;
        }

        void GateCompass(Rect safe,float u)
        {
            if(!ring || Event.current.type!=EventType.Repaint) return;
            Vector3 local=Quaternion.Inverse(Heading)*(ring.transform.position-walker.transform.position);
            var centre=new Vector2(safe.center.x,Screen.height-safe.yMax+2.5f*u);
            var ink=missedGate?Paint.Gold:Paint.Snow;
            Fill(new Rect(centre.x-1.55f*u,centre.y-.49f*u,3.1f*u,.98f*u),Paint.Ink);
            if(!Option("hideArrow"))
            {
                var dir=new Vector2(local.x,-local.z).normalized;
                var side=new Vector2(-dir.y,dir.x);
                var origin=centre-Vector2.right*u;
                var tip=origin+dir*.33f*u;
                MapInk.Line(origin-dir*.33f*u,tip,4,ink);
                for(int sign=-1;sign<=1;sign+=2)
                    MapInk.Line(tip,tip+(-dir+side*sign)*.18f*u,4,ink);
            }
            var cue=local.y>2?" ↑":local.y< -2?" ↓":"";
            string title=GateName(State.nextGate)+cue;
            if(missedGate) title=Say("واپس","Turn back")+" · "+title;
            var label=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true,
                fontSize=Mathf.RoundToInt(u*.26f*TextScale)};
            label.normal.textColor=Paints.Tint(ink);
            HudLabel(new Rect(centre.x-.57f*u,centre.y-.47f*u,2*u,.94f*u),title,label);
        }

        void GateStep(Vector3 previous)
        {
            if(!ring) return;
            var frame=ring.transform;
            Vector3 a=frame.InverseTransformPoint(previous);
            Vector3 b=frame.InverseTransformPoint(walker.transform.position);
            // Intersect the travelled segment with the hoop, including a return pass.
            bool crossed=(a.z<0 && b.z>=0) || (a.z>0 && b.z<=0);
            if(Mathf.Abs(b.z)>5) gateArmed=true;
            if(!crossed) return;
            Vector3 hit=Vector3.Lerp(a,b,a.z/(a.z-b.z));
            if(hit.sqrMagnitude>16)
            {
                if(!gateArmed) return;
                gateArmed=false;
                missedGate=true;
                Signal(WorldSynth.Cue.Retry);
                if(++gateMisses>=2)
                {
                    RecoverGate(true);
                    Caption(Say("رہنمائی فعال • سیدھا رکھیں","Guided retry · hold steady"),4);
                }
                else Caption(Say("دائرہ رہ گیا • واپس مڑیں","Missed the ring · turn back"),4);
                return;
            }
            if(State.nextGate>=2)
            {
                void FinishCourse()
                {
                    State.firstFlight=true;
                    State.nextGate=0;
                    if(medalRun && courseSeconds<=30 && !State.receipts.Contains("flight.medal"))
                        State.receipts.Add("flight.medal");
                }
                finishingCourse=true;
                bool saved=State.receipts.Contains("flight")
                    ?RecordChange(FinishCourse)
                    :PayOnce("flight",300,FinishCourse);
                finishingCourse=false;
                if(!saved) { RecoverGate(false); return; }
                LandClub();
                OpenFlightAlbum();
                Signal(WorldSynth.Cue.Finished);
                Caption(Say("ٹیم • واپسی مبارک، ایان!","Team · Welcome back, Ayan!"),4);
                return;
            }
            if(RecordChange(()=>State.nextGate++)) ShowGate();
            else RecoverGate(false);
        }
    }
}