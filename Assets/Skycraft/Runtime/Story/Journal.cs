using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool journal;
        Vector2 bookScroll;
        string Say(string ur,string en)=>State.locale=="ur-PK"?ur:en;
        bool Book(Rect safe,float u,GUIStyle style)
        {
            if(localMap || framing || riding!="") return false;
            if(!journal)
            {
                if(!HudButton(new Rect(safe.x+12,Screen.height-safe.yMax+2.05f*u,2*u,.8f*u),Say("ڈائری","Journal"))) return false;
                atCounter=false;
                journal=true;
                movement=lookInput=Vector2.zero;
                walkingTo=false;
            }
            var pane=new Rect(safe.x+safe.width*.07f,Screen.height-safe.yMax+8,safe.width*.86f,safe.height-16);
            Fill(pane,Art.Paint.Ink);
            GUILayout.BeginArea(pane,GUI.skin.box);
            GUILayout.BeginHorizontal();
            void CloseBook() { if(ActionButton("←",style,GUILayout.Width(u))) journal=atCounter=false; }
            if(!Rtl) CloseBook();
            Readout("SKYCRAFT   "+Number(State.received.Count)+"/48    "+Number(State.credits)+" SC",style);
            if(Rtl) CloseBook();
            GUILayout.EndHorizontal();
            bookScroll=GUILayout.BeginScrollView(bookScroll);
            Membership(style);
            if(atCounter) Counter(style);
            if(State.firstFlight)
            {
                Readout(Say("ہماری پہلی پرواز","Our first flight")+" · 48/48 · ★★★",style);
                foreach(var person in Catalog.People) Readout("✓ "+person.Value);
                Readout("SKYCRAFT · "+Say("قراقرم فلائٹ کلب","Karakoram Flight Club"),style);
                if(!State.receipts.Contains("flight") && ActionButton("+300 SC",style)) PayOnce("flight",300);
                if(walker && ActionButton(Say("دوبارہ پرواز","Replay flight"),style)) { journal=false; LaunchClub(true); }
            }
            if(!State.storyStarted || OpeningDue)
            {
                if(ActionButton(TextFor("story"),style))
                {
                    preferredHelp=Difficulty;
                    journal=false;
                    View=Page.DifficultyChoice;
                    menuScroll=Vector2.zero;
                }
            }
            else StoryPage(style);
            if(State.storyStarted && State.receipts.Contains("mehr")) Mystery(style);
            WorkshopStore(style);
            Inspection(style);
            Wallet(style);
            JobBoard(style);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            return true;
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
                if(ActionButton(Say("اشارہ","Hint"),s)) Caption(RoleOf(i),3);
                for(int j=0;j<3;j++)
                    if(ActionButton(symbols[j],s))
                    {
                        if(j!=i) Mistake(key,RoleOf(j));
                        else if(RecordChange(()=>
                        {
                            State.lessons.Add(key);
                            State.checkpoint=i==2?"letter":"intro."+(i+1);
                        })) Caption("✓ "+RoleOf(i),3);
                        return;
                    }
                return;
            }
            if(!State.receipts.Contains("grant"))
            {
                if(ActionButton(Say("رحیم کا لفافہ کھولیں","Open Rahim’s envelope")+" +600",s))
                    PayOnce("grant",600);
                return;
            }
            if(!State.receipts.Contains("mehr"))
            {
                Readout(Say("مہر: نیلا پر اور تین نقطے ملاؤ۔","Mehr: Find the blue wing with three dots."),s);
                foreach(string card in new[]{"Blue wing ••","Blue wing •••","Blue bird •••"})
                    if(ActionButton(card,s))
                    {
                        if(card=="Blue wing •••") RecordChange(()=>State.receipts.Add("mehr"));
                        else Caption(Say("نقطے اور شکل دونوں دیکھو۔","Check both shape and count."),3);
                        return;
                    }
                return;
            }
            Readout("A01 · "+JournalIndex["A01"]+(State.received.Contains("A01")?" ✓":" → W1"),s);
        }
    }
}