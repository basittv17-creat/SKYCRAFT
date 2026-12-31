using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        void District1()
        {
            Peak(0,24,13);
            Peak(-16,24,10);
            Peak(17,25,15);
            for(int i=0;i<4;i++) House(-14+i*5,-13,Paint.Cream,Paint.Copper);
            House(11,13,Paint.Sand,Paint.Ink);
            Box("Workshop shutters",11,1.15f,10.94f,3,2.3f,.1f,Paint.Sea);
            Bridge();
            for(int i=-3;i<=3;i++) Tree(i*5,18);
            PhotoTargets("Bridge", "Workshop shutters", "Peak");
        }
    }
}
