using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Skycraft
{
    public static class Catalog
    {
        public const string Home = "W1", Pilot = "ayaan";
        public static readonly IReadOnlyDictionary<string,string> Regions = Freeze(
            new Dictionary<string,string> {
                [Home]="Karakoram", ["W2"]="Harbour", ["W3"]="Green Valley",
                ["W4"]="Sun Dunes", ["W5"]="Coral Lagoon", ["W6"]="Northern Fjord"
            });
        public static readonly IReadOnlyDictionary<string,string> People = Freeze(
            new Dictionary<string,string> {
                [Pilot]="Ayaan", ["zara"]="Zara", ["rahim"]="Ustad Rahim",
                ["mehr"]="Mehr", ["bilal"]="Bilal", ["hina"]="Dr Hina", ["sameer"]="Sameer"
            });
        public static readonly IReadOnlyDictionary<string,string> Vehicles = Freeze(
            new Dictionary<string,string> {
                ["cycle"]="Bicycle", ["buggy"]="Buggy", ["boat"]="Boat", ["ferry"]="Ferry",
                ["van"]="Van", ["train"]="Train", ["bus"]="Bus", ["pickup"]="Pickup",
                ["shuttle"]="Shuttle", ["club"]="Club plane", ["custom"]="Personal plane"
            });
        public static readonly IReadOnlyDictionary<string,string> Parts = Freeze(
            new Dictionary<string,string> {
            ["A01"] = "Body frame",
            ["A02"] = "Bulkhead set",
            ["A03"] = "Stringer/longitudinal member set",
            ["A04"] = "Fuselage exterior panels",
            ["A05"] = "Cabin floor structure",
            ["A06"] = "Door/window frame set",
            ["B01"] = "Left wing structural carrier",
            ["B02"] = "Right wing structural carrier",
            ["B03"] = "Spar set",
            ["B04"] = "Rib set",
            ["B05"] = "Wing exterior panel set",
            ["B06"] = "Wing strut set",
            ["C01"] = "Horizontal stabilizer",
            ["C02"] = "Elevator",
            ["C03"] = "Vertical stabilizer",
            ["C04"] = "Rudder",
            ["C05"] = "Aileron set",
            ["C06"] = "Flap set",
            ["D01"] = "Main landing gear leg set",
            ["D02"] = "Nose gear unit",
            ["D03"] = "Main wheel assemblies",
            ["D04"] = "Nose wheel assembly",
            ["D05"] = "Brake module",
            ["D06"] = "Tire set",
            ["E01"] = "Sealed piston engine unit",
            ["E02"] = "Propeller unit",
            ["E03"] = "Engine mount module",
            ["E04"] = "Cowling module",
            ["E05"] = "Cooling module",
            ["E06"] = "Intake/exhaust educational module",
            ["F01"] = "Fuel tank set",
            ["F02"] = "Fuel delivery module",
            ["F03"] = "Ignition module",
            ["F04"] = "Battery module",
            ["F05"] = "Charging module",
            ["F06"] = "Electrical distribution/wiring module",
            ["G01"] = "Control stick/yoke",
            ["G02"] = "Pedal set",
            ["G03"] = "Flight-control linkage module",
            ["G04"] = "Engine-control console",
            ["G05"] = "Flight instrument panel",
            ["G06"] = "Radio/navigation unit",
            ["H01"] = "Windshield/window set",
            ["H02"] = "Seat set",
            ["H03"] = "Restraint set",
            ["H04"] = "Aircraft light set",
            ["H05"] = "Cabin ventilation module",
            ["H06"] = "Hardware and finishing kit",
            });

        static IReadOnlyDictionary<string,string> Freeze(Dictionary<string,string> entries)
            => new ReadOnlyDictionary<string,string>(entries);

        public static bool Playable(string id) => id == Pilot || id == "zara";
    }
    public sealed partial class SkySession
    {
        public IReadOnlyDictionary<string,string> Destinations => Catalog.Regions;
        public IReadOnlyDictionary<string,string> JournalIndex => UrduPartsSelected ? UrduParts.Names : CurrentText?.Names ?? Catalog.Parts;
    }
}
