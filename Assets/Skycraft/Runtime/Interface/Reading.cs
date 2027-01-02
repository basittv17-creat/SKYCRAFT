using Skycraft.Art;
using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        Texture2D contrastNormal,contrastDown,contrastPaper;
        static readonly int BrightnessId=Shader.PropertyToID("_SkyBrightness");
        string BrightnessKey=>"sky.brightness."+Slot;
        int readingSlot=-1;
        float brightness;

        static Texture2D Plate(Color32 centre,Color32 rim)
        {
            var pixels=new Color32[64];
            for(int y=0;y<8;y++)
                for(int x=0;x<8;x++)
                    pixels[y*8+x]=x<2 || y<2 || x>5 || y>5?rim:centre;
            var tile=new Texture2D(8,8,TextureFormat.RGBA32,false)
                {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point};
            tile.SetPixels32(pixels);
            tile.Apply(false,true);
            return tile;
        }

        void ReleasePlates()
        {
            if(contrastNormal) Destroy(contrastNormal);
            if(contrastDown) Destroy(contrastDown);
            if(contrastPaper) Destroy(contrastPaper);
        }

        void ReadingProfile()
        {
            if(readingSlot!=Slot)
            {
                readingSlot=Slot;
                brightness=Mathf.Clamp(PlayerPrefs.GetFloat(BrightnessKey,1),.65f,1.4f);
                Shader.SetGlobalFloat(BrightnessId,brightness);
            }
            MapInk.Contrast=Option("contrast");
            if(!MapInk.Contrast || contrastNormal) return;
            contrastNormal=Plate(new Color32(0,15,31,255),new Color32(255,220,51,255));
            contrastDown=Plate(new Color32(0,64,86,255),Color.white);
            contrastPaper=Plate(Color.black,Color.black);
        }

        void AccessibleStyle(GUIStyle style,bool button)
        {
            if(!MapInk.Contrast) return;
            style.border=new RectOffset(2,2,2,2);
            void Set(GUIStyleState state,bool active)
            {
                state.textColor=Color.white;
                state.background=button?(active?contrastDown:contrastNormal):contrastPaper;
            }
            Set(style.normal,false);
            Set(style.hover,false);
            Set(style.active,true);
            Set(style.focused,true);
        }

        void ReadingControls(GUIStyle style,float height)
        {
            bool previous=MapInk.Contrast;
            if(ActionButton((previous?"✓ ":"○ ")+Say("بلند تضاد","High contrast"),style))
                PlayerPrefs.SetInt("sky."+Slot+".contrast",previous?0:1);
            Readout(Say("تحریر کا سائز","Text size")+" · "+Number(Mathf.RoundToInt(TextScale*100))+"%",style);
            float scale=GUILayout.HorizontalSlider(TextScale,.85f,1.6f,GUILayout.Height(height*.55f));
            if(!Mathf.Approximately(scale,TextScale)) TextScale=scale;
            Readout(Say("منظر کی روشنی","Scene brightness")+" · "+Number(Mathf.RoundToInt(brightness*100))+"%",style);
            float value=GUILayout.HorizontalSlider(brightness,.65f,1.4f,GUILayout.Height(height*.55f));
            if(!Mathf.Approximately(value,brightness))
            {
                brightness=value;
                Shader.SetGlobalFloat(BrightnessId,value);
                PlayerPrefs.SetFloat(BrightnessKey,value);
            }
            if(ActionButton(Say("پڑھنے کی اصل ترتیبات","Restore reading defaults"),style))
            {
                TextScale=1;
                PlayerPrefs.DeleteKey(BrightnessKey);
                PlayerPrefs.DeleteKey("sky."+Slot+".contrast");
                readingSlot=-1;
            }
        }

        bool HoldKey(Rect area,string key)
        {
            var style=BodyStyle(GUI.skin.button,true);
            style.fontSize=Mathf.Max(14,Mathf.RoundToInt(area.height*Mathf.Min(.5f,.38f*TextScale)));
            var content=Lettering(key,style,area.width-8);
            bool down=GUI.RepeatButton(area,content.image?GUIContent.none:content,style);
            if(content.image) DrawInk(area,content.image);
            return down;
        }
    }
}
