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
        Transform Trim(string label,Paint tint,float x,float y,float z,float width,float length,float angle=0)
        {
            var detail=Shape(chest,label,tint,new Vector3(x,y,z),new Vector3(width,length,.016f));
            detail.localRotation=Quaternion.Euler(0,0,angle);
            return detail;
        }

        Transform souvenir;
        public void WearClubScarf()
        {
            if(souvenir || !Catalog.Playable(Identity)) return;
            souvenir=Shape(chest,"Club scarf",Paint.Sky,new Vector3(0,.375f,0),
                new Vector3(.204f,.069f,.181f));
            Shape(chest,"Scarf knot",Paint.Gold,new Vector3(-.098f,.342f,.154f),
                new Vector3(.052f,.048f,.045f));
            Trim("Scarf end",Paint.Sky,-.118f,.239f,.17f,.045f,.128f,-12);
            Trim("Scarf stripe",Paint.Gold,-.134f,.16f,.187f,.042f,.012f,-12);
            Trim("Short fold",Paint.Sea,-.054f,.277f,.164f,.033f,.087f,27);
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
                rig.Trim("Pocket flap",Paint.Copper,0,.15f,-.277f,.12f,.062f);
                rig.Trim("Clasp",Paint.Gold,0,.126f,-.295f,.025f,.033f);
                for(int side=-1;side<=1;side+=2)
                {
                    rig.Trim("Shoulder strap",Paint.Slate,.124f*side,.215f,.116f,.029f,.19f,-side*7);
                    rig.Trim("Pack piping",Paint.Sand,.119f*side,.183f,-.249f,.015f,.163f);
                    rig.Trim("Wing patch",Paint.Cream,.096f+.017f*side,.24f,.151f,.019f,.006f,side*24);
                }
                rig.Trim("Badge centre",Paint.Sea,.096f,.236f,.154f,.008f,.012f);
                for(int i=-2;i<=2;i++)
                    rig.Shape(rig.head,"Curl",Paint.Ink,new Vector3(i*.082f,.232f-.014f*i*i,.102f),
                        new Vector3(.088f,.098f,.111f));
            }
            else
            {
                rig.Shape(rig.chest,"Satchel",Paint.Copper,new Vector3(-.185f,.045f,-.092f),new Vector3(.09f,.112f,.084f));
                rig.Shape(rig.chest,"Strap",Paint.Cream,new Vector3(0,.184f,.142f),new Vector3(.016f,.229f,.016f))
                    .localRotation=Quaternion.Euler(0,0,-39);
                rig.Trim("Back strap",Paint.Copper,-.026f,.194f,-.144f,.026f,.255f,-39);
                rig.Trim("Strap seam",Paint.Cream,-.026f,.194f,-.153f,.009f,.255f,-39);
                rig.Trim("Bag flap",Paint.Sand,-.191f,.081f,-.162f,.082f,.046f);
                rig.Trim("Satchel stud",Paint.Gold,-.191f,.053f,-.179f,.013f,.013f);
                rig.Shape(rig.head,"Hair tie",Paint.Gold,new Vector3(.012f,-.233f,-.23f),new Vector3(.069f,.025f,.068f));
                for(int j=0;j<5;j++)
                    rig.Shape(rig.head,"Braid",Paint.Ink,new Vector3(.019f*(j%2),.065f-j*.086f,-.23f),
                        Vector3.one*(.097f-j*.009f));
            }
            return rig;
        }
    }
}
