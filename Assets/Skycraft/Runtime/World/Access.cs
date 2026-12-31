using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool Option(string key) => PlayerPrefs.GetInt("sky."+Slot+"."+key,0)!=0;
        bool walkingTo,touchPending;
        Vector2 groundStart;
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
            Toggle("hideArrow",Say("سمت کا تیر چھپائیں","Hide direction arrow"));
            Toggle("reduce","≈  "+TextFor("reduce"));
        }
        void TapGround()
        {
            var e=Event.current;
            if(!Option("tap") || !follow || Flying || OnWater) { touchPending=false; return; }
            var point=e.mousePosition;
            if(e.type==EventType.MouseDown)
            {
                groundStart=point;
                touchPending=point.y>=Screen.height*.32f && point.y<=Screen.height*.74f;
                return;
            }
            if(!touchPending || e.rawType!=EventType.MouseUp) return;
            touchPending=false;
            if(e.type==EventType.Used || (point-groundStart).sqrMagnitude>64) return;
            var ray=follow.ScreenPointToRay(new Vector3(point.x,Screen.height-point.y,0));
            if(Physics.Raycast(ray,out var hit,60,~(1<<2),QueryTriggerInteraction.Ignore) && hit.normal.y>.8f)
            {
                if(!PlanWalk(hit.point))
                    Caption(Say("کھلا راستہ چنیں۔","Choose an open path."),2);
                e.Use();
            }
        }
        Vector3 TravelDirection()
        {
            if(!Option("tap") || movement.sqrMagnitude>.01f) walkingTo=false;
            if(!walkingTo) return Heading*new Vector3(movement.x,0,movement.y);
            GuideWalk();
            Vector3 d=goal-walker.transform.position;
            d.y=0;
            while(d.sqrMagnitude<.055f)
            {
                if(steps.Count==0) { walkingTo=false; return Vector3.zero; }
                goal=steps.Pop();
                d=goal-walker.transform.position;
                d.y=0;
            }
            return d.normalized;
        }
    }
}
