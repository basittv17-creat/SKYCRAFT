using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        void District4()
        {
            for(int i=-2;i<=2;i++) Peak(i*10,25,7+Mathf.Abs(i)*2,Paint.Copper);
            House(-12,12,Paint.Cream,Paint.Sand);
            Round("Observatory",-12,3.2f,12,2.4f,2.2f,2.4f,Paint.Sky);
            Box("Telescope",-12,5,10,1,1,5,Paint.Ink).localRotation=Quaternion.Euler(24,0,0);
            for(int i=0;i<18;i++)
            {
                float a=i*Mathf.PI/9;
                Box("Track barrier",16*Mathf.Sin(a),.38f,16*Mathf.Cos(a),2,.76f,.5f,
                    i%2==0?Paint.Cream:Paint.Copper).localRotation=Quaternion.Euler(0,i*20,0);
            }
            Beacon(0,-10,-6,Paint.Gold); Beacon(1,0,-12,Paint.Sea); Beacon(2,11,4,Paint.Copper);
        }
    }
}
