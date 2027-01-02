using UnityEngine;
using System.Text;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool Rtl => RightToLeft(State.locale);

        // Keep Latin callsigns, directions, scores and mixed arithmetic in their
        // own run. Android shapes the surrounding words in logical order.
        static string IsolateRuns(string value)
        {
            bool Ltr(char c) => char.IsDigit(c) || (c>='A' && c<='Z') ||
                (c>='a' && c<='z') || "→←↑↓↶↷◀▶▲▼◆◇△□○●■▣★☾☀≈▱✓|?".IndexOf(c)>=0;
            bool Join(char c) => " /+−×=.,:-٫٬–%≠".IndexOf(c)>=0;
            var b=new StringBuilder(value.Length+8);
            for(int i=0;i<value.Length;)
            {
                if(!Ltr(value[i])) { b.Append(value[i++]); continue; }
                int first=i++, last=i;
                while(i<value.Length && (Ltr(value[i]) || Join(value[i])))
                {
                    if(Ltr(value[i])) last=i+1;
                    i++;
                }
                b.Append('\u2066').Append(value,first,last-first).Append('\u2069');
                i=last;
            }
            return b.ToString();
        }

        float TextWidth
        {
            get
            {
                float w=Screen.safeArea.width;
                if(paused) return Mathf.Min(w*.88f,Screen.safeArea.height*1.1f)-72;
                if(View==Page.Home || View==Page.DifficultyChoice) return Mathf.Min(w*.49f,Screen.safeArea.height*1.1f)-64;
                if(localMap) return w-Mathf.Min(Screen.safeArea.height-24,w*.61f)-96;
                if(journal) return w*.86f-72;
                if(showTasks && InWorld) return Mathf.Min(w*.42f,Screen.safeArea.height*.575f)-36;
                return Mathf.Min(w*.88f,Screen.safeArea.height*1.1f)-72;
            }
        }

        GUIContent Lettering(string text,GUIStyle style,float width,string language=null)
        {
            if(string.IsNullOrEmpty(text)) return GUIContent.none;
            string code=language ?? State.locale ?? "en";
            int size=style.fontSize>0?style.fontSize:Mathf.RoundToInt(Mathf.Clamp(Screen.height*.037f,16,40)*TextScale);
            var ink=Glyphs(RightToLeft(code)?IsolateRuns(text):text,code,size,Mathf.FloorToInt(width));
            return ink ? new GUIContent(ink) : new GUIContent(text);
        }

        float TouchHeight => Mathf.Clamp(Screen.safeArea.height*.095f,44,116);
        GUIStyle BodyStyle(GUIStyle basis,bool button)
        {
            var copy=new GUIStyle(basis) { wordWrap=true, richText=false, fixedHeight=0,
                stretchWidth=true, clipping=TextClipping.Clip };
            if(copy.fontSize<=0)
                copy.fontSize=Mathf.RoundToInt(Mathf.Clamp(Screen.safeArea.height*.038f,16,42)*TextScale);
            if(button) copy.alignment=TextAnchor.MiddleCenter;
            else copy.alignment=Rtl?TextAnchor.MiddleRight:TextAnchor.MiddleLeft;
            AccessibleStyle(copy,button);
            return copy;
        }

        bool ActionButton(string text,params GUILayoutOption[] options) =>
            ActionButton(text,GUI.skin.button,options);
        bool ActionButton(string text,GUIStyle style,params GUILayoutOption[] options)
        {
            var copy=BodyStyle(style,true);
            var content=Lettering(text,copy,TextWidth);
            var sizing=new GUILayoutOption[options.Length+1];
            options.CopyTo(sizing,0);
            float line=content.image?content.image.height:copy.CalcHeight(content,TextWidth);
            sizing[options.Length]=GUILayout.MinHeight(Mathf.Max(TouchHeight,line+12));
            bool hit=GUILayout.Button(content,copy,sizing);
            if(hit) Signal(WorldSynth.Cue.Tap);
            return hit;
        }

        void Readout(string text,params GUILayoutOption[] options) =>
            Readout(text,GUI.skin.label,options);
        void Readout(string text,GUIStyle style,params GUILayoutOption[] options)
        {
            var copy=BodyStyle(style,false);
            GUILayout.Label(Lettering(text,copy,TextWidth),copy,options);
        }

        bool HudButton(Rect box,string text,GUIStyle style=null)
        {
            style=BodyStyle(style??GUI.skin.button,true);
            var content=Lettering(text,style,box.width-12);
            if(!content.image)
                while(style.fontSize>12 && style.CalcHeight(content,box.width)>box.height) style.fontSize--;
            bool hit=GUI.Button(box,content.image?GUIContent.none:content,style);
            if(hit) Signal(WorldSynth.Cue.Tap);
            if(content.image) DrawInk(box,content.image);
            return hit;
        }

        void HudLabel(Rect box,string text,GUIStyle style=null)
        {
            style=BodyStyle(style??GUI.skin.label,false);
            var content=Lettering(text,style,box.width-12);
            if(content.image)
            {
                if(Art.MapInk.Contrast && Event.current.type==EventType.Repaint) Fill(box,Art.Paint.Ink);
                DrawInk(box,content.image);
            }
            else
            {
                while(style.fontSize>12 && style.CalcHeight(content,box.width)>box.height) style.fontSize--;
                GUI.Label(box,content,style);
            }
        }

        static void DrawInk(Rect box,Texture text)
        {
            if(Event.current.type!=EventType.Repaint) return;
            float scale=Mathf.Min(1,Mathf.Min((box.width-6)/text.width,(box.height-6)/text.height));
            var size=new Vector2(text.width,text.height)*Mathf.Max(0,scale);
            GUI.DrawTexture(new Rect(box.center-.5f*size,size),text);
        }
    }
}
