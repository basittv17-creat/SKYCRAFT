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
            foreach(var id in State.cargo)
            {
                if(State.received.Contains(id)) continue;
                State.received.Add(id);
                State.receipts.Add("rack."+id);
            }
            State.cargo.Clear();
        }
        void TicketPanel(GUIStyle style,float u)
        {
            if(ActionButton("←",style)) { View=Page.Destinations; return; }
            Readout(Interests[RegionNumber(destination)],style);
            Readout(PlaceName(destination)+" · "+Number(State.credits)+" SC",style);
            int boxes=State.cargo.Count;
            Readout("Cargo "+Number(boxes)+" / 6");
            foreach(string id in State.cargo) Readout("▣ "+id+" · "+JournalIndex[id],style);
            bool sale=State.ownsVan;
            int change=sale?240:-480;
            if(ActionButton(sale?"Trade in  +240 SC":"Buy van  −480 SC",style))
                offerIndex=offerIndex==-2?-1:-2;
            if(offerIndex==-2)
            {
                Readout(Number(State.credits)+" → "+Number((long)State.credits+change)+" SC · 6 "+
                    Say("صندوق","boxes"),style);
                if(sale && boxes>0)
                    Readout(Number(boxes)+" → "+Say("فروخت سے پہلے ریک پر","Rack before sale")+" · 0 SC",style);
                if(ActionButton(Say("تصدیق","Confirm"),style))
                {
                    if((!sale && State.credits<480) || (sale && State.credits>int.MaxValue-240))
                    {
                        Caption("480 SC · "+Say("مفت شٹل","Free shuttle"),3);
                        return;
                    }
                    if(RecordChange(()=>
                    {
                        if(sale)
                        {
                            Unload();
                            if(State.vehicle=="van") State.vehicle="";
                        }
                        State.credits+=change;
                        State.ownsVan=!sale;
                        State.receipts.Add((sale?"sale.":"van.")+State.revision+"."+change+"."+boxes);
                    })) offerIndex=-1;
                    return;
                }
            }
            int freightRate=15*boxes;
            if(boxes>0 && ActionButton("Freight → W1  −"+Number(freightRate)+" SC",style))
                offerIndex=offerIndex==-3?-1:-3;
            if(boxes>0 && offerIndex==-3)
            {
                Readout(Number(boxes)+" × 15 SC · "+Number(State.credits)+" → "+
                    Number(State.credits-freightRate)+" SC",style);
                if(ActionButton(Say("سامان بھیجیں","Dispatch cargo"),style))
                {
                    if(State.credits<freightRate) Caption("Free shuttle → W1",3);
                    else if(RecordChange(()=>
                    {
                        State.credits-=freightRate;
                        State.receipts.Add("freight."+State.revision+"."+freightRate+"."+string.Join(",",State.cargo));
                        Unload();
                    })) offerIndex=-1;
                    return;
                }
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