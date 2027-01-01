using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly string[] Sites={"North Metal Works","Aero Factory","Wind balcony","Gear & Wheel Works","Powerplant Museum","Circuit Center","Avionics Lab","Cabin and supplies"};
        static readonly string[] Samples={"Light metal","Airflow","Moving surface","Rubber","Energy conversion","Energy storage","Instrument signals","Glazing and fabric"};
        static readonly string[] Demonstrations={
            "A folded sheet resists bending better than a flat strip.",
            "Observe the air above and below a wing.",
            "Moving a surface changes how air pushes the model.",
            "A flexible tread changes shape where it touches the ground.",
            "The sealed model shows energy becoming motion and heat leaving the case.",
            "Energy tokens power a lamp. A sensor reports the change in light.",
            "A direction message travels from a dial to a display.",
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
        static readonly string[] Functions={
            "Supports the aircraft's body",
            "Separates/supports structural sections",
            "Supports body structure along its length",
            "Create the outer body surface",
            "Supports the cabin interior",
            "Supports openings in the body",
            "Represents the left wing structure",
            "Represents the right wing structure",
            "Main lengthwise structural members of the wing",
            "Helps give a wing its shape and structure",
            "Represents wing outer surfaces",
            "External support on the selected strut-equipped concept",
            "Helps longitudinal stability",
            "Helps control pitch",
            "Helps directional stability",
            "Helps control yaw",
            "Helps control roll",
            "Changes wing lift and drag characteristics",
            "Supports the airplane on ground",
            "Supports front of selected tricycle concept",
            "Allow ground movement",
            "Supports front ground movement",
            "Helps slow ground movement",
            "Contact between wheel and surface",
            "Produces mechanical power for the propeller",
            "Provides thrust by moving air",
            "Represents support for engine",
            "Covers engine area",
            "Helps manage engine heat",
            "Represents air entry and exhaust flow",
            "Represents fuel storage",
            "Represents fuel supply to powerplant",
            "Represents system that initiates combustion",
            "Stores electrical energy",
            "Helps replenish electrical energy",
            "Represents transfer of electrical power to systems",
            "Pilot input device",
            "Pilot directional-control input",
            "Represents transfer of control input",
            "General power-related user input",
            "Presents speed, altitude, attitude and other information",
            "Supports communications and navigation",
            "Clear viewing surfaces",
            "Supports occupants",
            "Helps secure occupants",
            "Helps visibility and identification",
            "Represents movement of air in cabin",
            "Represents multiple small approved fasteners and protective finishing items",
        };
        void Exhibit(string part,GUIStyle s)
        {
            if(Cards.TryGetValue(part,out var card)) { PartLesson(part,card,s); return; }
            int g=WorkshopSite(part);
            if(g>=Sites.Length) return;
            string overview=g==7?CabinObservation(part):Demonstrations[g];
            Readout((g==7?CabinSite(part):Sites[g])+" · "+Samples[g],s);
            Readout(overview,s);
            int pos=IndexOfPart(part);
            Readout(Notes[pos],s);
            string stamp="sample."+part;
            if(!State.discoveries.Contains(stamp))
            {
                Readout("Which sample belongs to this gallery?",s);
                for(int i=0;i<3;i++)
                {
                    int opt=(g+(i+pos)%3)%8;
                    if(!ActionButton(Samples[opt],s)) continue;
                    if(opt==g) RecordChange(()=>State.discoveries.Add(stamp));
                    else Caption(overview,3);
                    return;
                }
                return;
            }
            Readout("✓ "+Samples[g],s);
            int sample=StoreSample(part);
            Readout(Materials[g,sample]+" · "+Properties[g,sample],s);
            if(State.lessons.Contains(part)) { Readout(Functions[pos],s); return; }
            Readout("What does "+JournalIndex[part]+" do?",s);
            for(int j=0;j<3;j++)
            {
                int answer=(pos+(j+pos)%3*7)%48;
                if(!ActionButton(Functions[answer],s)) continue;
                if(answer==pos) RecordChange(()=>State.lessons.Add(part));
                else Caption(Functions[pos],4);
                return;
            }
        }
    }
}