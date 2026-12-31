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
                House(x,-14,Paint.Cream,i==1?Paint.Sky:Paint.Copper);
                for(int j=-1;j<=1;j++)
                {
                    Piece(yard.transform,"Basket",new Vector3(x+j*.82f,1.28f,-9.8f),
                        new Vector3(.4f,.17f,.37f),Paint.Copper,true);
                    for(int side=-1;side<=1;side+=2)
                        Piece(yard.transform,"Fruit",new Vector3(x+j*.82f+side*.16f,1.51f,-9.8f),
                            Vector3.one*.16f,j==0?Paint.Gold:Paint.Pine,true);
                }
                Box("Market stall",x,.6f,-10,3,1.2f,1,Paint.Sand);
                Box("Awning",x,2.6f,-10,3.6f,.18f,2,i%2==0?Paint.Gold:Paint.Copper);
            }
            House(-12,11,Paint.Slate,Paint.Ink);
            Box("Warehouse door",-12,1.3f,8.94f,3,2.6f,.12f,Paint.Gold);
            Piece(yard.transform,"Harbour inlet",new Vector3(10,.045f,15),
                new Vector3(20,.05f,10),Paint.Sea);
            Box("Pier",10,.12f,15,3,.24f,13,Paint.Sand);
            Box("Gangway",12,.17f,12,2.1f,.24f,2,Paint.Sand);
            for(int i=-1;i<=1;i+=2)
            {
                Box("Pier post",10+i*1.35f,.54f,17,.22f,1.08f,.22f,Paint.Copper);
                Piece(yard.transform,"Berth sign",new Vector3(10+i*1.35f,1.46f,17),
                    new Vector3(1,.88f,.11f),Paint.Slate);
                BerthMark(10+i*1.35f,1.46f,16.9f,i<0);
            }
            PathStrip(0,0,-12,7);
            PathStrip(0,0,10,9);
            PathStrip(-12,-7,12,-7);
            Box("Ferry",15,.42f,13,4,.9f,8,Paint.Ink);
            Box("Ferry deck",15,1.35f,13,3,1,5,Paint.Cream);
            Box("Funnel",15,2.5f,14,.75f,2,.75f,Paint.Copper);
            flags[0]=new Vector3(-10,0,-8);
            flags[1]=new Vector3(5,0,-8);
            flags[2]=new Vector3(12,0,-8);
            Round("Bell",-10,2.26f,-9.2f,.31f,.48f,.31f,Paint.Gold);
            Round("Bell lip",-10,1.99f,-9.2f,.46f,.09f,.46f,Paint.Gold);
            Round("Clapper",-10,1.86f,-9.2f,.12f,.14f,.12f,Paint.Slate);
            Box("Clock post",12,1.6f,-9,.22f,3.2f,.22f,Paint.Copper);
            Round("Clock",12,3.3f,-9,.82f,.82f,.1f,Paint.Cream);
            Piece(yard.transform,"Hour hand",new Vector3(12.16f,3.3f,-8.87f),new Vector3(.32f,.09f,.04f),Paint.Ink);
            Piece(yard.transform,"Minute hand",new Vector3(12,3.58f,-8.87f),new Vector3(.06f,.56f,.04f),Paint.Ink);
            Piece(yard.transform,"Sealed consignment",new Vector3(-13,.62f,7.34f),
                new Vector3(1.3f,1.22f,1.2f),Paint.Sea);
            BerthMark(15,1.36f,11.43f,true);
            BerthMark(15,1.36f,10.93f,false);
        }

        void BerthMark(float x,float y,float z,bool star)
        {
            for(int i=0;i<5;i++)
            {
                float a=i*72*Mathf.Deg2Rad;
                float dx=star?Mathf.Sin(a)*.14f:(i-2)*.134f;
                float dy=star?Mathf.Cos(a)*.14f:Mathf.Sin(i*1.6f)*.09f;
                Piece(yard.transform,star?"Star":"Wave",new Vector3(x+dx,y+dy,z),
                    new Vector3(star?.11f:.18f,star?.43f:.07f,.04f),star?Paint.Gold:Paint.Sky)
                    .localRotation=Quaternion.Euler(0,0,star?-i*72:34*Mathf.Cos(i*1.6f));
            }
        }
    }
}
