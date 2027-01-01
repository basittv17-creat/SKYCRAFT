using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        void Sculpt(string id,Transform root)
        {
            switch(id)
            {
                case "D01":
                    movingPart=DisplayNode(root,"Weight on the legs",Vector3.zero);
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var leg=DisplayNode(movingPart,"Main leg",new Vector3(sign*.63f,0,0));
                        leg.localRotation=Quaternion.Euler(0,0,sign*24);
                        Bar(leg,Paint.Snow,0,.22f,0,.23f,1.12f,.26f);
                        Bar(leg,Paint.Sea,0,-.43f,0,.16f,.7f,.19f);
                        Bar(leg,Paint.Gold,0,-.25f,0,.29f,.18f,.31f);
                        Disc(leg,Paint.Slate,0,-.8f,0,.2f,.4f);
                        Disc(leg,Paint.Gold,0,-.8f,-.21f,.09f,.04f);
                        if(!lightCase) Bar(leg,Paint.Sky,0,.58f,0,.26f,.07f,.29f);
                        if(!installedView)
                            Bar(root,Paint.Slate,.93f*sign,-1.08f,0,.68f,.09f,.66f);
                    }
                    break;
                default:
                    WorkshopShape(id,root);
                    break;
            }
        }

        void AnimateSample(string id,float phase)
        {
            switch(id)
            {
                case "D01":
                    float load=.5f-.5f*Mathf.Cos(phase);
                    movingPart.localScale=new Vector3(1,1-.1f*load,1);
                    movingPart.localPosition=Vector3.down*(load*.095f);
                    break;
            }
        }

        void PlacePart(string id)
        {
            switch(id)
            {
                case "D01":
                    exhibit.localPosition=new Vector3(0,-.44f,.04f);
                    exhibit.localScale=Vector3.one*.37f;
                    break;
                default:
                    // Broad teaching zones on the toy trainer, shared by each family.
                    exhibit.localScale=Vector3.one*.29f;
                    exhibit.localPosition=id[0] switch {
                        'A'=>new Vector3(.29f,0,.12f),
                        'B'=>new Vector3(id=="B01"?-.77f:.77f,.45f,-.15f),
                        'C'=>new Vector3(0,.41f,.95f),
                        'D'=>new Vector3(0,-.49f,-.18f),
                        'E'=>new Vector3(0,0,-1.23f),
                        'F'=>new Vector3(-.42f,.12f,-.46f),
                        'G'=>new Vector3(0,.54f,-.39f),
                        _=>new Vector3(.36f,.17f,.27f)
                    };
                    break;
            }
        }
    }
}
