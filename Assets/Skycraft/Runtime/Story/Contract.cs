using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        void ChestImage()
        {
            var r=GUILayoutUtility.GetRect(120,TouchHeight*1.65f,GUILayout.ExpandWidth(true));
            float w=r.height*.89f;
            var c=r.center;
            var face=new Rect(c.x-w,c.y-.46f*w,2*w,.92f*w);
            Fill(face,Paint.Sea);
            MapInk.Frame(face);
            MapInk.Line(c-new Vector2(w,.21f*w),c+new Vector2(w,-.21f*w),3,Paint.Sand);
            MapInk.Plane(c-new Vector2(.48f*w,-.05f*w),w*.31f,Paint.Cream);
            for(int j=0;j<3;j++)
            {
                Vector2 p=c+new Vector2(.14f+j*.28f,.12f)*w;
                MapInk.Line(p,p+Vector2.right,w*.14f,Paint.Gold);
            }
        }

        void FirstContract(GUIStyle s)
        {
            if(!State.receipts.Contains("grant"))
            {
                Readout(Say("زارا • نیچے پر، تین نقطے اور نیلا صندوق ہے۔ لفافے پر بھی وہی مہر ہے!",
                    "Zara · A wing, three dots and a blue chest. The envelope has the same stamp!"),s);
                ChestImage();
                Readout(Say("رحیم • سفر سے پہلے دیکھو کتنے کریڈٹ بچیں گے۔",
                    "Rahim · How much will you have left after the fare?"),s);
                Readout("600 − 20 = 580 SC    ·    600 − 0 = 600 SC",s);
                if(ActionButton("✉  "+Say("رحیم کا لفافہ کھولیں","Open Rahim’s envelope")+" +600",s) &&
                    PayOnce("grant",600,()=>State.checkpoint="mehr"))
                {
                    Signal(WorldSynth.Cue.Mail);
                    Caption("✉  ✓  +"+Number(600)+" SC",3);
                }
                return;
            }
            if(!State.receipts.Contains("mehr"))
            {
                bool nearby=currentPlace=="W1" && walker &&
                    (walker.transform.position-MehrPoint).sqrMagnitude<10;
                if(!nearby && !atCounter)
                {
                    Readout(Say("زارا • چوک سے مہر تک چلیں یا ان کا کاؤنٹر کھولیں۔",
                        "Zara · Walk across the square to Mehr or open her counter here."),s);
                    if(ActionButton("◎ "+PersonName("mehr"),s))
                    {
                        if(currentPlace=="W1") { Pin(MehrPoint); journal=false; }
                        else RideTo(Catalog.Home,0);
                    }
                    if(ActionButton(Say("کاؤنٹر","Counter"),s)) atCounter=true;
                    return;
                }
                Readout(Say("مہر • ایک صندوق پر دو رسیدیں ہیں۔ صرف رنگ سے فیصلہ نہ کرنا۔",
                    "Mehr · Two receipts for one blue chest. Check more than the colour."),s);
                ChestImage();
                string[] slips={Say("نیلا پر","Blue wing")+" ••",Say("نیلا پر","Blue wing")+" •••",
                    Say("نیلا پرندہ","Blue bird")+" •••"};
                for(int i=0;i<slips.Length;i++)
                {
                    if(!ActionButton(slips[i],s)) continue;
                    if(i!=1) Mistake("slip",Say("نقطے اور شکل دونوں دیکھو۔","Check both shape and count."));
                    else if(RecordChange(()=>{ State.receipts.Add("mehr"); State.checkpoint="north"; }))
                        Caption(Say("اگلا سراغ • شمالی دھات گھر","Next clue · North Metal Works"),4);
                    return;
                }
                return;
            }
            bool received=State.received.Contains("A01");
            bool fitted=State.fitted.Contains("A01");
            bool cargo=State.cargo.Contains("A01");
            bool ordered=AwaitingCollection("A01");
            Readout("A01 · "+JournalIndex["A01"]+" · "+(fitted?"✓ ✓":received?"✓":cargo?"▣":ordered?"→":"◇"),s);
            if(!State.discoveries.Contains("contract.route"))
            {
                Readout(Say("ایان • دو صندوق ساتھ لے جانے کے لیے کیا انتخاب کریں؟",
                    "Ayaan · Which route could carry two boxes together?"),s);
                if(ActionButton(Say("چار پیشکشیں دیکھیں","Compare four offers"),s))
                    OpenOffers();
                if(ActionButton(Say("استاد کی مفت شٹل • دھات گھر","Mentor shuttle · Metal Works")+" · 0 SC",s))
                {
                    if(RecordChange(()=>
                    {
                        State.discoveries.Add("contract.route");
                        State.checkpoint=fitted?"blue.chest":"A01";
                    }) && !fitted && !cargo) FocusCard("A01");
                }
                return;
            }
            if(fitted)
            {
                ChestImage();
                Readout(Say("زارا • ڈھانچے کے اندر بھی نیلا صندوق ہے۔",
                    "Zara · The blue chest appears inside the frame too."),s);
                string next=FirstPending(-1,true);
                if(next!=null && ActionButton("→ "+next+" · "+JournalIndex[next],s)) FocusCard(next);
            }
            else if(cargo)
            {
                if(ActionButton(Say("ریک پر پہنچائیں","Deliver to rack")+" · 0 SC",s))
                {
                    if(State.region==Catalog.Home) RecordChange(Unload);
                    else RideTo(Catalog.Home,0);
                }
            }
            else if(ordered) CollectOrder("A01",s);
            else if(ActionButton(received?Say("باڈی کی جگہ ملائیں","Match the body zone"):
                Say("حنا • ڈھانچہ یا سجاوٹ؟","Hina · Frame or decoration?"),s)) FocusCard("A01");
        }

        bool contractBoard;
        void FocusCard(string id)
        {
            SelectStock(id);
            storeOpen=journal=true;
            bookScroll=Vector2.zero;
        }
    }
}
