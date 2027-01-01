using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool journal;
        enum InspectionPage { Journal, Checklist, Stock, Story, Ending, Study }
        InspectionPage inspectionPage;

        void FocusInspection(string id)
        {
            bookScroll=Vector2.zero;
            if(id==null) { inspectionPage=InspectionPage.Story; return; }
            SelectStock(id);
            storeOpen=true;
            inspectionPage=InspectionPage.Stock;
        }

        void InspectionDestination(GUIStyle s)
        {
            if(inspectionPage==InspectionPage.Ending && State.firstFlight) { FlightAlbum(s); return; }
            bool checklist=inspectionPage==InspectionPage.Checklist;
            if(ActionButton(checklist?Say("ڈائری پر واپس","Back to journal"):
                Say("معائنے پر واپس","Back to inspection"),s))
            {
                inspectionPage=checklist?InspectionPage.Journal:InspectionPage.Checklist;
                bookScroll=Vector2.zero;
                return;
            }
            if(checklist) Inspection(s);
            else if(inspectionPage==InspectionPage.Stock) WorkshopStore(s);
            else if(!State.storyStarted || OpeningDue) BeginJournalStory(s);
            else if(!State.receipts.Contains("mehr")) StoryPage(s);
            else Mystery(s);
        }

        void BeginJournalStory(GUIStyle s)
        {
            if(!ActionButton(TextFor("story"),s)) return;
            preferredHelp=Difficulty;
            journal=false;
            View=Page.DifficultyChoice;
            menuScroll=Vector2.zero;
        }
        Vector2 bookScroll;
        string Say(string ur,string en)=>State.locale=="ur-PK"?ur:en;
        bool Book(Rect safe,float u,GUIStyle style)
        {
            if(localMap || framing || riding!="") return false;
            if(!journal)
            {
                if(!HudButton(new Rect(safe.x+12,Screen.height-safe.yMax+2.05f*u,2*u,.8f*u),Say("ڈائری","Journal"))) return false;
                atCounter=false;
                pendingPart=null;
                journal=true;
                inspectionPage=InspectionPage.Journal;
                reviewGroup=-1;
                previewJob=-1;
                contractBoard=false;
                bookScroll=Vector2.zero;
                movement=lookInput=Vector2.zero;
                walkingTo=false;
            }
            var pane=new Rect(safe.x+safe.width*.07f,Screen.height-safe.yMax+8,safe.width*.86f,safe.height-16);
            Fill(pane,Art.Paint.Ink);
            GUILayout.BeginArea(pane,GUI.skin.box);
            GUILayout.BeginHorizontal();
            void CloseBook() { if(ActionButton("←",style,GUILayout.Width(u)) &&
                (string.IsNullOrEmpty(State.activeJob) || RecordChange(ParkJob)))
            {
                pendingPart=null;
                journal=atCounter=contractBoard=false;
                previewJob=-1;
            } }
            if(!Rtl) CloseBook();
            Readout(RackCounts()+"   "+Number(State.credits)+" SC",style);
            if(Rtl) CloseBook();
            GUILayout.EndHorizontal();
            bookScroll=GUILayout.BeginScrollView(bookScroll);
            if(inspectionPage==InspectionPage.Study)
            {
                StudyBook(style);
                GUILayout.EndScrollView();
                GUILayout.EndArea();
                return true;
            }
            if(inspectionPage==InspectionPage.Journal &&
                ActionButton(Say("علم کی ڈائری اور اصطلاحات","Knowledge journal and glossary"),style))
            {
                OpenStudy();
                GUILayout.EndScrollView();
                GUILayout.EndArea();
                return true;
            }
            if(contractBoard || System.Array.IndexOf(offers,State.activeJob)>=0)
            {
                JobBoard(style);
                GUILayout.EndScrollView();
                GUILayout.EndArea();
                return true;
            }
            if(inspectionPage!=InspectionPage.Journal)
            {
                InspectionDestination(style);
                GUILayout.EndScrollView();
                GUILayout.EndArea();
                return true;
            }
            if(ActionButton(Say("ورچوئل معائنہ","Virtual inspection")+" · "+Number(State.fitted.Count)+"/48",style))
            {
                inspectionPage=InspectionPage.Checklist;
                bookScroll=Vector2.zero;
            }
            for(int i=0;i<offers.Length;i++)
                if(State.pausedJobs.Contains(offers[i]) &&
                    ActionButton(Say("مفت واپسی","Resume free")+" · "+JobLabel(i)+" · 0 SC",style))
                    TakeJob(i);
            if(ActionButton(Say("پیشکشیں","Job board"),style)) OpenOffers();
            Membership(style);
            if(atCounter) Counter(style);
            if(State.firstFlight && ActionButton("★ "+Say("پہلی پرواز کا البم","First flight album"),style))
                OpenFlightAlbum();
            if(!State.storyStarted || OpeningDue) BeginJournalStory(style);
            else StoryPage(style);
            if(State.storyStarted && State.receipts.Contains("mehr")) Mystery(style);
            WorkshopStore(style);
            if(storeOpen) Inspection(style);
            Wallet(style);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            return true;
        }

        int albumLeaf;
        float valleySplit;
        void OpenFlightAlbum()
        {
            inspectionPage=InspectionPage.Ending;
            albumLeaf=0;
            valleySplit=.5f;
            bookScroll=Vector2.zero;
            journal=true;
        }

        void FlightAlbum(GUIStyle s)
        {
            void Turn(int page) { albumLeaf=page; bookScroll=Vector2.zero; }
            Readout("★ SKYCRAFT · "+Say("پہلی پرواز کا بیج","First flight badge"),s);
            if(albumLeaf<2 && ActionButton(Say("اختتام چھوڑیں","Skip to results"),s)) { Turn(2); return; }
            if(albumLeaf==0)
            {
                Readout(Say("ٹیم • واپسی مبارک، ایان!","Team · Welcome back, Ayaan!"),s);
                Readout(Say("پرانی تصویر اور آج کی وادی کا موازنہ کریں۔","Slide to compare the old photograph with today's valley."),s);
                ValleyPage(s,true);
                valleySplit=GUILayout.HorizontalSlider(valleySplit,0,1);
                Readout(Say("ایان • اس صفحے پر تو جگہ اب بھی بچی ہے!","Ayaan · There’s still room on this page!"),s);
                if(ActionButton(Say("اگلا صفحہ","Turn the page"),s)) Turn(1);
                return;
            }
            if(albumLeaf==1)
            {
                Readout(Say("زارا • اگلی بار اس جزیرے تک چلیں؟","Zara · Shall we fly to this island next?"),s);
                IslandSketch();
                if(ActionButton(Say("نتیجہ","Results"),s)) Turn(2);
                return;
            }
            if(albumLeaf==3)
            {
                Readout(Say("قراقرم فلائٹ کلب • ٹیم","Karakoram Flight Club · Team"),s);
                foreach(var person in Catalog.People)
                {
                    string role=person.Key switch {
                        "ayaan"=>Say("پائلٹ","Pilot"), "zara"=>Say("نقشے","Maps"),
                        "rahim"=>Say("رہنمائی","Mentoring"), "bilal"=>Say("ورکشاپ","Workshop"),
                        "hina"=>Say("سائنس","Science"), "mehr"=>Say("بندرگاہ","Harbour"),
                        _=>Say("ڈائری کی حفاظت","Journal rescue")
                    };
                    Readout(person.Value+" · "+role,s);
                }
                if(ActionButton(Say("نتیجہ","Results"),s)) Turn(2);
                return;
            }

            int reviews=0;
            for(int i=0;i<8;i++) if(State.lessons.Contains("review."+i)) reviews++;
            Readout(RackCounts()+" · "+Say("سبق","Lessons")+" "+Number(reviews)+"/8",s);
            if(State.receipts.Contains("flight")) Readout("✓ +300 SC · "+Say("پہلی پرواز","First flight"),s);
            else if(ActionButton("+300 SC",s)) PayOnce("flight",300);
            if(State.receipts.Contains("flight.medal")) Readout("★ "+Say("وقت کا تمغہ","30s flight medal"),s);
            if(ActionButton(SummaryTitle(),s)) { OpenStudySummary(true); return; }
            FlightMemories(s);
            if(walker && ActionButton(Say("دوبارہ پرواز","Replay course"),s)) { journal=false; LaunchClub(true); return; }
            if(walker && ActionButton(Say("اپنے جہاز میں آزاد پرواز","Free flight in my plane"),s))
            {
                journal=false;
                LaunchClub(true,true);
                return;
            }
            if(ActionButton(Say("آزاد دنیا","Free world"),s)) { journal=false; return; }
            if(ActionButton(Say("کریڈٹس","Credits"),s)) Turn(3);
            if(ActionButton(Say("البم دوبارہ دیکھیں","Replay album"),s)) OpenFlightAlbum();
            if(ActionButton(Say("ڈائری","Journal"),s)) { inspectionPage=InspectionPage.Journal; bookScroll=Vector2.zero; }
        }

        void RememberHint(string key)
        {
            string marker="hint."+key;
            if(!State.discoveries.Contains(marker)) RecordChange(()=>State.discoveries.Add(marker));
        }

        void CompleteHint(string key,string id,bool assisted)
        {
            bool requested=State.discoveries.Remove("hint."+key);
            if(State.firstFlight || !(requested || assisted)) return;
            State.discoveries.RemoveAll(item=>item.StartsWith("learned."));
            State.discoveries.Add("learned."+id);
        }

        void FlightMemories(GUIStyle s)
        {
            string trip=null;
            foreach(string receipt in State.receipts)
            {
                if(receipt=="flight") break;
                if(!receipt.StartsWith("fare.")) continue;
                var fields=receipt.Split('.');
                if(fields.Length==7 && Catalog.Regions.ContainsKey(fields[2]) && Catalog.Regions.ContainsKey(fields[3])
                    && Catalog.Vehicles.TryGetValue(fields[4],out var vehicle))
                    trip=PlaceName(fields[2])+" → "+PlaceName(fields[3])+" · "+vehicle;
            }
            Readout(Say("سفر","Journey")+" · "+(trip??(GateName(0)+" → "+GateName(1)+" → "+GateName(2))),s);
            string concept=null;
            foreach(string entry in State.discoveries)
            {
                if(!entry.StartsWith("learned.")) continue;
                string id=entry.Substring(8);
                if(Catalog.Parts.ContainsKey(id)) concept=JournalIndex[id]+" · "+Functions[IndexOfPart(id)];
                else if(id=="0" || id=="1" || id=="2") concept=RoleOf(id[0]-'0');
            }
            Readout(concept==null?Say("کوئی اشارہ درج نہیں۔","No hint recorded."):
                Say("آخری اشارے سے سیکھا","Last lesson with a hint")+" · "+concept,s);
        }

        void IslandSketch()
        {
            Rect r=GUILayoutUtility.GetRect(100,TouchHeight*3,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(r,Art.Paint.Cream);
            Vector2 P(float x,float y)=>new Vector2(r.x+x*r.width,r.y+y*r.height);
            for(int i=0;i<5;i++)
                Art.MapInk.Line(P(.12f+i*.045f,.69f+i*.055f),P(.88f-i*.045f,.69f+i*.055f),3,Art.Paint.Sea);
            Art.MapInk.Line(P(.24f,.68f),P(.52f,.43f),5,Art.Paint.Copper);
            Art.MapInk.Line(P(.52f,.43f),P(.76f,.68f),5,Art.Paint.Copper);
            Art.MapInk.Line(P(.52f,.43f),P(.47f,.18f),4,Art.Paint.Ink);
            for(int i=-2;i<=2;i++) Art.MapInk.Line(P(.47f,.18f),P(.47f+i*.065f,.07f+i*i*.06f),4,Art.Paint.Pine);
            Art.MapInk.Route(P(.08f,.28f),P(.29f,.45f));
            Art.MapInk.Plane(P(.08f,.28f),Mathf.Min(r.width*.06f,r.height*.14f),Art.Paint.Sea);
        }

        void StoryPage(GUIStyle s)
        {
            if(ActionButton(Say("گم شدہ صفحہ","The missing page"),s)) showHistory=!showHistory;
            if(showHistory)
                for(int line=0;line<introVoices.Length;line++)
                    Readout(Catalog.People[introVoices[line]]+" · "+Introduction(line),s);
            if(!State.discoveries.Contains("desk") && !State.lessons.Contains("intro.0"))
            {
                if(ActionButton(Say("میز پر ڈائری دیکھیں۔","Inspect the journal on the desk."),s))
                {
                    if(State.region!=Catalog.Home) RideTo(Catalog.Home,0);
                    else { Pin(DeskPoint); journal=false; }
                }
                return;
            }
            string[] symbols={Say("پر","Wing"),Say("پروپیلر","Propeller"),Say("پہیے","Wheels")};
            string[] clues={Say("لفٹ بنانے میں کیا مدد دیتا ہے؟","Which helps create lift?"),
                Say("کون ہوا پیچھے دھکیلتا ہے؟","Which pushes air backwards?"),
                Say("زمین پر وزن کون سنبھالتا ہے؟","Which supports weight on the ground?")};
            for(int i=0;i<3;i++)
            {
                string key="intro."+i;
                if(State.lessons.Contains(key))
                {
                    if(showHistory) { SymbolSketch(i); Readout(RoleOf(i),s); }
                    continue;
                }
                Readout(Say("زارا: صفحہ غائب ہے۔ نیچے تین نشان ہیں۔","Zara: A page is missing. Three symbols remain."),s);
                Readout(clues[i],s);
                if(Difficulty==0 || retryFor==key) SymbolSketch(i);
                if(ActionButton(Say("اشارہ","Hint"),s)) { RememberHint(key); Caption(RoleOf(i),3); }
                for(int j=0;j<3;j++)
                    if(ActionButton(symbols[j],s))
                    {
                        if(j!=i) Mistake(key,RoleOf(j));
                        else if(RecordChange(()=>
                        {
                            State.lessons.Add(key);
                            CompleteHint(key,i.ToString(),retryFor==key);
                            State.checkpoint=i==2?"letter":"intro."+(i+1);
                        })) Caption("✓ "+RoleOf(i),3);
                        return;
                    }
                return;
            }
            FirstContract(s);
        }
    }
}
