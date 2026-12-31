using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool flagRun,postal;
        int lastFlag=-1;
        float lastLane;

        void DesertTrack()
        {
            if(!Driving || !flagRun)
            {
                Readout(Say("تین جھنڈے • کسی بھی سمت چلیں","Pass three flags in either direction."));
                if(ActionButton("↻   1 → 2 → 3")) StartCourse(1,false);
                if(ActionButton("↺   3 → 2 → 1")) StartCourse(-1,false);
                if(State.discoveries.Contains("W4.1") &&
                    ActionButton(Say("ڈاک کے تین نشان","Three postal stamps")+
                    (State.receipts.Contains("post")?" ✓":" +100 SC"))) StartCourse(1,true);
                return;
            }
            int n=trackSign>0?stage:2-stage;
            Readout("⚑ "+Number(n+1)+" · "+Number(stage)+"/3");
            if(postal) Readout(n==1?"▶":"◀");
            if(ActionButton(Say("آخری موڑ","Last turn"))) RetryTurn();
            if(ActionButton(Say("اتر جائیں","Leave track")))
            {
                flagRun=false;
                Mount("");
                ResetActivities();
            }
        }

        void StartCourse(int sign,bool letters)
        {
            if(Flying || OnWater) return;
            stage=0;
            lastFlag=-1;
            lastLane=0;
            flagRun=true;
            postal=letters;
            BeginDrive(sign);
        }

        void RetryTurn()
        {
            trackAngle=lastFlag<0?0:60+lastFlag*120;
            trackLane=lastLane;
            PlaceSafely(TrackPoint(trackAngle,TrackRadius+trackLane)+Vector3.up*.065f);
            SetDriverHeading();
        }

        void PassFlag()
        {
            if(!flagRun || !showTasks || taskIndex!=1 || !Driving) return;
            int n=trackSign>0?stage:2-stage;
            if(Mathf.Abs(Mathf.DeltaAngle(trackAngle,60+120*n))>2) return;
            if(postal && (n==1?trackLane>-.25f:trackLane<.25f))
            {
                RetryTurn();
                Caption(n==1?"▶":"◀",2);
                return;
            }
            if(stage<2)
            {
                lastFlag=n;
                lastLane=trackLane;
                stage++;
                Caption("✓ "+Number(stage)+"/3",1);
                return;
            }
            flagRun=false;
            if(!postal) Award();
            else
            {
                if(!State.receipts.Contains("post")) PayOnce("post",100);
                else Caption("✓ 3/3",2);
                ResetActivities();
            }
        }

        static readonly Vector2[] Stars={
            new Vector2(-.8f,.65f),new Vector2(-.4f,-.54f),
            new Vector2(.23f,-.19f),new Vector2(.8f,-.79f)
        };
        void Constellation()
        {
            Readout(Say("چار ستاروں کا خاکہ بائیں تصویر سے ملائیں۔","Turn the four stars to match the left chart."));
            var r=GUILayoutUtility.GetRect(120,TouchHeight*2,GUILayout.ExpandWidth(true));
            float scale=Mathf.Min(r.width*.2f,r.height*.4f);
            for(int side=-1;side<=1;side+=2)
            {
                Vector2 middle=r.center+Vector2.right*side*r.width*.25f;
                var rotation=Quaternion.Euler(0,0,side<0?0:90*(stage+1));
                Vector2 last=middle;
                for(int i=0;i<Stars.Length;i++)
                {
                    Vector2 point=middle+(Vector2)(rotation*(Vector3)Stars[i])*scale;
                    if(i>0) MapInk.Line(last,point,2,side<0?Paint.Sky:Paint.Gold);
                    HudLabel(new Rect(point.x-14,point.y-14,28,28),"★");
                    last=point;
                }
            }
            GUILayout.BeginHorizontal();
            if(ActionButton("↻ 90°")) stage=(stage+1)%4;
            if(ActionButton("✓"))
            {
                if(stage==3) Award();
                else Caption(Say("سب سے لمبی لکیر دیکھیں۔","Compare the longest segment."),3);
            }
            GUILayout.EndHorizontal();
        }
    }
}
