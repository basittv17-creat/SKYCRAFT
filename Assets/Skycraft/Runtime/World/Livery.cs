using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        [System.Serializable]
        public sealed class Finish
        {
            public int pattern,colour,stripe,mark,camera;
        }

        Finish design;
        GameObject salon;
        static readonly Paint[] Trims={Paint.Sea,Paint.Copper,Paint.Gold,Paint.Sky};
        Finish Livery => State.finish ?? new Finish{colour=Mathf.Clamp(PlayerPrefs.GetInt(FinishKey),0,2)};
        void OpenSalon()
        {
            design=JsonUtility.FromJson<Finish>(JsonUtility.ToJson(Livery));
            movement=lookInput=Vector2.zero;
            walkingTo=false;
            RepaintPlane();
        }

        void CloseSalon()
        {
            if(salon) { salon.SetActive(false); Destroy(salon); }
            salon=null;
            design=null;
        }
        void RepaintPlane()
        {
            if(salon) { salon.SetActive(false); Destroy(salon); }
            salon=new GameObject("Design studio");
            salon.transform.SetParent(yard.transform,false);
            salon.transform.localPosition=Vector3.up*46;
            Airframe(salon.transform,false,design);
        }
        void StudioEye()
        {
            if(!salon) return;
            Vector3 centre=salon.transform.position;
            Vector3 offset=design.camera switch
            {
                1=>new Vector3(7,1,0),2=>new Vector3(0,8,-.1f),_=>
                    new Vector3(5,3,6)
            };
            if(!Option("reduce"))
            {
                offset=Quaternion.Euler(0,Mathf.Sin(Time.time*.35f)*12,0)*offset;
                propeller.Rotate(0,0,Time.deltaTime*100);
            }
            follow.transform.SetPositionAndRotation(centre+offset,Quaternion.LookRotation(-offset));
        }

        void StudioPanel(Rect safe,float unit,GUIStyle style)
        {
            float y=Screen.height-safe.yMax;
            float w=safe.width/5;
            bool Key(int slot,string text,int value) => HudButton(new Rect(safe.x+slot*w,y+safe.height-unit,w,unit),
                text+" "+Number(value+1),style);
            if(HudButton(new Rect(safe.x,y,unit,unit),"←",style)) { CloseSalon(); return; }
            if(HudButton(new Rect(safe.center.x-unit*1.5f,y,unit*3,unit),Say("محفوظ","Save"),style))
            {
                if(RecordChange(()=>State.finish=design)) CloseSalon();
                return;
            }
            if(Key(0,Say("نمونہ","Shape"),design.pattern)) design.pattern=(design.pattern+1)%3;
            else if(Key(1,design.colour==3?Say("نیلا","Blue"):Say("رنگ","Paint"),design.colour)) design.colour=(design.colour+1)%(TrustedRegions()>=3?4:3);
            else if(Key(2,Say("پٹی","Stripe"),design.stripe)) design.stripe=(design.stripe+1)%3;
            else if(Key(3,Say("نشان","Emblem"),design.mark)) design.mark=(design.mark+1)%3;
            else if(Key(4,Say("کیمرہ","Camera"),design.camera)) design.camera=(design.camera+1)%3;
            else return;
            RepaintPlane();
        }

        int TrustedRegions()
        {
            int stars=0;
            foreach(var region in RegionOrder)
                if(State.discoveries.Contains(region+".1") || State.discoveries.Contains(region+".2")) stars++;
            return stars;
        }

        void Markings(Transform root,Finish finish,int sign)
        {
            var accent=finish.colour==2?Paint.Sea:Paint.Gold;
            for(int j=0;j<=finish.stripe;j++)
                Piece(root,"Wing band",new Vector3(sign*(2.39f+j*.24f),WingHeight+.07f,.24f),
                    new Vector3(.14f,.047f,.66f),j%2==0?Paint.Snow:accent);
            var pos=new Vector3(.1f*sign,.72f,-2.06f);
            if(finish.mark==0) Piece(root,"Sun",pos,new Vector3(.022f,.15f,.15f),accent,true);
            else if(finish.mark==1)
                Piece(root,"Kite",pos,new Vector3(.024f,.22f,.22f),Paint.Snow).localRotation=Quaternion.Euler(45,0,0);
            else
                for(int side=-1;side<=1;side+=2)
                    Piece(root,"Arrow",pos+Vector3.up*(side*.084f),new Vector3(.026f,.08f,.32f),accent)
                        .localRotation=Quaternion.Euler(32*side,0,0);
            if(finish.pattern==1)
                Piece(root,"Tip fin",new Vector3(3.72f*sign,WingHeight+.16f,.19f),new Vector3(.09f,.42f,.48f),Paint.Cream,true);
            if(finish.pattern==2)
                Piece(root,"Twin tail",new Vector3(.91f*sign,.37f,-2.06f),new Vector3(.07f,.48f,.27f),accent,true);
        }
    }
}
