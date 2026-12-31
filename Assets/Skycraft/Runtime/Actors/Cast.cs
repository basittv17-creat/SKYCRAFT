using UnityEngine;
using Skycraft.Art;
namespace Skycraft.Actors
{
    public sealed partial class ActorRig
    {
        public static ActorRig Spawn(string id,Transform parent)
        {
            if(Catalog.Playable(id)) return Child(id,parent);
            if(id==null || !Catalog.People.ContainsKey(id)) throw new System.ArgumentException(nameof(id));
            var r=new GameObject(id).AddComponent<ActorRig>();
            r.transform.SetParent(parent,false);
            r.transform.localScale=Vector3.one*(id=="sameer"?1.02f:1.19f);
            switch(id)
            {
                case "rahim":
                    r.Dress(id,Paint.Sand,Paint.Cream);
                    r.Cap(Paint.Cream);
                    r.Shape(r.head,"Beard",Paint.Snow,new Vector3(0,-.196f,.104f),new Vector3(.187f,.124f,.117f));
                    break;
                case "mehr":
                    r.Dress(id,Paint.Pine,Paint.Gold);
                    r.Shape(r.head,"Scarf",Paint.Gold,new Vector3(0,.012f,-.104f),new Vector3(.29f,.326f,.216f));
                    r.Shape(r.chest,"Scarf fold",Paint.Gold,new Vector3(-.09f,.266f,.139f),new Vector3(.06f,.172f,.035f));
                    break;
                case "bilal":
                    r.Dress(id,Paint.Slate,Paint.Sky);
                    r.Cap(Paint.Ink);
                    for(int i=0;i<2;i++)
                        for(int j=0;j<18;j++)
                        {
                            float a=j*Mathf.PI/9;
                            r.Shape(r.eyes[i],"Rim",Paint.Ink,new Vector3(.073f*Mathf.Cos(a),.073f*Mathf.Sin(a),.033f),
                                Vector3.one*.013f);
                        }
                    break;
                case "hina":
                    r.Dress(id,Paint.Snow,Paint.Pine);
                    r.Shape(r.head,"Bun",Paint.Ink,new Vector3(0,.139f,-.222f),Vector3.one*.112f);
                    r.Shape(r.chest,"Pen",Paint.Pine,new Vector3(-.084f,.208f,.145f),new Vector3(.012f,.058f,.012f));
                    break;
                case "sameer":
                    r.Dress(id,Paint.Sky,Paint.Ink);
                    r.Cap(Paint.Copper);
                    r.Shape(r.head,"Peak",Paint.Copper,new Vector3(0,.161f,.218f),new Vector3(.212f,.02f,.128f));
                    break;
            }
            return r;
        }
        void Cap(Paint p) => Shape(head,"Cap",p,new Vector3(0,.222f,-.01f),new Vector3(.291f,.11f,.259f));
    }
}
