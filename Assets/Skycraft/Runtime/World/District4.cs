using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        const float TrackRadius=12;
        static readonly Vector3 TrackCentre=new Vector3(1,0,-1);
        static Vector3 TrackPoint(float angle,float radius=TrackRadius)
        {
            float a=angle*Mathf.Deg2Rad;
            return TrackCentre+new Vector3(Mathf.Sin(a)*radius,0,Mathf.Cos(a)*radius);
        }
        void District4()
        {
            for(int i=-2;i<=2;i++) Peak(i*10,25,7+Mathf.Abs(i)*2,Paint.Copper);
            House(-14,14,Paint.Cream,Paint.Sand);
            Round("Observatory",-14,3.2f,14,2.4f,2.2f,2.4f,Paint.Sky);
            Box("Telescope",-14,5,12,1,1,5,Paint.Ink).localRotation=Quaternion.Euler(24,0,0);
            PathStrip(-12,8,-12,11);
            for(int i=0;i<36;i++)
            {
                int a=i*10;
                Piece(yard.transform,"Sand circuit",TrackPoint(a)+Vector3.up*.016f,
                    new Vector3(2.54f,.03f,4.68f),Paint.Copper).localRotation=Quaternion.Euler(0,a,0);
                for(int side=-1;side<=1;side+=2)
                {
                    if(i%9==0) continue;
                    Piece(yard.transform,"Kerb",TrackPoint(a,TrackRadius+side*2.2f)+Vector3.up*.115f,
                        new Vector3(side==1?2.52f:1.77f,.22f,.27f),i%2==0?Paint.Cream:Paint.Gold)
                        .localRotation=Quaternion.Euler(0,a,0);
                }
            }
            for(int i=0;i<3;i++)
            {
                float angle=60+i*120;
                Vector3 point=TrackPoint(angle,14.2f);
                Beacon(i,point.x,point.z,i==0?Paint.Gold:i==1?Paint.Sea:Paint.Cream);
                flags[i]=TrackPoint(angle);
            }
            for(int row=0;row<3;row++)
                Box("Grandstand",16+row,.38f+row*.48f,-1,1,.76f+row*.96f,8,Paint.Slate);
            Box("Shade",17,3.6f,-1,3.65f,.22f,9,Paint.Gold);
            for(int sign=-1;sign<=1;sign+=2)
                Box("Awning post",18,1.81f,-1+sign*4,.15f,3.62f,.15f,Paint.Ink);
        }

        float trackAngle,trackLane;
        int trackSign=1;
        bool Driving => riding=="buggy";
        void BeginDrive(int direction)
        {
            Mount("buggy");
            trackSign=direction;
            trackAngle=trackLane=0;
            walkingTo=false;
            PlaceSafely(TrackPoint(0)+Vector3.up*.065f);
            SetDriverHeading();
        }
        void SetDriverHeading()
        {
            bearing=trackAngle+trackSign*90;
            walker.transform.rotation=Heading;
            orbitPitch=18;
        }
        void DriveStep(float dt)
        {
            trackLane=Mathf.Clamp(trackLane-movement.x*trackSign*dt*3,-1.31f,1.31f);
            trackAngle=Mathf.Repeat(trackAngle+trackSign*dt*24,360);
            Vector3 next=TrackPoint(trackAngle,TrackRadius+trackLane);
            next.y=.064f;
            // A bounded arcade rail keeps the vehicle inside the fairground.
            walker.Move(next-walker.transform.position);
            SetDriverHeading();
            AnimateRide(dt);
            PassFlag();
        }
    }
}
