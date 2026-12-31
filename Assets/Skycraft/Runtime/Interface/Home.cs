using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        public enum Page { Home, Destinations, Story, Explore, Profiles, Transit }
        public Page View { get; private set; }
        public bool InWorld => !PickingLanguage && (View==Page.Explore || View==Page.Story);
        Vector2 menuScroll;
        public void Home() { localMap=false; listMode=false; View=Page.Home; menuScroll=Vector2.zero; }

        void Enter(string region,Page page)
        {
            string prior=State.region;
            bool started=State.storyStarted;
            State.region=region;
            if(page==Page.Story) State.storyStarted=true;
            if(Save()) { View=page; journal=page==Page.Story; }
            else
            {
                State.region=prior;
                State.storyStarted=started;
                Caption(TextFor(SaveError),4);
            }
        }

        void Menu()
        {
            Rect safe=Screen.safeArea;
            float u=Mathf.Clamp(safe.height/8,38,118);
            var style=new GUIStyle(GUI.skin.button){fontSize=Mathf.RoundToInt(u*.37f*TextScale),wordWrap=true};
            bool Button(string s) => ActionButton(s,style,GUILayout.MinHeight(u));
            if(View==Page.Destinations && !listMode)
            {
                WorldMap(safe,u,style);
                return;
            }
            if(InWorld)
            {
                if(Book(safe,u,style)) return;
                if(PhotoPanel(safe,u,style)) return;
                if(localMap) { LocalMap(safe,u,style); return; }
                if(HudButton(new Rect(safe.x+u+14,Screen.height-safe.yMax+8,2.3f*u,u),TextFor("map"),style))
                {
                    localMap=true;
                    movement=lookInput=Vector2.zero;
                    walkingTo=false;
                    return;
                }
                DrawBearing(safe,u);
                Climate();
                Activities(safe,u,style);
                Talk(safe,u,style);
                RideButtons(safe,u);
                WalkPad();
                CameraPad();
                TapGround();
                if(HudButton(new Rect(safe.x+8,Screen.height-safe.yMax+8,u,u),"☰",style)) Home();
                return;
            }
            float w=Mathf.Min(safe.width*.92f,u*9);
            var panel=new Rect(safe.center.x-w*.5f,Screen.height-safe.yMax+8,w,safe.height-16);
            MapInk.Frame(panel);
            GUILayout.BeginArea(panel,GUI.skin.box);
            menuScroll=GUILayout.BeginScrollView(menuScroll);
            Readout("SKYCRAFT",new GUIStyle(style){fontSize=(int)(u*.54f)});
            switch(View)
            {
                case Page.Home:
                    if(Button(TextFor("roam"))) { listMode=false; View=Page.Destinations; }
                    if(Button(TextFor("story"))) Enter(State.storyStarted?State.region:Catalog.Home,Page.Story);
                    if(State.revision>1 && Button(TextFor("continue"))) Enter(State.region,Page.Explore);
                    if(Button(TextFor("profile")+" "+Number(Slot+1))) View=Page.Profiles;
                    if(Button(Names[choice>=0 && Codes[choice]==State.locale ? choice :
                        System.Array.IndexOf(Codes,State.locale)])) ShowLanguages();
                    if(Button("↔ "+Catalog.People[State.actor]) &&
                        RecordChange(()=>State.actor=State.actor=="zara"?"ayaan":"zara")) ClearYard();
                    if(Button((State.companion?"✓ ":"○ ")+"Companion") &&
                        RecordChange(()=>State.companion=!State.companion)) ClearYard();
                    ControlsPanel(style,u);
                    TextScale=GUILayout.HorizontalSlider(TextScale,.85f,1.6f,GUILayout.Height(u*.5f));
                    break;
                case Page.Destinations:
                    if(Button("←")) Home();
                    if(Button(TextFor("map"))) listMode=false;
                    foreach(var place in Destinations)
                        if(Button(place.Key+"   "+place.Value)) ChooseTravel(place.Key);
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
