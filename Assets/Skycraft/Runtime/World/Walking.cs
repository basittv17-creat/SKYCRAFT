using UnityEngine;
using Skycraft.Actors;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        GameObject yard;
        CharacterController walker;
        Paints yardPaint;
        Mesh block;
        string currentPlace;
        int owner;
        float vertical;
        Vector2 movement;

        void Block(Vector3 center,Vector3 size,Paint tint)
        {
            var obj=new GameObject("Walkable");
            obj.transform.SetParent(yard.transform,false);
            obj.transform.localPosition=center;
            obj.transform.localScale=size;
            obj.AddComponent<BoxCollider>();
            obj.AddComponent<MeshFilter>().sharedMesh=block;
            obj.AddComponent<MeshRenderer>().sharedMaterial=yardPaint.Shared(tint);
        }

        static Mesh Cube()
        {
            var m=new Mesh();
            var p=new Vector3[24];
            var t=new int[36];
            var axes=new[]{Vector3.right,Vector3.up,Vector3.forward};
            for(int f=0;f<6;f++)
            {
                int a=f*4,k=f*6;
                float s=f<3?1:-1;
                var n=axes[f%3]*s*.5f;
                var u=axes[(f+1)%3]*.5f;
                var v=axes[(f+2)%3]*s*.5f;
                p[a]=n-u-v;p[a+1]=n+u-v;p[a+2]=n+u+v;p[a+3]=n-u+v;
                t[k]=a;t[k+1]=a+1;t[k+2]=a+2;t[k+3]=a;t[k+4]=a+2;t[k+5]=a+3;
            }
            m.vertices=p;m.triangles=t;m.RecalculateNormals();return m;
        }

        void ClearYard()
        {
            edgeHandled=edgePrompt=false;
            ClearFlightDeck();
            CloseSalon();
            ReleaseFraming();
            EndSpeech();
            closest=null;
            if(yard) { yard.SetActive(false); Destroy(yard); }
            course=false; ring=null; riding=""; ride=null; rideSpeed=3.5f;
            walker=null;
            follow=null;
            yard=null;
            walkingTo=false;
            movement=lookInput=Vector2.zero;
            if(nearRound && nearRound!=roundMesh) Destroy(nearRound);
            if(farRound) Destroy(farRound);
            if(roundMesh) Destroy(roundMesh);
            if(glass) Destroy(glass);
            glassView=false;
            if(block) Destroy(block);
            yardPaint?.Dispose();
            yardPaint=null;
        }

        System.Collections.IEnumerator SpawnYard()
        {
            ClearYard();
            follow=null;
            owner=Slot;
            currentPlace=DisplayRegion;
            yard=new GameObject(currentPlace);
            yard.transform.SetParent(transform,false);
            yardPaint=new Paints();
            loadStep=TextFor("map");
            block=Cube();
            Block(new Vector3(0,-.25f,0),new Vector3(40,.5f,40),GroundTint);
            for(int i=1;i<=5;i++) Block(new Vector3(0,i*.09f,3+i*.55f),
                new Vector3(4,i*.18f,.55f),Paint.Sand);
            Block(new Vector3(0,.45f,8),new Vector3(8,.9f,4.45f),Paint.Slate);
            ResetActivities();
            LoadRoute();
            yield return null;
            loadStep=Interests[RegionNumber(currentPlace)];
            BuildDistrict();
            yield return null;
            loadStep=Catalog.People[State.actor];
            CreateWalker();
            RestoreArrival();
            yield return null;
            Populate();
            landmark=null;
            Festival();
            ProjectFrame();
            ResumeAfterLoad();
        }

        void Update()
        {
            if(backgrounded) return;
            SampleFrames();
            GraphicsStep();
            PollBack();
            SoundStep();
            if(paused) return;
            UpdatePorch();
            UpdateCase();
            if(!InWorld) { if(yard) yard.SetActive(false); walkingTo=false; movement=lookInput=Vector2.zero; return; }
            if(yard && (owner!=Slot || currentPlace!=DisplayRegion))
            {
                loading=null;
                ClearYard();
                return;
            }
            if(DistrictBusy) { StreamDistrict(); return; }
            if(!yard.activeSelf) yard.SetActive(true);
            if(Opening) { StageOpening(); return; }
            if(salon || localMap || framing || aligned || journal || edgePrompt) return;
            float dt=Mathf.Min(.05f,Time.deltaTime);
            walker.GetComponent<ActorRig>().ReduceMotion=Option("reduce");
            if(!LightEffects || Time.time>=effectsAt)
            {
                effectsAt=Time.time+.095f;
                Festival();
                NorthernLights(DayPeriod);
            }
            FaceBuoys();
            AdvanceRoute();
            Residents();
            if(ByRail) { RailwayStep(dt); return; }
            if(Driving) { DriveStep(dt); return; }
            if(Flying) { ClubStep(dt); if(Flying) AtBoundary(); return; }
            var direction=TravelDirection();
            if(direction.sqrMagnitude>.001f)
                walker.transform.rotation=Quaternion.RotateTowards(walker.transform.rotation,
                    Quaternion.LookRotation(direction),540*dt);
            if(OnWater) { SailStep(direction,dt); AtBoundary(); return; }
            vertical=walker.isGrounded?-2:Mathf.Max(vertical-18*dt,-25);
            walker.Move((direction*rideSpeed+Vector3.up*vertical)*dt);
            AtBoundary();
            AnimateRide(dt);
            if(walker.transform.position.y < -4)
            {
                walker.enabled=false;
                walker.transform.position=Vector3.up*.1f;
                walker.enabled=true;
                vertical=0;
            }
        }

        void WalkPad()
        {
            float size=Mathf.Clamp(Screen.height*.12f,40,135);
            float x=Option("swap")?Screen.safeArea.xMax-size*2.25f:Screen.safeArea.x+size*1.25f,y=Screen.height-Screen.safeArea.yMin-size*2.3f;
            if(Flying)
            {
                if(Departing) { movement=Vector2.zero; return; }
                var pad=new Rect(x-size,y-size,size*3,size*3);
                bool held=GUI.RepeatButton(pad,GUIContent.none);
                if(Event.current.type==EventType.Repaint)
                {
                    Vector2 axis=(Event.current.mousePosition-pad.center)/size;
                    axis.y=-axis.y;
                    if(levelAssist) axis.y=0;
                    movement=held && axis.sqrMagnitude>.012f?Vector2.ClampMagnitude(axis,1):Vector2.zero;
                    GUI.Label(pad,levelAssist?"◀       ▶":"      ▲\n◀       ▶\n      ▼",
                        new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.RoundToInt(size*Mathf.Min(.54f,.4f*TextScale))});
                    var knob=pad.center+new Vector2(movement.x,-movement.y)*size;
                    Fill(new Rect(knob.x-size*.14f,knob.y-size*.14f,size*.28f,size*.28f),Art.Paint.Gold);
                }
                return;
            }
            bool Pad(int dx,int dy,string key)=>HoldKey(new Rect(x+dx*size,y+dy*size,size,size),key);
            float h=(Pad(1,0,"▶")?1:0)-(Pad(-1,0,"◀")?1:0);
            float v=(Pad(0,-1,"▲")?1:0)-(Pad(0,1,"▼")?1:0);
            if(Event.current.type==EventType.Repaint) movement=Vector2.ClampMagnitude(new Vector2(h,v),1);
        }
    }
}
