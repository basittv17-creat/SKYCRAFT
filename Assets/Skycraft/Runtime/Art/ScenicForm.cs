using UnityEngine;

namespace Skycraft.Art
{
    [RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
    public sealed class ScenicForm : MonoBehaviour
    {
        Mesh nearMesh,farMesh,shadeMesh;
        MeshFilter surface;
        Transform eye,shade;
        float range;
        bool close;
        float next;
        public void Configure(Camera camera,Paints paints,Paint paint,Mesh detailed,Mesh simple,
            Vector3 footprint,float switchAt,float groundY)
        {
            if(surface!=null) throw new System.InvalidOperationException("Already configured");
            eye=camera.transform;
            range=Mathf.Max(1,switchAt);
            nearMesh=detailed;
            farMesh=simple;
            surface=GetComponent<MeshFilter>();
            surface.sharedMesh=farMesh;
            GetComponent<MeshRenderer>().sharedMaterial=paints.Shared(paint);
            if(footprint.x<=0 || footprint.z<=0) return;
            var shadow=new GameObject("Contact");
            shade=shadow.transform;
            shade.SetParent(transform,false);
            shade.position=new Vector3(transform.position.x,groundY+.008f,transform.position.z);
            shade.rotation=Quaternion.identity;
            shadeMesh=Surfaces.Oval(new Vector3(footprint.x,.006f,footprint.z),12);
            shadow.AddComponent<MeshFilter>().sharedMesh=shadeMesh;
            shadow.AddComponent<MeshRenderer>().sharedMaterial=paints.Shared(Paint.Slate);
        }
        void LateUpdate()
        {
            if(!eye || Time.time<next) return;
            next=Time.time+.2f;
            float limit=close?range*1.15f:range;
            bool visible=(eye.position-transform.position).sqrMagnitude < limit*limit;
            if(visible!=close)
            {
                close=visible;
                surface.sharedMesh=close?nearMesh:farMesh;
            }
            if(shade) shade.gameObject.SetActive(close);
        }
        // Each static prop owns its geometry. Shared paint belongs to the region.
        void OnDestroy()
        {
            if(nearMesh) Destroy(nearMesh);
            if(farMesh && farMesh!=nearMesh) Destroy(farMesh);
            if(shadeMesh) Destroy(shadeMesh);
        }
    }
}
