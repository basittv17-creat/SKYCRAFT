using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly string[] Zones={"Fuselage","Wing","Tail and surfaces","Landing gear","Powerplant","Energy systems","Cockpit","Cabin"};
        void FitPanel(string part,GUIStyle s)
        {
            if(State.fitted.Contains(part)) { GUILayout.Label("✓ "+Zones[part[0]-'A'],s); return; }
            GUILayout.Label(Say("پرزے کا حصہ منتخب کریں","Select an aircraft zone"),s);
            for(int i=0;i<Zones.Length;i++)
                if(GUILayout.Button(Zones[i],s))
                {
                    if(i!=part[0]-'A') Caption(Zones[i]+" → "+Demonstrations[i],4);
                    else RecordChange(()=>State.fitted.Add(part));
                    return;
                }
        }
    }
}