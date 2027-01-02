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
            if(!Catalog.Regions.ContainsKey(id??"")) return;
            // A new pilot is choosing a starting point, not buying a trip from W1.
            // The map and its accessible list share this decision.
            bool firstLanding=!State.storyStarted && State.arrivals.Count==0 &&
                !State.discoveries.Contains("exploring") && State.cargo.Count==0 &&
                State.received.Count==0 && State.receipts.Count==0;
            if(firstLanding || id==State.region)
            {
                if(!browseFree && mapOrigin==Page.Story && !firstLanding)
                    LeaveRegions();
                else Enter(id,Page.Explore);
                return;
            }
            offerIndex=-1;
            destination=id;
            menuScroll=Vector2.zero;
            View=Page.Transit;
        }
        bool RecordChange(System.Action change)
        {
            var snapshot=JsonUtility.ToJson(State);
            int stampsBefore=State.lessons.Count,visitsBefore=State.discoveries.Count;
            int rackBefore=State.received.Count, balanceBefore=State.credits;
            change();
            // All rack transfers settle with the triggering action, including bulk freight.
            int prior=State.credits;
            if(rackBefore!=State.received.Count || prior<balanceBefore) PostGroupRewards();
            if(Save())
            {
                if(State.lessons.Count>stampsBefore || (visitingPart!=null && State.discoveries.Count>visitsBefore &&
                    State.discoveries.Contains("visit."+visitingPart))) Signal(WorldSynth.Cue.Stamp);
                if(State.credits>prior)
                    Caption(Say("گروپ مکمل","Group complete")+" +"+Number(State.credits-prior)+" SC",3);
                return true;
            }
            State=Progress.Read(snapshot);
            Caption(TextFor(SaveError)+" "+Say("دوبارہ یہی عمل کریں۔","Repeat the action to try again."),5);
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
            Readout(RegionGuide(RegionNumber(destination)),style);
            Readout(PlaceName(destination)+" · "+Number(State.credits)+" SC",style);
            int boxes=State.cargo.Count;
            Readout(Say("سامان","Cargo")+" "+Number(boxes)+" / 6");
            foreach(string id in State.cargo) Readout("▣ "+id+" · "+JournalIndex[id],style);
            bool sale=State.ownsVan;
            int change=sale?240:-480;
            if(ActionButton(sale?Say("وین فروخت کریں","Trade in")+"  +240 SC":Say("وین خریدیں","Buy van")+"  −480 SC",style))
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
                    string trade=(sale?"sale.":"van.")+State.revision+"."+change+"."+boxes;
                    if(WalletChange(trade,change,()=>
                    {
                        if(sale)
                        {
                            Unload();
                            if(State.vehicle=="van") State.vehicle="";
                        }
                        State.ownsVan=!sale;
                    })) offerIndex=-1;
                    return;
                }
            }
            int freightRate=15*boxes;
            if(boxes>0 && ActionButton(Say("سامان کی ترسیل","Freight")+" → W1  −"+Number(freightRate)+" SC",style))
                offerIndex=offerIndex==-3?-1:-3;
            if(boxes>0 && offerIndex==-3)
            {
                Readout(Number(boxes)+" × 15 SC · "+Number(State.credits)+" → "+
                    Number(State.credits-freightRate)+" SC",style);
                if(ActionButton(Say("سامان بھیجیں","Dispatch cargo"),style))
                {
                    if(State.credits<freightRate) Caption(Say("مفت شٹل","Free shuttle")+" → W1",3);
                    else
                    {
                        string freight="freight."+State.revision+"."+freightRate+"."+string.Join(",",State.cargo);
                        if(WalletChange(freight,-freightRate,Unload)) offerIndex=-1;
                    }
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
                string info=Number(minutes)+" "+Say("منٹ","min")+" · "
                    +(i==0 && boxes>1?Number(boxes)+" "+Say("چکر","trips")+" · ":"")
                    +RideName(services[i])+" · "+Number(capacities[i])+" "+Say("صندوق","boxes")+" · "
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