using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        Transform beaconBeam,aurora;
        readonly Transform[] ribbons=new Transform[19];
        void District6()
        {
            Water();
            Peak(-12,24,14); Peak(14,27,11);
            House(-7,9,Paint.Copper,Paint.Snow);
            Box("Fjord club door",-7,1.15f,6.93f,1.33f,2.3f,.16f,Paint.Sea);
            PathStrip(-7,6,0,0);
            PathStrip(0,0,1,11);
            for(int i=0;i<6;i++)
            {
                Piece(yard.transform,"Tower",new Vector3(0,.75f+i*1.5f,14),
                    new Vector3(2.16f-.19f*i,1.5f,2.16f-.19f*i),
                    i%2==0?Paint.Cream:Paint.Copper);
            }
            Box("Tower base",0,1.25f,14,2.24f,2.5f,2.24f,Paint.Cream);
            Box("Tower door",0,1,12.82f,.92f,2,.14f,Paint.Slate);
            Round("Gallery",0,8.92f,14,1.64f,.17f,1.64f,Paint.Ink);
            Round("Lamp",0,9.6f,14,1,1,1,Paint.Gold);
            Round("Crown",0,10.61f,14,1.39f,.56f,1.39f,Paint.Copper);
            beaconBeam=new GameObject("Beacon").transform;
            beaconBeam.SetParent(yard.transform,false);
            beaconBeam.localPosition=new Vector3(0,9.6f,14);
            for(int j=0;j<4;j++)
            {
                float size=.1f+j*.055f;
                Piece(beaconBeam,"Ray",new Vector3(0,0,1.8f+j*1.67f),
                    new Vector3(size,size,.86f),Paint.Cream,true);
            }
            aurora=new GameObject("Aurora").transform;
            aurora.SetParent(yard.transform,false);
            for(int i=0;i<ribbons.Length;i++)
            {
                float x=(i-9)*2.35f;
                ribbons[i]=Piece(aurora,"Light curtain",new Vector3(x,14,27),
                    new Vector3(2.65f,3,.28f),i%3==0?Paint.Sea:Paint.Sky);
                Piece(ribbons[i],"Lower edge",Vector3.down*.49f,new Vector3(1,.08f,1.1f),Paint.Cream);
            }
            for(int i=0;i<3;i++)
            {
                Round("Ice",-10+i*10,.3f,-11,2,.9f,1+i,Paint.Sky);
                for(int j=0;j<=i;j++)
                    Piece(yard.transform,"Ice spur",new Vector3(-10+i*10+(j-i*.5f)*1.07f,1.19f,-11),
                        new Vector3(.72f,.79f+.21f*j,.75f),Paint.Snow).localRotation=Quaternion.Euler(0,0,18);
            }
            for(int i=0;i<8;i++)
                Piece(yard.transform,"Drift",new Vector3(-17+4.6f*i,.05f,-19),
                    new Vector3(1.9f,.38f,1),Paint.Cream,true);
            photoPoints[0]=beaconBeam.localPosition;
            photoPoints[1]=ribbons[8].localPosition;
            photoPoints[2]=new Vector3(0,4,14);
            NorthernLights(DayPeriod);
        }

        void NorthernLights(int hour)
        {
            if(currentPlace!="W6" || !aurora) return;
            aurora.gameObject.SetActive(hour==3);
            beaconBeam.gameObject.SetActive(hour>=2);
            float phase=Option("reduce")?0:Time.time*.49f;
            beaconBeam.localRotation=Quaternion.Euler(0,160+Mathf.Sin(phase)*65,0);
            if(hour!=3) return;
            for(int i=0;i<ribbons.Length;i++)
            {
                var t=ribbons[i];
                float wave=i*.61f+phase;
                t.localPosition=new Vector3((i-9)*2.35f,14+Mathf.Sin(wave),27+Mathf.Cos(wave));
                t.localScale=new Vector3(2.65f,3+Mathf.Sin(wave*.74f),.28f);
                t.localRotation=Quaternion.Euler(0,0,Mathf.Cos(wave)*13);
            }
            photoPoints[1]=ribbons[8].position;
        }
    }
}
