using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool framing;
        public bool PhotoPaused => framing;
        int frameIndex=-1;
        Vector3 savedSubject;
        Quaternion savedPose;
        float oldFov;
        bool PhotoPanel(Rect safe,float u,GUIStyle style)
        {
            if(ByRail || aligned || Flying || !walker || !follow || localMap || currentPlace!=State.region) return false;
            Rect r=new Rect(safe.center.x-1.5f*u,Screen.height-safe.yMax+u*1.4f,3*u,.7f*u);
            if(!framing)
            {
                if(!HudButton(r,"◎ "+Number(State.album.Count)+"/12")) return false;
                framing=true;
                savedSubject=walker.transform.position;
                savedPose=walker.transform.rotation;
                oldFov=follow.fieldOfView;
                movement=lookInput=Vector2.zero;
                walker.enabled=false;
                frameIndex=-1;
            }
            r.y=Screen.height-safe.yMin-u;
            r.x=safe.x;
            r.width=safe.width/6;
            bool Key(string title)
            {
                bool pressed=HudButton(r,title);
                r.x+=r.width;
                return pressed;
            }
            if(Key("←"))
            {
                framing=false;
                walker.transform.SetPositionAndRotation(savedSubject,savedPose);
                walker.enabled=true;
                follow.fieldOfView=oldFov;
                follow.backgroundColor=Art.Paints.Tint(Art.Paint.Sky);
                return true;
            }
            if(Key("−")) follow.fieldOfView=Mathf.Min(85,follow.fieldOfView+5);
            if(Key("+")) follow.fieldOfView=Mathf.Max(35,follow.fieldOfView-5);
            if(Key("↻")) follow.transform.RotateAround(walker.transform.position,Vector3.up,15);
            if(Key("Album"))
            {
                for(int i=0;i<State.album.Count;i++)
                {
                    frameIndex=(frameIndex+1)%State.album.Count;
                    var f=State.album[frameIndex];
                    if(f.place!=currentPlace || f.actor!=State.actor) continue;
                    follow.fieldOfView=f.zoom>0?f.zoom:oldFov;
                    follow.transform.SetPositionAndRotation(f.eye,f.rotation);
                    walker.transform.SetPositionAndRotation(f.subject,f.pose);
                    follow.backgroundColor=Color.Lerp(skyTones[f.hour],Color.gray,f.weather*.55f);
                    break;
                }
            }
            bool full=State.album.Count>=12;
            if(Key(full?"Replace "+Number(frameIndex+1):"◎ Save"))
            {
                if(full && frameIndex<0) { Caption("Album → choose a frame",3); return true; }
                var shot=new Progress.Frame {place=currentPlace,actor=State.actor,eye=follow.transform.position,
                    rotation=follow.transform.rotation,subject=walker.transform.position,pose=walker.transform.rotation,
                    zoom=follow.fieldOfView,hour=DayPeriod,weather=PlayerPrefs.GetInt(WeatherKey)};
                RecordChange(()=>{ if(full) State.album[frameIndex]=shot; else State.album.Add(shot); });
            }
            return true;
        }
    }
}