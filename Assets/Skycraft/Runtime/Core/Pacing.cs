using UnityEngine;
using System;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        readonly FrameTiming[] latestTiming=new FrameTiming[1];
        float nextPowerPoll,nextHeadroom,frameWindow,stablePlay,changeAfter,loadingDelay;
        float cpuMean,gpuMean,slowFraction,measuredRate,thermalForecast;
        int observed,lateFrames,slowWindows,heat,decorationCut,oldCollections,allocatedSpikes;
        int powerLimit=4;
        long previousHeap;
        bool savingPower,criticalHeat;
        float effectsAt;
        bool LightEffects=>decorationCut>0 || DetailTier<=1;
        public bool DistantAnimationBudget=>LightEffects;
        public float SceneryRange=>DetailRange*(decorationCut==0?1:.68f);
        string Adjustment=>MemoryGuard?Say("میموری کی بچت","Memory protection"):
            heat>=2?Say("حرارت کم کی جا رہی ہے","Cooling down"):
            savingPower?Say("بیٹری کی بچت","Power saving"):
            decorationCut>0 || scalePenalty>0 || safetyCap<4?Say("فریم کے مطابق منظر","Adjusted for frame pacing"):"";

        void PollPower(float now)
        {
            if(now<nextPowerPoll) return;
            nextPowerPoll=now+4;
            bool conserve=SystemInfo.batteryStatus==BatteryStatus.Discharging &&
                SystemInfo.batteryLevel>=0 && SystemInfo.batteryLevel<.14f;
            int status=0;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
                using var bridge=new AndroidJavaClass("skycraft.com.SkyDevice");
                bool forecast=now>=nextHeadroom;
                if(forecast) nextHeadroom=now+15;
                int[] values=bridge.CallStatic<int[]>("pressure",activity,forecast);
                status=values[0];
                conserve|=values[1]!=0;
                if(values[2]!=0 && !MemoryGuard) ReduceResidency();
                if(forecast) thermalForecast=Math.Max(0,values[3])*.001f;
                if(thermalForecast>=.94f) status=Math.Max(status,3);
                else if(thermalForecast>=.8f) status=Math.Max(status,2);
            }
            catch(AndroidJavaException) { /* Frame pacing remains available without the OS service. */ }
#endif
            bool emergency=status>=4;
            int cap=emergency?0:status>=3 || conserve?1:status>=2?2:4;
            if(emergency!=criticalHeat || cap!=powerLimit)
            {
                if(cap<powerLimit)
                {
                    decorationCut=1;
                    safetyCap=Math.Min(safetyCap,cap);
                    changeAfter=now+15;
                }
                stablePlay=0;
                requestGraphics=true;
            }
            powerLimit=cap;
            heat=status;
            savingPower=conserve;
            criticalHeat=emergency;
        }

        void SampleFrames()
        {
            float now=Time.realtimeSinceStartup;
            PollPower(now);
            if(!InWorld || DistrictBusy || paused || framing || localMap || journal || Opening || salon)
            {
                if(loading!=null) loadingDelay=now+3;
                frameWindow=0;
                observed=lateFrames=allocatedSpikes=0;
                return;
            }
            float dt=Time.unscaledDeltaTime;
            if(dt<=0 || dt>.5f || now<loadingDelay) return;
            int target=Mathf.Max(1,Application.targetFrameRate);
            float limit=1000f/target;
            if(FrameTimingManager.IsFeatureEnabled())
            {
                FrameTimingManager.CaptureFrameTimings();
                if(FrameTimingManager.GetLatestTimings(1,latestTiming)>0)
                {
                    var frame=latestTiming[0];
                    float main=(float)(frame.cpuMainThreadFrameTime-frame.cpuMainThreadPresentWaitTime);
                    float cpu=Math.Max(main,(float)frame.cpuRenderThreadFrameTime);
                    if(cpu>0 && cpu<500) cpuMean=Mathf.Lerp(cpuMean,cpu,.075f);
                    float gpu=(float)frame.gpuFrameTime;
                    if(gpu>0 && gpu<500) gpuMean=Mathf.Lerp(gpuMean,gpu,.075f);
                }
            }
            observed++;
            frameWindow+=dt;
            if(dt*1000>limit*1.28f) lateFrames++;
            if((observed&15)==0)
            {
                long heap=GC.GetTotalMemory(false);
                int collections=GC.CollectionCount(0);
                if(previousHeap>0 && (collections!=oldCollections || heap-previousHeap>2097152)) allocatedSpikes++;
                previousHeap=heap;
                oldCollections=collections;
            }
            if(frameWindow<3) return;
            measuredRate=observed/frameWindow;
            slowFraction=(float)lateFrames/observed;
            bool gpuBound=gpuMean>limit*.84f && gpuMean>cpuMean;
            bool busy=slowFraction>.12f || measuredRate<.9f*target || gpuBound || cpuMean>limit*.91f;
            bool comfortable=slowFraction<.035f && measuredRate>.965f*target && gpuMean<limit*.74f &&
                cpuMean<limit*.76f && allocatedSpikes<2 && heat<2 && !savingPower && !MemoryGuard;
            float window=frameWindow;
            bool churn=allocatedSpikes>=3;
            frameWindow=0;
            observed=lateFrames=allocatedSpikes=0;
            slowWindows=busy?slowWindows+1:0;
            stablePlay=comfortable?stablePlay+window:0;
            if(now<changeAfter || MemoryGuard) return;
            if(slowWindows>=2)
            {
                // Reduce background work first. Preserve route timing, collisions,
                // UI resolution, key characters, tutorials and steering throughout.
                if(decorationCut==0) decorationCut=1;
                else if((gpuBound || gpuMean==0) && !churn && scalePenalty<.15f)
                    scalePenalty=Math.Min(.15f,scalePenalty+.05f);
                else if(DetailTier>0) safetyCap=DetailTier-1;
                else scalePenalty=.15f;
                slowWindows=0;
                changeAfter=now+10;
                requestGraphics=true;
            }
            else if(stablePlay>=45)
            {
                if(safetyCap<device.Ceiling && safetyCap<powerLimit) safetyCap++;
                else if(scalePenalty>0) scalePenalty=Math.Max(0,scalePenalty-.05f);
                else if(decorationCut!=0) decorationCut=0;
                else if(!ultraReady && device.Ceiling==4 && DetailTier==3 && target>=59 &&
                    gpuMean>0 && cpuMean>0 && stablePlay>=90) ultraReady=true;
                else return;
                requestGraphics=true;
                changeAfter=now+20;
                stablePlay=0;
            }
        }

        void PacingReadout(GUIStyle s)
        {
            if(!string.IsNullOrEmpty(Adjustment)) Readout("◈ "+Adjustment,s);
            if(measuredRate>0)
                Readout(Say("حالیہ کھیل","Recent play")+" · "+Number(Mathf.RoundToInt(measuredRate))+
                    " "+Say("فریم فی سیکنڈ","FPS")+" · "+Number(Mathf.RoundToInt(slowFraction*100))+"% "+Say("سست فریم","slow frames"),s);
        }
    }
}
