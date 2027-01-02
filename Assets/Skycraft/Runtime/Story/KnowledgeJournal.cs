using System.Collections.Generic;
using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        sealed class StudyNote
        {
            public readonly string Contrast, Example;
            public StudyNote(string contrast,string example) { Contrast=contrast; Example=example; }
        }

        static readonly Dictionary<string,StudyNote> StudyNotes=new Dictionary<string,StudyNote>
        {
            ["A01"]=new StudyNote("Paint changes appearance. The frame carries loads.","An umbrella holds its shape because of its ribs."),
            ["A02"]=new StudyNote("A bulkhead can support a shape as well as divide space.","Dividers help a carton resist squashing."),
            ["A03"]=new StudyNote("These members run along the body, unlike crosswise frames.","Long rails help a ladder stay straight."),
            ["A04"]=new StudyNote("Thin outer panels can share loads as well as cover gaps.","A folded paper shell stiffens a lantern."),
            ["A05"]=new StudyNote("A carpet covers the floor. The structure below supports people.","Floorboards spread the weight of a chair."),
            ["A06"]=new StudyNote("Clear glass and its supporting frame have different jobs.","A picture frame keeps the edges in place."),
            ["B01"]=new StudyNote("Left follows the pilot even when the viewer faces the nose.","Your left glove stays left when you turn."),
            ["B02"]=new StudyNote("The viewer's right can be the pilot's left.","Face a friend and compare your right hands."),
            ["B03"]=new StudyNote("A spar carries loads across the span. It is more than a cover.","A shelf beam resists bending under books."),
            ["B04"]=new StudyNote("Ribs shape the wing across its width rather than along its span.","A tent hoop shapes the fabric above it."),
            ["B05"]=new StudyNote("The surface affects airflow as well as appearance.","Smooth paper and crumpled paper meet air differently."),
            ["B06"]=new StudyNote("This brace supports the wing. It does not steer it.","A diagonal shelf bracket helps support a load."),
            ["C01"]=new StudyNote("The horizontal tail steadies pitch. The upright fin steadies direction.","A paper glider can rock nose up and down."),
            ["C02"]=new StudyNote("The elevator changes pitch rather than lifting the aircraft straight up.","A seesaw tips one end up while the other falls."),
            ["C03"]=new StudyNote("The fin helps steady direction without spinning like a wheel.","A weather vane aligns with the breeze."),
            ["C04"]=new StudyNote("Yaw turns the nose sideways. Roll tilts the wings.","A toy boat changes heading as it turns."),
            ["C05"]=new StudyNote("Ailerons move in opposite directions to help roll.","Tilt a tray so one edge rises and the other falls."),
            ["C06"]=new StudyNote("Flaps can increase drag as well as lift.","An open umbrella catches more air than a closed one."),
            ["D01"]=new StudyNote("The legs support weight on the ground. They do not make thrust.","A table stands on legs even when still."),
            ["D02"]=new StudyNote("The nose gear shares the load with the main gear.","A tricycle has both front and rear support."),
            ["D03"]=new StudyNote("Rolling reduces resistance but does not remove friction.","A suitcase rolls more easily than it slides."),
            ["D04"]=new StudyNote("The front wheel rolls on the ground. It is not a propeller.","A shopping trolley has small rolling wheels."),
            ["D05"]=new StudyNote("Brakes slow rolling wheels. They do not stop a flying model in midair.","A bicycle slows when its brakes rub."),
            ["D06"]=new StudyNote("The tire grips the surface. The hub supports the wheel centre.","Rubber soles grip a floor differently from socks."),
            ["E01"]=new StudyNote("The engine turns the propeller. The propeller moves air.","A fan motor turns the blades."),
            ["E02"]=new StudyNote("The propeller pushes air backward as the plane moves forward.","A desk fan sends air across a room."),
            ["E03"]=new StudyNote("The mount supports the engine without making power.","A stand holds a fan while its blades turn."),
            ["E04"]=new StudyNote("The cowling is an outer cover, not the engine itself.","A cover surrounds a sewing machine motor."),
            ["E05"]=new StudyNote("Cooling moves heat elsewhere. Heat does not vanish.","A warm mug transfers heat to its surroundings."),
            ["E06"]=new StudyNote("Incoming air and outgoing gases travel in different directions.","A room has separate inlet and outlet vents."),
            ["F01"]=new StudyNote("The tank stores fuel. It does not create it.","A bottle stores water for later."),
            ["F02"]=new StudyNote("Delivery moves a supply from storage to use.","A dispenser draws water from a container."),
            ["F03"]=new StudyNote("Ignition starts a process. It does not store fuel.","A start button begins a toy's motion without powering it."),
            ["F04"]=new StudyNote("Stored energy is finite even when the battery looks unchanged.","A torch dims as its battery runs down."),
            ["F05"]=new StudyNote("A charger transfers energy from a source. It cannot create energy.","A phone gains charge from a power bank."),
            ["F06"]=new StudyNote("Distribution carries power to several devices without generating it.","A power strip shares one supply among several lamps."),
            ["G01"]=new StudyNote("The stick gives an input. It does not provide thrust.","A game controller sends a movement command."),
            ["G02"]=new StudyNote("These pedals give directional input rather than pedalling a bicycle.","A foot switch can send a command."),
            ["G03"]=new StudyNote("A linkage passes movement along instead of deciding the direction.","A bicycle brake lever sends motion through a cable."),
            ["G04"]=new StudyNote("A power control requests a change. It is not the power source.","A fan speed dial changes how fast the fan turns."),
            ["G05"]=new StudyNote("The display reports motion. The dial itself does not move the plane.","A speedometer reports the speed of a car."),
            ["G06"]=new StudyNote("A direction message helps navigation without turning the plane.","A map shows a route while you choose where to walk."),
            ["H01"]=new StudyNote("Transparent and shiny are different properties.","See through a window and compare it with a mirror."),
            ["H02"]=new StudyNote("A seat supports a person. A restraint helps keep them in place.","A chair supports your weight."),
            ["H03"]=new StudyNote("A restraint limits movement rather than providing a cushion.","A backpack strap keeps a bag against your shoulder."),
            ["H04"]=new StudyNote("Lights can help others see the aircraft as well as light a scene.","A bicycle light helps others notice the rider."),
            ["H05"]=new StudyNote("Moving air is not always colder air.","A room fan moves air across your skin."),
            ["H06"]=new StudyNote("A smooth finish and small fasteners serve different purposes.","A book has both a cover and binding."),
        };

        int studyGroup,studyPrompt,studySlot;
        string studyPart;
        bool studySavedOnly,studyGlossary,studyPaused;
        float studyStart,studyTime;

        void OpenStudy(string id=null)
        {
            if(studySlot!=Slot)
            {
                studySlot=Slot;
                studyGroup=0;
                studySavedOnly=false;
            }
            inspectionPage=InspectionPage.Study;
            bookScroll=Vector2.zero;
            studyGlossary=studySummary=false;
            studyVisit=null;
            comparison=practiceTopic=-1;
            studyPart=id;
            studyPrompt=0;
            studyStart=Time.time;
            studyTime=0;
            studyPaused=Option("reduce");
            if(id!=null) studyGroup=id[0]-'A';
        }

        void StudyBook(GUIStyle s)
        {
            if(studySlot!=Slot) OpenStudy();
            if(practiceTopic>=0) { PracticePage(s); return; }
            if(comparison>=0) { CompareLesson(s); return; }
            if(studyPart!=null)
            {
                if(ActionButton(studySummary?Say("خلاصے پر واپس","Back to summary"):Say("فہرست","Index"),s))
                {
                    if(studySummary) { studyPart=null; bookScroll=Vector2.zero; }
                    else OpenStudy();
                    return;
                }
                StudyEntry(studyPart,s);
                return;
            }
            if(studySummary) { StudySummary(s); return; }
            if(ActionButton(Say("ڈائری پر واپس","Back to journal"),s))
            {
                inspectionPage=InspectionPage.Journal;
                bookScroll=Vector2.zero;
                return;
            }
            if(ActionButton(studyGlossary?Say("پرزے","Parts"):Say("اصطلاحات","Glossary"),s))
            {
                studyGlossary=!studyGlossary;
                bookScroll=Vector2.zero;
                return;
            }
            if(studyGlossary) { StudyTerms(s); return; }
            if(ActionButton(SummaryTitle(),s)) { OpenStudySummary(false); return; }
            if(ActionButton(ComparisonTitle(8),s)) { OpenComparison(8); return; }
            for(int topic=0;topic<=8;topic++)
                if(State.discoveries.Contains("study.remind."+topic) &&
                    ActionButton(Say("یاد دہانی","Reminder")+" · "+ComparisonTitle(topic),s))
                {
                    OpenPractice(topic);
                    return;
                }
            int seen=0;
            foreach(string id in StudyNotes.Keys)
                if(State.discoveries.Contains("study.seen."+id)) seen++;
            Readout(Say("مطالعہ","Studied")+" · "+Number(seen)+"/48",s);
            if(ActionButton(studySavedOnly?Say("تمام گروپ","All groups"):Say("محفوظ صفحات","Bookmarks"),s))
                studySavedOnly=!studySavedOnly;
            if(!studySavedOnly)
            {
                GUILayout.BeginHorizontal();
                if(ActionButton("◀",s)) studyGroup=(studyGroup+7)%8;
                Readout(((char)('A'+studyGroup))+" · "+Zones[studyGroup],s);
                if(ActionButton("▶",s)) studyGroup=(studyGroup+1)%8;
                GUILayout.EndHorizontal();
                if(ActionButton(Say("موازنہ","Compare")+" · "+ComparisonTitle(studyGroup),s))
                {
                    OpenComparison(studyGroup);
                    return;
                }
                if(ActionButton(Say("اختیاری مشق","Optional practice")+" · "+ComparisonTitle(studyGroup),s))
                {
                    OpenPractice(studyGroup);
                    return;
                }
            }
            bool any=false;
            for(int n=0;n<48;n++)
            {
                string id=((char)('A'+n/6))+"0"+(n%6+1);
                bool saved=State.discoveries.Contains("study.star."+id);
                if(studySavedOnly ? !saved : n/6!=studyGroup) continue;
                any=true;
                string mark=State.discoveries.Contains("study.seen."+id)?"✓ ":"";
                if(ActionButton((saved?"★ ":"")+mark+id+" · "+JournalIndex[id],s))
                {
                    OpenStudy(id);
                    return;
                }
            }
            if(!any) Readout(Say("صفحہ کھول کر ستارہ چنیں۔","Open a page and tap its star to save it."),s);
        }

        void StudyEntry(string id,GUIStyle s)
        {
            int pos=IndexOfPart(id),site=WorkshopSite(id);
            var note=UrduPartsSelected && UrduStudy.Notes.TryGetValue(id,out var translated)
                ? translated : (CurrentText?.Notes??StudyNotes)[id];
            string star="study.star."+id;
            bool saved=State.discoveries.Contains(star);
            if(ActionButton((saved?"★ ":"☆ ")+id+" · "+JournalIndex[id],s))
                RecordChange(()=>{ if(saved) State.discoveries.Remove(star); else State.discoveries.Add(star); });
            Readout(Functions[pos],s);
            if(speechLevel>0 && voiceStatus==1)
                ReadButton(JournalIndex[id]+" · "+Functions[pos]+" · "+note.Contrast+" · "+note.Example,s);
            if(ActionButton(Say("گروپ کا موازنہ","Group comparison")+" · "+ComparisonTitle(pos/6),s))
            {
                studyPaused=true;
                OpenComparison(pos/6);
                return;
            }
            ShowPart(id,s);
            bool specific=Cards.TryGetValue(id,out var entry) && entry.Draw!=null;
            if(specific) Readout(LessonSite(entry.Site)+" · "+entry.Example,s);
            else Readout((id=="A05" || id=="A04"?ExhibitTitle(id,site):site==7?CabinSite(id):Sites[site])+" · "+
                (id switch {
                    "B06"=>StrutObservation(),
                    "B05"=>WingSkinObservation(),
                    "B04"=>RibObservation(),
                    "B03"=>SparObservation(),
                    "B02"=>RightCarrierObservation(),
                    "B01"=>LeftCarrierObservation(),
                    "A06"=>OpeningObservation(),
                    "A05"=>FloorObservation(),
                    "A04"=>PanelObservation(),
                    "A03"=>StringerObservation(),
                    "A02"=>BulkheadObservation(),
                    _=>site==7?CabinObservation(id):Demonstrations[site]
                }),s);
            if(Option("reduce")) studyPaused=true;
            if(!studyPaused) studyTime=Mathf.Repeat(Time.time-studyStart,6f);
            if(specific) DrawBoard(entry,studyTime/6f);
            else DrawWorkshop(id,site,studyTime/6f);
            if(!Option("reduce") && ActionButton(studyPaused?Say("جاری رکھیں","Play"):Say("روکیں","Pause"),s))
            {
                studyPaused=!studyPaused;
                studyStart=Time.time-studyTime;
            }
            float frame=GUILayout.HorizontalSlider(studyTime,0,6);
            if(!Mathf.Approximately(frame,studyTime)) { studyPaused=true; studyTime=frame; }
            Readout(Say("عام غلط فہمی کی وضاحت","Common mix-up")+" · "+note.Contrast,s);
            Readout(Say("روزمرہ مثال","Everyday example")+" · "+note.Example,s);
            if(ActionButton(Say("کیا دیکھا؟","What did you observe?"),s)) studyPrompt=1;
            if(ActionButton(Say("ایسا کیوں ہوا؟","Why did it happen?"),s)) studyPrompt=2;
            if(ActionButton(Say("یہ بات کہاں اور کام آئے گی؟","Where else could you use this idea?"),s)) studyPrompt=3;
            if(studyPrompt==1) Readout(Materials[site,StoreSample(id)]+" · "+Properties[site,StoreSample(id)],s);
            if(studyPrompt==2) Readout(Cards.TryGetValue(id,out var card)?card.Reason:ZonePurpose(pos/6)+" "+note.Contrast,s);
            if(studyPrompt==3) Readout(note.Example,s);
            string seen="study.seen."+id;
            if(State.discoveries.Contains(seen)) Readout("✓ "+Say("دیکھا","Seen"),s);
            else if(ActionButton(Say("دیکھا نشان لگائیں","Mark as seen"),s))
                RecordChange(()=>State.discoveries.Add(seen));
        }

        void StudyTerms(GUIStyle s)
        {
            void Term(string id,string name,string meaning)
            {
                Readout(name+" · "+meaning,s);
                if(ActionButton("→ "+id+" · "+JournalIndex[id],s)) OpenStudy(id);
            }
            Term("A01",Say("دھڑ","Fuselage"),
                Say("جہاز کا مرکزی جسم۔","The main body of an aircraft."));
            Term("A03",Say("طولی سہارا","Longeron"),
                Say("دھڑ کی لمبائی کے رخ لگا سہارا۔","A support running along the body."));
            Term("B01",Say("اٹھان","Lift"),
                Say("ہوا سے پیدا ہونے والی قوت کا وہ حصہ جو ہوا کے بہاؤ سے قائمہ زاویہ بناتا ہے۔","The component of aerodynamic force perpendicular to the airflow."));
            Term("B03",Say("شہتیر","Spar"),
                Say("پر کی جڑ سے سرے تک جانے والا مرکزی سہارا۔","A major support running along a wing."));
            Term("C02",Say("پچ","Pitch"),
                Say("جہاز کی ناک کا اوپر یا نیچے جھکنا۔","The nose tilting up or down."));
            Term("C04",Say("یاو","Yaw"),
                Say("جہاز کی ناک کا بائیں یا دائیں مڑنا۔","The nose turning left or right."));
            Term("C05",Say("رول","Roll"),
                Say("ایک پر کا اوپر اٹھنا اور دوسرے کا نیچے جھکنا۔","One wing rising as the other lowers."));
            Term("C06",Say("ہوا کی مزاحمت","Drag"),
                Say("وہ قوت جو ہوا میں حرکت کی مخالفت کرتی ہے۔","Air resistance opposing motion through the air."));
            Term("D05",Say("رگڑ","Friction"),
                Say("وہ قوت جو دو سطحوں کو ایک دوسرے پر پھسلنے سے روکتی ہے۔","A force resisting sliding between surfaces."));
            Term("D06",Say("ٹائر کی چلنے والی سطح","Tread"),
                Say("ٹائر کا بیرونی حصہ جو زمین کو چھوتا ہے۔","The outer surface of a tire that meets the ground."));
            Term("E02",Say("آگے کی قوت","Thrust"),
                Say("ہوا کو پیچھے دھکیلنے سے آگے کی طرف ملنے والا دھکا۔","A push produced by moving air backward."));
            Term("E04",Say("انجن کا غلاف","Cowling"),
                Say("انجن کے گرد حفاظتی ڈھکنا۔","A cover around the engine."));
            Term("F04",Say("چارج","Charge"),
                Say("عام بول چال میں بیٹری میں باقی توانائی کی مقدار۔","A battery's available stored capacity in everyday language."));
            Term("G05",Say("بلندی پیما","Altimeter"),
                Say("وہ آلہ جو بلندی دکھاتا ہے۔","An instrument that indicates altitude."));
            Term("G06",Say("ناک کا رخ","Heading"),
                Say("وہ سمت جس طرف جہاز کی ناک ہے۔","The direction the aircraft's nose points."));
            Term("H01",Say("شفافیت","Transparency"),
                Say("کسی چیز کی وہ خاصیت جس سے اس کے پار دکھائی دے۔","The ability to see through a material."));
        }
    }
}
