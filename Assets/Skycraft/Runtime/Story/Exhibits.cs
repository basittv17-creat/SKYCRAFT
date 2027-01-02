using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly string[] EnglishSites={"North Metal Works","Aero Factory","Wind balcony","Gear & Wheel Works","Powerplant Museum","Circuit Center","Avionics Lab","Cabin and supplies"};
        static readonly string[] EnglishDemonstrations={
            "A folded sheet resists bending better than a flat strip.",
            "Observe the air above and below a wing.",
            "Moving a surface changes how air pushes the model.",
            "A flexible tread changes shape where it touches the ground.",
            "The sealed model shows energy becoming motion and heat leaving the case.",
            "Energy tokens power a lamp. A sensor reports the change in light.",
            "A direction message travels from a dial to a display.",
            "Clear glazing lets light through. Woven fabric bends around a seat."
        };
        static readonly string[] EnglishFunctions={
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
            if(Cards.TryGetValue(part,out var card) && SampleStage(part,s)) PartLesson(part,card,s);
        }
    }
}
