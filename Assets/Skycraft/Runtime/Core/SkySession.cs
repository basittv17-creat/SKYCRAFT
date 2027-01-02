using UnityEngine;

namespace Skycraft
{
    [DisallowMultipleComponent]
    public sealed partial class SkySession : MonoBehaviour
    {
        public const string AndroidId = "skycraft.com";
        public static SkySession Current { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSession() => Current = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void StartSession()
        {
            if (Current != null) return;
            new GameObject("SKYCRAFT").AddComponent<SkySession>();
        }

        void Awake()
        {
            if (Current != null && Current != this)
            {
                Destroy(this);
                return;
            }
            Current = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 30;
            DetectGraphics();
            Application.lowMemory+=ReduceResidency;
            Screen.orientation = ScreenOrientation.AutoRotation;
            Screen.autorotateToPortrait = Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = Screen.autorotateToLandscapeRight = true;
        }

        void OnDestroy()
        {
            Application.lowMemory-=ReduceResidency;
            if(paused) Time.timeScale=savedScale;
            ReleaseGraphics();
            ReleasePlates();
            StopVoice(true);
            CloseSound();
            ClosePorch();
            ClearText();
            ReleaseCase();
            ClearYard();
            if (Current == this) Current = null;
        }
    }
}
