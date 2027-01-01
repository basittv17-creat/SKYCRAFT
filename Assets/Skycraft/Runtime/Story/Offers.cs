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

        bool AdvancedJob(int n)=>State.receipts.Contains("job."+offers[n]);
        string PracticeStamp(int n)=>"practice."+offers[n];
        string JobLabel(int n)=>JobTitle(n)+(AdvancedJob(n)?Say(" · اضافی مشق"," · Extra challenge"):"");

        string Briefing(int n)=>AdvancedJob(n)?(n switch {
            0=>Say("رحیم • زمین سے پرواز تک تین کام ترتیب سے ملاؤ۔","Rahim · Match three functions in sequence."),
            1=>Say("مہر • دو رسیدوں کے لیے کم خرچ سفر کا حساب لگاؤ۔","Mehr · Compare two shipping plans for the same receipts."),
            2=>Say("زارا • تین نشانوں کا عکس تلاش کرو۔","Zara · Reflect three symbols including an arrow."),
            _=>Say("ایان • میلے کے کھیل میں اگلی دو شکلیں چنو۔","Ayaan · Find the next two symbols in the fair puzzle.")
        }):n switch {
            0=>Say("رحیم • پر، پہیہ اور پروپیلر ان کے کام سے ملاؤ۔","Rahim · Match the wing, wheel and propeller to their jobs."),
            1=>Say("مہر • ایک اور دو صندوق ایک ہی سفر میں بھیجو۔","Mehr · Send one box plus two more in a single trip."),
            2=>Say("زارا • عمودی آئینے کے دو یکساں عکس چنو۔","Zara · Find two identical reflections in the vertical mirror."),
            _=>Say("ایان • میلے کا فرضی والٹ کھیلنے کی دعوت ہے۔ تین شکلوں کی قطار مکمل کرو۔","Ayaan · The fair host invites you to the pretend vault. Complete the pattern.")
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
            if(State.discoveries.Contains(PracticeStamp(n))) return;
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
                if(AdvancedJob(i))
                {
                    Readout("✓ "+JobTitle(i)+" · +"+Number(jobRewards[i])+" SC",s);
                    if(State.discoveries.Contains(PracticeStamp(i)))
                    {
                        Readout("★ "+JobLabel(i),s);
                        continue;
                    }
                }
                if(i==current) { Readout("● "+JobLabel(i),s); continue; }
                if(State.pausedJobs.Contains(id) && ActionButton(Say("مفت واپسی","Resume free")+" · "+JobLabel(i)+" · 0 SC",s))
                {
                    TakeJob(i);
                    return;
                }
                if(ActionButton(Say("دیکھیں","Preview")+" · "+JobLabel(i)+PrizeLabel(i),s))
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
            int steps=JobRounds(n);
            int step=CurrentRound(n);
            Readout("● "+JobLabel(n)+" · "+Number(ready?step+2:1)+"/"+Number(steps+1)+PrizeLabel(n),s);
            Readout(Briefing(n),s);
            if(!ready)
            {
                if(ActionButton(Say("سمجھ گیا، سوال دکھائیں","Got it · Show challenge"),s))
                {
                    RecordChange(()=>State.jobBriefings.Add(id));
                    return;
                }
            }
            else if(AnswerJob(n,key,step,s)) return;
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
                    ClearJobSteps(n);
                })) retryFor=null;
            }
        }

        string PrizeLabel(int n)=>AdvancedJob(n)
            ?Say(" · صرف ستارہ، صفر کریڈٹ"," · Star only, 0 SC")
            :" +"+Number(jobRewards[n])+" SC";

        int JobRounds(int n)=>AdvancedJob(n)?1:n==0?3:n==1?2:1;
        string RoundStamp(int n,int step)=>"round."+offers[n]+"."+step;
        int CurrentRound(int n)
        {
            int step=0;
            while(step<JobRounds(n)-1 && State.discoveries.Contains(RoundStamp(n,step))) step++;
            return step;
        }

        void ClearJobSteps(int n)
        {
            State.jobBriefings.Remove(offers[n]);
            State.discoveries.Remove(RoundStamp(n,0));
            State.discoveries.Remove(RoundStamp(n,1));
        }

        void FinishRound(int n,string key,int step)
        {
            if(State.activeJob!=offers[n] || CurrentRound(n)!=step) return;
            if(step+1<JobRounds(n))
            {
                if(RecordChange(()=>State.discoveries.Add(RoundStamp(n,step))))
                {
                    retryFor=null;
                    Caption("✓ "+JobTitle(n)+" · "+Number(step+1)+"/"+Number(JobRounds(n)),2);
                }
                return;
            }
            void CloseOffer()
            {
                ClearJobSteps(n);
                State.activeJob="";
                State.pausedJobs.Remove(offers[n]);
            }
            if(AdvancedJob(n))
            {
                if(State.discoveries.Contains(PracticeStamp(n))) return;
                if(!RecordChange(()=>{
                    CloseOffer();
                    State.discoveries.Add(PracticeStamp(n));
                })) return;
                Caption("★ "+JobLabel(n),3);
            }
            else if(!PayOnce(key,jobRewards[n],CloseOffer)) return;
            retryFor=null;
            contractBoard=true;
            previewJob=-1;
            bookScroll=Vector2.zero;
        }

        bool AnswerJob(int n,string key,int step,GUIStyle s)
        {
            bool advanced=AdvancedJob(n);
            string attemptKey=advanced?PracticeStamp(n):RoundStamp(n,step);
            bool Ask(string question,string hint,int correct,params string[] choices)
            {
                Readout(question,s);
                int attempts=retryFor==attemptKey?wrongAnswers:0;
                if(Difficulty==0 || attempts>=3) Readout(hint,s);
                else if(ActionButton(Say("زارا سے اشارہ","Ask Zara"),s)) Caption(hint,4);
                int count=Mathf.Clamp(Difficulty+2,2,choices.Length);
                // Keep the answer reachable even when Explorer shows only two buttons.
                int answerSlot=correct%count;
                int hidden=(answerSlot+1)%count;
                for(int i=0;i<count;i++)
                {
                    if(attempts>=2 && i==hidden) continue;
                    int option=i==answerSlot?correct:i;
                    if(!ActionButton(choices[option],s)) continue;
                    if(option==correct) FinishRound(n,key,step);
                    else Mistake(attemptKey,hint);
                    return true;
                }
                return false;
            }

            if(n==0)
            {
                string wheel=Say("پہیہ","Wheel"),wing=Say("پر","Wing"),
                    prop=Say("پروپیلر","Propeller"),seat=Say("نشست","Seat");
                if(advanced)
                {
                    string Sequence(string a,string b,string c)=>a+" → "+b+" → "+c;
                    return Ask(Say("زمین پر گھومنا، ہوا پیچھے دھکیلنا، لفٹ پیدا کرنا۔ اسی ترتیب میں چنو۔",
                        "Match in order: rolling on the ground, pushing air back, generating lift."),
                        Say("پہیہ پہلے اور پر آخر میں ہے۔","Start with wheels and end with wings."),2,
                        Sequence(wheel,wing,prop),Sequence(prop,wheel,wing),
                        Sequence(wheel,prop,wing),Sequence(wing,prop,wheel));
                }
                if(step==0) return Ask(Say("لفٹ کون پیدا کرتا ہے؟","Which surface produces lift?"),
                    Say("پر کے گرد ہوا کا بہاؤ دیکھو۔","Follow the airflow around the wing."),1,wheel,wing,seat,prop);
                if(step==1) return Ask(Say("زمین پر کون لڑھکتا ہے؟","Which part rolls along the runway?"),
                    Say("گول پہیہ زمین کو چھوتا ہے۔","The round wheel touches the ground."),0,wheel,prop,wing,seat);
                return Ask(Say("کون ہوا کو پیچھے دھکیلتا ہے؟","Which part spins to push air backward?"),
                    Say("پروپیلر کے بلیڈ گھومتے ہیں۔","The propeller blades spin."),2,wing,seat,prop,wheel);
            }
            if(n==1)
            {
                Readout(Say("رسید الف • ۱ صندوق     رسید ب • ۲ صندوق","Slip A · 1 crate     Slip B · 2 crates"),s);
                if(advanced)
                    return Ask(Say("صرف حساب • ریل کا ایک سفر ۴۰، فی صندوق ۱۵۔ دو الگ سفروں کے مقابلے میں اکٹھے بھیجنے کا خرچ اور بچت؟",
                        "Estimate only · Train 40 SC per trip plus 15 per crate. Combined cost and saving over two trips?"),
                        Say("تین صندوقوں کی فیس دونوں صورتوں میں ایک ہے۔","Both plans pay for three crates. Combining saves one fare."),1,
                        "75 / 15 SC","85 / 40 SC","125 / 40 SC","85 / 15 SC");
                if(step==0) return Ask(Say("دونوں رسیدوں پر کل کتنے صندوق ہیں؟","How many crates are on both slips together?"),
                    Say("ایک اور دو جمع کرو۔","Add one and two."),2,"2","4","3","1");
                return Ask(Say("مہر کرایہ دے گی۔ تین صندوق ایک بار بھیجنے کے لیے کم سے کم گنجائش چنو۔",
                    "Mehr covers the fare. Dispatch all three in the smallest service that fits."),
                    Say("بس میں دو، ریل میں چار جگہیں ہیں۔","The bus takes two and the train takes four."),0,
                    Say("ریل","Train")+" · 4",Say("بس","Bus")+" · 2",Say("شٹل","Shuttle")+" · 1",Say("وین","Van")+" · 6");
            }
            if(n==2)
            {
                string pair=Say("ایک جیسے دو درست عکس چنو۔","Choose the pair of identical mirror images.");
                string hint=Say("ترتیب اور تیر کی سمت دونوں بدلو۔","Reverse both the order and the arrow direction.");
                if(advanced) return Ask(pair+"   ◀ ◆ ●  |",hint,3,
                    "● ◆ ◀ / ● ◆ ◀","● ◆ ▶ / ◆ ● ▶","▶ ◆ ● / ▶ ◆ ●","● ◆ ▶ / ● ◆ ▶");
                return Ask(pair+"   ◀ ●  |",hint,2,
                    "● ◀ / ● ◀","● ▶ / ▶ ●","● ▶ / ● ▶","▶ ● / ▶ ●");
            }
            if(advanced) return Ask("● ▲ ◆ ▲   ● ▲ ◆ ▲   ● ▲ ? ?",
                Say("چار نشانوں کا گروپ دہراؤ۔","Repeat the four-symbol group."),0,
                "◆ ▲","▲ ◆","● ▲","◆ ●");
            return Ask("● ▲ ▲   ● ▲ ?",Say("ایک دائرہ، دو مثلث۔","One circle, two triangles."),1,
                "●","▲","■","◆");
        }
    }
}
