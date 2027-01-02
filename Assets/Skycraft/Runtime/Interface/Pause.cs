using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool paused,pauseOptions;
        Vector2 pauseScroll;
        float savedScale=1,pausedAt;
        int backFrame=-1;
        Page parkedView;
        bool parkedMap;
        int parkedSlot=-1;
        string parkedRegion;

        void SetPaused(bool hold)
        {
            if(paused==hold) return;
            paused=hold;
            pauseOptions=false;
            pauseScroll=movement=lookInput=Vector2.zero;
            draggingView=touchPending=false;
            EndCaseDrag();
            if(Event.current!=null) GUIUtility.hotControl=0;
            if(hold)
            {
                StopVoice();
                savedScale=Time.timeScale;
                pausedAt=Time.unscaledTime;
                Time.timeScale=0;
                if(synth!=null) synth.Level=synth.MusicLevel=0;
            }
            else
            {
                Time.timeScale=savedScale;
                float duration=Time.unscaledTime-pausedAt;
                expires+=duration;
                speechEnds+=duration;
                if(View==Page.Journey) departed+=duration;
            }
        }

        void PausePanel()
        {
            Rect safe=Screen.safeArea;
            float h=Mathf.Clamp(safe.height/8f,44,112);
            float w=Mathf.Min(safe.width*.88f,safe.height*1.1f);
            var panel=new Rect(safe.center.x-w*.5f,Screen.height-safe.yMax+9,w,safe.height-18);
            Fill(panel,Paint.Ink);
            MapInk.Frame(panel);
            var style=BodyStyle(GUI.skin.button,true);
            GUILayout.BeginArea(panel,GUI.skin.box);
            pauseScroll=GUILayout.BeginScrollView(pauseScroll);
            if(pauseOptions)
            {
                if(ActionButton("← "+Say("توقف","Pause"),style)) { pauseOptions=false; pauseScroll=Vector2.zero; }
                GraphicsControls(style);
                ReadingControls(style,h);
                SoundControls(style,h);
                ControlsPanel(style,h);
            }
            else
            {
                Readout("Ⅱ  "+Say("توقف","Paused")+" · "+PlaceName(State.region),style);
                Readout(RackCounts()+" · "+Number(State.credits)+" SC",style);
                PacingReadout(style);
                if(ActionButton("▶ "+TextFor("continue"),style)) SetPaused(false);
                if(ActionButton(Say("ترتیبات","Settings"),style)) { pauseOptions=true; pauseScroll=Vector2.zero; }
                if(!DistrictBusy && !Opening && !framing && !salon && View!=Page.Journey)
                {
                    if(riding=="" && !course && ActionButton(TextFor(View==Page.Story?"roam":"story"),style))
                    {
                        if(string.IsNullOrEmpty(State.activeJob) || RecordChange(ParkJob))
                        {
                            SetPaused(false);
                            edgePrompt=showTasks=localMap=false;
                            if(View==Page.Story)
                            {
                                journal=false;
                                BrowseRegions(true);
                            }
                            else
                            {
                                preferredHelp=Difficulty;
                                journal=false;
                                View=Page.DifficultyChoice;
                                menuScroll=Vector2.zero;
                            }
                        }
                    }
                    if(riding=="" && ActionButton(Say("ڈائری اور رکے ہوئے کام","Journal and paused jobs"),style))
                    {
                        if(!journal) inspectionPage=InspectionPage.Journal;
                        journal=true;
                        edgePrompt=localMap=showTasks=false;
                        ReleaseFraming();
                        SetPaused(false);
                    }
                    if(ActionButton(TextFor("map"),style) &&
                        (string.IsNullOrEmpty(State.activeJob) || RecordChange(ParkJob)))
                    {
                        journal=edgePrompt=showTasks=false;
                        ReleaseFraming();
                        localMap=true;
                        SetPaused(false);
                    }
                }
                if(ActionButton(Say("محفوظ کریں اور مینو کھولیں","Save and return to menu"),style))
                    ParkView();
                SaveStatus(style);
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void ParkView()
        {
            if(!Save()) return;
            parkedMap=localMap;
            parkedView=View;
            parkedSlot=Slot;
            parkedRegion=State.region;
            SetPaused(false);
            Home();
        }

        void DiscardParkedView()
        {
            if(parkedSlot<0) return;
            parkedSlot=-1;
            if(framing) LeaveCamera();
            if(openingSet || salon || loading!=null)
            {
                loading=null;
                ClearYard();
            }
            journal=atCounter=contractBoard=storeOpen=ledger=false;
            visitingPart=pendingPart=null;
            inspectionPage=InspectionPage.Journal;
            reviewGroup=previewJob=-1;
        }

        void ContinueSession()
        {
            if(parkedSlot==Slot && parkedRegion==State.region && (yard || parkedView==Page.Journey))
            {
                parkedSlot=-1;
                localMap=parkedMap;
                View=parkedView==Page.Journey?PlayMode:parkedView;
                return;
            }
            bool job=!string.IsNullOrEmpty(State.activeJob);
            bool same=State.resumeRegion==State.region;
            bool book=same && State.resumeJournal;
            bool flight=same && State.resumeCourse;
            string part=State.resumeCard,vehicle=State.resumeRide;
            bool opening=PlayMode==Page.Story && OpeningDue;
            Enter(opening?Catalog.Home:State.region,PlayMode,true);
            if(!InWorld || opening) return;
            if(job || book)
            {
                journal=true;
                inspectionPage=InspectionPage.Journal;
                if(!job && Catalog.Parts.ContainsKey(part??"")) FocusInspection(part);
            }
            else if(same && (flight || !string.IsNullOrEmpty(vehicle)))
            {
                restoreCourse=flight;
                pendingRide=vehicle;
                if(!DistrictBusy) ResumeAfterLoad();
            }
        }

        void CloseJournal()
        {
            if(!string.IsNullOrEmpty(State.activeJob) && !RecordChange(ParkJob)) return;
            pendingPart=visitingPart=null;
            journal=atCounter=contractBoard=false;
            previewJob=-1;
            StopVoice();
        }

        void BackFromBook()
        {
            if(pendingPart!=null) { pendingPart=null; return; }
            if(visitingPart!=null) { visitingPart=null; return; }
            if(inspectionPage==InspectionPage.Study)
            {
                if(practiceTopic>=0) practiceTopic=-1;
                else if(comparison>=0) comparison=-1;
                else if(studyVisit!=null) studyVisit=null;
                else if(studyPart!=null) studyPart=null;
                else if(studyGlossary) studyGlossary=false;
                else if(studySummary)
                {
                    if(studyFromAlbum) inspectionPage=InspectionPage.Ending;
                    else OpenStudy();
                }
                else inspectionPage=InspectionPage.Journal;
                bookScroll=Vector2.zero;
                return;
            }
            if(previewJob!=-1) { previewJob=-1; return; }
            if(!string.IsNullOrEmpty(State.activeJob)) { RecordChange(ParkJob); return; }
            if(contractBoard) { contractBoard=false; return; }
            if(reviewGroup>=0) { reviewGroup=-1; return; }
            if(inspectionPage!=InspectionPage.Journal)
            {
                if(inspectionPage==InspectionPage.Stock) storeOpen=false;
                inspectionPage=inspectionPage==InspectionPage.Stock || inspectionPage==InspectionPage.Story?
                    InspectionPage.Checklist:InspectionPage.Journal;
                bookScroll=Vector2.zero;
                return;
            }
            if(ledger) { ledger=false; return; }
            if(storeOpen) { storeOpen=false; return; }
            CloseJournal();
        }

        void BackPressed()
        {
            if(backFrame==Time.frameCount) return;
            backFrame=Time.frameCount;
            if(PickingLanguage)
            {
                int index=System.Array.IndexOf(Codes,State.locale);
                if(Slot>=0 && Readable(index)) { choice=index; choosing=false; }
                return;
            }
            if(paused)
            {
                if(pauseOptions) { pauseOptions=false; pauseScroll=Vector2.zero; }
                else SetPaused(false);
                return;
            }
            if(!string.IsNullOrEmpty(caption) && Time.unscaledTime<expires)
            {
                caption=null;
                StopVoice();
                EndSpeech();
                return;
            }
            if(View==Page.Journey) { SetPaused(true); return; }
            if(!InWorld)
            {
                if(View==Page.Transit)
                {
                    if(offerIndex!=-1) offerIndex=-1;
                    else View=Page.Destinations;
                }
                else if(View==Page.Destinations && listMode) listMode=false;
                else if(View==Page.Destinations) LeaveRegions();
                else if(View!=Page.Home) Home();
                else titleShown=true;
                return;
            }
            if(Opening || DistrictBusy) { SetPaused(true); return; }
            if(salon) { CloseSalon(); return; }
            if(edgePrompt) { edgePrompt=false; return; }
            if(journal) { BackFromBook(); return; }
            if(cleanView) { cleanView=false; return; }
            if(framing)
            {
                if(replaceIndex>=0) replaceIndex=-1;
                else if(browsing) ReturnToCamera();
                else LeaveCamera();
                return;
            }
            if(localMap) { localMap=false; return; }
            if(showTasks) { showTasks=false; ReleaseFraming(); return; }
            SetPaused(true);
        }

        void PollBack()
        {
#if ENABLE_INPUT_SYSTEM
            var keys=UnityEngine.InputSystem.Keyboard.current;
            if(keys!=null && keys.escapeKey.wasPressedThisFrame) BackPressed();
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if(Input.GetKeyDown(KeyCode.Escape)) BackPressed();
#endif
        }
    }
}
