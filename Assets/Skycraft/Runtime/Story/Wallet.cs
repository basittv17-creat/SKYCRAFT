using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        // A single save may include a fare, a delivery and several group awards.
        bool CanPost(string id,int delta)
        {
            long next=(long)State.credits+delta;
            return !string.IsNullOrWhiteSpace(id) && !State.receipts.Contains(id) &&
                next>=0 && next<=int.MaxValue;
        }

        void PostEntry(string id,int delta)
        {
            int next=checked(State.credits+delta);
            State.transactions.Add(new Progress.WalletEntry {
                id=id, before=State.credits, delta=delta, after=next
            });
            State.receipts.Add(id);
            State.credits=next;
        }

        bool WalletChange(string id,int delta,System.Action apply=null)
        {
            if(!CanPost(id,delta)) return false;
            return RecordChange(()=>{
                PostEntry(id,delta);
                apply?.Invoke();
            });
        }

        bool GroupDue(int group)=>GroupCount(group,State.received)==6 && CanPost("group."+group,200);

        void PostGroupRewards()
        {
            if(State.received.Count<6) return;
            for(int group=0;group<8;group++)
                if(GroupDue(group)) PostEntry("group."+group,200);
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
                case "flight" when id=="flight.medal": return Say("وقت کا تمغہ","30s flight medal");
                case "inspection": return Say("ورچوئل معائنہ","Virtual inspection");
                case "mehr": return PersonName("mehr")+" · "+Say("تعلیمی مہر","Lesson stamp");
                case "rack" when fields.Length==2: return Say("ریک پر موجود","On the rack")+" · "+fields[1];
                case "voucher" when fields.Length==2: return Say("واؤچر مل گیا","Voucher earned")+" · "+fields[1];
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
                    if(Catalog.Vehicles.ContainsKey(fields[4]) && Catalog.Regions.ContainsKey(fields[2])
                        && Catalog.Regions.ContainsKey(fields[3]))
                        return PlaceName(fields[2])+" → "+PlaceName(fields[3])+" · "+RideName(fields[4])+" · ▣ "+fields[6];
                    break;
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
                if(!posted.Contains(id)) Readout(ReceiptTitle(id),s);
            foreach(string region in RegionOrder)
                for(int i=1;i<=2;i++)
                {
                    string key=region+"."+i;
                    if(State.discoveries.Contains(key) && !posted.Contains("activity."+key))
                        Readout(Say("سرگرمی","Activity")+" · "+key+" · +50 SC",s);
                }
        }
        bool stickerBook;
        string StickerName(int id)=>id switch {
            0=>Say("چوٹی","Peak"),1=>Say("پتنگ","Kite"),
            2=>Say("کشتی","Boat"),3=>Say("گھڑی","Clock"),
            4=>Say("پل","Bridge"),5=>Say("ٹوکری","Basket"),
            6=>Say("پرچم","Flag"),7=>Say("ستارہ","Star"),
            8=>Say("محراب","Arch"),9=>Say("بوئی","Buoy"),
            10=>Say("مینار","Beacon"),_=>Say("برف","Ice")
        };

        void StickerPair(int region,bool first,bool second)
        {
            var r=GUILayoutUtility.GetRect(100,TouchHeight*1.6f,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            float unit=Mathf.Min(r.height/12,r.width/28);
            for(int j=0;j<2;j++)
            {
                var c=r.center+Vector2.right*((j==0?-1:1)*r.width*.24f);
                var tile=new Rect(c.x-5*unit,c.y-5*unit,10*unit,10*unit);
                bool earned=j==0?first:second;
                Fill(tile,earned?(j==0?Paint.Sea:Paint.Pine):Paint.Slate);
                if(!earned) continue;
                MapInk.Frame(tile);
                void Stroke(float x,float y,float a,float b)
                {
                    MapInk.Line(c+new Vector2(x,y)*unit,c+new Vector2(a,b)*unit,
                        Mathf.Max(2,unit*.52f),Paint.Cream);
                }
                switch(region*2+j)
                {
                    case 0: Stroke(-4,3,0,-3); Stroke(0,-3,4,3); Stroke(-2,0,2,0); break;
                    case 1: Stroke(0,-4,-3,-1); Stroke(-3,-1,0,2); Stroke(0,2,3,-1);
                        Stroke(3,-1,0,-4); Stroke(0,2,1,4); break;
                    case 2: Stroke(-4,1,4,1); Stroke(4,1,2,3); Stroke(2,3,-2,3);
                        Stroke(-2,3,-4,1); Stroke(0,1,0,-4); Stroke(0,-4,3,0); break;
                    case 3: Stroke(-3,-3,3,-3); Stroke(3,-3,3,3); Stroke(3,3,-3,3);
                        Stroke(-3,3,-3,-3); Stroke(0,-2,0,0); Stroke(0,0,2,1); break;
                    case 4: Stroke(-4,0,4,0); Stroke(-3,3,-3,-2); Stroke(3,3,3,-2);
                        Stroke(-3,-2,0,0); Stroke(0,0,3,-2); break;
                    case 5: Stroke(-4,-1,4,-1); Stroke(-4,-1,-2,3); Stroke(4,-1,2,3);
                        Stroke(-2,3,2,3); Stroke(-2,-1,0,-4); Stroke(0,-4,2,-1); break;
                    case 6: Stroke(-2,4,-2,-4); Stroke(-2,-4,4,-2); Stroke(4,-2,-2,0); break;
                    case 7: Stroke(0,-4,2,3); Stroke(2,3,-4,-1); Stroke(-4,-1,4,-1);
                        Stroke(4,-1,-2,3); Stroke(-2,3,0,-4); break;
                    case 8: Stroke(-4,3,-3,-2); Stroke(-3,-2,0,-3); Stroke(0,-3,3,-2);
                        Stroke(3,-2,4,3); Stroke(-4,3,4,3); break;
                    case 9: Stroke(-3,0,3,0); Stroke(-3,0,0,3); Stroke(3,0,0,3);
                        Stroke(0,0,0,-4); Stroke(-1,-3,1,-3); break;
                    case 10: Stroke(-2,4,-1,-2); Stroke(2,4,1,-2); Stroke(-2,-2,2,-2);
                        Stroke(-1,-3,-4,-4); Stroke(1,-3,4,-4); break;
                    case 11: Stroke(0,-4,0,4); Stroke(-4,-2,4,2); Stroke(-4,2,4,-2); break;
                }
            }
        }

        void Wallet(GUIStyle s)
        {
            if(ActionButton(Say("رسیدیں","Receipts")+" · "+Number(State.credits),s)) { ledger=!ledger; walletPage=0; showStamps=false; }
            int stars=TrustedRegions(),activitiesPaid=0;
            Readout(Say("اعتماد","Trust")+" · ★ "+Number(stars)+"/6",s);
            Readout((stars>=3?"✓ ":"☆ ")+Say("تین علاقے • کلب میں نیلا جہاز","Three regions · Blue paint in the club studio"),s);
            Readout((stars==6?"✓ ":"☆ ")+Say("چھ علاقے • یادگاری اسکارف","Six regions · Commemorative scarf"),s);
            if(ActionButton(Say("علاقائی اسٹیکر","Regional stickers"),s)) stickerBook=!stickerBook;
            for(int i=0;i<RegionOrder.Length;i++)
            {
                string region=RegionOrder[i];
                bool first=State.discoveries.Contains(region+".1"),second=State.discoveries.Contains(region+".2");
                if(first) activitiesPaid+=50;
                if(second) activitiesPaid+=50;
                if(stickerBook)
                {
                    Readout((first || second?"★ ":"☆ ")+PlaceName(region),s);
                    StickerPair(i,first,second);
                    Readout((first?"✓ ":"○ ")+StickerName(2*i)+"   "+(second?"✓ ":"○ ")+StickerName(2*i+1),s);
                }
            }
            if(ledger)
                for(int g=0;g<8;g++)
                    Readout(((char)('A'+g))+" · "+Number(GroupCount(g,State.received))+"/6"+
                        (State.receipts.Contains("group."+g)?" ✓ +200 SC":""),s);
            if(State.region!="W1" && ActionButton(RideName("shuttle")+" → W1 · 0 SC",s))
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