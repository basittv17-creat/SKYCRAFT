using System.Collections.Generic;
using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        // The exhibit and journal use the same facts. Positions never identify a part in a save.
        sealed class LessonCard
        {
            public readonly string Site, Prompt, Correct, Contrast, Reason, Example;
            public readonly bool Second, IllustrateAnswers;
            public readonly string Third, Fourth;
            public readonly SortingSet Sorting;
            public readonly System.Action<LessonBoard> Draw;
            public LessonCard(string site,bool second,string prompt,string correct,string contrast,string reason,string example,
                string third=null,string fourth=null,System.Action<LessonBoard> draw=null,bool illustrateAnswers=false,SortingSet sorting=null)
            {
                Site=site;
                Second=second;
                Prompt=prompt;
                Correct=correct;
                Contrast=contrast;
                Reason=reason;
                Example=example;
                Third=third;
                Fourth=fourth;
                Draw=draw;
                IllustrateAnswers=illustrateAnswers;
                Sorting=sorting;
            }
        }

        static readonly Dictionary<string,LessonCard> EnglishCards=new Dictionary<string,LessonCard>
        {
            ["A01"]=new LessonCard("Hina · North Metal Works",false,
                "Hina removes the coloured trim from a toy plane. Which piece still supports the body?",
                "The connected hoops and rails","The decorative stripe",
                "The rails spread the load across the hoops. The coloured stripe only changes the appearance.",
                "Umbrella ribs hold the canopy open even if you remove its decorative edging."),
            ["A02"]=new LessonCard("Hina · North Metal Works",true,
                "Which bulkhead follows the gold outline all the way around?",
                "Round section","Square section",
                "A round edge meets the circular outline everywhere. The partition separates bays and helps the body keep its shape.",
                "A round lid follows the edge of a round tin."),
            ["A03"]=new LessonCard("Hina · North Metal Works",false,
                "Read the toy rack from top to bottom. Long, short, long … which rail comes next?",
                "Short rail","Long rail",
                "The toy repeats a long and a short rail in pairs. Stringers run lengthwise to help the body resist bending.",
                "Follow the two long side rails of a ladder from one end to the other."),
            ["A04"]=new LessonCard("Materials Lab",true,
                "The two metal samples have equal volume. Which has less mass?",
                "Aluminum","Steel",
                "Aluminum is less dense than steel, so an equal volume weighs less. A composite panel can share loads across its layers.",
                "On a balance with equal arms, the lighter sample rises."),
            ["A05"]=new LessonCard("Workshop supply depot",false,
                "Move the three toy crates until both floor bays carry the same number of units.",
                "3 = 2 + 1","3 + 1 ≠ 2",
                "The floor supports the cabin load. Six units split evenly into three per bay.",
                "Put the largest crate on one side and combine the smaller crates on the other."),
            ["A06"]=new LessonCard("North Metal Works",false,
                "Which frame matches the doorway without turning it?",
                "Tall rectangular frame","Wide rectangular frame",
                "The tall frame lines up with the top, bottom and both sides. It supports the edges around the opening.",
                "A picture frame should follow every edge of the picture."),
            ["B01"]=new LessonCard("Zara · Aero Factory",true,
                "The arrow points toward the nose. Which picture marks the left wing carrier?",
                "Wing on the right of the screen","Wing on the left of the screen",
                "The plane faces you, so the pilot’s left appears on your right. The carrier supports that wing.",
                "Face a friend and watch where their left hand appears."),
            ["B02"]=new LessonCard("Zara · Aero Factory",true,
                "Which right wing matches the left when folded across the centre line?",
                "One band near the body and two near the tip","Two near the body and one near the tip",
                "Reflection keeps each band the same distance from the centre. Both carriers have a pair at the outer tip.",
                "Imagine folding a paper plane down the middle so the two tips touch."),
            ["B03"]=new LessonCard("Zara · Aero Factory",true,
                "Which part is the arrow pointing to, and what does it do?",
                "Spar · carries loads along the wing","Rib · shapes the wing from front to back",
                "The spar runs along the span and resists bending. The shorter ribs give the wing its cross-sectional shape.",
                "Think of the long beam supporting a shelf full of books."),
            ["B04"]=new LessonCard("Zara · Aero Factory",false,
                "Choose the three rib cards in order from shortest to longest.",
                "B → C → A","A → C → B",
                "B ends first, then C, then A. Ribs support the wing covering and give it a curved shape.",
                "Compare the right ends of the three outlines, just as you would compare rulers lined up at zero."),
            ["B05"]=new LessonCard("Zara · Aero Factory",false,
                "Which blue wing panel matches the gold sample from edge to edge?",
                "Continuous curve","Raised bump",
                "The skin covers the ribs. Only the uninterrupted curve follows the sample without a bump, dent or gap.",
                "Trace the gold line with your eyes. Look closely at the middle of each blue line."),
            ["B06"]=new LessonCard("North Metal Works",false,
                "Which support symbol joins the same points as the gold struts on the toy aircraft?",
                "Rise outward","Run level",
                "The struts rise from the lower body to the wing on each side. They brace the wing like brackets under a shelf.",
                "Start at the two inner pins. Trace each line toward the outer pin under the blue wing."),
            ["D01"]=new LessonCard("Gear Works",true,
                "Bilal lowers the model onto two pads. Which symbol carries its weight?",
                "↓  ╱ ╲  ━   Ground support","→  ≋   Air thrust",
                "The two legs pass the weight to the wheels on the ground. Thrust pushes forward.",
                "A table stands on legs even when nothing is moving."),
            ["C01"]=new LessonCard("Rahim · Aero Factory",true,
                "Which picture marks the horizontal stabilizer in gold?",
                "Short level pair at the tail","Upright fin",
                "The level pair at the rear helps steady the nose after a pitch disturbance. The upright fin helps steady direction.",
                "Compare the two crossbars on a toy plane. The shorter one sits behind the wing.",
                "Long main wing","Body centre line",board=>board.HorizontalTail(),true),
            ["C02"]=new LessonCard("Learning Lab · Elevator",false,
                "Compare the toy’s nose with the dotted horizon. Which motion does the elevator help control?",
                "Pitch · nose up and down","Yaw · nose left and right",
                "The nose rises as the tail drops, then the nose drops as the tail rises. This rotation viewed from the side is pitch.",
                "Imagine two ends of a seesaw. The white end is the nose and the gold end is the tail.",
                "Roll · one wing rises","Forward travel without turning",board=>board.Pitch()),
            ["C03"]=new LessonCard("Rahim · Aero Factory",true,
                "Match the gold fin above the tail to its outline without rotating or flipping it.",
                "Upright fin with a sloping front","Flat tailplane",
                "The fin stands above the body, with its tall edge at the back. Air flowing past it helps steady the direction of the nose.",
                "Imagine a weather vane seen from the side. Find the edge rising straight above the right end.",
                "Fin below the body","Upright fin with a sloping back",board=>board.Fin(),true),
            ["C04"]=new LessonCard("Learning Lab · Rudder",true,
                "Look down on the toy. Choose the arrow showing where the white nose turns from the centre line.",
                "Right","Left",
                "The nose swings to the right of the dotted line while the tail swings left. This turning motion is yaw, which the rudder helps control.",
                "Follow the white nose from the top of the dotted line. The short gold strip sits at the other end.",
                "Straight ahead","Back toward the tail",board=>board.Yaw(),true),
            ["C05"]=new LessonCard("Learning Lab · Ailerons",false,
                "Look straight at the toy. Which motion do the two gold surfaces help produce?",
                "Roll · the wings bank","Pitch · the nose rises or falls",
                "The wing tips move in opposite directions about the nose-to-tail axis. This is roll. Pitch and yaw change where the nose points up or sideways.",
                "Hold your arms out like wings. Tilt one up and the other down while looking straight ahead.",
                "Yaw · the nose swings sideways","Climb with wings level",board=>board.Roll()),
            ["C06"]=new LessonCard("Wind exhibit · Aero Factory",true,
                "The top wing is the starting shape. Which flow arrow matches the lower wing after the gold flap moves?",
                "Bends down behind the flap","Continues straight",
                "The lowered flap changes the wing’s curve and turns more air downward in this sketch. A flap can increase both lift and drag.",
                "Compare the arrows to the right of the two gold edges. Follow each one from left to right.",
                "Bends up","Reverses toward the nose",board=>board.Flow(),true),
            ["D02"]=new LessonCard("Bilal · Gear Works",true,
                "The gold guide shows the nose gear seen from the front. Which silhouette follows both sides of its fork?",
                "Single narrow wheel between two arms","Round hub seen from the side",
                "The fork surrounds a single wheel. From the front you see a narrow tread. The same wheel looks round from the side.",
                "Look at the front wheel of a toy tricycle. Count the supports alongside it.",
                "Two wheels set far apart","Solid post without a fork",board=>board.Fork(),true),
            ["D03"]=new LessonCard("Bilal · Wheel Works",true,
                "Which pair of main wheels fills both large rings and mirrors across the divider?",
                "Two matching large wheels","One large and one small",
                "Both main wheels must match the large guides and sit equally far from the divider. Their hubs rotate as the toy rolls along the ground.",
                "Fold the picture at the centre. The large rims should meet exactly.",
                "Two matching small wheels","Two large wheels with unequal spacing",board=>board.Pair(),true),
            ["D04"]=new LessonCard("Bilal · Wheel Works",false,
                "A circle stands for one wheel and a square for a crate. Which receipt records just the nose wheel inside the crate?",
                "One circle","Two circles",
                "The nose of this tricycle model has one rolling wheel. Two circles would be the main pair. The square records packaging.",
                "Count only the round object that rolls into the open box.",
                "One square","One circle and one square",board=>board.Receipt(),true),
            ["D05"]=new LessonCard("Learning Lab · Friction",false,
                "The toy wheels start together at the same speed. Which stops sooner in this demonstration?",
                "Lower wheel on the rough mat","Upper wheel on the smooth mat",
                "The rough mat resists rolling more in this example. A brake also uses friction to slow a moving wheel, transferring some of its motion energy into heat.",
                "Use the slider. Find the moment when one gold spoke stops while the other still turns.",
                "They stop together","Both roll forever",board=>board.Resistance()),
            ["D06"]=new LessonCard("Polymer Works",false,
                "The gold sample bends around the bumps and stays in place. Which card matches its flexibility and grip?",
                "Rubber tread · flexible and gripping","Polished metal · stiff and sliding",
                "The rubber sample changes shape to follow the small bumps. That contact helps the tread grip. The metal sample keeps its shape.",
                "Compare a rubber shoe sole pressing on a bumpy floor with a smooth metal plate.",
                "Loose ribbon · flexible and sliding","Rigid toothed block · stiff and gripping",board=>board.Grip(),true),
            ["E01"]=new LessonCard("Rahim · Powerplant Museum",false,
                "A gold energy token enters the sealed museum model. What useful change does the turning marker represent?",
                "Stored energy becomes rotary motion","Rotation becomes a stored message",
                "The engine converts some stored energy to mechanical motion that turns the propeller. Some energy also leaves as heat.",
                "Find the short white mark on the hub. Follow it around the circle like the painted dot on a toy fan.",
                "Heat becomes a direction signal","Stored energy becomes a new fuel supply",board=>board.Motor()),
            ["E02"]=new LessonCard("Wind exhibit · Propeller",false,
                "Match the gold thrust arrow for the toy and the blue arrow for the air. The nose points right.",
                "Toy forward, air backward","Toy backward, air forward",
                "The spinning propeller pushes air backward. The air pushes the toy forward in return. That forward force is thrust.",
                "Look at the gold hub on the nose. Compare its travel with the blue air streaks behind it.",
                "Both forward","Both backward",board=>board.Thrust(),true),
            ["E03"]=new LessonCard("Powerplant supplier · Model gallery",false,
                "The sealed blue model settles into a gold cradle. Which symbol describes what the mount does?",
                "Braced cradle · supports the engine","Spinning disc · makes motion",
                "The frame carries the model’s weight and keeps it supported as the marker turns. Power comes from the engine.",
                "A desk fan has a stand. Watch which part stays still while the blue model rests on it.",
                "Closed shell · covers the outside","Arrows · releases heat",board=>board.Cradle(),true),
            ["E04"]=new LessonCard("Powerplant supplier · Exterior shapes",true,
                "Choose the exterior shape card that wraps around the entire blue model and follows the gold outline.",
                "Rounded outer cover","Small central cap",
                "The cowling forms the curved outside of the engine area. A small cap covers only the centre and the frame supports the model.",
                "Look for the continuous curved edge around the whole model, like the shell of a lunch box.",
                "Square support frame","Flat wing panel",board=>board.Cover(),true),
            ["E05"]=new LessonCard("Training Lab · Cooling",true,
                "Compare the warm samples in both panels. Where do the copper heat arrows point?",
                "Out from both samples","Into both samples",
                "Both warm objects transfer heat to cooler surroundings. The heat leaves the objects at different rates. It does not disappear.",
                "Imagine two warm cups cooling on a table. Start at each copper centre and follow the arrowheads.",
                "Out only on the left","Out only on the right",board=>board.Cooling(),true),
            ["E06"]=new LessonCard("Powerplant Museum · Flow cards",true,
                "Place the two labels beside the matching arrows on the sealed exhibit. The circles are air and the squares are used gases.",
                "Air in, gases out","Gases in, air out",
                "The circles travel toward the exhibit, representing incoming air. The squares travel away, representing outgoing gases. They have separate labels.",
                "Watch whether each symbol gets closer to the closed box or farther from it.",
                "Both move in","Both move out",board=>board.Exchange(),
                sorting:new SortingSet(new[]{"○  →  ▣","▣  →  □"},
                    new[]{"Air enters","Gases leave","Air leaves","Gases enter"})),
            ["F01"]=new LessonCard("Systems Lab · Sealed model",false,
                "Gold counters stay inside the sealed tank while the outside marker moves. Which symbol belongs on the tank?",
                "A stored reserve","A spinning shaft",
                "The tank holds a supply for later use. The moving marker shows how much is inside. It does not create more fuel.",
                "Think of a closed water bottle waiting in a bag. Look for counters held inside a border.",
                "A message arrow","A light sensor",board=>board.Reserve(),true),
            ["F02"]=new LessonCard("Systems Lab · Supply game",false,
                "Watch the gold token. Which direction describes delivery in this museum game?",
                "From the storage box to the consumer","From the consumer back to storage",
                "The box is a reserve. Delivery makes a portion available to the powerplant, represented by the turning wheel.",
                "Follow the single moving token from where it starts until the wheel starts turning.",
                "Around inside storage","From the consumer to a message display",board=>board.Supply()),
            ["F03"]=new LessonCard("Powerplant Museum · Ignition",true,
                "The exhibit sensor marks the first change in the sealed model. Which card represents the event that starts combustion?",
                "Spark symbol","Storage box",
                "In this museum model a spark starts combustion. Energy released after ignition can produce heat and motion. The spark is the starting event.",
                "Watch the order. The small jagged star appears before the wheel begins to move.",
                "Cooling arrows","Turning wheel",board=>board.Ignition(),true),
            ["F04"]=new LessonCard("Hina · Circuit Center",false,
                "The lamp uses one gold unit. Which icon shows the item supplying stored electrical energy?",
                "Battery with remaining bars","Lamp with rays",
                "A battery stores energy that can later supply electrical power. The lamp uses energy and the number of remaining bars falls.",
                "Look for the rectangle whose bars change as the lamp lights, like the battery icon on a phone.",
                "Turning dial","Direction arrow",board=>board.Battery(),true),
            ["F05"]=new LessonCard("Hina · Circuit Center",false,
                "Five tokens start in the top row. The lamp spends two and the charging tray returns one. How many are in the row at the end?",
                "4","3",
                "Five minus two leaves three. Adding one from the separate tray brings the reserve back to four. Charging transfers energy from a source.",
                "Pause when the lamp is bright. Then follow the single gold square from the blue tray into an empty space.",
                "5","2",board=>board.Recharge()),
            ["F06"]=new LessonCard("Hina · Circuit Center",true,
                "Send a power token to each matching picture. Pair the symbols on the two game cards.",
                "Star with star, moon with moon","Star with moon",
                "Each symbol identifies a destination. The distribution module shares available power among users. The cards are a matching game.",
                "Trace the five points of the star and the curved edge of the moon. Match by shape even when colours differ.",
                "Star with sun","Moon with square",board=>board.Distribution(),
                sorting:new SortingSet(new[]{"★ Star destination","☾ Moon destination"},
                    new[]{"★ Star token","☾ Moon token","☀ Sun token","□ Square token"})),
            ["G01"]=new LessonCard("Zara · Aviation Learning Center",false,
                "The simulator pairs a movement of the gold yoke with a change in the toy’s wings. Which two pictures go together?",
                "Tilted yoke and banked wings","Tilted yoke and a rising nose",
                "The virtual yoke sends an input. Here it requests roll, shown by one wing rising as the other drops. Pitch would tip the nose up or down.",
                "Compare the slopes of the gold handle and the two wings, as if they were the hands of two clocks.",
                "Tilted yoke and turning nose","Tilted yoke and brighter lamp",board=>board.Yoke(),true),
            ["G02"]=new LessonCard("Training exhibit · Direction game",false,
                "You are looking forward with the toy. Which picture repeats the direction shown by the gold pedal and arrow?",
                "Left pedal and left arrow","Right pedal and right arrow",
                "The left tile moves and the arrow points left in the same view. The pedals send directional input to the toy.",
                "Use the vertical divider as a guide. Compare the side of the moving tile with the tip of the arrow.",
                "Left pedal and right arrow","Right pedal and left arrow",board=>board.Pedals(),true),
            ["G03"]=new LessonCard("Learning Center · Motion relay",false,
                "Make three pairs. Each receiving tile needs the same pattern and colour as its sending tile.",
                "One, two and three stripes paired alike","One stripe with two",
                "The matching pattern arrives unchanged at the other end. A linkage transfers a control input, just as the game passes a pattern between tiles.",
                "Count the strokes if the colours look similar. Each pattern on the left needs its twin.",
                "Two stripes with three","One stripe with three",board=>board.Relay(),
                sorting:new SortingSet(new[]{"Send · Gold |","Send · Blue ||","Send · White |||"},
                    new[]{"Receive · Gold |","Receive · Blue ||","Receive · White |||","Receive · Gold ||","Receive · Blue |"})),
            ["G04"]=new LessonCard("Simulator exhibit · Power game",true,
                "The fictional slider changes the number of bars and the toy fan speeds up. What does this control request?",
                "A change in power","A change in map direction",
                "The control sends a power request. More bars mean more power in this game. The spinning output changes while the direction stays the same.",
                "Think about a desk fan with several speed settings. Watch the bars beside the moving tile.",
                "A change in cabin light","A change in message volume",board=>board.PowerRequest()),
            ["G05"]=new LessonCard("Zara · Avionics Lab",true,
                "The toy rises above the blue reference line. Which instrument and reading belong to the gold dial?",
                "Altimeter · altitude","Airspeed indicator · airspeed",
                "The altimeter indicates altitude relative to a reference level. In this animation the toy rises straight up and the gold pointer follows its height.",
                "Trace the vertical gap between the toy and the blue line, as if you were watching an elevator floor display.",
                "Compass · direction","Clock · time",board=>board.Altitude()),
            ["G06"]=new LessonCard("Zara · Avionics Lab",false,
                "North is at the top of the map. A message arrives saying EAST. Which arrow should appear on the receiver?",
                "Right · east","Left · west",
                "On a north-up map, east is to the right. The radio carries a message and the navigation display shows its direction.",
                "Follow the gold arrow as it turns a quarter turn clockwise from the marker at the top.",
                "Up · north","Down · south",board=>board.DirectionMessage(),true),
            ["H01"]=new LessonCard("Mehr · Glass & Polymer Lab",false,
                "Which sample gives an unobstructed view of the entire snowy peak through the windshield?",
                "Transparent glazing","Opaque cover",
                "Light passes through clear glazing, so both mountain slopes and the summit remain visible. A shiny reflection alone cannot show the scene behind a surface.",
                "Find the white cap and follow both slopes all the way down to the base.",
                "Half-covered pane","Reflective screen",board=>board.View(),true),
            ["H02"]=new LessonCard("Mehr · Cabin Works",true,
                "Choose the place in the cabin that fits the gold seat. Match the backrest, cushion and both feet without turning the seat.",
                "Sloping back on the left and long base","Sloping back on the right",
                "The back tilts left, both feet reach the floor and the cushion occupies the full guide. The seat supports the occupant while its cover bends around it.",
                "Start with the tall end of the gold outline. Then check where each short leg meets the floor.",
                "Vertical back and short base","Low bench with no backrest",board=>board.Seating(),true),
            ["H03"]=new LessonCard("Mehr · Cabin Works",true,
                "Match the safety label on the toy seat. Which symbol shows the restraint and its purpose?",
                "Two straps and a check mark · limits movement","A cushion · supports weight",
                "The bands meet at the safety badge. A restraint helps hold an occupant in place. The seat cushion has a separate supporting role.",
                "Follow the two straps down to the white check mark between them.",
                "Two arrows · moves air","A star · marks a favourite",board=>board.Harness(),true),
            ["H04"]=new LessonCard("Hina · Circuit Center",true,
                "The viewing sensor finds three bright points on a dim toy. Select the picture that explains what the lights help people do.",
                "Notice the aircraft in dim light","Hear a radio message",
                "The bright points make the aircraft easier to notice and identify against a dark background. The light rays mark visibility in this picture.",
                "Think about spotting a bicycle after sunset. Find the picture with the bright points and the watching eye.",
                "Slow a rolling wheel","Store fuel",board=>board.Visibility(),true),
            ["H05"]=new LessonCard("Mehr · Cabin Works",true,
                "The large rectangle is the cabin. Which arrow shows fresh air passing through the grille and reaching the people inside?",
                "From outside into the cabin","From inside to outside",
                "Fresh air crosses the grille into the cabin. Air moving around inside alone does not bring in a fresh supply.",
                "Start on the left of the grille. Choose the arrow that ends inside the large rectangle.",
                "Across the outside wall","Around inside the cabin only",board=>board.Vent(),true),
            ["H06"]=new LessonCard("Mehr · Supply Depot",true,
                "Sort the three labels from the blue chest. Put the remaining diamond packet in the tray for small accessories.",
                "Small hardware and finishing tray","Large parts bay",
                "The diamond packet represents the small approved fasteners and protective finishing supplies. The large triangle and clear pane have their own spaces.",
                "Watch the little diamond travel from the chest. Match the large triangle and the window first.",
                "Glazing stand","Message board",board=>board.Supplies(),
                sorting:new SortingSet(new[]{"△ Large parts bay","□ Glazing stand","◇ Small accessories"},
                    new[]{"△ Large panel","□ Clear pane","◇ Hardware and finishing packet","○ Wheel crate","★ Star message"})),
        };

        static readonly string[,] EnglishMaterials={
            {"Metal sheet","Fibre composite"}, {"Light sheet","Fibre ribbon"},
            {"Fabric strip","Air arrows"}, {"Rubber","Metal"},
            {"Energy","Heat"}, {"Stored energy","Sensor"},
            {"Direction and message","Display"}, {"Clear glazing","Fabric and supplies"}
        };
        static readonly string[,] EnglishProperties={
            {"A sheet can hold a fold.","Layers can share a load."},
            {"A thin skin covers a shape.","Fibres can resist pulling."},
            {"A strip bends and moves.","An arrow shows a change in flow."},
            {"Flexible tread can grip.","A stiff member carries a load."},
            {"Energy can produce motion.","Warm objects transfer heat."},
            {"A reserve can supply a system.","A sensor reports a change."},
            {"Signals carry information.","A dial makes a change visible."},
            {"A clear surface lets light through.","Soft cloth bends around shapes."}
        };
        static int IndexOfPart(string id)=>(id[0]-'A')*6+id[2]-'1';
        string retryFor;
        int wrongAnswers;
        void Mistake(string key,string explanation)
        {
            if(retryFor!=key) { retryFor=key; wrongAnswers=0; }
            wrongAnswers++;
            Signal(WorldSynth.Cue.Retry);
            Caption(explanation,4);
        }

        bool PickSample(string id,int correct,GUIStyle s,bool voucher)
        {
            int g=WorkshopSite(id);
            string key=(voucher?"voucher.":"match.")+id;
            if(voucher)
                Readout(Say("مفت واؤچر • اس خاصیت کا نمونہ چنیں۔","Free voucher · Which sample has this property?"),s);
            Readout(Properties[g,correct],s);
            for(int j=0;j<2;j++)
            {
                int index=(j+IndexOfPart(id)+(voucher?1:0))%2;
                if(!ActionButton(Materials[g,index],s)) continue;
                if(index!=correct) Mistake(key,Properties[g,index]+" "+Properties[g,correct]);
                else if(RecordChange(()=>{
                    var stamps=voucher?State.receipts:State.discoveries;
                    if(!stamps.Contains(key)) stamps.Add(key);
                }))
                {
                    retryFor=null;
                    if(voucher) Caption(id+" · "+Say("واؤچر مل گیا","Voucher earned")+" · 0 SC",3);
                }
                return true;
            }
            return false;
        }

        bool SampleStage(string id,GUIStyle s)
        {
            int g=WorkshopSite(id);
            int choice=StoreSample(id);
            if(State.lessons.Contains(id))
            {
                Readout("✓ "+Say("تعلیمی مہر","Lesson stamp")+" · "+id+" · "+Materials[g,choice],s);
                return true;
            }
            Readout(ExhibitTitle(id,g)+" · "+Say("دونوں نمونے لیں اور موازنہ کریں","Collect and compare both samples"),s);
            bool both=true;
            for(int i=0;i<2;i++)
            {
                string sample="tray."+g+"."+i;
                bool taken=State.discoveries.Contains(sample);
                if(taken) Readout("✓ "+Materials[g,i]+" · "+Properties[g,i],s);
                else
                {
                    both=false;
                    if(ActionButton((i==0?"◇ ":"△ ")+Materials[g,i]+" · 0 SC",s))
                    {
                        RecordChange(()=>State.discoveries.Add(sample));
                        return false;
                    }
                }
            }
            if(!both) return false;
            if(!State.discoveries.Contains("match."+id))
            {
                Readout(id+" · "+Say("کارڈ پر درست نمونہ رکھیں","Place the matching sample on the card"),s);
                PickSample(id,choice,s,false);
                return false;
            }
            Readout("✓ "+id+" · "+Materials[g,choice],s);
            if(State.discoveries.Contains("seen."+id) || State.discoveries.Contains("visit."+id)) return true;
            if(visitingPart==id && visitorSlot==Slot) return false;
            if(ActionButton(Say("نمائش دیکھیں","Watch exhibit"),s)) StartTour(id);
            if(ActionButton(Say("نمائش چھوڑ کر پہیلی حل کریں","Skip to puzzle"),s))
                RecordChange(()=>State.discoveries.Add("seen."+id));
            return false;
        }

        void PartLesson(string id,LessonCard card,GUIStyle s)
        {
            int g=WorkshopSite(id);
            Readout(LessonSite(card.Site)+" · "+Functions[IndexOfPart(id)],s);
            if(State.lessons.Contains(id))
            {
                Readout("✓ "+card.Reason+" "+card.Example,s);
                return;
            }
            if(id=="A05")
            {
                FloorPuzzle(card,s);
                return;
            }
            if(id=="A02")
            {
                Readout(Properties[g,StoreSample(id)],s);
                DrawBulkheadOutline(0,Art.Paint.Gold,80);
            }
            else if(id=="A03")
            {
                Readout(Properties[g,StoreSample(id)],s);
                DrawWorkshop(id,g,0);
            }
            else if(id=="A04")
            {
                Readout(PanelObservation(),s);
                DrawWorkshop(id,g,1);
            }
            else if(id=="A06")
            {
                Readout(Properties[g,StoreSample(id)],s);
                Readout(Say("دروازے کا خاکہ","Doorway outline"),s);
                OpeningTile(0,Art.Paint.Gold,96);
            }
            else if(id=="B01" || id=="B02") Readout(Properties[g,StoreSample(id)],s);
            else if(id=="B03")
            {
                Readout(Properties[g,StoreSample(id)],s);
                DrawWorkshop(id,g,.5f);
            }
            else if(id=="B04")
            {
                Readout(Properties[g,StoreSample(id)],s);
                Readout(RibObservation(),s);
                RibDiagram(1,true);
            }
            else if(id=="B05")
            {
                Readout(Properties[g,StoreSample(id)],s);
                WingSkinDiagram(4,1,72);
            }
            else if(id=="B06")
            {
                Readout(Materials[g,StoreSample(id)]+" · "+Properties[g,StoreSample(id)],s);
                StrutDiagram(-1,1);
            }
            else if(card.Draw!=null) Readout(Materials[g,StoreSample(id)]+" · "+Properties[g,StoreSample(id)],s);
            else Readout(Demonstrations[g],s);
            CardQuiz(id,card,s,id);
        }

        int floorCrates,floorSlot=-1;

        void FloorPuzzle(LessonCard card,GUIStyle s)
        {
            const string id="A05";
            if(floorSlot!=Slot) { floorSlot=Slot; floorCrates=0; }
            Readout(card.Prompt,s);
            ReadButton(card.Prompt+" "+FloorObservation(),s);
            Readout(FloorObservation(),s);
            DrawWorkshop(id,WorkshopSite(id),1,floorCrates);
            int right=0;
            for(int weight=3;weight>=1;weight--)
            {
                int bit=1<<weight;
                bool onRight=(floorCrates&bit)!=0;
                if(onRight) right+=weight;
                if(ActionButton(Number(weight)+" · "+(onRight?Say("بائیں بھیجیں","Move left"):Say("دائیں بھیجیں","Move right")),s))
                {
                    floorCrates^=bit;
                    return;
                }
            }
            bool tried=retryFor==id && wrongAnswers>0;
            if(Difficulty<2 || tried)
                Readout(Say("بائیں","Left")+" "+Number(6-right)+" · "+Say("دائیں","Right")+" "+Number(right),s);
            if(tried) Readout(card.Reason,s);
            if(ActionButton(Say("اشارہ","Hint"),s)) { RememberHint(id); Caption(card.Example,4); }
            if(tried && wrongAnswers>=3 && ActionButton(Say("زارا کے ساتھ حل کریں","Solve with Zara"),s))
            {
                floorCrates=(1<<2)|(1<<1);
                return;
            }
            if(!ActionButton(Say("تقسیم چیک کریں","Check both bays"),s)) return;
            if(right!=3) { Mistake(id,card.Reason); return; }
            if(RecordChange(()=>
            {
                State.lessons.Add(id);
                CompleteHint(id,id,tried);
            }))
            {
                retryFor=null;
                floorCrates=0;
                Caption("✓ "+card.Correct+" · "+card.Reason,4);
            }
        }

        void CardQuiz(string id,LessonCard card,GUIStyle s,string stamp)
        {
            Readout(card.Prompt,s);
            if(speechLevel>0 && voiceStatus==1)
            {
                string spoken=id+" · "+JournalIndex[id]+" · "+card.Prompt;
                if(card.Sorting!=null)
                    for(int i=0;i<card.Sorting.Targets.Length;i++) spoken+=" · "+card.Sorting.Targets[i];
                else
                {
                    spoken+=" · "+card.Contrast+" · "+card.Correct;
                    if(Difficulty>=1 && card.Third!=null) spoken+=" · "+card.Third;
                    if(Difficulty>=2 && card.Fourth!=null) spoken+=" · "+card.Fourth;
                }
                ReadButton(spoken,s);
            }
            if(card.Draw!=null) Demonstrate(stamp,card,s);
            int attempts=retryFor==stamp?wrongAnswers:0;
            if(attempts>0) Readout(Say("زارا","Zara")+" · "+card.Reason,s);
            if(ActionButton(Say("اشارہ","Hint"),s)) { RememberHint(stamp); Caption(card.Example,4); }
            if(Difficulty==0) Readout(card.Example,s);
            if(card.Sorting!=null) { SortTiles(id,stamp,card,s,attempts); return; }
            int choices=Difficulty+2;
            int pos=IndexOfPart(id);
            if(Difficulty==2) Readout("◇ "+Properties[WorkshopSite(id),card.Second?1:0],s);
            for(int j=0;j<choices;j++)
            {
                int option=(pos+pos/6+j+(id=="B06"?1:0))%choices;
                bool correct=option==0;
                string answer=correct?card.Correct:option==1?card.Contrast:Functions[(pos+option*7)%48];
                if(option==2 && card.Third!=null) answer=card.Third;
                if(option==3 && card.Fourth!=null) answer=card.Fourth;
                if(id=="F05") answer=Number(option==0?4:option==1?3:option==2?5:2);
                if((option==1 && attempts>=2) || (!correct && attempts>=3)) continue;
                if(attempts>=3 && correct) answer=Say("زارا کے ساتھ حل کریں","Solve with Zara")+" · "+answer;
                if(card.IllustrateAnswers) DrawBoard(card,1,option);
                bool chosen;
                if(id=="A02")
                {
                    if(option==2) answer=Say("بیضوی حصہ","Oval section");
                    if(option==3) answer=Say("مثلث حصہ","Triangular section");
                    GUILayout.BeginHorizontal();
                    DrawBulkheadOutline(option,Art.Paint.Sky,54);
                    chosen=ActionButton(answer,s);
                    GUILayout.EndHorizontal();
                }
                else if(id=="A03")
                {
                    if(option==2) answer=Say("درمیانی پٹی","Medium rail");
                    if(option==3) answer=Say("دو لمبی پٹیاں","Two long rails");
                    chosen=ActionButton(answer,s);
                }
                else if(id=="A04")
                {
                    if(option==2) answer=Say("دونوں کی کمیت برابر ہے","Both have equal mass");
                    if(option==3) answer=Say("ترازو سے فرق معلوم نہیں ہوتا","The balance shows no difference");
                    chosen=ActionButton(answer,s);
                }
                else if(id=="A06")
                {
                    if(option==2) answer=Say("گول فریم","Round frame");
                    if(option==3) answer=Say("مربع فریم","Square frame");
                    GUILayout.BeginHorizontal();
                    OpeningTile(option,Art.Paint.Sky,60);
                    chosen=ActionButton(answer,s);
                    GUILayout.EndHorizontal();
                }
                else if(id=="B01")
                {
                    if(option==2) answer=Say("دم","Tail");
                    if(option==3) answer=Say("ناک","Nose");
                    LeftCarrierDiagram(Mathf.PI,option,106);
                    chosen=ActionButton(answer,s);
                }
                else if(id=="B02")
                {
                    if(option==2) answer=Say("دونوں جگہ ایک ایک پٹی","Single bands at both ends");
                    if(option==3) answer=Say("دونوں جگہ دو دو پٹیاں","Pairs at both ends");
                    CarrierMirror(option,1,114);
                    chosen=ActionButton(answer,s);
                }
                else if(id=="B03")
                {
                    if(option==2) answer=Say("بیرونی تہہ جو پر کو ڈھانپتی ہے","Skin · covers the wing");
                    if(option==3) answer=Say("ترچھا سہارا جو پر کو جسم سے ملاتا ہے","Strut · braces the wing against the body");
                    chosen=ActionButton(answer,s);
                }
                else if(id=="B04")
                {
                    if(option==2) answer="C → B → A";
                    if(option==3) answer="B → A → C";
                    chosen=ActionButton(answer,s);
                }
                else if(id=="B05")
                {
                    if(option==2) answer=Say("دبی ہوئی سطح","Dent");
                    if(option==3) answer=Say("درمیان میں خلا","Gap in the middle");
                    WingSkinDiagram(option,1,72);
                    chosen=ActionButton(answer,s);
                }
                else if(id=="B06")
                {
                    if(option==2) answer=Say("سیدھے اوپر","Straight up");
                    if(option==3) answer=Say("باہر کی طرف نیچے","Slope down outward");
                    StrutDiagram(option,1);
                    chosen=ActionButton(answer,s);
                }
                else chosen=ActionButton(answer,s);
                if(!chosen) continue;
                if(!correct) Mistake(stamp,card.Reason);
                else if(RecordChange(()=>
                {
                    State.lessons.Add(stamp);
                    CompleteHint(stamp,id,attempts>0);
                }))
                {
                    retryFor=null;
                    Caption("✓ "+card.Reason,4);
                }
                return;
            }
        }
    }
}
