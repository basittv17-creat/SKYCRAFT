using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        // Tier is a local resource ceiling. Only regular play can establish headroom.
        sealed class DeviceProfile
        {
            public int Ram,Available,Threshold,Api,Refresh,Ceiling;
            public bool LowMemory,Wide;
            public long Storage=-1;
            public GraphicsDeviceType Graphics;
            public int Width,Height;

            public void Inspect()
            {
                Width=Screen.width;
                Height=Screen.height;
                Graphics=SystemInfo.graphicsDeviceType;
                Ram=SystemInfo.systemMemorySize;
                Wide=System.IntPtr.Size==8;
                Refresh=Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
                if(Refresh<24 || Refresh>500) Refresh=60;
#if UNITY_ANDROID && !UNITY_EDITOR
                try
                {
                    using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                    using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
                    using var bridge=new AndroidJavaClass("skycraft.com.SkyDevice");
                    long[] state=bridge.CallStatic<long[]>("inspect",activity,Application.persistentDataPath);
                    Api=(int)state[0];
                    if(state[1]>0) Ram=(int)state[1];
                    LowMemory=state[2]!=0;
                    Available=(int)state[3];
                    Threshold=(int)state[4];
                    Storage=state[5];
                    Wide&=state[6]!=0;
                }
                catch(AndroidJavaException) { LowMemory=true; }
#endif
                int memory=LowMemory || Ram<1650?0:Ram<3500?1:Ram<5450?2:Ram<10500?3:4;
                if(Available>0 && Available<Threshold+220) memory=Mathf.Min(memory,1);
                int cpu=SystemInfo.processorCount;
                int compute=cpu<=2?0:!Wide || cpu<=4?1:cpu<8?2:4;
                int texture=SystemInfo.maxTextureSize,shader=SystemInfo.graphicsShaderLevel;
                int gpu=texture<4096 || shader<35?0:!SystemInfo.supportsComputeShaders || shader<45?1:
                    texture<8192?2:texture<16384?3:4;
                int videoRam=SystemInfo.graphicsMemorySize;
                if(videoRam>0 && videoRam<1024) gpu=Mathf.Min(gpu,videoRam<512?0:1);
                if(Graphics==GraphicsDeviceType.OpenGLES3) gpu=Mathf.Min(gpu,2);
                if(Api>0 && Api<26) compute=Mathf.Min(compute,1);
                Ceiling=Mathf.Min(memory,Mathf.Min(compute,gpu));
            }

            public int Pace(int limit)
            {
                // Android presents on a whole number of refresh intervals.
                int intervals=Mathf.Max(1,Mathf.CeilToInt((Refresh-.5f)/limit));
                return Mathf.RoundToInt((float)Refresh/intervals);
            }
        }

        readonly DeviceProfile device=new DeviceProfile();
        static readonly float[] Scales={.6f,.71f,.84f,.95f,1};
        static readonly int[] Rates={30,45,60};
        UniversalRenderPipelineAsset runtimePipeline;
        RenderPipelineAsset originalPipeline;
        int qualityPreference=-1,rateChoice,graphicsSlot=-2;
        int safetyCap=4;
        bool ultraReady,requestGraphics=true;
        float scalePenalty;
        public int DetailTier { get; private set; }
        public static int DetailLevel=>Current?Current.DetailTier:0;
        public float DetailRange { get; private set; }=9;
        int TargetRate=>Rates[rateChoice];
        string ProfileKey=>"sky.graphics."+Slot;
        string LimitKey=>"sky.fps."+Slot;

        void DetectGraphics()
        {
            device.Inspect();
            ultraReady=false;
            stablePlay=0;
            slowWindows=0;
            if(!MemoryGuard && powerLimit==4)
            {
                safetyCap=4;
                decorationCut=0;
                scalePenalty=0;
            }
            requestGraphics=true;
        }

        void GraphicsStep()
        {
            if(graphicsSlot!=Slot)
            {
                graphicsSlot=Slot;
                qualityPreference=Mathf.Clamp(PlayerPrefs.GetInt(ProfileKey,-1),-2,4);
                rateChoice=Mathf.Clamp(PlayerPrefs.GetInt(LimitKey,0),0,2);
                requestGraphics=true;
            }
            if(!requestGraphics) return;
            requestGraphics=false;
            int desire=qualityPreference==-2?0:qualityPreference<0?4:qualityPreference;
            int hardware=Mathf.Min(device.Ceiling,ultraReady?4:3);
            DetailTier=MemoryGuard?0:Mathf.Min(desire,Mathf.Min(hardware,Mathf.Min(powerLimit,safetyCap)));
            DetailRange=9+DetailTier*5;
            int cap=DetailTier<2?30:DetailTier==2?45:60;
            if(criticalHeat || MemoryGuard) cap=24;
            Application.targetFrameRate=device.Pace(Mathf.Min(cap,TargetRate));
            if(!runtimePipeline && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset source)
            {
                // Edit a private runtime copy. Keep the installed renderer intact.
                originalPipeline=QualitySettings.renderPipeline;
                runtimePipeline=Instantiate(source);
                QualitySettings.renderPipeline=runtimePipeline;
            }
            if(!runtimePipeline) return;
            float scale=Scales[DetailTier]-(qualityPreference==-2?.09f:0);
            if((long)device.Width*device.Height>3000000 && DetailTier<3) scale-=.045f;
            runtimePipeline.renderScale=Mathf.Clamp(scale-scalePenalty,.5f,1);
            runtimePipeline.msaaSampleCount=DetailTier>=3?2:1;
            runtimePipeline.shadowDistance=DetailTier<2?0:DetailRange;
        }

        void ReleaseGraphics()
        {
            if(!runtimePipeline) return;
            if(QualitySettings.renderPipeline==runtimePipeline) QualitySettings.renderPipeline=originalPipeline;
            Destroy(runtimePipeline);
            runtimePipeline=null;
        }

        string TierName(int tier)=>tier switch
        {
            -2=>Say("بیٹری کی بچت","Battery saver"),
            -1=>Say("خودکار","Auto"),
            0=>Say("ہلکا","Lite"),
            1=>Say("کم","Low"),
            2=>Say("متوازن","Balanced"),
            3=>Say("اعلیٰ","High"),
            _=>Say("انتہائی","Ultra")
        };

        void GraphicsControls(GUIStyle s)
        {
            Readout(Say("موجودہ گرافکس","Active graphics")+" · "+TierName(DetailTier)+" · "+
                Number(Application.targetFrameRate)+" "+Say("فریم فی سیکنڈ کا ہدف","FPS target"),s);
            PacingReadout(s);
            if(ActionButton(Say("گرافکس کی حد","Quality cap")+" · "+TierName(qualityPreference),s))
            {
                int top=Mathf.Min(device.Ceiling,ultraReady?4:3);
                qualityPreference=qualityPreference>=top?-2:qualityPreference+1;
                PlayerPrefs.SetInt(ProfileKey,qualityPreference);
                requestGraphics=true;
            }
            if(ActionButton(Say("فریم کی حد","FPS cap")+" · "+Number(TargetRate),s))
            {
                rateChoice=(rateChoice+1)%Rates.Length;
                PlayerPrefs.SetInt(LimitKey,rateChoice);
                requestGraphics=true;
            }
            if(ActionButton(Say("خودکار گرافکس بحال کریں","Recalibrate automatic graphics"),s))
            {
                PlayerPrefs.DeleteKey(ProfileKey);
                PlayerPrefs.DeleteKey(LimitKey);
                graphicsSlot=-2;
                DetectGraphics();
            }
        }
    }
}
