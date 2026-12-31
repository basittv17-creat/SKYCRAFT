using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        readonly struct Stop
        {
            public readonly string Name;
            public readonly Vector3 Point;
            public Stop(string name,float x,float z)
            {
                Name=name;
                Point=new Vector3(x,0,z);
            }
        }

        // Arrival points sit on the path side of the scenery. The list and
        // map share coordinates; switching script never mirrors geography.
        static readonly Stop[][] Highlights={
            new[]{new Stop("Workshop",11,9),new Stop("Cedar bridge",0,12),new Stop("Mehr",6,-4),
                new Stop("Village",-9,-9),new Stop("Airfield",-13,9),new Stop("Science fair",8,1),
                new Stop("Desk",11,13),new Stop("Bench",13,12),new Stop("Rack",8.8f,12)},
            new[]{new Stop("Pier",10,9),new Stop("Warehouse",-12,7),new Stop("Market",0,-8),
                new Stop("Ferry",14,7)},
            new[]{new Stop("Farm",-8,1),new Stop("Station",10,5),new Stop("Train",2,-10),
                new Stop("Mirror bridge",0,12)},
            new[]{new Stop("Observatory",-12,10),new Stop("West track",-9,5),
                new Stop("South turn",1,-13),new Stop("East track",11,5)},
            new[]{new Stop("Boathouse",-10,-16),new Stop("Rock arch",0,8),new Stop("Jetty",-11,-18)},
            new[]{new Stop("Lighthouse",0,10),new Stop("Ice",0,-8),new Stop("Fjord club",-7,6)}
        };

        static readonly string[] Interests={
            "A–D · Workshop · Metal · Wind · Wheels","E–H · Museum · Circuits · Avionics · Cabin",
            "Rail · Farm · Baskets","Buggy park · Stars","Boat · Buoys · Reefs","Lighthouse · Ice · Aurora"
        };
        Vector2 localScroll;
        static int RegionNumber(string id)=>System.Array.IndexOf(RegionOrder,id);
        string PlaceName(string id)=>State.locale=="ur-PK"?UrduPlaces[RegionNumber(id)]:Destinations[id];

        void Pin(Vector3 point)
        {
            int x=Mathf.Clamp(Mathf.RoundToInt(point.x*10)+200,4,396);
            int z=Mathf.Clamp(Mathf.RoundToInt(point.z*10)+200,4,396);
            PlayerPrefs.SetInt(PinKey,z*401+x);
        }

        void MapScenery(Rect area)
        {
            var stops=Highlights[RegionNumber(currentPlace)];
            var club=Project(area,Vector3.zero);
            for(int i=0;i<stops.Length;i++)
            {
                Vector2 at=Project(area,stops[i].Point);
                MapInk.Route(club,at);
                float size=area.height*.064f;
                var icon=new Rect(at.x-size*.5f,at.y-size*.5f,size,size);
                Fill(icon,Paint.Ink);
                MapInk.Frame(icon);
                if(HudButton(icon,Number(i+1))) Pin(stops[i].Point);
            }
            MapInk.Plane(club,area.height*.033f,Paint.Gold);
        }

        void MapTools(Rect field,GUIStyle style,float unit)
        {
            GUILayout.BeginArea(field);
            localScroll=GUILayout.BeginScrollView(localScroll);
            if(ActionButton(TextFor("roam"),style))
            {
                localMap=false;
                listMode=false;
                View=Page.Destinations;
            }
            if(ActionButton(Say("راستہ بھول گیا • کلب","Lost? Return to the club")+" · 0 SC",style))
                BackToClub();
            Readout(TextFor("placePin"),style);
            if(ActionButton(TextFor("clearPin"),style)) PlayerPrefs.DeleteKey(PinKey);
            if(ActionButton("✈ "+Say("کلب","Club"),style)) Pin(Vector3.zero);
            var stops=Highlights[RegionNumber(currentPlace)];
            for(int i=0;i<stops.Length;i++)
            {
                if(ActionButton(Number(i+1)+" · "+stops[i].Name,style)) Pin(stops[i].Point);
            }
            if(ReadPin(out var goalPoint) && Option("tap") && !Flying && !OnWater &&
                ActionButton(Say("نشان تک چلیں","Walk to pin"),style))
            {
                if(PlanWalk(goalPoint)) localMap=false;
                else Caption("→ "+TextFor("placePin"),2);
            }
            Readout(Say("تعلیمی کاؤنٹر","Learning counters"),style);
            for(int group=0;group<8;group++)
            {
                if(!ActionButton((group<4?"W1":"W2")+" · "+Sites[group],style)) continue;
                shelf=group;
                selectedPart=((char)('A'+group))+"01";
                if(riding=="")
                {
                    journal=storeOpen=true;
                    localMap=false;
                    bookScroll=Vector2.zero;
                }
                else Caption(Say("پہلے سواری سے اتریں۔","Leave your ride first."),2);
                break;
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
