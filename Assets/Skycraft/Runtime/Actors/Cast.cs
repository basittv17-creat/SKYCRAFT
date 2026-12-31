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
            r.Insignia(id);
            return r;
        }
        void Insignia(string id)
        {
            void Thread(Paint tint,float x,float y,float a,float b,float angle=0) =>
                Trim("Embroidery",tint,x,.19f+y,-.15f,a,b,angle);

            switch(id)
            {
                case "rahim":
                    for(int row=-1;row<=1;row++)
                        for(int side=-1;side<=1;side+=2)
                            Thread(Paint.Copper,.034f*side,row*.069f,.012f,.048f,side*45);
                    break;
                case "mehr":
                    Thread(Paint.Cream,0,0,.089f,.089f);
                    Trim("Post stamp",Paint.Copper,0,.19f,-.166f,.072f,.072f);
                    for(int i=-1;i<=1;i++)
                        Trim("Postmark",Paint.Gold,0,.19f+.025f*i,-.178f,.054f,.006f);
                    Trim("Ledger cover",Paint.Copper,.2f,.105f,.071f,.102f,.127f,-14);
                    Trim("Ledger pages",Paint.Cream,.2f,.106f,.082f,.091f,.116f,-14);
                    Trim("Ledger binding",Paint.Ink,.128f,.125f,.088f,.015f,.121f,-14);
                    break;
                case "bilal":
                    Thread(Paint.Sky,0,0,.091f,.091f);
                    Trim("Tyre",Paint.Ink,0,.19f,-.164f,.077f,.077f);
                    for(int j=0;j<3;j++)
                        Trim("Spoke",Paint.Gold,0,.19f,-.177f,.008f,.07f,j*60);
                    break;
                case "hina":
                    for(int side=-1;side<=1;side+=2)
                        for(int j=0;j<3;j++)
                            Thread(Paint.Pine,side*(.046f-.007f*j),.035f-.024f*j,.012f,.054f,side*65);
                    Thread(Paint.Gold,0,0,.02f,.048f);
                    break;
                case "sameer":
                    Thread(Paint.Gold,0,.032f,.064f,.066f,45);
                    Trim("Kite spar",Paint.Copper,0,.22f,-.168f,.008f,.064f);
                    Thread(Paint.Cream,.018f,-.059f,.009f,.049f,28);
                    Trim("Blue notebook",Paint.Sea,-.131f,.101f,.123f,.066f,.097f,10);
                    Trim("Bookmark",Paint.Gold,-.119f,.111f,.142f,.009f,.093f,10);
                    break;
            }
        }
        void Cap(Paint p) => Shape(head,"Cap",p,new Vector3(0,.222f,-.01f),new Vector3(.291f,.11f,.259f));
    }
}
