using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        void District3()
        {
            Peak(-19,26,11); Peak(16,25,12);
            Bridge();
            for(int i=0;i<7;i++)
            {
                Box("Terrace",-14,.09f,i*2-5,8,.18f,1.6f,i%2==0?Paint.Gold:Paint.Pine);
                Tree(17,i*3-9);
            }
            House(10,9,Paint.Cream,Paint.Pine);
            for(int i=0;i<2;i++) Box("Rail",0,.05f,-14+i*1.8f,39,.1f,.15f,Paint.Ink);
            for(int i=-2;i<=2;i++)
            {
                Box("Carriage",i*6,1.4f,-13,5.7f,2.7f,2.8f,Paint.Sea);
                Box("Windows",i*6,1.85f,-11.55f,5,.9f,.12f,Paint.Sky);
                Box("Coach roof",i*6,2.9f,-13,6,.3f,3,Paint.Cream);
            }
            Beacon(0,-8,1,Paint.Gold); Beacon(1,10,5,Paint.Pine);
        }
    }
}
