using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool Option(string key) => PlayerPrefs.GetInt("sky."+Slot+"."+key,0)!=0;
        bool walkingTo;
        Vector3 goal;
        void ControlsPanel(GUIStyle style,float height)
        {
            void Toggle(string key,string title)
            {
                bool initial=Option(key);
                if(ActionButton((initial?"✓  ":"○  ")+title,style,GUILayout.MinHeight(height)))
                    PlayerPrefs.SetInt("sky."+Slot+"."+key,initial?0:1);
            }
            Readout(Say("کیمرے کی حساسیت","Camera sensitivity"),style);
            float next=GUILayout.HorizontalSlider(Sensitivity,.35f,2,GUILayout.Height(height*.55f));
            if(!Mathf.Approximately(next,Sensitivity)) PlayerPrefs.SetFloat(SensitivityKey,next);
            Toggle("swap","⇄  "+TextFor("mirror"));
            Toggle("tap","◎  "+TextFor("tap"));
            Toggle("reduce","≈  "+TextFor("reduce"));
        }
        void TapGround()
        {
            var e=Event.current;
            if(!Option("tap") || !follow || e.type!=EventType.MouseDown) return;
            var point=e.mousePosition;
            if(point.y<Screen.height*.18f || point.y>Screen.height*.56f) return;
            var ray=follow.ScreenPointToRay(new Vector3(point.x,Screen.height-point.y,0));
            if(Physics.Raycast(ray,out var hit,60,~(1<<2),QueryTriggerInteraction.Ignore) && hit.normal.y>.8f)
            {
                goal=hit.point;
                walkingTo=true;
                e.Use();
            }
        }
        Vector3 TravelDirection()
        {
            if(!Option("tap") || movement.sqrMagnitude>.01f) walkingTo=false;
            if(!walkingTo) return Heading*new Vector3(movement.x,0,movement.y);
            Vector3 d=goal-walker.transform.position;
            d.y=0;
            if(d.sqrMagnitude<.05f) { walkingTo=false; return Vector3.zero; }
            return d.normalized;
        }
    }
}
