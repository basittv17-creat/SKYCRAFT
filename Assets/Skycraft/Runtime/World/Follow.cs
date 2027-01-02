using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        Camera follow;
        bool cockpit,levelAssist;
        float bearing, zoom=4.6f, reach=4.6f;
        Vector2 lookInput;
        float orbitPitch=17;
        string SensitivityKey => "sky.look."+Slot;
        float Sensitivity => Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey,1),.35f,2);
        bool draggingView;
        Vector2 dragStart;

        void Orbit(Vector2 delta)
        {
            float scale=155*Sensitivity/Mathf.Max(1,Screen.safeArea.height);
            if(Option("reduce")) scale*=.5f;
            bearing=Mathf.Repeat(bearing+delta.x*scale,360);
            orbitPitch=Mathf.Clamp(orbitPitch-delta.y*scale,-8,65);
            walkingTo=false;
        }

        bool ViewArea(Vector2 point)
        {
            Rect r=Screen.safeArea;
            var uv=Rect.PointToNormalized(r,point);
            float side=Option("swap")?1-uv.x:uv.x;
            return side>.5f && side<.8f && uv.y>.26f && uv.y<.62f;
        }

        void SwipeCamera()
        {
            if(Driving || Flying || !follow || showTasks) { draggingView=false; return; }
#if ENABLE_INPUT_SYSTEM
            var screen=UnityEngine.InputSystem.Touchscreen.current;
            if(screen!=null)
            {
                foreach(var touch in screen.touches)
                {
                    if(!touch.press.isPressed || !ViewArea(touch.startPosition.ReadValue())) continue;
                    Vector2 delta=touch.delta.ReadValue();
                    if(delta.sqrMagnitude>0) Orbit(delta);
                }
                return;
            }
#endif
        }

        void MouseOrbit()
        {
#if ENABLE_INPUT_SYSTEM
            if(UnityEngine.InputSystem.Touchscreen.current!=null) return;
#endif
            var e=Event.current;
            if(e.type==EventType.MouseDown)
            {
                dragStart=e.mousePosition;
                draggingView=!Flying && !showTasks && ViewArea(new Vector2(dragStart.x,Screen.height-dragStart.y));
            }
            if(e.rawType==EventType.MouseUp) draggingView=false;
            if(draggingView && e.type==EventType.MouseDrag && (e.mousePosition-dragStart).sqrMagnitude>36)
            {
                Orbit(new Vector2(e.delta.x,-e.delta.y));
                e.Use();
            }
        }
        Quaternion Heading => Quaternion.Euler(0,bearing,0);

        void EnsureCamera()
        {
            if(follow) return;
            var obj=new GameObject("Valley camera");
            obj.transform.SetParent(yard.transform,false);
            follow=obj.AddComponent<Camera>();
            follow.clearFlags=CameraClearFlags.SolidColor;
            follow.backgroundColor=Art.Paints.Tint(Art.Paint.Sky);
            follow.nearClipPlane=.05f;
            follow.farClipPlane=180;
            follow.depth=20;
            follow.cullingMask &= ~(1<<DisplayLayer);
        }

        void LateUpdate()
        {
            if(backgrounded || paused || !InWorld || !walker || Opening || framing || aligned || journal || localMap) return;
            EnsureCamera();
            if(salon) { StudioEye(); return; }
            SwipeCamera();
            float dt=Mathf.Min(.05f,Time.deltaTime);
            if(glassView && OnWater)
            {
                follow.transform.SetPositionAndRotation(walker.transform.position+Heading*new Vector3(0,.84f,.78f),
                    Heading*Quaternion.Euler(89,0,0));
                return;
            }
            if(Driving) lookInput=Vector2.zero;
            if(ByRail)
            {
                var eye=walker.transform.position+Vector3.up*1.03f+Vector3.forward*.94f;
                follow.transform.SetPositionAndRotation(eye,Quaternion.Euler(6,Mathf.Sin(railTime*.4f)*(Option("reduce")?0:19),0));
                return;
            }
            if(Flying)
            {
                bool still=Option("reduce");
                if(cockpit && !Departing)
                {
                    var eye=walker.transform.TransformPoint(new Vector3(0,.69f,1.17f));
                    follow.transform.SetPositionAndRotation(eye,Heading*(still?Quaternion.identity:
                        Quaternion.Euler(-flightStick.y*9,0,-flightStick.x*11)));
                    return;
                }
                float blend=Departing?Mathf.SmoothStep(0,1,Mathf.InverseLerp(.64f,1,departure)):1;
                var chase=Vector3.Lerp(new Vector3(0,2,-7),new Vector3(0,4,-10),blend);
                follow.transform.SetPositionAndRotation(walker.transform.position+Heading*chase,
                    Heading*Quaternion.Euler(Mathf.Lerp(12,18,blend),0,0));
                return;
            }
            bearing=Mathf.Repeat(bearing+lookInput.x*Sensitivity*(Option("reduce")?44:92)*dt,360);
            zoom=Mathf.Clamp(zoom-lookInput.y*Sensitivity*3*dt,1.6f,8);
            var focus=walker.transform.position+Vector3.up*1.21f;
            var rot=Heading*Quaternion.Euler(orbitPitch,0,0);
            var back=rot*Vector3.back;
            float free=zoom;
            if(Physics.SphereCast(focus,.14f,back,out var hit,zoom,~(1<<2),QueryTriggerInteraction.Ignore))
                free=Mathf.Max(.15f,hit.distance-.07f);
            reach=Mathf.Min(free,reach+dt*4);
            follow.transform.SetPositionAndRotation(focus+back*reach,rot);
        }

        void CameraPad()
        {
            if(Flying) return;
            MouseOrbit();
            float w=Mathf.Clamp(Screen.height*.1f,38,112);
            float x=Option("swap")?Screen.safeArea.x+.2f*w:Screen.safeArea.xMax-2.2f*w,y=Screen.height-Screen.safeArea.yMin-2.2f*w;
            bool Key(int i,int j,string key)=>HoldKey(new Rect(x+i*w,y+j*w,w,w),key);
            float spin=(Key(1,0,"↷")?1:0)-(Key(0,0,"↶")?1:0);
            float push=(Key(0,1,"+")?1:0)-(Key(1,1,"−")?1:0);
            if(Event.current.type==EventType.Repaint) lookInput=new Vector2(spin,push);
        }
    }
}
