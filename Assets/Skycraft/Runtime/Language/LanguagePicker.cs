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
            StopVoice(true);
            EndSpeech();
            choosing = true;
            choice = Array.IndexOf(Codes,State.locale);
            if (choice < 0)
            {
                var system = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                choice = Array.FindIndex(Codes,c=>c.Split('-')[0] == system);
                if (choice < 0) choice = 1;
            }
            if(!Readable(choice)) choice=1;
            scroll = Vector2.zero;
            movement=lookInput=Vector2.zero;
        }

        void OnGUI()
        {
            ReadingProfile();
            if(Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape)
            {
                BackPressed();
                Event.current.Use();
                return;
            }
            if (Slot != observing)
            {
                observing = Slot;
                if (!Readable(Array.IndexOf(Codes,State.locale))) ShowLanguages();
                else choosing = false;
            }
            if (Slot >= 0 && !choosing)
            {
                if(paused) { PausePanel(); Globe(); return; }
                Menu();
                if(!cleanView) DrawCaption();
                if(!cleanView && (!InWorld || salon || journal || localMap || showTasks || framing))
                    Globe();
                return;
            }
            var safe = Screen.safeArea;
            float unit = Mathf.Clamp(safe.height / 8f,42f,120f);
            var button = new GUIStyle(GUI.skin.button) {
                fontSize = Mathf.RoundToInt(unit * .39f * TextScale), wordWrap = true };
            AccessibleStyle(button,true);
            Fill(new Rect(0,0,Screen.width,Screen.height),Art.Paint.Ink);
            GUILayout.BeginArea(new Rect(safe.x,Screen.height-safe.yMax,safe.width,safe.height),GUI.skin.box);
            if (Slot < 0)
            {
                Readout(SaveError == null ? "SKYCRAFT" : TextFor(SaveError));
                for (int i=0;i<3;i++)
                    if (GUILayout.Button(TextFor("profile")+" "+Number(i+1),button,GUILayout.Height(unit))) OpenProfile(i);
            }
            else
            {
                Art.MapInk.Plane(new Vector2(unit*.65f,unit*.4f),unit*.31f,Art.Paint.Gold);
                string selected=Codes[choice];
                string heading="SKYCRAFT   /   "+TextFor("language",selected);
                var titleBox=GUILayoutUtility.GetRect(0,unit*.88f,GUILayout.ExpandWidth(true));
                var ink=Glyphs(RightToLeft(selected)?IsolateRuns(heading):heading,selected,
                    button.fontSize,(int)(titleBox.width-2*unit));
                if(ink) DrawInk(titleBox,ink);
                else GUI.Label(titleBox,heading,button);
                float space=safe.width-64;
                scroll = GUILayout.BeginScrollView(scroll);
                int columns = safe.width > unit * 13 ? 3 : 2;
                for (int i=0;i<Codes.Length;i+=columns)
                {
                    GUILayout.BeginHorizontal();
                    for (int j=i;j<Math.Min(i+columns,Codes.Length);j++)
                    {
                        var old = GUI.backgroundColor;
                        GUI.backgroundColor = j == choice ? new Color(1f,.72f,.23f) : new Color(.2f,.55f,.76f);
                        bool supported=Readable(j);
                        string title=supported?Names[j]+"  ·  "+Codes[j]:Codes[j]+"  →  English";
                        if(j==choice) title="✓ "+title;
                        if(LanguageButton(title,supported?Codes[j]:"en",button,space/columns-6,unit))
                            choice=supported?j:1;
                        GUI.backgroundColor = old;
                    }
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndScrollView();
                if (SaveError != null)
                {
                    var error=BodyStyle(GUI.skin.label,false);
                    var message=Lettering(TextFor(SaveError,selected),error,space,selected);
                    GUILayout.Label(message,error);
                }
                if (LanguageButton(TextFor("continue",selected),selected,button,space,unit))
                {
                    string previous = State.locale;
                    State.locale = selected;
                    if (Save()) { ClearText(); choosing = false; Caption(Names[Array.IndexOf(Codes,selected)], 2f); }
                    else State.locale = previous;
                }
            }
            GUILayout.EndArea();
        }

        void Globe()
        {
            Rect safe=Screen.safeArea;
            float u=Mathf.Clamp(safe.height/9,38,100);
            var rect=new Rect(safe.xMax-u,Screen.height-safe.yMin-u,u,u);
            if(!paused && InWorld && !journal) rect.y=Screen.height-safe.yMax+(localMap || framing ? 0 : 4.6f*u);
            if(GUI.Button(rect,GUIContent.none)) ShowLanguages();
            for(int i=0;i<20;i++)
            {
                Vector2 P(int n,float ratio)
                {
                    float a=n*Mathf.PI/10;
                    return rect.center+new Vector2(ratio*Mathf.Cos(a),Mathf.Sin(a))*u*.31f;
                }
                Art.MapInk.Line(P(i,1),P(i+1,1),2,Art.Paint.Gold);
                Art.MapInk.Line(P(i,.42f),P(i+1,.42f),2,Art.Paint.Gold);
            }
            Art.MapInk.Line(rect.center-Vector2.right*u*.31f,rect.center+Vector2.right*u*.31f,2,Art.Paint.Gold);
        }
    }
}
