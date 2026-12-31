using UnityEngine;
using Skycraft.Art;
namespace Skycraft.Actors
{
    public sealed partial class ActorRig : MonoBehaviour
    {
        readonly Paints paints=new Paints();
        Mesh sphere;
        Transform chest,head,mouth;
        readonly Transform[] arms=new Transform[2], legs=new Transform[2], eyes=new Transform[2];
        readonly Transform[] elbows=new Transform[2],hands=new Transform[2],thumbs=new Transform[2];
        readonly Transform[,] fingers=new Transform[2,4],tips=new Transform[2,4];
        readonly Transform[] knees=new Transform[2],feet=new Transform[2];
        public bool Cycling { get; set; }
        public float CrankAngle { get; set; }
        public bool HoldingBar { get; set; }
        float grip;

        void Hold(int side,float amount)
        {
            float sign=side*2-1;
            elbows[side].localRotation=Quaternion.Euler(-43*amount,0,0);
            hands[side].localRotation=Quaternion.Euler(22*amount,-12*sign*amount,0);
            for(int j=0;j<4;j++)
            {
                float bend=(.08f+amount*.92f)*(1-.04f*j);
                fingers[side,j].localRotation=Quaternion.Euler(-66*bend,0,(j-1.5f)*4*(1-amount));
                tips[side,j].localRotation=Quaternion.Euler(-78*bend,0,0);
            }
            thumbs[side].localRotation=Quaternion.Euler(-24*amount,-sign*48*amount,sign*28*amount);
        }

        Transform Joint(Transform parent,string title,float x,float y,float z)
        {
            Transform t=new GameObject(title).transform;
            t.SetParent(parent,false);
            t.localPosition=new Vector3(x,y,z);
            return t;
        }

        Transform Shape(Transform parent,string label,Paint color,Vector3 position,Vector3 radii)
        {
            var t=Joint(parent,label,position.x,position.y,position.z);
            t.localScale=radii;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=sphere;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=paints.Shared(color);
            return t;
        }

        void Awake()
        {
            sphere=Surfaces.Oval(Vector3.one,SystemInfo.systemMemorySize<=2048?8:16);
            chest=Joint(transform,"Spine",0,.62f,0);
            head=Joint(chest,"Head",0,.62f,0);
            Shape(head,"Face",Paint.Sand,Vector3.zero,new Vector3(.255f,.275f,.23f));
            Shape(head,"Nose",Paint.Sand,new Vector3(0,-.035f,.226f),new Vector3(.032f,.036f,.032f));
            mouth=Shape(head,"Smile",Paint.Copper,new Vector3(0,-.105f,.208f),new Vector3(.064f,.012f,.012f));
            for(int i=0;i<2;i++)
            {
                float s=i*2-1;
                Shape(head,"Ear",Paint.Sand,new Vector3(.248f*s,-.01f,0),new Vector3(.04f,.065f,.036f));
                eyes[i]=Joint(head,"Eye",s*.092f,.018f,.21f);
                Shape(eyes[i],"White",Paint.Snow,Vector3.zero,new Vector3(.054f,.065f,.022f));
                Shape(eyes[i],"Iris",Paint.Ink,new Vector3(0,0,.018f),new Vector3(.035f,.048f,.014f));
                Shape(eyes[i],"Glint",Paint.Snow,new Vector3(-.01f,.02f,.032f),Vector3.one*.009f);
                Shape(head,"Brow",Paint.Ink,new Vector3(s*.095f,.11f,.19f),new Vector3(.056f,.012f,.016f));
                arms[i]=Joint(chest,"Shoulder",s*.196f,.31f,0);
                var elbow=elbows[i]=Joint(arms[i],"Elbow",0,-.21f,0);
                Shape(elbow,"Forearm",Paint.Sand,new Vector3(0,-.085f,0),new Vector3(.055f,.13f,.057f));
                var palm=hands[i]=Joint(elbow,"Hand",0,-.225f,0);
                Shape(palm,"Palm",Paint.Sand,Vector3.zero,new Vector3(.046f,.059f,.04f));
                for(int j=0;j<4;j++)
                {
                    float length=.036f-.004f*Mathf.Abs(j-1);
                    var digit=fingers[i,j]=Joint(palm,"Knuckle",(j-1.5f)*.021f,-.035f,0);
                    Shape(digit,"Finger",Paint.Sand,Vector3.down*(length*.5f),new Vector3(.011f,length*.64f,.013f));
                    var tip=tips[i,j]=Joint(digit,"Tip",0,-length,0);
                    Shape(tip,"Pad",Paint.Sand,Vector3.down*.012f,new Vector3(.01f,.017f,.011f));
                }
                thumbs[i]=Joint(palm,"Thumb base",-s*.038f,.01f,.02f);
                Shape(thumbs[i],"Thumb",Paint.Sand,new Vector3(0,-.02f,.006f),new Vector3(.018f,.039f,.018f));
                legs[i]=Joint(chest,"Hip",s*.095f,0,0);
                Shape(legs[i],"Thigh",Paint.Slate,new Vector3(0,-.126f,0),new Vector3(.093f,.172f,.102f));
                knees[i]=Joint(legs[i],"Knee",0,-.27f,0);
                Shape(knees[i],"Shin",Paint.Slate,new Vector3(0,-.123f,0),new Vector3(.084f,.162f,.094f));
                feet[i]=Shape(knees[i],"Boot",Paint.Ink,new Vector3(0,-.27f,.036f),new Vector3(.095f,.082f,.148f));
            }
        }
        void OnDestroy() { paints.Dispose(); if(sphere) Destroy(sphere); }
    }
}
