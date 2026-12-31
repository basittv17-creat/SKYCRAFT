using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool storeOpen;
        int shelf;
        string selectedPart="A01";
        void WorkshopStore(GUIStyle s)
        {
            if(GUILayout.Button(Say("پرزوں کی دکان","Parts store")+" · "+Number(State.cargo.Count)+"/6",s)) storeOpen=!storeOpen;
            if(!storeOpen) return;
            RackSummary(s);
            if(State.region==Catalog.Home && State.cargo.Count>0 && GUILayout.Button("Unload → Rack",s)) RecordChange(Unload);
            GUILayout.BeginHorizontal();
            if(GUILayout.Button("◀",s)) shelf=(shelf+7)%8;
            GUILayout.Label(((char)('A'+shelf)).ToString(),s);
            if(GUILayout.Button("▶",s)) shelf=(shelf+1)%8;
            GUILayout.EndHorizontal();
            for(int i=1;i<=6;i++)
            {
                string id=((char)('A'+shelf))+"0"+i;
                string status=State.received.Contains(id)?" ✓":State.cargo.Contains(id)?" ▣":"";
                if(GUILayout.Button(id+" "+JournalIndex[id]+status,s)) selectedPart=id;
            }
            string part=selectedPart;
            GUILayout.Label(part+" · "+JournalIndex[part],s);
            InspectModel(part,s);
            if(State.received.Contains(part)) FitPanel(part,s);
            Exhibit(part,s);
            if(State.received.Contains(part) || State.cargo.Contains(part)) return;
            if(!State.lessons.Contains(part)) { GUILayout.Label("→ "+Say("تعلیمی کارڈ","Learning card"),s); return; }
            bool free=part=="A01" || State.receipts.Contains("voucher."+part);
            if(!free && Cards.TryGetValue(part,out var lesson))
            {
                if(PickSample(part,lesson,s,true)) return;
            }
            else if(!free && GUILayout.Button("Voucher · "+JournalIndex[part],s))
                RecordChange(()=>State.receipts.Add("voucher."+part));
            if(GUILayout.Button(free?"Collect · 0 SC":"Order · 30 SC",s))
            {
                if(!free && State.credits<30) { Caption("Voucher",2); return; }
                if(State.region!="W1" && State.cargo.Count>=6) { Caption("→ W1",2); return; }
                RecordChange(()=>{
                    if(!free) State.credits-=30;
                    (State.region=="W1"?State.received:State.cargo).Add(part);
                    State.receipts.Add("order."+part);
                });
            }
        }
    }
}