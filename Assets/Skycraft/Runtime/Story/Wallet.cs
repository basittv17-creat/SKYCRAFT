using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        // Apply the balance, unique claim and its gameplay effects in one profile save.
        bool WalletChange(string id,int delta,System.Action apply=null)
        {
            long next=(long)State.credits+delta;
            if(string.IsNullOrWhiteSpace(id) || State.receipts.Contains(id) ||
                next<0 || next>int.MaxValue) return false;
            return RecordChange(()=>{
                State.transactions.Add(new Progress.WalletEntry {
                    id=id, before=State.credits, delta=delta, after=(int)next
                });
                State.receipts.Add(id);
                State.credits=(int)next;
                apply?.Invoke();
            });
        }

        bool PayOnce(string id,int amount,System.Action extra=null)
        {
            if(amount<0 || !WalletChange(id,amount,extra)) return false;
            Caption("+"+Number(amount)+" SC",2);
            return true;
        }

        bool ledger,showStamps;
        int walletPage;
        const int ReceiptsPerPage=8;

        string ReceiptTitle(string id)
        {
            string[] fields=id.Split('.');
            switch(fields[0])
            {
                case "grant": return Say("رحیم کا تحفہ","Rahim’s grant");
                case "flight": return Say("پہلی پرواز","First flight");
                case "post": return Say("ڈاک کی دوڑ","Postal run");
                case "order" when fields.Length==2:
                    return Say("آرڈر","Order")+" · "+fields[1];
                case "group" when fields.Length==2:
                    if(int.TryParse(fields[1],out int group) && group>=0 && group<8)
                        return Say("گروپ","Group")+" "+(char)('A'+group);
                    break;
                case "job" when fields.Length==2:
                    int n=System.Array.IndexOf(offers,fields[1]);
                    if(n>=0) return JobTitle(n);
                    break;
                case "activity" when fields.Length==3:
                    return Say("سرگرمی","Activity")+" · "+fields[1]+" · "+fields[2];
                case "fare" when fields.Length==7:
                    return fields[2]+" → "+fields[3]+" · "+fields[4]+" · ▣ "+fields[6];
                case "freight" when fields.Length==4:
                    return Say("سامان کی ترسیل","Freight")+" · "+fields[3];
                case "sale": return Say("وین کی فروخت","Van trade-in");
                case "van": return Say("وین کی خرید","Van purchase");
            }
            return id;
        }

        void ReceiptBook(GUIStyle s)
        {
            var entries=State.transactions;
            int opening=entries.Count==0?State.credits:entries[0].before;
            Readout(Say("ابتدائی رقم","Opening balance")+" · "+Number(opening)+" SC",s);
            int last=Mathf.Max(0,(entries.Count-1)/ReceiptsPerPage);
            walletPage=Mathf.Clamp(walletPage,0,last);
            if(walletPage>0 && ActionButton(Say("نئی رسیدیں","Newer receipts"),s)) walletPage--;
            int start=entries.Count-1-walletPage*ReceiptsPerPage;
            for(int i=start;i>=0 && i>start-ReceiptsPerPage;i--)
            {
                var e=entries[i];
                Readout("#"+Number(i+1)+" · "+ReceiptTitle(e.id),s);
                string sign=e.delta<0?"−":"+";
                Readout(Number(e.before)+" "+sign+" "+Number(System.Math.Abs((long)e.delta))+
                    " → "+Number(e.after)+" SC",s);
            }
            if(walletPage<last && ActionButton(Say("پرانی رسیدیں","Older receipts"),s)) walletPage++;
            if(ActionButton(Say("پچھلی رسیدیں اور مہریں","Legacy receipts and stamps"),s))
                showStamps=!showStamps;
            if(!showStamps) return;
            var posted=new System.Collections.Generic.HashSet<string>();
            foreach(var e in entries) posted.Add(e.id);
            foreach(string id in State.receipts)
                if(!posted.Contains(id)) Readout(id,s);
            foreach(string region in RegionOrder)
                for(int i=1;i<=2;i++)
                {
                    string key=region+"."+i;
                    if(State.discoveries.Contains(key) && !posted.Contains("activity."+key))
                        Readout(Say("سرگرمی","Activity")+" · "+key+" · +50 SC",s);
                }
        }
        void Wallet(GUIStyle s)
        {
            if(ActionButton(Say("رسیدیں","Receipts")+" · "+Number(State.credits),s)) { ledger=!ledger; walletPage=0; showStamps=false; }
            int stars=0,activitiesPaid=0;
            foreach(var region in RegionOrder)
            {
                bool first=State.discoveries.Contains(region+".1"), second=State.discoveries.Contains(region+".2");
                if(first || second) stars++;
                if(first) activitiesPaid+=50;
                if(second) activitiesPaid+=50;
                if(ledger) Readout(region+"  "+(first?"★":"☆")+" "+(second?"★":"☆"),s);
            }
            Readout("★ "+Number(stars)+"/6"+(stars>=3?" · Blue plane":"")+(stars==6?" · Scarf":""),s);
            for(int g=0;g<8;g++)
                if(GroupCount(g,State.received)==6 && !State.receipts.Contains("group."+g)
                    && ActionButton("★ "+((char)('A'+g))+" +200 SC",s)) PayOnce("group."+g,200);
            if(State.region!="W1" && ActionButton("Shuttle → W1 · 0 SC",s))
            {
                RideTo("W1",0);
                return;
            }
            if(ledger)
            {
                Readout(Say("آزاد سرگرمیوں کی کل آمدنی","Lifetime activity rewards")+" · "+
                    Number(activitiesPaid)+" / 600 SC",s);
                ReceiptBook(s);
            }
        }
    }
}