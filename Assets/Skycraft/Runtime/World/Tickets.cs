using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        string destination;
        readonly string[] services={"shuttle","bus","train","pickup","van"};
        readonly int[] fares={0,20,40,70,0}, capacities={1,2,4,6,6};
        void ChooseTravel(string id)
        {
            if(id==State.region) { Enter(id,Page.Explore); return; }
            offerIndex=-1;
            destination=id;
            menuScroll=Vector2.zero;
            View=Page.Transit;
        }
        bool RecordChange(System.Action change)
        {
            var snapshot=JsonUtility.ToJson(State);
            change();
            if(Save()) return true;
            State=Progress.Read(snapshot);
            Caption(TextFor(SaveError),4);
            return false;
        }
        void Unload()
        {
            foreach(var id in State.cargo) if(!State.received.Contains(id)) State.received.Add(id);
            State.cargo.Clear();
        }
        void TicketPanel(GUIStyle style,float u)
        {
            if(ActionButton("←",style)) { View=Page.Destinations; return; }
            Readout(Interests[RegionNumber(destination)],style);
            Readout(PlaceName(destination)+" · "+Number(State.credits)+" SC",style);
            int boxes=State.cargo.Count;
            Readout("Cargo "+Number(boxes)+" / 6");
            if(ActionButton(State.ownsVan?"Trade in  +240 SC":"Buy van  −480 SC",style))
            {
                if(State.ownsVan || State.credits>=480)
                    RecordChange(()=>{ State.credits+=State.ownsVan?240:-480; State.ownsVan=!State.ownsVan; });
                else Caption("480 SC",2);
                return;
            }
            if(boxes>0 && ActionButton("Freight → W1  −"+Number(15*boxes)+" SC",style))
            {
                if(State.credits>=15*boxes) RecordChange(()=>{State.credits-=15*boxes; Unload();});
                else Caption("Free shuttle → W1",3);
                return;
            }
            for(int i=0;i<services.Length;i++)
            {
                if(services[i]=="van" && !State.ownsVan) continue;
                if(boxes>capacities[i] && i!=0) continue;
                int fare=fares[i];
                int trips=i==0?Mathf.Max(1,boxes):1;
                int minutes=(Mathf.Abs(RegionNumber(destination)-RegionNumber(State.region))+1)
                    *new[]{8,6,4,5,5}[i]*trips;
                string info=Number(minutes)+" min · "+(i==0 && boxes>1?Number(boxes)+" trips · ":"")+Catalog.Vehicles[services[i]]+" · "+Number(capacities[i])+" boxes · "
                    + Number(fare)+" SC → "+Number(State.credits-fare);
                GUI.enabled=State.credits>=fare;
                if(ActionButton(info,style,GUILayout.MinHeight(u))) offerIndex=i;
                GUI.enabled=true;
                if(offerIndex!=i) continue;
                Readout(PlaceName(destination)+" · "+Number(boxes)+" / "+Number(trips*capacities[i]),style);
                if(ActionButton("✓ "+Say("تصدیق","Confirm")+" · "+Number(fare)+" SC",style))
                {
                    RideTo(destination,i);
                    return;
                }
            }
        }
    }
}