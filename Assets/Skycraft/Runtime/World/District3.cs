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
            PathStrip(-8,1,0,0);
            PathStrip(0,0,10,5);
            PathStrip(10,5,7,-10);
            Box("Platform",5,.12f,-10,11,.24f,2.2f,Paint.Sand);
            for(int i=-1;i<=1;i+=2)
            {
                Box("Canopy column",5+i*4,1.6f,-9.25f,.16f,3.2f,.16f,Paint.Slate);
                Box("Station bench",5+i*3,.47f,-9.56f,2,.46f,.6f,Paint.Copper);
            }
            Box("Station roof",5,3.29f,-10,11.3f,.2f,2.7f,Paint.Pine);
            for(int row=0;row<6;row++)
            {
                for(int side=-1;side<=1;side+=2)
                    Piece(yard.transform,"Tea shrub",new Vector3(-12+side*1.4f,.37f,row*2-5),
                        new Vector3(1.27f,.42f,.66f),Paint.Pine,true);
            }
            BuildTrain();
            Beacon(0,-8,1,Paint.Gold); Beacon(1,10,5,Paint.Pine);
        }

        GameObject valleyTrain;
        float railTime;
        bool ByRail => riding=="train";

        void BuildTrain()
        {
            valleyTrain=new GameObject("Green valley railway");
            var t=valleyTrain.transform;
            t.SetParent(yard.transform,false);
            t.localPosition=new Vector3(3,0,-13);
            for(int i=-1;i<=1;i++)
            {
                float x=i*5;
                Piece(t,"Carriage",new Vector3(x,.8f,0),new Vector3(4.86f,1.02f,2.5f),Paint.Sea);
                Piece(t,"Coach roof",new Vector3(x,2.72f,0),new Vector3(4.9f,.21f,2.62f),Paint.Cream);
                for(int j=-1;j<=1;j++)
                    Piece(t,"Window post",new Vector3(x+j*2.26f,1.95f,-1.2f),
                        new Vector3(.16f,1.4f,.14f),Paint.Copper);
                for(int j=-1;j<=1;j+=2)
                {
                    Piece(t,"Bench",new Vector3(x+j*1.5f,1.44f,0),new Vector3(1,.32f,1.9f),Paint.Gold);
                    Piece(t,"Running wheel",new Vector3(x+j*1.6f,.37f,0),new Vector3(.37f,.37f,1.29f),Paint.Ink,true);
                }
            }
            var driver=Actors.ActorRig.Spawn("rahim",t);
            driver.transform.localPosition=new Vector3(6.52f,1.24f,0);
            driver.transform.localRotation=Quaternion.Euler(0,90,0);
            driver.transform.localScale=Vector3.one*.86f;
        }

        void BoardTrain()
        {
            railTime=0;
            riding="train";
            ride=valleyTrain;
            walkingTo=false;
            bearing=0;
            orbitPitch=10;
            walker.enabled=false;
            walker.transform.rotation=Heading;
            walker.transform.position=valleyTrain.transform.position+Vector3.up*1.28f;
        }

        void RailwayStep(float dt)
        {
            railTime+=dt;
            float x=3+Mathf.Sin(railTime*.32f)*8;
            valleyTrain.transform.localPosition=new Vector3(x,0,-13);
            walker.transform.position=valleyTrain.transform.position+Vector3.up*1.28f;
            if(railTime>=Mathf.PI*2/.32f) LeaveTrain();
        }

        void LeaveTrain()
        {
            valleyTrain.transform.localPosition=new Vector3(3,0,-13);
            riding="";
            ride=null;
            PlaceSafely(new Vector3(4,.34f,-10));
            bearing=0;
            orbitPitch=17;
        }
    }
}
