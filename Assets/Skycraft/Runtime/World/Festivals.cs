using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool BothActivities => State.discoveries.Contains(currentPlace+".1") &&
            State.discoveries.Contains(currentPlace+".2");

        void Festival()
        {
            if(!(viewFrame?.celebrating ?? BothActivities)) return;
            if(!landmark) Decorate();
            bool evening=currentPlace=="W2" || currentPlace=="W4";
            landmark.SetActive(!evening || DayPeriod>=2);
            if(currentPlace=="W1") landmark.transform.localRotation=Quaternion.Euler(0,0,
                Option("reduce")?0:Mathf.Sin(Time.time*1.2f)*3);
        }

        void Decorate()
        {
            landmark=new GameObject("District celebration");
            var root=landmark.transform;
            root.SetParent(yard.transform,false);
            Transform Prop(string name,Paint tint,float x,float y,float z,float w,float h,float d,bool round=false) =>
                Piece(root,name,new Vector3(x,y,z),new Vector3(w,h,d),tint,round);

            switch(currentPlace)
            {
                case "W1":
                    root.localPosition=new Vector3(0,4,6);
                    Prop("Cord",Paint.Cream,0,0,0,9,.035f,.035f);
                    for(int j=-2;j<=2;j++)
                    {
                        float x=j*1.8f;
                        Prop("Kite",j==0?Paint.Gold:j%2==0?Paint.Copper:Paint.Sea,
                            x,0,0,.84f,.84f,.08f).localRotation=Quaternion.Euler(0,0,45);
                        Prop("Spine",Paint.Cream,x,0,-.05f,.045f,1.15f,.04f);
                        Prop("Tail",Paint.Gold,x,-.77f,0,.065f,.55f,.04f);
                    }
                    break;
                case "W2":
                    for(int j=-4;j<=4;j++)
                    {
                        float x=2.5f*j,y=3+.06f*j*j;
                        Prop("Festival cord",Paint.Cream,x,y+.46f,-9,2.6f,.04f,.04f)
                            .localRotation=Quaternion.Euler(0,0,j*2.72f);
                        Prop("Lantern",j%2==0?Paint.Gold:Paint.Cream,x,y,-9,.29f,.45f,.28f,true);
                        Prop("Tassel",Paint.Copper,x,y-.51f,-9,.1f,.32f,.1f);
                    }
                    break;
                case "W3":
                    Prop("Flower box",Paint.Copper,10,.4f,6.7f,3,.8f,1);
                    for(int i=-3;i<=3;i++)
                    {
                        float x=10+i*.4f;
                        Prop("Stem",Paint.Pine,x,1,6.7f,.05f,.76f,.04f);
                        Prop("Bloom",i%2==0?Paint.Snow:Paint.Gold,x,1.36f,6.7f,.23f,.23f,.12f,true);
                        Prop("Heart",Paint.Copper,x,1.36f,6.58f,.1f,.1f,.06f,true);
                    }
                    break;
                case "W4":
                    root.localPosition=new Vector3(0,0,-12);
                    for(int i=-1;i<=1;i+=2) Prop("Arch post",Paint.Gold,i*3,1,0,.22f,2,.22f);
                    for(int i=0;i<=16;i++)
                    {
                        float a=Mathf.PI*i/16;
                        Prop("Arch light",i%2==0?Paint.Cream:Paint.Gold,3*Mathf.Cos(a),2+3*Mathf.Sin(a),
                            0,.61f,.24f,.24f).localRotation=Quaternion.Euler(0,0,i*11.25f+90);
                    }
                    break;
                case "W5":
                    root.localPosition=new Vector3(-11,1.4f,-18);
                    Prop("Route card",Paint.Ink,0,0,0,2.6f,1.2f,.14f);
                    for(int i=0;i<3;i++)
                    {
                        int buoy=SavedBuoy(i);
                        float x=(i-1)*.76f;
                        int sides=buoy==0?10:buoy==1?3:4;
                        for(int j=0;j<sides;j++)
                        {
                            var q=Quaternion.Euler(0,0,j*360f/sides+(buoy==1?60:0));
                            Piece(root,"Route stop",new Vector3(x,0,-.14f)+q*Vector3.up*(.31f*Mathf.Cos(Mathf.PI/sides)),
                                new Vector3(.62f*Mathf.Sin(Mathf.PI/sides)+.03f,.055f,.04f),
                                buoy==0?Paint.Gold:buoy==1?Paint.Sky:Paint.Copper).localRotation=q;
                        }
                    }
                    break;
                case "W6":
                    root.localPosition=new Vector3(-2,1.55f,5);
                    for(int j=-1;j<=1;j++)
                    {
                        float x=j*1.68f;
                        Prop("Gallery frame",Paint.Gold,x,0,0,1.56f,1.14f,.12f);
                        Prop("Sky",Paint.Ink,x,0,-.07f,1.4f,1,.04f);
                        Prop("Aurora",Paint.Sea,x,.19f,-.11f,1.32f,.14f,.04f)
                            .localRotation=Quaternion.Euler(0,0,j*14);
                        Prop("Tower",Paint.Snow,x+j*.28f,-.15f,-.14f,.18f,.62f,.05f);
                        Prop("Beacon",Paint.Gold,x+j*.28f,.18f,-.16f,.23f,.14f,.05f);
                    }
                    break;
            }
        }

        int SavedBuoy(int position)
        {
            for(int i=0;i<3;i++)
                if(State.discoveries.Contains("buoy."+position+"."+i)) return i;
            return position;
        }
    }
}
