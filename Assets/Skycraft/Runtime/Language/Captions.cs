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
            float width = safe.width * .88f;
            float content = style.CalcHeight(new GUIContent(caption),Mathf.Max(1,width-52))+18;
            float height = Mathf.Min(content,safe.height*.42f);
            if (content > height) expires = float.PositiveInfinity;
            var area = new Rect(safe.center.x-width/2,Screen.height-safe.yMin-height-12,width,height);
            GUILayout.BeginArea(area,GUI.skin.box);
            captionScroll = GUILayout.BeginScrollView(captionScroll,false,false);
            GUILayout.Label(caption,style,GUILayout.ExpandWidth(true));
            GUILayout.EndScrollView();
            if (GUI.Button(new Rect(width-34,0,34,34),"×")) caption = null;
            GUILayout.EndArea();
        }
    }
}
