using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        void RememberArrival()
        {
            if (Opening || framing || !walker || owner!=Slot || !Catalog.Regions.ContainsKey(currentPlace)) return;
            var point=walker.transform.position;
            if (!walker.isGrounded || Mathf.Abs(point.x)>19.5f || Mathf.Abs(point.z)>19.5f || point.y<-.1f) return;
            var entry=State.arrivals.Find(x=>x!=null && x.region==currentPlace);
            if(entry==null) State.arrivals.Add(entry=new Progress.Arrival {region=currentPlace});
            entry.point=point;
            entry.heading=bearing;
        }

        void RestoreArrival()
        {
            bearing=0;
            orbitPitch=17;
            zoom=reach=4.6f;
            var entry=State.arrivals.Find(x=>x!=null && x.region==currentPlace);
            if(entry==null) return;
            Vector3 p=entry.point;
            if(!(Mathf.Abs(p.x)<=19.5f && Mathf.Abs(p.z)<=19.5f && p.y>=-.1f && p.y<6)) return;
            walker.enabled=false;
            walker.transform.position=p+Vector3.up*.04f;
            walker.enabled=true;
            bearing=entry.heading;
            walker.transform.rotation=Heading;
        }
    }
}
