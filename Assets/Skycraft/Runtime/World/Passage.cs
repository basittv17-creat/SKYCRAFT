using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        System.Collections.IEnumerator loading;
        bool loadFailed,edgePrompt,edgeHandled;
        string loadStep;
        bool DistrictBusy => loading!=null || loadFailed || !walker ||
            owner!=Slot || DisplayRegion!=currentPlace;

        void StreamDistrict()
        {
            if(loadFailed) return;
            try
            {
                loading??=SpawnYard();
                if(!loading.MoveNext()) loading=null;
            }
            catch(System.Exception ex)
            {
                Debug.LogWarning("District unavailable · "+ex.GetType().Name);
                loading=null;
                ClearYard();
                loadFailed=true;
            }
        }

        void LoadingPanel(Rect safe,float u,GUIStyle s)
        {
            var panel=new Rect(safe.x,Screen.height-safe.yMax,safe.width,safe.height);
            Fill(panel,Art.Paint.Ink);
            Art.MapInk.Plane(panel.center-Vector2.up*u*2,u*.8f,Art.Paint.Gold);
            HudLabel(new Rect(panel.x,panel.center.y-u,panel.width,u),
                PlaceName(DisplayRegion)+" · "+(loadFailed?Say("علاقہ کھل نہیں سکا","Couldn't open area"):loadStep),s);
            if(!loadFailed) return;
            if(HudButton(new Rect(panel.center.x-2*u,panel.center.y,4*u,u),Say("دوبارہ کوشش","Retry"),s))
                loadFailed=false;
            if(HudButton(new Rect(panel.center.x-2*u,panel.center.y+1.2f*u,4*u,u),TextFor("roam"),s))
            {
                loadFailed=false;
                if(framing) LeaveCamera();
                View=Page.Destinations;
            }
        }

        void PlaceSafely(Vector3 point)
        {
            walker.enabled=false;
            walker.transform.position=point;
            walker.enabled=true;
            movement=lookInput=Vector2.zero;
            vertical=0;
            walkingTo=false;
        }

        void BackToClub()
        {
            if(ByRail) LeaveTrain();
            else if(Flying) LandClub();
            else if(OnWater) Sail("");
            else if(ride) Mount("");
            edgeHandled=edgePrompt=localMap=framing=journal=false;
            racing=false;
            bearing=0;
            orbitPitch=17;
            PlaceSafely(Vector3.up*.08f);
            walker.transform.rotation=Heading;
            var entry=State.arrivals.Find(a=>a.region==State.region);
            if(entry!=null) { entry.point=Vector3.zero; entry.heading=0; }
            if(!Save()) Caption(TextFor(SaveError),4);
        }

        void AtBoundary()
        {
            Vector3 p=walker.transform.position;
            bool edge;
            if(Flying) edge=p.x*p.x+p.z*p.z>=36*36;
            else if(OnWater) edge=Mathf.Abs(p.x)>44.8f || p.z< -45.8f;
            else
            {
                edge=Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.z))>19.25f;
                p.x=Mathf.Clamp(p.x,-19.3f,19.3f);
                p.z=Mathf.Clamp(p.z,-19.3f,19.3f);
                if(p!=walker.transform.position) PlaceSafely(p);
            }
            if(!edge) { edgeHandled=false; return; }
            if(edgeHandled || course || racing) return;
            edgeHandled=edgePrompt=true;
            walkingTo=false;
            movement=lookInput=Vector2.zero;
        }

        void EdgePanel(Rect safe,float u,GUIStyle s)
        {
            var box=new Rect(safe.center.x-3*u,Screen.height-safe.center.y-2.5f*u,6*u,5*u);
            Fill(box,Art.Paint.Ink);
            GUILayout.BeginArea(box);
            if(ActionButton(Say("یہیں رہیں","Stay here"),s)) edgePrompt=false;
            if(ActionButton(Say("واپس مڑیں","Turn back"),s))
            {
                var p=walker.transform.position;
                bearing=Mathf.Atan2(-p.x,-p.z)*Mathf.Rad2Deg;
                walker.transform.rotation=Heading;
                edgePrompt=false;
            }
            if(ActionButton(TextFor("map"),s))
            {
                edgePrompt=false;
                listMode=false;
                if(framing) LeaveCamera();
                View=Page.Destinations;
            }
            if(ActionButton(Say("کلب واپس","Back to club"),s)) BackToClub();
            GUILayout.EndArea();
        }
    }
}
