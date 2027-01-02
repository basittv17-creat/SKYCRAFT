using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        public enum Page { Home, Destinations, Story, Explore, Profiles, Transit, Journey, Settings, DifficultyChoice }
        public Page View { get; private set; }
        public bool InWorld => !PickingLanguage && (View==Page.Explore || View==Page.Story);
        Vector2 menuScroll;
        public void Home() { localMap=false; listMode=false; View=Page.Home; menuScroll=Vector2.zero; }

        Page PlayMode=>State.storyStarted && !State.freeRoam?Page.Story:Page.Explore;

        void Enter(string region,Page page,bool continuing=false)
        {
            if(!Catalog.Regions.ContainsKey(region??"")) return;
            if(!RecordChange(()=>
            {
                if(!continuing && !string.IsNullOrEmpty(State.activeJob)) ParkJob();
                State.region=region;
                State.freeRoam=page==Page.Explore;
                if(page==Page.Story) State.storyStarted=true;
                if(!State.discoveries.Contains("exploring")) State.discoveries.Add("exploring");
                if(!continuing)
                {
                    State.resumeRegion=region;
                    State.resumeRide=State.resumeCard="";
                    State.resumeJournal=page==Page.Story && !OpeningDue;
                    State.resumeCourse=false;
                }
            })) return;

            DiscardParkedView();
            if(!continuing && (ride || !string.IsNullOrEmpty(riding) || openingSet || course || loadFailed))
            {
                loading=null;
                loadFailed=false;
                ClearYard();
            }
            restoreCourse=false;
            pendingRide=pendingPart=visitingPart=null;
            localMap=listMode=atCounter=contractBoard=storeOpen=ledger=edgePrompt=false;
            inspectionPage=InspectionPage.Journal;
            bookScroll=Vector2.zero;
            reviewGroup=previewJob=-1;
            View=page;
            journal=!continuing && page==Page.Story && !OpeningDue;
        }

        void Menu()
        {
            Rect safe=Screen.safeArea;
            float u=Mathf.Clamp(safe.height/8,38,118);
            var style=new GUIStyle(GUI.skin.button){fontSize=Mathf.RoundToInt(u*.37f*TextScale),wordWrap=true};
            bool Button(string s) => ActionButton(s,style,GUILayout.MinHeight(u));
            if(View==Page.Journey) { TravelScene(safe,u,style); return; }
            if(View==Page.Destinations && !listMode)
            {
                WorldMap(safe,u,style);
                return;
            }
            if(InWorld)
            {
                if(DistrictBusy) { LoadingPanel(safe,u,style); return; }
                if(Opening)
                {
                    if(HudButton(new Rect(safe.x,Screen.height-safe.yMax,u,u),"Ⅱ",style)) SetPaused(true);
                    else OpeningPanel(safe,u,style);
                    return;
                }
                if(salon) { StudioPanel(safe,u,style); return; }
                if(edgePrompt) { EdgePanel(safe,u,style); return; }
                if(Book(safe,u,style)) return;
                if(PhotoPanel(safe,u,style)) return;
                if(localMap) { LocalMap(safe,u,style); return; }
                if(!ExploringLane && HudButton(new Rect(safe.x+u+14,Screen.height-safe.yMax+8,2.3f*u,u),TextFor("map"),style))
                {
                    localMap=true;
                    movement=lookInput=Vector2.zero;
                    walkingTo=false;
                    return;
                }
                if(!ExploringLane) DrawBearing(safe,u);
                Climate();
                Activities(safe,u,style);
                if(!WorkshopAction(safe,u,style)) Talk(safe,u,style);
                RideButtons(safe,u);
                WalkPad();
                CameraPad();
                TapGround();
                if(HudButton(new Rect(safe.x+8,Screen.height-safe.yMax+8,u,u),"Ⅱ",style)) SetPaused(true);
                return;
            }
            if(Title(safe,style)) return;
            bool front=View==Page.Home || View==Page.DifficultyChoice;
            float w=Mathf.Min(safe.width*(front?.49f:.87f),u*9);
            var panel=new Rect(safe.center.x-w*.5f,Screen.height-safe.yMax+8,w,safe.height-16);
            if(front) panel.x=Rtl?safe.xMax-w-10:safe.x+10;
            Fill(panel,Paint.Ink);
            MapInk.Frame(panel);
            GUILayout.BeginArea(panel,GUI.skin.box);
            menuScroll=GUILayout.BeginScrollView(menuScroll);
            Readout("SKYCRAFT",new GUIStyle(style){fontSize=(int)(u*.54f*TextScale)});
            switch(View)
            {
                case Page.Home:
                    SaveStatus(style);
                    if(Button(TextFor("roam"))) BrowseRegions();
                    if(Button(TextFor("story"))) { preferredHelp=Difficulty; View=Page.DifficultyChoice; menuScroll=Vector2.zero; }
                    if((State.storyStarted || State.arrivals.Count>0 || State.receipts.Count>0 || State.discoveries.Contains("exploring"))
                        && Button(TextFor("continue"))) ContinueSession();
                    if(Button(Say("ترتیبات","Settings"))) { View=Page.Settings; menuScroll=Vector2.zero; }
                    if(Button(TextFor("profile")+" "+Number(Slot+1))) View=Page.Profiles;
                    break;
                case Page.DifficultyChoice:
                    if(Button("←")) Home();
                    ChooseHelp(style);
                    break;
                case Page.Settings:
                    if(Button("←")) Home();
                    if(Button(Names[choice>=0 && Codes[choice]==State.locale ? choice :
                        System.Array.IndexOf(Codes,State.locale)])) ShowLanguages();
                    Membership(style);
                    if(Button(Say("والدین • اختیاری اپ ڈیٹ","Parents · Optional updates")))
                        Caption(Say("تمام کھیل آف لائن ہے۔ مفت اپ ڈیٹ کے لیے والدین پلے اسٹور دیکھ سکتے ہیں۔",
                            "All play is offline. A parent can check the Play Store for optional free updates."),5);
                    GraphicsControls(style);
                    ReadingControls(style,u);
                    SoundControls(style,u);
                    ControlsPanel(style,u);
                    break;
                case Page.Destinations:
                    if(Button("←")) LeaveRegions();
                    else if(Button(TextFor("map"))) listMode=false;
                    foreach(var place in Destinations)
                        if(Button(place.Key+"   "+PlaceName(place.Key)+" · "+RegionGuide(RegionNumber(place.Key)))) ChooseTravel(place.Key);
                    break;
                case Page.Transit:
                    TicketPanel(style,u);
                    break;
                case Page.Profiles:
                    if(Button("←")) Home();
                    for(int i=0;i<3;i++)
                        if(Button(TextFor("profile")+" "+Number(i+1)))
                        {
                            if(OpenProfile(i)) Home();
                            else Caption(TextFor(SaveError),4);
                            break;
                        }
                    break;
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
