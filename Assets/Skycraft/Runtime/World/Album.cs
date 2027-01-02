using UnityEngine;
using Skycraft.Actors;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool framing,cleanView,browsing;
        public bool PhotoPaused => framing;
        int frameIndex=-1,replaceIndex=-1;
        float oldFov,savedHeading,savedPitch,savedZoom,savedTrack,savedLane;
        int savedStage,savedTask,savedVisited,savedOrder,savedTarget;
        float savedElapsed;
        bool savedRace,savedShow,savedRun;
        Progress.Frame originalFrame,viewFrame,pendingShot;
        string DisplayRegion=>viewFrame?.place??State.region;
        string DisplayActor=>viewFrame?.actor??State.actor;
        int SceneSeed=>viewFrame!=null && viewFrame.seed!=0?viewFrame.seed:831+RegionNumber(DisplayRegion)*37;

        Progress.Frame Capture()
        {
            var shot=new Progress.Frame {place=currentPlace,actor=State.actor,eye=follow.transform.position,
                rotation=follow.transform.rotation,subject=walker.transform.position,pose=walker.transform.rotation,
                zoom=follow.fieldOfView,hour=DayPeriod,weather=PlayerPrefs.GetInt(WeatherKey),
                seed=SceneSeed,celebrating=BothActivities,ride=riding,actors=new System.Collections.Generic.List<Progress.Portrait>()};
            void Record(ActorRig actor)
            {
                if(!actor || !actor.gameObject.activeSelf) return;
                shot.actors.Add(actor.Portrait());
            }
            Record(walker.GetComponent<ActorRig>());
            Record(friend);
            foreach(var actor in locals) Record(actor);
            return shot;
        }

        void SwitchFrame(Progress.Frame target)
        {
            viewFrame=target;
            ClearYard();
        }

        void ProjectFrame()
        {
            var f=viewFrame;
            if(f==null) return;
            if(f.ride=="cycle" || f.ride=="buggy") Mount(f.ride);
            else if(f.ride=="boat" || f.ride=="ferry") Sail(f.ride);
            walker.enabled=false;
            walker.transform.SetPositionAndRotation(f.subject,f.pose);
            if(f.actors!=null)
            {
                foreach(var resident in locals) if(resident) resident.gameObject.SetActive(false);
                if(friend) friend.gameObject.SetActive(false);
                foreach(var portrait in f.actors)
                {
                    if(portrait==null || !Catalog.People.ContainsKey(portrait.id??"")) continue;
                    ActorRig actor=portrait.id==f.actor?walker.GetComponent<ActorRig>():null;
                    if(!actor && friend && friend.Identity==portrait.id) actor=friend;
                    if(!actor) actor=System.Array.Find(locals,r=>r && r.Identity==portrait.id);
                    if(!actor) actor=ActorRig.Spawn(portrait.id,yard.transform);
                    actor.gameObject.SetActive(true);
                    actor.RestorePortrait(portrait);
                }
            }
            follow.fieldOfView=Mathf.Clamp(f.zoom,30,90);
            follow.transform.SetPositionAndRotation(f.eye,f.rotation);
            follow.backgroundColor=Color.Lerp(skyTones[f.hour],Color.gray,f.weather*.55f);
            Shader.SetGlobalVector(LightKey,daylight[f.hour]);
            FaceBuoys();
            NorthernLights(f.hour);
            if(f!=originalFrame) return;
            taskIndex=savedTask;
            stage=savedStage;
            visited=savedVisited;
            showTasks=savedShow;
            flagRun=savedRun;
            trackAngle=savedTrack;
            trackLane=savedLane;
            routeLength=savedOrder;
            targetNode=savedTarget;
            elapsed=savedElapsed;
            racing=savedRace;
            bearing=savedHeading;
            orbitPitch=savedPitch;
            zoom=savedZoom;
        }

        void ReturnToCamera()
        {
            browsing=false;
            replaceIndex=frameIndex=-1;
            pendingShot=null;
            SwitchFrame(originalFrame);
        }

        void LeaveCamera()
        {
            framing=cleanView=browsing=false;
            viewFrame=originalFrame=pendingShot=null;
            frameIndex=replaceIndex=-1;
            if(!walker || !follow) return;
            walker.enabled=true;
            follow.fieldOfView=oldFov;
            foreach(var actor in yard.GetComponentsInChildren<ActorRig>(true)) actor.ReleasePortrait();
        }

        void KeepShot(Progress.Frame shot,int index)
        {
            if(RecordChange(()=>
            {
                if(index<0) State.album.Add(shot);
                else State.album[index]=shot;
            }))
            {
                pendingShot=null;
                replaceIndex=-1;
                Caption("✓ "+Number(State.album.Count)+"/12",2);
            }
        }

        bool PhotoPanel(Rect safe,float u,GUIStyle style)
        {
            if(ByRail || aligned || Flying || !walker || !follow || localMap) return false;
            Rect r=new Rect(safe.center.x-1.5f*u,Screen.height-safe.yMax+u*1.4f,3*u,.7f*u);
            if(!framing)
            {
                if(!HudButton(r,"◎ "+Number(State.album.Count)+"/12")) return false;
                originalFrame=Capture();
                savedTask=taskIndex; savedStage=stage; savedVisited=visited; savedShow=showTasks;
                savedRace=racing; savedTarget=targetNode; savedElapsed=elapsed;
                savedTrack=trackAngle; savedLane=trackLane; savedRun=flagRun; savedOrder=routeLength;
                savedHeading=bearing; savedPitch=orbitPitch; savedZoom=zoom;
                framing=true;
                oldFov=follow.fieldOfView;
                movement=lookInput=Vector2.zero;
                walker.enabled=false;
                frameIndex=-1;
            }
            if((viewFrame?.weather ?? PlayerPrefs.GetInt(WeatherKey))==1) RainStrokes(SceneSeed*.01f);
            if(cleanView)
            {
                if(GUI.Button(new Rect(safe.x,Screen.height-safe.yMax,safe.width,safe.height),
                    GUIContent.none,GUIStyle.none)) cleanView=false;
                return true;
            }
            r.y=Screen.height-safe.yMin-u;
            r.x=safe.x;
            r.width=safe.width/7;
            bool Key(string title)
            {
                bool pressed=HudButton(r,title,style);
                r.x+=r.width;
                return pressed;
            }
            if(Key("←"))
            {
                if(browsing) ReturnToCamera();
                else LeaveCamera();
                return true;
            }
            if(browsing)
            {
                int step=Key("◀")?-1:0;
                if(Key("▶")) step=1;
                if(step!=0)
                {
                    frameIndex=(frameIndex+State.album.Count+step)%State.album.Count;
                    replaceIndex=-1;
                    SwitchFrame(State.album[frameIndex]);
                    return true;
                }
                Key(Number(frameIndex+1)+"/"+Number(State.album.Count));
                Key(PlaceName(DisplayRegion));
                if(Key("◎")) cleanView=true;
                if(pendingShot!=null && Key(replaceIndex<0?Say("بدلیں","Replace"):Say("تصدیق","Confirm")))
                {
                    if(replaceIndex!=frameIndex) replaceIndex=frameIndex;
                    else
                    {
                        KeepShot(pendingShot,frameIndex);
                        if(pendingShot==null) SwitchFrame(State.album[frameIndex]);
                    }
                }
                return true;
            }
            if(Key("−")) follow.fieldOfView=Mathf.Min(85,follow.fieldOfView+5);
            if(Key("+")) follow.fieldOfView=Mathf.Max(35,follow.fieldOfView-5);
            if(Key("↻")) follow.transform.RotateAround(walker.transform.position,Vector3.up,15);
            if(Key("◎")) cleanView=true;
            bool album=Key(Say("البم","Album"));
            if(Key(Say("محفوظ","Save")))
            {
                var shot=Capture();
                if(State.album.Count<12) KeepShot(shot,-1);
                else { pendingShot=shot; album=true; }
            }
            if(album && State.album.Count>0)
            {
                originalFrame=Capture();
                browsing=true;
                frameIndex=0;
                SwitchFrame(State.album[0]);
            }
            return true;
        }
    }
}
