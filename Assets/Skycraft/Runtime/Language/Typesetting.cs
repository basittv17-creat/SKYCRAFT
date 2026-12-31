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
                (c>='a' && c<='z') || "→←↑↓↶↷◀▶".IndexOf(c)>=0;
            bool Join(char c) => " /+−×=.,:-٫٬".IndexOf(c)>=0;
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
                if(journal) return w*.86f-72;
                if(showTasks && InWorld) return Mathf.Min(w*.42f,Screen.safeArea.height*.575f)-36;
                return Mathf.Min(w*.88f,Screen.safeArea.height*1.1f)-72;
            }
        }

        GUIContent Lettering(string text,GUIStyle style,float width)
        {
            if(string.IsNullOrEmpty(text)) return GUIContent.none;
            string code=State.locale ?? "en";
            int size=style.fontSize>0?style.fontSize:Mathf.RoundToInt(Mathf.Clamp(Screen.height*.037f,16,40)*TextScale);
            var ink=Glyphs(Rtl?IsolateRuns(text):text,code,size,Mathf.FloorToInt(width));
            return ink ? new GUIContent(ink) : new GUIContent(text);
        }

        bool ActionButton(string text,params GUILayoutOption[] options) =>
            ActionButton(text,GUI.skin.button,options);
        bool ActionButton(string text,GUIStyle style,params GUILayoutOption[] options)
        {
            var content=Lettering(text,style,TextWidth);
            return GUILayout.Button(content,style,options);
        }

        void Readout(string text,params GUILayoutOption[] options) =>
            Readout(text,GUI.skin.label,options);
        void Readout(string text,GUIStyle style,params GUILayoutOption[] options)
        {
            var copy=new GUIStyle(style) { alignment=Rtl?TextAnchor.MiddleRight:TextAnchor.MiddleLeft,
                wordWrap=true };
            GUILayout.Label(Lettering(text,copy,TextWidth),copy,options);
        }

        bool HudButton(Rect box,string text,GUIStyle style=null)
        {
            style??=GUI.skin.button;
            var content=Lettering(text,style,box.width-12);
            if(!content.image) return GUI.Button(box,content,style);
            bool hit=GUI.Button(box,GUIContent.none,style);
            DrawInk(box,content.image);
            return hit;
        }

        void HudLabel(Rect box,string text,GUIStyle style=null)
        {
            style??=GUI.skin.label;
            var content=Lettering(text,style,box.width-12);
            if(content.image) DrawInk(box,content.image);
            else GUI.Label(box,content,style);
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
