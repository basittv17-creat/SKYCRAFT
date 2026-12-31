using UnityEngine;
using Skycraft.Art;

namespace Skycraft.Actors
{
    public sealed partial class ActorRig
    {
        public string Identity { get; private set; }

        void Dress(string id,Paint cloth,Paint trim)
        {
            Identity=id;
            name=Catalog.People[id];
            Shape(chest,"Coat",cloth,new Vector3(0,.164f,0),new Vector3(.223f,.275f,.151f));
            Shape(chest,"Collar",trim,new Vector3(0,.384f,0),new Vector3(.171f,.053f,.155f));
            Shape(chest,"Badge",Paint.Gold,new Vector3(.096f,.235f,.134f),new Vector3(.037f,.037f,.011f));
            Shape(head,"Hair",Paint.Ink,new Vector3(0,.16f,-.032f),new Vector3(.274f,.15f,.251f));
            for(int i=0;i<2;i++)
            {
                Shape(arms[i],"Sleeve",cloth,new Vector3(0,-.118f,0),new Vector3(.082f,.181f,.09f));
                Shape(arms[i],"Cuff",trim,new Vector3(0,-.24f,0),new Vector3(.075f,.036f,.078f));
            }
        }
        public static ActorRig Child(string id,Transform parent)
        {
            if(!Catalog.Playable(id)) throw new System.ArgumentException(nameof(id));
            var rig=new GameObject(id).AddComponent<ActorRig>();
            rig.transform.SetParent(parent,false);
            bool ayaan=id==Catalog.Pilot;
            rig.Dress(id,ayaan?Paint.Copper:Paint.Sea,ayaan?Paint.Cream:Paint.Copper);
            if(ayaan)
            {
                rig.Shape(rig.chest,"Pack",Paint.Sea,new Vector3(0,.185f,-.183f),new Vector3(.165f,.206f,.097f));
                for(int i=-2;i<=2;i++)
                    rig.Shape(rig.head,"Curl",Paint.Ink,new Vector3(i*.082f,.232f-.014f*i*i,.102f),
                        new Vector3(.088f,.098f,.111f));
            }
            else
            {
                rig.Shape(rig.chest,"Satchel",Paint.Copper,new Vector3(-.185f,.045f,-.092f),new Vector3(.09f,.112f,.084f));
                rig.Shape(rig.chest,"Strap",Paint.Cream,new Vector3(0,.184f,.142f),new Vector3(.016f,.229f,.016f))
                    .localRotation=Quaternion.Euler(0,0,-39);
                for(int j=0;j<5;j++)
                    rig.Shape(rig.head,"Braid",Paint.Ink,new Vector3(.019f*(j%2),.065f-j*.086f,-.23f),
                        Vector3.one*(.097f-j*.009f));
            }
            return rig;
        }
    }
}
