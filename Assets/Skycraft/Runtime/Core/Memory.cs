using UnityEngine;
using Skycraft.Art;
using Skycraft.Actors;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        float lightUntil;
        bool trimming;
        bool MemoryGuard=>Time.realtimeSinceStartup<lightUntil;
        int TextBudget=>MemoryGuard?1024*1024:DetailTier<=1?2097152:4194304;

        void ReduceResidency()
        {
            if(trimming || Current!=this) return;
            trimming=true;
            try
            {
                lightUntil=Time.realtimeSinceStartup+180;
                requestGraphics=true;
                safetyCap=0;
                decorationCut=1;
                stablePlay=0;
                ClearText();
                ReleaseCase();
                if(!InWorld) ClosePorch();
                if(yard)
                {
                    // Keep the coarse silhouette and every collider and interaction.
                    foreach(var form in yard.GetComponentsInChildren<ScenicForm>(true))
                        form.DropDetail();
                    if(nearRound && nearRound!=roundMesh) Destroy(nearRound);
                    nearRound=roundMesh;
                }
                ActorRig.TrimSharedGeometry();
                if(Slot<0) return;
                if(Save()) Caption(Say("پیش رفت محفوظ ہے۔ عارضی ہلکے گرافکس فعال ہیں۔",
                    "Progress saved. Using Lite graphics while memory is low."),4);
                else Caption(TextFor(SaveError),5);
            }
            finally { trimming=false; }
        }
    }
}
