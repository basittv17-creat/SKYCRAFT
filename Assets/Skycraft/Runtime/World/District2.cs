using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        void District2()
        {
            Water();
            for(int i=-2;i<=2;i++)
            {
                float x=i*5;
                House(x,-14,Paint.Cream,i%2==0?Paint.Copper:Paint.Sea);
                Box("Market stall",x,.6f,-10,3,1.2f,1,Paint.Sand);
                Box("Awning",x,2.6f,-10,3.6f,.18f,2,i%2==0?Paint.Gold:Paint.Copper);
            }
            House(-12,11,Paint.Slate,Paint.Ink);
            Box("Warehouse door",-12,1.3f,8.94f,3,2.6f,.12f,Paint.Gold);
            Box("Pier",10,.12f,14,3,.24f,11,Paint.Sand);
            Box("Ferry",15,.42f,13,4,.9f,8,Paint.Ink);
            Box("Ferry deck",15,1.35f,13,3,1,5,Paint.Cream);
            Box("Funnel",15,2.5f,14,.75f,2,.75f,Paint.Copper);
            Beacon(0,-10,-8,Paint.Gold);
            Beacon(1,4,-8,Paint.Sea);
            Beacon(2,12,-8,Paint.Cream);
        }
    }
}
