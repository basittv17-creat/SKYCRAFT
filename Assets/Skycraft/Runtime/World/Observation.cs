using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool aligned;
        Quaternion priorView;
        Vector3 priorEye;
        float priorLens;

        void ReleaseFraming()
        {
            if(aligned && follow)
            {
                follow.transform.SetPositionAndRotation(priorEye,priorView);
                follow.fieldOfView=priorLens;
            }
            aligned=false;
        }

        void FrameTargets()
        {
            if(aligned) { ReleaseFraming(); return; }
            aligned=true;
            priorEye=follow.transform.position;
            priorView=follow.transform.rotation;
            priorLens=follow.fieldOfView;
            movement=lookInput=Vector2.zero;
            walkingTo=false;
            // All three overlooks face north. Centre the actual generated
            // landmarks, allowing extra space on the right for the controls.
            var centre=(photoPoints[0]+photoPoints[1]+photoPoints[2])/3;
            Vector3 eye=currentPlace switch
            {
                "W1"=>new Vector3(3,7,-7),
                "W5"=>new Vector3(0,3,-3),
                _=>new Vector3(1,6,-7)
            };
            var heading=Quaternion.LookRotation(centre-eye);
            follow.transform.SetPositionAndRotation(eye,heading*Quaternion.Euler(0,14,0));
            follow.fieldOfView=56;
        }

        void Reticle()
        {
            if(!showTasks || taskIndex!=1 || !follow ||
               (currentPlace!="W1" && currentPlace!="W5" && currentPlace!="W6")) return;
            var safe=Screen.safeArea;
            var guide=new Rect(safe.x+.025f*safe.width, Screen.height-safe.yMax+.09f*safe.height,
                safe.width*.94f,safe.height*.82f);
            MapInk.Frame(guide);
            foreach(var p in photoPoints)
            {
                var screen=follow.WorldToScreenPoint(p);
                var point=new Vector2(screen.x,Screen.height-screen.y);
                if(screen.z>0 && guide.Contains(point))
                    MapInk.Marker(point,Mathf.Clamp(safe.height*.013f,5,18));
            }
        }

        static readonly string[] KiteMarks={"▲","■","●"};
        void KiteTable()
        {
            Readout(Say("ہر پتنگ کو اسی نشان کی ڈور دیں۔","Match each kite to the tag on its string."));
            var frame=GUILayoutUtility.GetRect(120,TouchHeight*1.55f,GUILayout.ExpandWidth(true));
            GUILayout.BeginHorizontal();
            for(int i=0;i<3;i++)
            {
                var centre=new Vector2(frame.x+(i+.5f)*frame.width/3,frame.y+frame.height*.42f);
                var tint=i==0?Paint.Gold:i==1?Paint.Sea:Paint.Copper;
                float r=frame.height*.35f;
                var dx=Vector2.right*r*.78f;
                var dy=Vector2.up*r;
                MapInk.Line(centre-dy,centre+dx,3,tint);
                MapInk.Line(centre+dx,centre+dy,3,tint);
                MapInk.Line(centre+dy,centre-dx,3,tint);
                MapInk.Line(centre-dx,centre-dy,3,tint);
                MapInk.Line(centre+dy,centre+dy*1.55f,2,tint);
                HudLabel(new Rect(centre.x-r,centre.y-r,2*r,2*r),i<stage?"✓":KiteMarks[i]);
                if(stage==i) MapInk.Frame(new Rect(centre.x-r,centre.y-r,2*r,2*r));
                int tag=(i+stage+1)%3;
                if(ActionButton("∿ "+KiteMarks[tag]))
                {
                    if(tag!=stage) Caption(KiteMarks[stage]+" → ∿ "+KiteMarks[stage],2);
                    else if(stage==2) Award();
                    else stage++;
                    break;
                }
            }
            GUILayout.EndHorizontal();
        }
    }
}
