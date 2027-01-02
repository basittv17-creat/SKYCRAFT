using UnityEngine;
using System;
using System.IO;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool backgrounded,lostFocus,systemPause,savePending;
        bool restoreCourse,finishingCourse,personalFlight;
        string pendingRide;
        float nextDiskRead;
        bool StorageTight=>device.Storage>=0 && device.Storage<4L*1024*1024;

        void ReadSpace()
        {
            nextDiskRead=Time.realtimeSinceStartup+3;
            device.Storage=-1;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var bridge=new AndroidJavaClass("skycraft.com.SkyDevice");
                device.Storage=bridge.CallStatic<long>("freeBytes",Application.persistentDataPath);
            }
            catch(AndroidJavaException) { device.Storage=-1; }
#else
            try
            {
                string root=Path.GetPathRoot(Application.persistentDataPath);
                if(!string.IsNullOrEmpty(root)) device.Storage=new DriveInfo(root).AvailableFreeSpace;
            }
            catch(Exception e) when(e is IOException || e is ArgumentException || e is UnauthorizedAccessException)
            { device.Storage=-1; }
#endif
        }

        bool RoomFor(long bytes)
        {
            if(StorageTight || Time.realtimeSinceStartup>=nextDiskRead) ReadSpace();
            return device.Storage<0 || device.Storage>=bytes+16384;
        }

        void SaveStatus(GUIStyle style)
        {
            if(Slot<0) return;
            if(savePending || SaveError=="save.write" || SaveError=="save.space")
            {
                Readout(TextFor(SaveError??"save.write"),style);
                if(ActionButton(Say("موجودہ حالت دوبارہ محفوظ کریں","Retry saving current progress"),style))
                {
                    ReadSpace();
                    if(Save()) Caption(Say("موجودہ حالت محفوظ ہے۔","Current progress saved."),3);
                }
            }
            else if(StorageTight)
                Readout(Say("ذخیرہ کم ہے۔ جگہ خالی کریں۔ محفوظ پیش رفت برقرار رہے گی۔",
                    "Storage is low. Free up space on this device. Your existing progress is kept."),style);
            if(Recovered)
                Readout(Say("پچھلی درست نقل سے پیش رفت بحال ہوئی۔","Recovered progress from the last intact copy."),style);
        }

        void CaptureResume()
        {
            // Album previews, travel purchases and inactive profiles must never
            // replace the last playable location with a temporary scene.
            if(walker && owner==Slot && State.region==currentPlace && !framing && InWorld)
            {
                State.resumeRegion=currentPlace;
                State.resumeJournal=journal && !Opening;
                State.resumeCourse=course && Flying && !finishingCourse;
                State.resumeCard=journal && storeOpen?selectedPart:"";
                State.resumeRide=finishingCourse?"":Flying && personalFlight?"custom":riding;
            }
            else if(State.resumeRegion!=State.region)
            {
                State.resumeJournal=State.resumeCourse=false;
                State.resumeRide=State.resumeCard="";
            }
        }

        void ResumeAfterLoad()
        {
            bool training=restoreCourse;
            string vehicle=pendingRide;
            pendingRide=null;
            restoreCourse=false;
            if(State.resumeRegion!=currentPlace || journal || framing || riding!="" || Opening || !walker) return;
            if(training && State.receipts.Contains("inspection")) LaunchClub(true);
            else if(vehicle=="cycle") Mount("cycle");
            else if(vehicle=="train" && currentPlace=="W3" && valleyTrain) BoardTrain();
            else if(vehicle=="buggy" && currentPlace=="W4") BeginDrive(1);
            else if((vehicle=="boat" || vehicle=="ferry") &&
                (currentPlace=="W2" || currentPlace=="W5" || currentPlace=="W6")) Sail(vehicle);
            else if(vehicle=="club") LaunchClub();
            else if(vehicle=="custom" && State.firstFlight) LaunchClub(true,true);
        }

        void Checkpoint()
        {
            if(Slot<0) return;
            savePending=!Save();
            try { PlayerPrefs.Save(); }
            catch(PlayerPrefsException) { Caption(TextFor("save.write"),4); }
        }

        void ChangeFocus()
        {
            if(Current!=this) return;
            bool sleep=lostFocus || systemPause;
            if(sleep==backgrounded) return;
            backgrounded=sleep;
            if(sleep)
            {
                if(InWorld || View==Page.Journey) SetPaused(true);
                movement=lookInput=Vector2.zero;
                StopVoice(true);
                if(channel) channel.Pause();
                Checkpoint();
                ReleaseCase();
                ClearText();
                return;
            }

            // No movement or elapsed challenge time is charged while suspended.
            nextPowerPoll=nextHeadroom=0;
            loadingDelay=Time.realtimeSinceStartup+3;
            requestGraphics=true;
            soundUnavailable=false;
            if(channel)
            {
                channel.UnPause();
                if(!channel.isPlaying) channel.Play();
            }
            ReadSpace();
            if(savePending) Checkpoint();
            if(savePending && !paused) Caption(TextFor(SaveError),5);
        }

        void OnApplicationPause(bool hold) { systemPause=hold; ChangeFocus(); }
        void OnApplicationFocus(bool focus) { lostFocus=!focus; ChangeFocus(); }
        void OnApplicationQuit()
        {
            if(Current==this && (!backgrounded || savePending)) Checkpoint();
        }
    }
}
