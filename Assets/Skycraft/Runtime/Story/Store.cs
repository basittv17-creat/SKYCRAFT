using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool storeOpen;
        int shelf;
        string selectedPart="A01";
        string pendingPart;
        int pendingSlot;
        long pendingRevision;

        static int StoreSample(string part)=>EnglishCards[part].Second?1:0;

        void SelectStock(string id)
        {
            pendingPart=null;
            visitingPart=null;
            selectedPart=id;
            shelf=id[0]-'A';
        }

        bool AwaitingCollection(string id)=>State.receipts.Contains("order."+id) &&
            !State.received.Contains(id) && !State.cargo.Contains(id);

        // Recover an already paid order without replaying the sale, charging
        // a second time, or silently exceeding the six-crate carrying limit.
        void CollectOrder(string id,GUIStyle style)
        {
            bool home=State.region==Catalog.Home;
            if(!home && State.cargo.Count>=6)
            {
                Readout(Say("پہلے سامان ریک پر بھیجیں۔","Deliver cargo to the rack first."),style);
                return;
            }
            string target=home?Say("ریک","Rack"):Say("سامان","Cargo");
            if(ActionButton("✓ "+id+" → "+target+" · 0 SC",style) && AwaitingCollection(id))
                RecordChange(()=>PlaceOrder(id,home));
        }

        void PlaceOrder(string id,bool home)
        {
            if(!home) { State.cargo.Add(id); return; }
            State.received.Add(id);
            if(!State.receipts.Contains("rack."+id)) State.receipts.Add("rack."+id);
        }

        void WorkshopStore(GUIStyle s)
        {
            if(ActionButton(Say("پرزوں کی دکان","Parts store")+" · "+Number(State.cargo.Count)+"/6",s))
            {
                pendingPart=null;
                visitingPart=null;
                storeOpen=!storeOpen;
            }
            if(!storeOpen) return;
            RackSummary(s);
            if(State.cargo.Count>0)
            {
                Readout(Say("سامان","Cargo")+" · "+string.Join(", ",State.cargo),s);
                if(ActionButton(Say("ریک پر پہنچائیں","Deliver to rack")+" · 0 SC",s))
                {
                    pendingPart=null;
                    if(State.region==Catalog.Home) RecordChange(Unload);
                    else RideTo(Catalog.Home,0);
                    return;
                }
            }
            GUILayout.BeginHorizontal();
            if(ActionButton("◀",s)) SelectStock(((char)('A'+(shelf+7)%8))+"01");
            Readout(((char)('A'+shelf))+" · "+Say("موصول","Received")+" "+Number(GroupCount(shelf,State.received))+"/6 · "+
                Say("نصب","Fitted")+" "+Number(GroupCount(shelf,State.fitted))+"/6",s);
            if(ActionButton("▶",s)) SelectStock(((char)('A'+(shelf+1)%8))+"01");
            GUILayout.EndHorizontal();
            for(int i=1;i<=6;i++)
            {
                string id=((char)('A'+shelf))+"0"+i;
                string status=State.fitted.Contains(id)?" ✓✓":State.received.Contains(id)?" ✓":
                    State.cargo.Contains(id)?" ▣":AwaitingCollection(id)?" → 0 SC":State.receipts.Contains("voucher."+id)?" · 0 SC":"";
                if(ActionButton(id+" "+JournalIndex[id]+status,s)) SelectStock(id);
            }
            string part=selectedPart;
            Readout(part+" · "+JournalIndex[part],s);
            VisitorPanel(part,s);
            InspectModel(part,s);
            if(State.received.Contains(part))
            {
                Readout(State.fitted.Contains(part)?Say("نصب","Fitted"):Say("ریک پر موجود","On the rack"),s);
                FitPanel(part,s);
            }
            Exhibit(part,s);
            if(State.received.Contains(part)) return;
            if(State.cargo.Contains(part))
            {
                Readout(Say("صندوق میں ہے۔ ریک پر پہنچائیں۔","In cargo. Deliver to the rack to fit it."),s);
                return;
            }
            if(AwaitingCollection(part)) { CollectOrder(part,s); return; }
            if(!State.lessons.Contains(part))
            {
                Readout("→ "+Say("پہلے تعلیمی کارڈ مکمل کریں۔","Complete the learning card first."),s);
                return;
            }
            OrderPanel(part,s);
        }

        void OrderPanel(string part,GUIStyle s)
        {
            if(State.receipts.Contains("order."+part)) return;
            bool home=State.region==Catalog.Home;
            bool voucher=State.receipts.Contains("voucher."+part);
            int fee=part=="A01" || voucher?0:30;
            if(pendingSlot!=Slot || pendingRevision!=State.revision || pendingPart!=part)
                pendingPart=null;
            if(voucher) Readout("✓ "+Say("واؤچر صرف اسی پرزے کے لیے","Voucher for this part only")+" · "+part,s);
            if(fee>0)
            {
                if(PickSample(part,StoreSample(part),s,true)) return;
            }
            int used=home?State.received.Count:State.cargo.Count;
            int capacity=home?48:6;
            string destination=home?Say("ریک","Rack"):Say("سامان","Cargo");
            Readout(part+" · "+Number(fee)+" SC · "+destination+" "+Number(used)+"/"+Number(capacity),s);
            if(used>=capacity)
            {
                Readout(Say("پہلے سامان ریک پر بھیجیں۔","Deliver cargo to the rack first."),s);
                return;
            }
            if(State.credits<fee)
            {
                Readout(Number(State.credits)+" SC · "+Say("مفت واؤچر کا سوال حل کریں۔","Use the free voucher question above."),s);
                return;
            }
            Readout(Number(State.credits)+" → "+Number(State.credits-fee)+" SC · "+
                destination+" → "+Number(used+1)+"/"+Number(capacity),s);
            int group=part[0]-'A';
            bool completesGroup=home && GroupCount(group,State.received)==5 &&
                !State.receipts.Contains("group."+group) && State.credits-fee<=int.MaxValue-200;
            if(completesGroup)
                Readout(Say("گروپ کا انعام","Group reward")+" +200 SC → "+Number(State.credits-fee+200)+" SC",s);
            if(pendingPart==null)
            {
                if(ActionButton(Say("آرڈر دیکھیں","Review order")+" · "+part,s))
                {
                    pendingSlot=Slot;
                    pendingRevision=State.revision;
                    pendingPart=part;
                }
                return;
            }
            if(ActionButton(Say("واپس","Cancel order"),s)) { pendingPart=null; return; }
            if(!ActionButton(Say("تصدیق","Confirm")+" · "+part+" · "+Number(fee)+" SC",s)) return;
            pendingPart=null;
            if(WalletChange("order."+part,-fee,()=>PlaceOrder(part,home)) && !completesGroup) Caption("✓ "+part+" → "+destination,3);
        }
    }
}
