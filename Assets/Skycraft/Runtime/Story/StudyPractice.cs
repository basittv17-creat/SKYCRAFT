using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        int practiceTopic=-1,practiceStep;
        bool practiceHelp,practiceRetry,practiceUnsaved;

        void OpenPractice(int topic,bool guided=false)
        {
            practiceTopic=topic;
            practiceStep=0;
            practiceHelp=guided;
            practiceRetry=practiceUnsaved=false;
            bookScroll=Vector2.zero;
        }

        (string prompt,string prediction,string alternative,string reason,string misconception) PracticeCard(int topic)
        {
            return topic switch {
                0=>(Say("بھری شیلف کا درمیانی سہارا ہٹا دیں تو کیا ہوگا؟","Remove the middle support of a loaded shelf. What changes?"),
                    Say("زیادہ جھکے گی","More bending"),
                    Say("کم جھکے گی","Less bending"),
                    Say("بغیر سہارے کا فاصلہ بڑھا","The unsupported span grew"),
                    Say("کتابیں بھاری ہو گئیں","The books became heavier")),
                1=>(Say("آٹھ خانوں کے پر کے دونوں سروں سے ایک ایک خانہ ہٹائیں۔ کتنے بچے؟","Trim one tile from each tip of an eight-tile wing. How many remain?"),
                    Say("چھ","Six"),
                    Say("سات","Seven"),
                    Say("دونوں سروں سے کل دو خانے نکلے","The two tips lost two tiles in total"),
                    Say("صرف ایک سرا شمار ہوگا","Only one tip counts")),
                2=>(Say("پر برابر ہیں مگر ناک بائیں مڑی۔ کون سی حرکت ہے؟","The wings stay level as the nose swings left. Which motion is this?"),
                    Say("یا","Yaw"),
                    Say("رول","Roll"),
                    Say("ماڈل عمودی محور پر مڑا","The model turned about its vertical axis"),
                    Say("ایک پر اوپر گیا","One wing rose")),
                3=>(Say("اسی رفتار سے کھلونا قالین سے بھی زیادہ مزاحمت والی ریت پر چلائیں۔ کہاں رکے گا؟","Start the same toy at the same speed on sand with greater rolling resistance than carpet. Where will it stop?"),
                    Say("قالین سے پہلے","Shorter distance than on carpet"),
                    Say("قالین سے آگے","Farther than on carpet"),
                    Say("ہر میٹر میں زیادہ توانائی ضائع ہوتی ہے","More energy is lost per metre"),
                    Say("پہیے توانائی پیدا کرتے ہیں","The wheels generate energy")),
                4=>(Say("ہوا کاغذ کی پٹی کے بجائے دوسری طرف بھیجیں۔ پٹی کیا کرے گی؟","Aim the fan away from a paper strip in still air. What happens after it settles?"),
                    Say("سیدھی لٹکے گی","It hangs straight down"),
                    Say("مزید مڑے گی","It bends farther"),
                    Say("ہوا کا دھارا اب پٹی سے نہیں ٹکراتا","The air stream misses the strip"),
                    Say("پنکھا ہر طرف برابر ہوا بھیجتا ہے","The fan blows equally in every direction")),
                5=>(Say("دس اکائیوں سے تین بلب دو دو اکائیاں لیں۔ کتنی بچیں؟","Three lights use two units each from a store of ten. How many remain?"),
                    Say("چار","Four"),
                    Say("آٹھ","Eight"),
                    Say("تین بلب کل چھ اکائیاں لیتے ہیں","Three lights use six units together"),
                    Say("صرف پہلے بلب کا خرچ ہوتا ہے","Only the first light uses energy")),
                6=>(Say("شمال اوپر ہے۔ مشرق سے دائیں چوتھائی چکر مڑیں۔ سوئی کہاں ہوگی؟","North is up. Turn a quarter turn right from east. Where will the pointer point?"),
                    Say("نیچے","Down"),
                    Say("اوپر","Up"),
                    Say("اب رخ جنوب ہے","The new heading is south"),
                    Say("اب رخ شمال ہے","The new heading is north")),
                7=>(Say("دھندلے شیشے سے روشنی بکھر کر گزرتی ہے۔ باہر کا درخت کیسا دکھے گا؟","Frosted glass scatters light passing through it. How will a distant tree appear?"),
                    Say("دھندلا","Blurred"),
                    Say("زیادہ صاف","Sharper"),
                    Say("روشنی کئی سمتوں میں بکھرتی ہے","Light spreads in many directions"),
                    Say("تمام روشنی رک جاتی ہے","All light is blocked")),
                _=>(Say("فی سفر ۲۰ اور فی صندوق ۵۔ چار صندوق دو سفروں کے بجائے ایک میں بھیجنے سے کتنی بچت ہوگی؟","Each trip costs 20 SC plus 5 SC per crate. Send four crates in one trip instead of two. How much do you save?"),
                    Say("۲۰","20 SC"),
                    Say("۴۰","40 SC"),
                    Say("صرف ایک سفر کی فیس بچی","Only one trip fee disappears"),
                    Say("صندوقوں کی فیس بھی ختم ہوئی","The crate charges disappear too"))
            };
        }

        bool SavePractice()
        {
            string key=(practiceHelp?"study.guided.":"study.independent.")+practiceTopic;
            return State.discoveries.Contains(key) || RecordChange(()=>State.discoveries.Add(key));
        }

        void PracticePage(GUIStyle s)
        {
            if(ActionButton(Say("واپس","Back"),s))
            {
                practiceTopic=-1;
                bookScroll=Vector2.zero;
                return;
            }
            Readout(ComparisonTitle(practiceTopic),s);
            string reminder="study.remind."+practiceTopic;
            bool marked=State.discoveries.Contains(reminder);
            if(ActionButton(marked?Say("یاد دہانی ہٹائیں","Remove reminder"):Say("ڈائری میں یاد دلائیں","Remind me in the journal"),s))
                RecordChange(()=>{ if(marked) State.discoveries.Remove(reminder); else State.discoveries.Add(reminder); });

            var card=PracticeCard(practiceTopic);
            Readout(card.prompt,s);
            if(practiceStep>0) Readout("✓ "+card.prediction,s);
            if(practiceStep==2)
            {
                Readout("✓ "+card.reason,s);
                Readout(practiceHelp?Say("مدد سے سمجھا","Understood with help"):Say("خود سمجھایا","Explained independently"),s);
                if(practiceUnsaved && ActionButton(Say("محفوظ نہیں ہوا، دوبارہ کوشش کریں","Unsaved · Retry save"),s))
                    practiceUnsaved=!SavePractice();
                if(ActionButton(Say("دوبارہ مشق","Practise again"),s)) OpenPractice(practiceTopic);
                return;
            }
            if(!practiceHelp && ActionButton(Say("اشارہ","Hint"),s)) practiceHelp=true;
            if(practiceRetry) Readout(Say("اشارہ پڑھ کر پھر سوچیں۔","Read the hint and try again."),s);
            if(practiceHelp) Readout(ComparisonReason(practiceTopic),s);
            bool why=practiceStep==1;
            Readout(why?Say("کیوں؟","Why?"):Say("اندازہ لگائیں","Predict"),s);
            string right=why?card.reason:card.prediction;
            string wrong=why?card.misconception:card.alternative;
            bool rightFirst=((practiceTopic+practiceStep*3)%5)<2;
            bool first=ActionButton(rightFirst?right:wrong,s);
            bool second=ActionButton(rightFirst?wrong:right,s);
            if(!first && !second) return;
            bookScroll=Vector2.zero;
            practiceRetry=first!=rightFirst;
            if(practiceRetry) { practiceHelp=true; return; }
            practiceStep++;
            if(practiceStep==2) practiceUnsaved=!SavePractice();
        }
    }
}
