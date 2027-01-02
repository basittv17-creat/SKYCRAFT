using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        float musicLevel,effectLevel,speechLevel,quietUntil;
        string voiceLocale,queuedLine;
        int voiceStatus;
        float voicePoll;
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaObject reader;
#endif
        void SetVolumes()
        {
            StopVoice(true);
            soundSlot=Slot;
            float Gain(string key,float initial)=>Mathf.Clamp01(PlayerPrefs.GetFloat("sky."+key+"."+Slot,initial));
            ambience=Gain("ambience",.62f);
            musicLevel=Gain("music",.32f);
            effectLevel=Gain("signals",.68f);
            speechLevel=Gain("speech",0);
        }

        void Signal(WorldSynth.Cue cue)=>synth?.Signal(cue);

        void SoundControls(GUIStyle style,float h)
        {
            void Level(string key,string title,ref float level)
            {
                float old=level;
                if(ActionButton((old>0?"◉ ":"○ ")+title+" · "+Number(Mathf.RoundToInt(100*old))+"%",style))
                    level=old>0?0:.6f;
                level=GUILayout.HorizontalSlider(level,0,1,GUILayout.Height(h*.56f));
                if(Mathf.Approximately(level,old)) return;
                PlayerPrefs.SetFloat("sky."+key+"."+Slot,level);
                if(key=="signals") Signal(WorldSynth.Cue.Stamp);
                if(key=="speech") StopVoice(level<=0);
            }
            Level("music",Say("موسیقی","Music"),ref musicLevel);
            Level("ambience",Say("ماحول اور حرکت","Ambience and movement"),ref ambience);
            Level("signals",Say("اشارے اور بٹن","Cues and buttons"),ref effectLevel);
            Level("speech",Say("آف لائن مکالمہ","Offline speech"),ref speechLevel);
            if(speechLevel>0)
            {
                if(voiceStatus==1) ReadButton(Introduction(0),style);
                else Readout(voiceStatus==0?Say("مقامی آواز کی تلاش","Checking installed voices"):
                    Say("مقامی آواز دستیاب نہیں۔ تمام اشارے لکھے ہوئے ہیں۔",
                        "Offline voice unavailable. All cues are also shown on screen."),style);
            }
        }

        void ReadButton(string message,GUIStyle s)
        {
            if(speechLevel>0 && voiceStatus==1 && ActionButton(Say("سنیں","Read aloud"),s))
                Narrate(message);
        }

        void StopVoice(bool dispose=false)
        {
            queuedLine=null;
            quietUntil=0;
            if(dispose) { voiceLocale=null; voiceStatus=0; }
#if UNITY_ANDROID && !UNITY_EDITOR
            if(reader==null) return;
            try { reader.Call(dispose?"close":"stop"); }
            catch(AndroidJavaException) { voiceStatus=-1; }
            if(dispose) { reader.Dispose(); reader=null; }
#endif
        }

        void VoiceStep()
        {
            if(speechLevel<=0 || PickingLanguage) return;
            if(voiceLocale==State.locale && (voiceStatus!=0 || Time.unscaledTime<voicePoll)) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                if(voiceLocale!=State.locale)
                {
                    StopVoice(true);
                    voiceLocale=State.locale;
                    using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                    using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
                    reader=new AndroidJavaObject("skycraft.com.SkyReader",activity,voiceLocale);
                }
                voicePoll=Time.unscaledTime+.35f;
                voiceStatus=reader.Call<int>("state");
                if(voiceStatus==1 && queuedLine!=null) Narrate(queuedLine);
            }
            catch(AndroidJavaException) { voiceStatus=-1; }
#else
            voiceLocale=State.locale;
            voiceStatus=-1;
#endif
        }

        void Narrate(string message)
        {
            if(speechLevel<=0 || voiceStatus<0 || string.IsNullOrEmpty(message)) return;
            if(voiceStatus==0) { queuedLine=message; return; }
            queuedLine=null;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                reader?.Call("read",message,speechLevel);
                quietUntil=Time.unscaledTime+Mathf.Clamp(message.Length/11f,2,30);
            }
            catch(AndroidJavaException) { voiceStatus=-1; }
#endif
        }
    }
}
