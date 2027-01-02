using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool localMap, listMode;
        Page mapOrigin=Page.Home;
        bool browseFree;
        void BrowseRegions(bool free=false)
        {
            browseFree=free || View!=Page.Story;
            mapOrigin=InWorld && !DistrictBusy?View:Page.Home;
            localMap=listMode=false;
            menuScroll=movement=lookInput=Vector2.zero;
            walkingTo=touchPending=false;
            View=Page.Destinations;
        }

        void LeaveRegions()
        {
            listMode=false;
            if(mapOrigin==Page.Home || !yard || owner!=Slot || currentPlace!=State.region)
                Home();
            else
            {
                View=mapOrigin;
                localMap=true;
            }
        }

        static readonly string[] RegionOrder={"W1","W2","W3","W4","W5","W6"};
        static readonly string[] UrduPlaces={"قراقرم","ساحلی شہر","سبز وادی","صحرا","مرجان جھیل","شمالی خلیج"};
        static readonly int[] Circuit={0,1,2,5,4,3,0};
        string PinKey => "sky.pin."+Slot+"."+State.region;
        static Vector2 Node(Rect r,int i) =>
            new Vector2(r.x+r.width*((i%3+.5f)/3f),r.y+r.height*(i<3?.23f:.72f));

        static void Fill(Rect area,Paint ink)
        {
            var previous=GUI.color;
            GUI.color=MapInk.Colour(ink);
            GUI.DrawTexture(area,Texture2D.whiteTexture);
            GUI.color=previous;
        }

        void WorldMap(Rect safe,float u,GUIStyle style)
        {
            var bounds=new Rect(safe.x+6,Screen.height-safe.yMax+6,safe.width-12,safe.height-12);
            Fill(bounds,Paint.Ink);
            MapInk.Frame(bounds);
            if(HudButton(new Rect(Rtl?bounds.xMax-u:bounds.x,bounds.y,u,u),"←",style)) { LeaveRegions(); return; }
            if(HudButton(new Rect(Rtl?bounds.x:bounds.xMax-3*u,bounds.y,3*u,u),TextFor("list"),style))
                listMode=true;
            var field=new Rect(bounds.x,bounds.y+u,bounds.width,bounds.height-u);
            for(int i=1;i<Circuit.Length;i++)
                MapInk.Route(Node(field,Circuit[i-1]),Node(field,Circuit[i]));
            var label=new GUIStyle(style){fontSize=Mathf.Min(style.fontSize,(int)(field.width/33*TextScale))};
            float width=field.width*.285f;
            for(int i=0;i<RegionOrder.Length;i++)
            {
                var id=RegionOrder[i];
                var p=Node(field,i);
                float size=Mathf.Min(u*.28f,field.height*.065f);
                MapInk.Marker(p,size);
                if(id==State.region) MapInk.Plane(p+Vector2.right*size*2,size,Paint.Gold);
                string title=PlaceName(id);
                var box=new Rect(p.x-width/2,p.y+4,width,field.height*.23f);
                if(HudButton(box,id+" · "+title+"\n"+RegionGuide(i),label)) { ChooseTravel(id); return; }
            }
        }

        // The current courtyard covers [-20,20] on both ground axes. North is +Z.
        static Vector2 Project(Rect r,Vector3 p) =>
            new Vector2(r.x+r.width*Mathf.InverseLerp(-20,20,p.x),
                        r.y+r.height*Mathf.InverseLerp(20,-20,p.z));

        bool ReadPin(out Vector3 point)
        {
            int key=PlayerPrefs.GetInt(PinKey,-1);
            point=new Vector3((key%401-200)*.1f,0,(key/401-200)*.1f);
            return key>=0 && key<401*401;
        }

        void LocalMap(Rect safe,float u,GUIStyle style)
        {
            float top=Screen.height-safe.yMax;
            float size=Mathf.Min(safe.height-24,safe.width*.61f);
            var area=new Rect(safe.x+10,top+(safe.height-size)/2,size,size);
            Fill(new Rect(safe.x,top,safe.width,safe.height),Paint.Ink);
            Fill(area,Paint.Pine);
            MapInk.Frame(area);
            for(int i=1;i<=5;i++)
            {
                Vector2 edge=Project(area,new Vector3(-2,0,3+i*.55f));
                MapInk.Line(edge,edge+Vector2.right*size*.1f,size*.009f,Paint.Sand);
            }
            Vector2 corner=Project(area,new Vector3(-4,0,10.225f));
            Fill(new Rect(corner.x,corner.y,size*.2f,size*4.45f/40),Paint.Slate);
            if(route==null) return;
            MapScenery(area);
            RoutePanel(area);
            var e=Event.current;
            if(e.type==EventType.MouseDown && area.Contains(e.mousePosition) && e.mousePosition.y<area.yMax-area.height*.095f)
            {
                var uv=Rect.PointToNormalized(area,e.mousePosition);
                int x=Mathf.Clamp(Mathf.RoundToInt(400*uv.x),4,396);
                int z=Mathf.Clamp(Mathf.RoundToInt(400*(1-uv.y)),4,396);
                PlayerPrefs.SetInt(PinKey,z*401+x);
                e.Use();
            }
            Vector2 here=Project(area,walker?walker.transform.position:Vector3.zero);
            if(ReadPin(out var pin))
            {
                var at=Project(area,pin);
                MapInk.Route(here,at);
                MapInk.Marker(at,u*.17f);
            }
            MapInk.Plane(here,u*.21f,Paint.Snow);
            float right=area.xMax+8, width=safe.xMax-right-6;
            if(HudButton(new Rect(right,top+5,width-u,u),"← "+PlaceName(State.region),style)) localMap=false;
            MapTools(new Rect(right,top+u+10,width,safe.height-3*u-18),style,u);
            WeatherPanel(new Rect(right,top+safe.height-2*u,width,.91f*u),style);
        }

        void DrawBearing(Rect safe,float u)
        {
            if(!walker || Option("hideArrow")) return;
            Vector3 pin;
            if(NavigatingBuoys) pin=flags[courseBuoys[stage]];
            else if(walkingTo) pin=goal;
            else if(racing) pin=route.nodes[targetNode];
            else if(!ReadPin(out pin)) return;
            var offset=Quaternion.Inverse(Heading)*(pin-walker.transform.position);
            var flat=new Vector2(offset.x,-offset.z);
            var origin=new Vector2(safe.center.x,Screen.height-safe.yMax+u*.7f);
            if(flat.magnitude>.6f)
            {
                var direction=flat.normalized;
                var tip=origin+direction*u*.45f;
                var wing=new Vector2(-direction.y,direction.x)*u*.13f;
                MapInk.Line(origin,tip,4,Paint.Gold);
                MapInk.Line(tip,tip-direction*u*.17f+wing,4,Paint.Gold);
                MapInk.Line(tip,tip-direction*u*.17f-wing,4,Paint.Gold);
            }
            HudLabel(new Rect(origin.x+u*.5f,origin.y-12,110,32),Number(Mathf.RoundToInt(flat.magnitude))+" "+Say("میٹر","m"));
        }
    }
}
