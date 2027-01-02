using UnityEngine;

namespace Skycraft.Art
{
    // Meshes and materials belong to the active district. No per-prop duplicates.
    [RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
    public sealed class ScenicForm : MonoBehaviour
    {
        Mesh nearMesh,farMesh;
        MeshFilter surface;
        Transform eye,shade;
        float range;
        bool close;
        float next;
        public void Configure(Camera camera,Paints paints,Mesh detailed,Mesh simple,
            Mesh contact,Vector2 footprint,float switchAt,float groundY)
        {
            eye=camera.transform;
            range=Mathf.Max(1,switchAt);
            nearMesh=detailed;
            farMesh=simple;
            surface=GetComponent<MeshFilter>();
            surface.sharedMesh=farMesh;
            if(footprint.x<=0 || footprint.y<=0) return;
            // Sibling in world coordinates, independent of the object's rotation and scale.
            shade=new GameObject("Contact").transform;
            shade.SetParent(transform.parent,false);
            var p=transform.position;
            shade.position=new Vector3(p.x-.08f,groundY+.009f,p.z+.08f);
            shade.localScale=new Vector3(footprint.x,.006f,footprint.y);
            shade.gameObject.AddComponent<MeshFilter>().sharedMesh=contact;
            shade.gameObject.AddComponent<MeshRenderer>().sharedMaterial=paints.Shared(Paint.Slate);
            shade.gameObject.SetActive(false);
        }

        public void DropDetail()
        {
            nearMesh=farMesh;
            surface.sharedMesh=farMesh;
            if(shade) Destroy(shade.gameObject);
            shade=null;
            enabled=false;
        }

        void LateUpdate()
        {
            if(!eye || Time.time<next) return;
            var session=SkySession.Current;
            next=Time.time+(session && session.DistantAnimationBudget?.46f:.2f);
            float radius=session?session.SceneryRange:range;
            float limit=close?radius*1.15f:radius;
            bool visible=(eye.position-transform.position).sqrMagnitude < limit*limit;
            if(visible==close) return;
            close=visible;
            surface.sharedMesh=close?nearMesh:farMesh;
            if(shade) shade.gameObject.SetActive(close);
        }
        void OnDestroy() { if(shade) Destroy(shade.gameObject); }
    }
}
