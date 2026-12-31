using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        void District5()
        {
            Water();
            House(-13,10,Paint.Cream,Paint.Sea);
            Box("Jetty",-13,.08f,14,4,.16f,10,Paint.Sand);
            for(int i=-1;i<=1;i+=2)
            {
                Round("Cliff",i*4,2,15,2.4f,5,3,Paint.Slate);
                Round("Island",i*15,0,25,7,2,6,Paint.Pine);
            }
            Round("Arch",0,6,15,5.2f,1.6f,2.5f,Paint.Sand);
            Beacon(0,-10,-9,Paint.Gold); Beacon(1,0,-14,Paint.Sea); Beacon(2,11,-7,Paint.Copper);
            PhotoTargets("Cliff","Cliff","Arch");
        }
    }
}
