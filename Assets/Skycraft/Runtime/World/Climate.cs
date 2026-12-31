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
        GameObject landmark;
        void Climate()
        {
            if(!walker || !follow || localMap) return;
            int t=Mathf.Clamp(DayPeriod,0,3);
            bool rain=PlayerPrefs.GetInt(WeatherKey)==1;
            follow.backgroundColor=Color.Lerp(skyTones[t],Color.gray,rain?.55f:0);
            if(landmark) landmark.SetActive(State.discoveries.Contains(currentPlace+".1") &&
                State.discoveries.Contains(currentPlace+".2"));
            if(!rain || Event.current.type!=EventType.Repaint) return;
            float clock=Option("reduce")?0:Time.time;
            for(int i=0;i<32;i++)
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
            if(GUI.Button(r,ur?hoursUr[t]:hours[t],style))
                PlayerPrefs.SetInt("sky.clock."+Slot,(t+1)%4);
            r.y+=r.height+4;
            if(GUI.Button(r,wet?(ur?"بارش":"Rain"):(ur?"صاف":"Clear"),style))
                PlayerPrefs.SetInt(WeatherKey,wet?0:1);
        }
    }
}