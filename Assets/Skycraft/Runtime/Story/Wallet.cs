using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool PayOnce(string id,int amount,System.Action extra=null)
        {
            if(State.receipts.Contains(id) || amount<0 || State.credits>int.MaxValue-amount) return false;
            bool ok=RecordChange(()=>{
                State.receipts.Add(id);
                State.credits+=amount;
                extra?.Invoke();
            });
            if(ok) Caption("+"+Number(amount)+" SC",2);
            return ok;
        }
        bool ledger;
        void Wallet(GUIStyle s)
        {
            if(GUILayout.Button(Say("رسیدیں","Receipts")+" · "+Number(State.credits),s)) ledger=!ledger;
            int stars=0;
            foreach(var region in RegionOrder)
            {
                bool first=State.discoveries.Contains(region+".1"), second=State.discoveries.Contains(region+".2");
                if(first || second) stars++;
                if(ledger) GUILayout.Label(region+"  "+(first?"★":"☆")+" "+(second?"★":"☆"),s);
            }
            GUILayout.Label("★ "+Number(stars)+"/6"+(stars>=3?" · Blue plane":"")+(stars==6?" · Scarf":""),s);
            for(int g=0;g<8;g++)
                if(GroupCount(g,State.received)==6 && !State.receipts.Contains("group."+g)
                    && GUILayout.Button("★ "+((char)('A'+g))+" +200 SC",s)) PayOnce("group."+g,200);
            if(State.region!="W1" && GUILayout.Button("Shuttle → W1 · 0 SC",s))
            {
                if(RecordChange(()=>{ Unload(); State.region="W1"; State.vehicle="shuttle"; })) journal=false;
                return;
            }
            if(ledger) foreach(string id in State.receipts) GUILayout.Label(id,s);
        }
    }
}