using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        string WeatherKey => "sky.rain."+Slot+"."+currentPlace;
        readonly Color[] skyTones={new Color(.55f,.79f,.94f),new Color(.27f,.68f,.91f),
            new Color(.98f,.52f,.33f),new Color(.055f,.08f,.19f)};
        readonly string[] hours={"Morning","Noon","Sunset","Night"};
        readonly string[] hoursUr={"صبح","دوپہر","شام","رات"};
        static readonly int LightKey=Shader.PropertyToID("_SkyDaylight");
        static readonly Vector4[] daylight={
            new Vector4(1.08f,1,.87f,1),new Vector4(1,1,1,1),
            new Vector4(1.1f,.78f,.61f,1),new Vector4(.49f,.61f,.85f,1)
        };
        GameObject landmark;
        void Climate()
        {
            if(!walker || !follow || localMap) return;
            bool meeting=journal && !contractBoard && string.IsNullOrEmpty(State.activeJob) &&
                currentPlace=="W2" && !State.pageRecovered && State.discoveries.Contains("harbour.meeting");
            int t=Flying && course?0:meeting?3:Mathf.Clamp(DayPeriod,0,3);
            bool rain=!(Flying && course) && (meeting || PlayerPrefs.GetInt(WeatherKey)==1);
            var tint=daylight[t];
            if(rain) tint=Vector4.Lerp(tint,new Vector4(.72f,.79f,.91f,1),.45f);
            Shader.SetGlobalVector(LightKey,tint);
            follow.backgroundColor=Color.Lerp(skyTones[t],Color.gray,rain?.55f:0);
            if(rain) RainStrokes(Option("reduce")?0:Time.time);
        }
        void RainStrokes(float clock)
        {
            if(Event.current.type!=EventType.Repaint) return;
            for(int i=0;i<16+8*DetailTier;i++)
            {
                var p=new Vector2(Mathf.Repeat(i*.618f-clock*.1f,1)*Screen.width,
                    Mathf.Repeat(i*.317f+clock*.81f,1)*Screen.height);
                MapInk.Line(p,p+new Vector2(-3,12),1,Paint.Snow);
            }
        }
        void WeatherPanel(Rect r,GUIStyle style)
        {
            int t=Mathf.Clamp(DayPeriod,0,3);
            bool wet=PlayerPrefs.GetInt(WeatherKey)==1;
            bool ur=State.locale=="ur-PK";
            if(HudButton(r,ur?hoursUr[t]:hours[t],style))
                PlayerPrefs.SetInt("sky.clock."+Slot,(t+1)%4);
            r.y+=r.height+4;
            if(HudButton(r,wet?(ur?"بارش":"Rain"):(ur?"صاف":"Clear"),style))
                PlayerPrefs.SetInt(WeatherKey,wet?0:1);
        }
    }
}