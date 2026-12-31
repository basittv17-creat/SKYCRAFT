using UnityEngine;
using Skycraft.Art;
using Skycraft.Actors;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        GameObject porch;
        Camera menuEye;
        ActorRig inventor, friendAtDoor;
        Transform glider;
        Mesh porchCube, porchBall;
        Paints porchColors;
        float openedAt;
        bool titleShown;
        int preferredHelp=1;
        int Difficulty => Mathf.Clamp(PlayerPrefs.GetInt("sky.difficulty."+Slot,1),0,2);

        void ClosePorch()
        {
            if(!porch) return;
            porch.SetActive(false);
            Destroy(porch);
            porch=null;
            Destroy(porchCube);
            Destroy(porchBall);
            porchColors.Dispose();
        }

        void UpdatePorch()
        {
            if(InWorld || PickingLanguage || View==Page.Destinations || View==Page.Transit || View==Page.Journey)
            {
                ClosePorch();
                return;
            }
            if(!porch) OpenPorch();
            bool still=Option("reduce") || SystemInfo.systemMemorySize<=1536;
            float t=Time.unscaledTime-openedAt;
            float pan=still?0:Mathf.Sin(t*.32f)*.13f;
            menuEye.transform.localPosition=new Vector3(Rtl?1.65f:-1.65f,1.37f+pan,-4.6f);
            menuEye.transform.localRotation=Quaternion.Euler(-6,pan*7,0);
            float x=Rtl?-1:1;
            inventor.ReduceMotion=friendAtDoor.ReduceMotion=still;
            inventor.transform.localPosition=new Vector3(.22f*x,0,still?.3f:.24f+Mathf.PingPong(t*.3f,.98f));
            inventor.transform.localRotation=Quaternion.Euler(0,x*(still?24:Mathf.Cos(t)*24),0);
            friendAtDoor.transform.localPosition=new Vector3(1.54f*x,0,1.83f);
            friendAtDoor.Pose=still || t%6<2?ActorRig.Gesture.Wave:ActorRig.Gesture.Rest;
            glider.localPosition=new Vector3(still?1:Mathf.Repeat(t*1.25f,12)-6,3.05f+pan,1);
        }

        void OpenPorch()
        {
            openedAt=Time.unscaledTime;
            porch=new GameObject("Workshop at dawn");
            porch.transform.SetParent(transform,false);
            porch.transform.localPosition=Vector3.up*350;
            porchCube=Cube();
            porchBall=Surfaces.Oval(Vector3.one,10);
            porchColors=new Paints();
            Shader.SetGlobalVector(LightKey,daylight[0]);
            Transform Prop(string name,Paint paint,Vector3 point,Vector3 scale,bool round=false)
            {
                var part=new GameObject(name).transform;
                part.SetParent(porch.transform,false);
                part.localPosition=point;
                part.localScale=scale;
                part.gameObject.AddComponent<MeshFilter>().sharedMesh=round?porchBall:porchCube;
                part.gameObject.AddComponent<MeshRenderer>().sharedMaterial=porchColors.Shared(paint);
                return part;
            }
            menuEye=new GameObject("Welcome camera").AddComponent<Camera>();
            menuEye.transform.SetParent(porch.transform,false);
            menuEye.clearFlags=CameraClearFlags.SolidColor;
            menuEye.backgroundColor=Paints.Tint(Paint.Sky);
            menuEye.fieldOfView=46;
            menuEye.farClipPlane=65;
            menuEye.depth=22;
            Prop("Meadow",Paint.Pine,Vector3.down*.12f,new Vector3(60,.24f,60));
            Prop("Path",Paint.Sand,new Vector3(0,.013f,2),new Vector3(5,.024f,15));
            Prop("Hangar",Paint.Copper,new Vector3(0,2,8),new Vector3(8,4,5));
            Prop("Bay",Paint.Ink,new Vector3(0,1.7f,5.45f),new Vector3(6,3.4f,.12f));
            for(int i=-1;i<=1;i+=2)
            {
                Prop("Roof",Paint.Slate,new Vector3(i*2.13f,4.58f,8),new Vector3(4.8f,.27f,6))
                    .localRotation=Quaternion.Euler(0,0,-i*17);
                Prop("Lamp",Paint.Gold,new Vector3(i*2.7f,3.1f,5.2f),Vector3.one*.19f,true);
            }
            for(int i=-3;i<=3;i++)
            {
                float h=11+3*Mathf.Sin(i*4);
                Prop("Summit",Paint.Slate,new Vector3(i*8,0,18),new Vector3(h,h,6))
                    .localRotation=Quaternion.Euler(0,0,45);
                Prop("Snow",Paint.Snow,new Vector3(i*8,h*.5f,18),new Vector3(h*.3f,h*.3f,6.2f))
                    .localRotation=Quaternion.Euler(0,0,45);
                Prop("Cedar",Paint.Pine,new Vector3((i<0?-6:6)+i,1.6f,3+i),new Vector3(1.25f,2.4f,1.25f),true);
            }
            glider=Prop("Paper wing",Paint.Cream,Vector3.zero,new Vector3(.62f,.04f,.87f));
            glider.localRotation=Quaternion.Euler(17,30,-10);
            inventor=ActorRig.Child("ayaan",porch.transform);
            friendAtDoor=ActorRig.Child("zara",porch.transform);
            friendAtDoor.transform.localRotation=Quaternion.Euler(0,180,0);
            friendAtDoor.Expression=ActorRig.Mood.Happy;
            friendAtDoor.Focus=inventor.transform;
            inventor.Focus=friendAtDoor.transform;
        }

        bool Title(Rect safe,GUIStyle style)
        {
            if(titleShown || View!=Page.Home || !porch) return false;
            if(Time.unscaledTime-openedAt>1.9f || Option("reduce"))
            { titleShown=true; return false; }
            var logo=new GUIStyle(style){fontSize=Mathf.RoundToInt(safe.height*.1f)};
            HudLabel(new Rect(safe.center.x-safe.width*.35f,Screen.height-safe.center.y-safe.height*.14f,
                safe.width*.7f,safe.height*.28f),"SKYCRAFT",logo);
            if(GUI.Button(new Rect(safe.x,Screen.height-safe.yMax,safe.width,safe.height),GUIContent.none,GUIStyle.none))
                titleShown=true;
            return true;
        }

        void ChooseHelp(GUIStyle style)
        {
            string[] names={Say("کھوجی","Explorer"),Say("انجینئر","Engineer"),Say("ماہر","Expert")};
            string[] details={Say("مثال اور دو انتخاب","Examples and two choices"),
                Say("تین انتخاب اور اشارہ","Three choices with a clue"),
                Say("دو شرطیں اور چار انتخاب","Two conditions and four choices")};
            for(int i=0;i<3;i++)
                if(ActionButton((preferredHelp==i?"✓ ":"")+names[i]+" · "+details[i],style))
                    preferredHelp=i;
            if(ActionButton(State.storyStarted?TextFor("continue"):Say("سفر شروع کریں","Begin journey"),style))
            {
                PlayerPrefs.SetInt("sky.difficulty."+Slot,preferredHelp);
                Enter(State.storyStarted && !OpeningDue?State.region:Catalog.Home,Page.Story);
            }
        }
    }
}
