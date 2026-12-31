using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        // Stable profile keys, independent of the display language.
        readonly string[] offers={"Study","Delivery","Science fair","Vault of patterns"};
        readonly int[] jobRewards={80,160,200,200};
        int previewJob=-1;

        string JobTitle(int n)=>Say(n switch {
            0=>"مطالعہ",1=>"ترسیل",2=>"سائنس میلہ",_=>"نمونوں کا خزانہ"
        },offers[n]);

        string Briefing(int n)=>n switch {
            0=>Say("رحیم • ہوا سے لفٹ پیدا کرنے والا پرزہ چنو۔","Rahim · Identify the part that generates lift in moving air."),
            1=>Say("مہر • ایک اور دو صندوق ایک ہی سفر میں بھیجو۔","Mehr · Send one box plus two more in a single trip."),
            2=>Say("زارا • عمودی آئینے میں تیر اور نقطہ دیکھو۔","Zara · Reflect the arrow and dot across a vertical mirror."),
            _=>Say("ایان • دہرائی جانے والی تین شکلوں کی قطار مکمل کرو۔","Ayaan · Complete the repeating group of three shapes.")
        };

        void OpenOffers()
        {
            previewJob=-1;
            contractBoard=true;
            bookScroll=Vector2.zero;
        }

        void ParkJob()
        {
            string id=State.activeJob;
            if(!string.IsNullOrEmpty(id) && !State.pausedJobs.Contains(id))
                State.pausedJobs.Add(id);
            State.activeJob="";
        }

        void TakeJob(int n)
        {
            string id=offers[n];
            if(State.receipts.Contains("job."+id)) return;
            if(RecordChange(()=>{
                ParkJob();
                State.pausedJobs.Remove(id);
                State.activeJob=id;
                if(State.receipts.Contains("mehr") && !State.discoveries.Contains("contract.route"))
                    State.discoveries.Add("contract.route");
            }))
            {
                contractBoard=false;
                previewJob=-1;
                bookScroll=Vector2.zero;
            }
        }

        void JobBoard(GUIStyle s)
        {
            int current=System.Array.IndexOf(offers,State.activeJob);
            if(current>=0 && previewJob==-1)
            {
                JobChallenge(current,s);
                return;
            }
            Readout(Say("مہر • پہلے دیکھ لو، فیصلہ بعد میں کرنا۔","Mehr · Look around before deciding."),s);
            for(int i=0;i<offers.Length;i++)
            {
                string id=offers[i];
                if(State.receipts.Contains("job."+id)) { Readout("✓ "+JobTitle(i),s); continue; }
                if(i==current) { Readout("● "+JobTitle(i),s); continue; }
                if(State.pausedJobs.Contains(id) && ActionButton(Say("مفت واپسی","Resume free")+" · "+JobTitle(i)+" · 0 SC",s))
                {
                    TakeJob(i);
                    return;
                }
                if(ActionButton(Say("دیکھیں","Preview")+" · "+JobTitle(i)+" +"+Number(jobRewards[i])+" SC",s))
                    previewJob=i;
                if(previewJob!=i) continue;
                Readout(Briefing(i),s);
                Readout(Say("تقریباً ایک منٹ • خرچ صفر • دوسرا کام یا آزاد سفر بھی چن سکتے ہیں۔",
                    "About one minute · 0 SC · Choose another offer or explore freely."),s);
                if(current>=0) Readout(Say("قبول کرنے پر موجودہ کام رک جائے گا۔","Accepting pauses your current job."),s);
                if(ActionButton(Say("قبول کریں","Accept"),s)) { TakeJob(i); return; }
            }
            if(ActionButton(Say("ابھی نہیں","Not now"),s))
            {
                previewJob=-1;
                contractBoard=false;
                bookScroll=Vector2.zero;
            }
        }

        void JobChallenge(int n,GUIStyle s)
        {
            string id=offers[n], key="job."+id;
            bool ready=State.jobBriefings.Contains(id);
            Readout("● "+JobTitle(n)+" · "+(ready?"2/2":"1/2")+" +"+Number(jobRewards[n])+" SC",s);
            Readout(Briefing(n),s);
            if(!ready)
            {
                if(ActionButton(Say("سمجھ گیا، سوال دکھائیں","Got it · Show challenge"),s))
                {
                    RecordChange(()=>State.jobBriefings.Add(id));
                    return;
                }
            }
            else if(AnswerJob(n,key,s)) return;
            if(ActionButton(Say("راستہ بدلیں","Compare other offers"),s)) previewJob=-2;
            else if(ActionButton(Say("بعد میں","Pause"),s))
            {
                if(RecordChange(ParkJob)) bookScroll=Vector2.zero;
            }
            else if(ActionButton(Say("آزاد سفر","Explore freely"),s))
            {
                if(RecordChange(ParkJob)) journal=atCounter=false;
            }
            else if(ActionButton(Say("چھوڑ دیں اور قدم مٹائیں","Cancel and reset steps"),s))
            {
                if(RecordChange(()=>{
                    State.activeJob="";
                    State.pausedJobs.Remove(id);
                    State.jobBriefings.Remove(id);
                })) retryFor=null;
            }
        }

        bool AnswerJob(int n,string key,GUIStyle s)
        {
            string[] questions={
                Say("لفٹ کس سے بنتی ہے؟","Which surface produces lift?"),
                Say("تین صندوق کے لیے سب سے چھوٹی موزوں سواری؟","Smallest service for three boxes?"),
                "◀ ●  |  ?", "● ▲ ▲ ● ▲ ?"
            };
            string[,] choices={
                {Say("پہیہ","Wheel"),Say("پر","Wing"),Say("کیبن","Cabin"),Say("بریک","Brake")},
                {Say("ریل","Train")+" · 4",Say("بس","Bus")+" · 2",Say("شٹل","Shuttle")+" · 1",Say("وین","Van")+" · 6"},
                {"◀ ●","● ◀","● ▶","▶ ●"},
                {"●","▲","■","◆"}
            };
            string[] hints={
                Say("زارا • پر کے گرد ہوا کا بہاؤ دیکھو۔","Zara · Follow the air over the wing."),
                Say("زارا • تین یا زیادہ جگہوں میں سب سے کم چنو۔","Zara · Find the lowest capacity of at least three."),
                Say("زارا • ترتیب اور سمت دونوں بدلتی ہیں۔","Zara · Reverse both order and direction."),
                Say("زارا • ایک دائرہ، دو مثلث۔","Zara · One circle, then two triangles.")
            };
            int correct=new[]{1,0,2,1}[n];
            int attempts=retryFor==key?wrongAnswers:0;
            Readout(questions[n],s);
            if(Difficulty==0 || attempts>=3) Readout(hints[n],s);
            else if(ActionButton(Say("زارا سے اشارہ","Ask Zara"),s)) Caption(hints[n],4);
            for(int i=0;i<Difficulty+2;i++)
            {
                int option=Difficulty==0 && correct==2 && i==1?2:i;
                if(attempts>=2 && i==(correct==0?1:0)) continue;
                if(!ActionButton(choices[n,option],s)) continue;
                if(option!=correct) Mistake(key,hints[n]);
                else if(PayOnce(key,jobRewards[n],()=>{
                    State.activeJob="";
                    State.jobBriefings.Remove(offers[n]);
                })) retryFor=null;
                return true;
            }
            return false;
        }
    }
}
