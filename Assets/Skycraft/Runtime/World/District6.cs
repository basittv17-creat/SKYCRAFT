using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        void District6()
        {
            Water();
            Peak(-12,24,14); Peak(14,27,11);
            for(int i=0;i<6;i++) Box("Tower",0,.75f+i*1.5f,14,3-i*.22f,1.5f,3-i*.22f,
                i%2==0?Paint.Cream:Paint.Copper);
            Round("Lamp",0,9.6f,14,1.2f,1,1.2f,Paint.Gold);
            for(int i=-6;i<=6;i++) Box("Aurora",i*3,13+Mathf.Cos(i),27,3.1f,2+Mathf.Sin(i),.2f,
                i%2==0?Paint.Sea:Paint.Sky).localRotation=Quaternion.Euler(0,0,15);
            for(int i=0;i<3;i++) Round("Ice",-10+i*10,.3f,-11,2,.9f,1+i,Paint.Sky);
            PhotoTargets("Lamp","Aurora","Tower");
        }
    }
}
