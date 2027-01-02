using UnityEngine;
using Skycraft.Art;
using System.Collections.Generic;

namespace Skycraft.Actors
{
    public sealed partial class ActorRig
    {
        // All articulated shapes are scaled instances of a single unit mesh.
        // The last actor out releases the shared materials and geometry.
        static readonly HashSet<ActorRig> users=new HashSet<ActorRig>();
        static Mesh sphere;
        static Paints paints;
        static int density;
        readonly List<MeshFilter> shapes=new List<MeshFilter>();

        void AcquireRig()
        {
            if(!sphere)
            {
                density=8+SkySession.DetailLevel*3;
                sphere=Surfaces.Oval(Vector3.one,density);
                sphere.UploadMeshData(true);
            }
            paints??=new Paints();
            users.Add(this);
        }

        public static void TrimSharedGeometry()
        {
            if(!sphere || density<=8) return;
            Mesh old=sphere;
            density=8;
            sphere=Surfaces.Oval(Vector3.one,density);
            sphere.UploadMeshData(true);
            foreach(var actor in users)
            {
                if(!actor) continue;
                foreach(var filter in actor.shapes)
                    if(filter) filter.sharedMesh=sphere;
            }
            Destroy(old);
        }

        void OnDestroy()
        {
            shapes.Clear();
            if(!users.Remove(this) || users.Count!=0) return;
            paints?.Dispose();
            paints=null;
            if(sphere) Destroy(sphere);
            sphere=null;
        }
    }
}
