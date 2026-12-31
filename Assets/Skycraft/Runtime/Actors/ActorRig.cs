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
            sphere=Surfaces.Oval(Vector3.one,16);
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
                var elbow=Joint(arms[i],"Elbow",0,-.21f,0);
                Shape(elbow,"Forearm",Paint.Sand,new Vector3(0,-.085f,0),new Vector3(.055f,.13f,.057f));
                var palm=Joint(elbow,"Hand",0,-.225f,0);
                Shape(palm,"Palm",Paint.Sand,Vector3.zero,new Vector3(.046f,.059f,.04f));
                for(int j=0;j<4;j++)
                    Shape(palm,"Finger",Paint.Sand,new Vector3((j-1.5f)*.021f,-.058f,.01f),
                        new Vector3(.011f,.035f-.004f*Mathf.Abs(j-1),.014f));
                Shape(palm,"Thumb",Paint.Sand,new Vector3(-s*.041f,-.01f,.026f),new Vector3(.018f,.039f,.018f));
                legs[i]=Joint(chest,"Hip",s*.095f,0,0);
                Shape(legs[i],"Trousers",Paint.Slate,new Vector3(0,-.23f,0),new Vector3(.093f,.31f,.102f));
                Shape(legs[i],"Boot",Paint.Ink,new Vector3(0,-.54f,.036f),new Vector3(.095f,.082f,.148f));
            }
        }
        void OnDestroy() { paints.Dispose(); if(sphere) Destroy(sphere); }
    }
}
