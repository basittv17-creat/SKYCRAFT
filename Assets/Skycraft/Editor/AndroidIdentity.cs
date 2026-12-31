using UnityEditor;
using UnityEditor.Build;

namespace Skycraft.Editor
{
    internal static class AndroidIdentity
    {
        [InitializeOnLoadMethod]
        static void Schedule() => EditorApplication.delayCall += Apply;

        static void Apply()
        {
            var target = NamedBuildTarget.Android;
            if (PlayerSettings.GetApplicationIdentifier(target) != SkySession.AndroidId)
                PlayerSettings.SetApplicationIdentifier(target, SkySession.AndroidId);
        }
    }
}
