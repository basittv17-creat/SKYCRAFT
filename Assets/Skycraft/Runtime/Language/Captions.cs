using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        string caption;
        float expires;
        Vector2 captionScroll;
        public float TextScale
        {
            get => Mathf.Clamp(PlayerPrefs.GetFloat("sky.text." + Slot,1f),.85f,1.6f);
            set => PlayerPrefs.SetFloat("sky.text." + Slot,Mathf.Clamp(value,.85f,1.6f));
        }

        public void Caption(string text,float seconds = 0)
        {
            caption = text;
            captionScroll = Vector2.zero;
            expires = seconds <= 0 ? float.PositiveInfinity :
                Time.unscaledTime + Mathf.Max(seconds, (text?.Length ?? 0) / 12f);
        }

        void DrawCaption()
        {
            if (string.IsNullOrEmpty(caption) || Time.unscaledTime > expires) return;
            var safe = Screen.safeArea;
            int size = Mathf.RoundToInt(Mathf.Clamp(safe.height / 23f,16,52) * TextScale);
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = size, wordWrap = true, richText = false,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(12,12,8,8)
            };
            AccessibleStyle(style,false);
            float width = safe.width * .88f;
            float close=TouchHeight;
            float available=Mathf.Max(width-close-68,50);
            var line=Lettering(caption,style,available-24);
            float content=(line.image ? line.image.height+20 : style.CalcHeight(line,available))+20;
            float height=Mathf.Clamp(content,close+16,safe.height*.42f);
            if (content > height) expires = float.PositiveInfinity;
            var area = new Rect(safe.center.x-width/2,Screen.height-safe.yMin-height-12,width,height);
            Fill(area,Art.Paint.Ink);
            Art.MapInk.Frame(area);
            GUILayout.BeginArea(area);
            GUILayout.BeginHorizontal();
            void Dismiss()
            {
                if(GUILayout.Button("×",style,GUILayout.Width(close),GUILayout.Height(close)))
                    caption=null;
            }
            if(Rtl) Dismiss();
            captionScroll=GUILayout.BeginScrollView(captionScroll,false,false);
            GUILayout.Label(line,style,GUILayout.ExpandWidth(true));
            GUILayout.EndScrollView();
            if(!Rtl) Dismiss();
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }
    }
}
