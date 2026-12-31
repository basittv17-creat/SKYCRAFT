using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        Camera follow;
        bool cockpit,levelAssist;
        float bearing, zoom=4.6f, reach=4.6f;
        Vector2 lookInput;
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
            if(!InWorld || !walker || framing) return;
            EnsureCamera();
            float dt=Mathf.Min(.05f,Time.deltaTime);
            if(Flying)
            {
                if(cockpit)
                {
                    follow.transform.SetPositionAndRotation(walker.transform.position+Heading*new Vector3(0,.91f,.55f),
                        Heading*Quaternion.Euler(5-movement.y*8,0,-movement.x*12));
                    return;
                }
                follow.transform.SetPositionAndRotation(walker.transform.position+Heading*new Vector3(0,4,-10),
                    Heading*Quaternion.Euler(18,0,0));
                return;
            }
            bearing=Mathf.Repeat(bearing+lookInput.x*(Option("reduce")?44:92)*dt,360);
            zoom=Mathf.Clamp(zoom-lookInput.y*3*dt,1.6f,8);
            var focus=walker.transform.position+Vector3.up*1.21f;
            var rot=Heading*Quaternion.Euler(17,0,0);
            var back=rot*Vector3.back;
            float free=zoom;
            if(Physics.SphereCast(focus,.14f,back,out var hit,zoom,~(1<<2),QueryTriggerInteraction.Ignore))
                free=Mathf.Max(.15f,hit.distance-.07f);
            reach=Mathf.Min(free,reach+dt*4);
            follow.transform.SetPositionAndRotation(focus+back*reach,rot);
        }

        void CameraPad()
        {
            float w=Mathf.Clamp(Screen.height*.1f,38,112);
            float x=Option("swap")?Screen.safeArea.x+.2f*w:Screen.safeArea.xMax-2.2f*w,y=Screen.height-Screen.safeArea.yMin-2.2f*w;
            bool Key(int i,int j,string key)=>GUI.RepeatButton(new Rect(x+i*w,y+j*w,w,w),key);
            float spin=(Key(1,0,"↷")?1:0)-(Key(0,0,"↶")?1:0);
            float push=(Key(0,1,"+")?1:0)-(Key(1,1,"−")?1:0);
            if(Event.current.type==EventType.Repaint) lookInput=new Vector2(spin,push);
        }
    }
}
