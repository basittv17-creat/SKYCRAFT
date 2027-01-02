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
            "Holds the body together and carries loads",
            "Divides the body into sections and supports its shape",
            "Stiffens the body along its length",
            "Form the outside surface of the body",
            "Spreads the weight of people and seats across the cabin floor",
            "Supports the edges of door and window openings",
            "Supports the aircraft's left wing",
            "Supports the aircraft's right wing",
            "Carry loads along the span of the wing",
            "Shape the wing from its leading edge to its trailing edge",
            "Cover the wing structure with a smooth surface",
            "Brace the wings against the body on this model",
            "Helps steady the aircraft when its nose tips up or down",
            "Helps control pitch",
            "Helps the aircraft keep a steady heading",
            "Helps control yaw",
            "Help control roll",
            "Change lift and drag by changing the shape of the wing",
            "Support the aircraft's weight on the ground",
            "Supports the nose on this three-wheel model",
            "Let the aircraft roll on the ground",
            "Lets the front wheel roll with the aircraft",
            "Uses friction to slow a turning wheel",
            "Provide grip where the wheels meet the ground",
            "Produces mechanical power to turn the propeller",
            "Provides thrust by pushing air backward",
            "Holds the engine in place",
            "Covers the engine",
            "Moves heat away from the engine",
            "Shows incoming air and outgoing gases",
            "Holds fuel for later use",
            "Supplies fuel to the engine",
            "Starts combustion in the sealed model",
            "Stores energy to supply electrical power",
            "Transfers energy to recharge the battery",
            "Routes electrical power to different devices",
            "Lets the pilot request pitch and roll changes",
            "Let the pilot request a change in yaw",
            "Carry the pilot's inputs to moving control surfaces",
            "Lets the pilot request a change in engine power",
            "Shows speed, altitude and how the aircraft is tilted",
            "Carries messages and helps the pilot find the way",
            "Let occupants see outside",
            "Support the people on board",
            "Help keep people in their seats",
            "Help others see and identify the aircraft",
            "Shows how fresh air enters the cabin",
            "Contains approved small fasteners and protective finishing supplies",
        };
        void Exhibit(string part,GUIStyle s)
        {
            if(Cards.TryGetValue(part,out var card) && SampleStage(part,s)) PartLesson(part,card,s);
        }
    }
}
