using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        string serviceUsed,journeyOrigin;
        float departed;
        int paidFare;
        int offerIndex=-1;
        void RideTo(string place,int service)
        {
            bool exploring=View==Page.Transit?browseFree:View!=Page.Story;
            int cost=fares[service];
            int crates=State.cargo.Count;
            if(State.credits<cost || (service!=0 && crates>capacities[service]) ||
                (services[service]=="van" && !State.ownsVan)) return;
            string origin=State.region,vehicle=services[service];
            string ticket="fare."+State.revision+"."+origin+"."+place+"."+vehicle+"."+cost+"."+crates;
            if(!WalletChange(ticket,-cost,()=>
            {
                State.freeRoam=exploring;
                State.region=place;
                State.vehicle=vehicle=="pickup"?"":vehicle;
                if(!State.discoveries.Contains("exploring")) State.discoveries.Add("exploring");
                if(place==Catalog.Home) Unload();
            })) return;

            DiscardParkedView();
            journeyOrigin=origin;
            serviceUsed=vehicle;
            paidFare=cost;
            offerIndex=-1;
            journal=localMap=atCounter=false;
            ClearYard();
            departed=Time.unscaledTime;
            View=Option("reduce")?PlayMode:Page.Journey;
        }

        void TravelScene(Rect safe,float unit,GUIStyle style)
        {
            float t=Mathf.Clamp01((Time.unscaledTime-departed)/3.2f);
            Rect bounds=new Rect(safe.x,Screen.height-safe.yMax,safe.width,safe.height);
            Fill(bounds,Paint.Ink);
            Rect routeArea=new Rect(bounds.x,bounds.y+unit,bounds.width,bounds.height*.39f);
            Vector2 from=Node(routeArea,RegionNumber(journeyOrigin));
            Vector2 to=Node(routeArea,RegionNumber(State.region));
            MapInk.Route(from,to);
            for(int i=0;i<6;i++)
            {
                var p=Node(routeArea,i);
                MapInk.Marker(p,unit*.14f);
                HudLabel(new Rect(p.x-unit*.5f,p.y,unit,unit*.5f),RegionOrder[i]);
            }
            MapInk.Plane(Vector2.Lerp(from,to,t),unit*.19f,Paint.Gold);
            HudLabel(new Rect(bounds.x,bounds.y,bounds.width,unit),
                PlaceName(journeyOrigin)+" → "+PlaceName(State.region)+" · "+RideName(serviceUsed)+
                " · "+Number(paidFare)+" SC",style);

            Vector2 centre=new Vector2(Mathf.Lerp(bounds.x+.27f*bounds.width,bounds.xMax-.27f*bounds.width,t),
                bounds.y+bounds.height*.7f);
            DrawCoach(centre,unit,serviceUsed,t);
            HudLabel(new Rect(bounds.x,bounds.yMax-unit,bounds.width*.65f,unit),
                Say("استاد رحیم کے ساتھ","With Ustad Rahim"),style);
            if(HudButton(new Rect(bounds.xMax-3.4f*unit,bounds.yMax-unit,2.25f*unit,unit),
                TextFor("continue"),style) || t>=1) View=PlayMode;
        }

        static void DrawCoach(Vector2 c,float u,string service,float t)
        {
            bool rail=service=="train",truck=service=="pickup";
            float length=rail?4.1f:service=="bus"?3.8f:truck?3.2f:2.85f;
            Paint color=service switch
            {
                "train"=>Paint.Sea,"bus"=>Paint.Gold,"pickup"=>Paint.Copper,
                "van"=>Paint.Pine,_=>Paint.Sky
            };
            Vector2 At(float x,float y) => c+new Vector2(x,y)*u;
            void Panel(float x,float y,float w,float h,Paint p) => Fill(new Rect(At(x,y),new Vector2(w*u,h*u)),p);
            float left=-length*.5f;
            Panel(left,-.12f,length,.65f,color);
            Panel(truck?.04f:left,-.78f,truck?1.25f:length-.19f,.68f,color);
            Panel(left,.22f,length,.08f,Paint.Cream);
            if(!truck)
                for(float x=left+.13f;x<.41f;x+=.59f) Panel(x,-.67f,.49f,.42f,Paint.Slate);
            else Panel(left+.14f,-.43f,1.22f,.3f,Paint.Sand);
            float driver=length*.5f-.62f;
            Panel(driver-.3f,-.69f,.62f,.55f,Paint.Ink);
            Panel(driver-.16f,-.58f,.31f,.29f,Paint.Sand);
            Panel(driver-.19f,-.66f,.36f,.1f,Paint.Cream);
            Panel(driver-.12f,-.36f,.24f,.16f,Paint.Snow);
            Panel(driver+.07f,-.51f,.046f,.046f,Paint.Ink);
            int wheels=rail?4:2;
            for(int i=0;i<wheels;i++)
            {
                Vector2 pivot=At(Mathf.Lerp(left+.49f,-left-.49f,i/(wheels-1f)),.52f);
                for(int j=0;j<12;j++)
                {
                    Vector2 rim=pivot+(Vector2)(Quaternion.Euler(0,0,j*30+t*720)*Vector3.right)*u*.21f;
                    MapInk.Line(pivot,rim,.13f*u,j%4==0?Paint.Cream:Paint.Slate);
                }
            }
        }
    }
}
