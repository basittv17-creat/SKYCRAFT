using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly string[] Sites={"Metal Works","Wind gallery","Control lab","Wheel Works","Engine museum","Circuit centre","Avionics gallery"};
        static readonly string[] Samples={"Light metal","Airflow","Moving surface","Rubber","Energy conversion","Energy storage","Instrument signals"};
        static readonly string[] Demonstrations={
            "A folded sheet resists bending better than a flat strip.",
            "Observe the air above and below a wing.",
            "Moving a surface changes how air pushes the model.",
            "A flexible tread changes shape where it touches the ground.",
            "A rotating shaft carries mechanical energy.",
            "Stored energy can supply a lamp until the supply is replenished.",
            "A sensor observes a change and a display presents a reading."
        };
        void Exhibit(string part,GUIStyle s)
        {
            int g=part[0]-'A';
            if(g>=Sites.Length) return;
            GUILayout.Label(Sites[g]+" · "+Samples[g],s);
            GUILayout.Label(Demonstrations[g],s);
        }
    }
}