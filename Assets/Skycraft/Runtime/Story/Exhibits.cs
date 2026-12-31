using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly string[] Sites={"Metal Works","Wind gallery","Control lab","Wheel Works","Engine museum","Circuit centre","Avionics gallery","Cabin and supplies"};
        static readonly string[] Samples={"Light metal","Airflow","Moving surface","Rubber","Energy conversion","Energy storage","Instrument signals","Glazing and fabric"};
        static readonly string[] Demonstrations={
            "A folded sheet resists bending better than a flat strip.",
            "Observe the air above and below a wing.",
            "Moving a surface changes how air pushes the model.",
            "A flexible tread changes shape where it touches the ground.",
            "A rotating shaft carries mechanical energy.",
            "Stored energy can supply a lamp until the supply is replenished.",
            "A sensor observes a change and a display presents a reading.",
            "Clear glazing lets light through. Woven fabric bends around a seat."
        };
        static readonly string[] Notes={
            "Metal Works: identify structural versus cosmetic sample cards",
            "Metal Works: match cross-section silhouettes",
            "Metal Works: pattern completion on a toy structural model",
            "Materials Lab: compare general properties of aluminum, steel and composite sample icons",
            "Workshop supply depot: distribute fictional cargo weights on a training diagram",
            "Metal Works: match a labeled frame to shape silhouettes",
            "Aero Factory: identify left/right model silhouettes",
            "Aero Factory: mirrored pattern logic",
            "Aero Factory: identify the highlighted member by function",
            "Aero Factory: sequence abstract shape cards",
            "Materials Lab: visual surface-quality comparison",
            "Metal Works: match support icons to annotated toy model",
            "Aero Factory: recognize the horizontal tail surface",
            "Learning Lab: associate pitch with a short toy-plane animation",
            "Aero Factory: match vertical-tail silhouette",
            "Learning Lab: arrow-direction matching with a toy plane",
            "Learning Lab: identify roll versus pitch versus yaw",
            "Wind exhibit: compare simplified before/after airflow visualization",
            "Gear Works: identify load-support icon",
            "Gear Works: match front/side silhouette",
            "Wheel Works: shape/symmetry classification",
            "Wheel Works: crate label reasoning",
            "Learning Lab: friction concept matching with toy wheels",
            "Polymer Works: match flexibility and grip sample cards",
            "Powerplant Museum: energy-conversion concept quiz, sealed approved game kit",
            "Wind exhibit: match thrust arrow to a toy propeller animation",
            "Powerplant supplier: recognize mounting function on an abstract 3D model",
            "Powerplant supplier: compare exterior shape cards",
            "Training lab: compare heat-transfer sample animations",
            "Powerplant Museum: arrange labeled input/output concept icons, no real routing or fitting",
            "Systems Lab: label a sealed inert model tank",
            "Systems Lab: general supply-to-consumer concept animation, no actual configuration",
            "Powerplant Museum: identify an energy-conversion concept card",
            "Circuit Center: identify energy storage icon",
            "Circuit Center: compare consumption and replenishment using virtual tokens",
            "Circuit Center: connect abstract matching symbols in a puzzle, no real wiring diagram",
            "Aviation Learning Center: match input to virtual pitch/roll animation",
            "Training exhibit: recognize left/right motion",
            "Learning Center: connect abstract same-color puzzle tiles",
            "Simulator exhibit: distinguish purpose of controls on clearly fictional UI",
            "Avionics Lab: match instrument names to purpose",
            "Avionics Lab: fictional map-direction and message recognition",
            "Glass & Polymer Lab: compare transparency samples",
            "Cabin Works: fit a seat silhouette into the cabin illustration",
            "Cabin Works: identify seat belts and safety labels",
            "Circuit Center: match visual purpose cards rather than real wiring",
            "Cabin Works: general airflow illustration challenge",
            "Supply Depot: sort symbolic labels to their purpose (no actual installation parameters)",
        };
        void Exhibit(string part,GUIStyle s)
        {
            int g=part[0]-'A';
            if(g>=Sites.Length) return;
            GUILayout.Label(Sites[g]+" · "+Samples[g],s);
            GUILayout.Label(Demonstrations[g],s);
            GUILayout.Label(Notes[g*6+part[2]-'1'],s);
        }
    }
}