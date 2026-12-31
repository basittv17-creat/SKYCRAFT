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
            if(ledger) foreach(string id in State.receipts) GUILayout.Label(id,s);
        }
    }
}