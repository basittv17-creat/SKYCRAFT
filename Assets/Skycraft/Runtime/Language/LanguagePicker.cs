using UnityEngine;
using System;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly string[] Codes = { "ur-PK","en","ar","hi","bn","zh-Hans","es","pt-BR",
            "fr","de","ru","ja","ko","id","tr","fa" };
        static readonly string[] Names = { "اردو","English","العربية","हिन्दी","বাংলা","简体中文",
            "Español","Português (Brasil)","Français","Deutsch","Русский","日本語","한국어",
            "Bahasa Indonesia","Türkçe","فارسی" };


        int choice = -1, observing = -1;
        bool choosing;
        Vector2 scroll;
        public bool PickingLanguage => choosing || Slot < 0 || observing != Slot;

        public void ShowLanguages()
        {
            choosing = true;
            choice = Array.IndexOf(Codes,State.locale);
            if (choice < 0)
            {
                var system = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                choice = Array.FindIndex(Codes,c=>c.Split('-')[0] == system);
                if (choice < 0) choice = 1;
            }
            scroll = Vector2.zero;
        }

        void OnGUI()
        {
            if (Slot != observing)
            {
                observing = Slot;
                if (Array.IndexOf(Codes,State.locale) < 0) ShowLanguages();
                else choosing = false;
            }
            if (Slot >= 0 && !choosing) { Menu(); DrawCaption(); return; }
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Slot >= 0 && NativePicker()) return;
#endif
            var safe = Screen.safeArea;
            float unit = Mathf.Clamp(safe.height / 8f,42f,120f);
            var button = new GUIStyle(GUI.skin.button) {
                fontSize = Mathf.RoundToInt(unit * .39f * TextScale), wordWrap = true };
            GUILayout.BeginArea(new Rect(safe.x,Screen.height-safe.yMax,safe.width,safe.height),GUI.skin.box);
            if (Slot < 0)
            {
                GUILayout.Label(SaveError == null ? "SKYCRAFT" : TextFor(SaveError));
                for (int i=0;i<3;i++)
                    if (GUILayout.Button(TextFor("profile")+" "+Number(i+1),button,GUILayout.Height(unit))) OpenProfile(i);
            }
            else
            {
                Art.MapInk.Plane(new Vector2(unit*.65f,unit*.4f),unit*.31f,Art.Paint.Gold);
                GUILayout.Label("SKYCRAFT   /   Language",button,GUILayout.Height(unit*.8f));
                scroll = GUILayout.BeginScrollView(scroll);
                int columns = safe.width > unit * 13 ? 3 : 2;
                for (int i=0;i<Codes.Length;i+=columns)
                {
                    GUILayout.BeginHorizontal();
                    for (int j=i;j<Math.Min(i+columns,Codes.Length);j++)
                    {
                        var old = GUI.backgroundColor;
                        GUI.backgroundColor = j == choice ? new Color(1f,.72f,.23f) : new Color(.2f,.55f,.76f);
                        if (GUILayout.Button(Names[j]+"  ·  "+Codes[j],button,
                            GUILayout.Width((safe.width-60)/columns),GUILayout.MinHeight(unit))) choice=j;
                        GUI.backgroundColor = old;
                    }
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndScrollView();
                if (SaveError != null) GUILayout.Label(TextFor(SaveError,Codes[choice]));
                if (GUILayout.Button(TextFor("continue",Codes[choice]),button,GUILayout.MinHeight(unit)))
                {
                    string previous = State.locale;
                    State.locale = Codes[choice];
                    if (Save()) { choosing = false; Caption(Names[choice], 2f); }
                    else State.locale = previous;
                }
            }
            GUILayout.EndArea();
        }
    }
}
