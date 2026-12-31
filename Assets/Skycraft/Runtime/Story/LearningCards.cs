using System.Collections.Generic;
using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        // The exhibit and journal use the same facts. Positions never identify a part in a save.
        sealed class LessonCard
        {
            public readonly string Site, Prompt, Correct, Contrast, Reason, Example;
            public readonly bool Second;
            public LessonCard(string site,bool second,string prompt,string correct,string contrast,string reason,string example)
            {
                Site=site;
                Second=second;
                Prompt=prompt;
                Correct=correct;
                Contrast=contrast;
                Reason=reason;
                Example=example;
            }
        }

        static readonly Dictionary<string,LessonCard> Cards=new Dictionary<string,LessonCard>
        {
            ["D01"]=new LessonCard("Gear Works",true,
                "Bilal lowers the model onto two pads. Which symbol carries its weight?",
                "↓  ╱ ╲  ━   Ground support","→  ≋   Air thrust",
                "The two legs pass the weight to the wheels on the ground. Thrust pushes forward.",
                "A table stands on legs even when nothing is moving."),
        };

        static readonly string[,] Materials={
            {"Metal sheet","Fibre composite"}, {"Light sheet","Fibre ribbon"},
            {"Fabric strip","Air arrows"}, {"Rubber","Metal"},
            {"Energy","Heat"}, {"Stored energy","Sensor"},
            {"Direction and message","Display"}, {"Clear glazing","Fabric and supplies"}
        };
        static readonly string[,] Properties={
            {"A sheet can hold a fold.","Layers can share a load."},
            {"A thin skin covers a shape.","Fibres can resist pulling."},
            {"A strip bends and moves.","An arrow shows a change in flow."},
            {"Flexible tread can grip.","A stiff member carries a load."},
            {"Energy can produce motion.","Warm objects transfer heat."},
            {"A reserve can supply a system.","A sensor reports a change."},
            {"Signals carry information.","A dial makes a change visible."},
            {"A clear surface lets light through.","Soft cloth bends around shapes."}
        };
        static int IndexOfPart(string id)=>(id[0]-'A')*6+id[2]-'1';
        string retryFor;
        int wrongAnswers;
        void Mistake(string key,string explanation)
        {
            if(retryFor!=key) { retryFor=key; wrongAnswers=0; }
            wrongAnswers++;
            Caption(explanation,4);
        }

        bool PickSample(string id,LessonCard card,GUIStyle s,bool voucher)
        {
            int g=id[0]-'A';
            int correct=card.Second?1:0;
            string key=(voucher?"voucher.":"match.")+id;
            GUILayout.Label((voucher?"Voucher · ":"")+Properties[g,correct],s);
            for(int j=0;j<2;j++)
            {
                int index=(j+IndexOfPart(id)+(voucher?1:0))%2;
                if(!GUILayout.Button(Materials[g,index],s)) continue;
                if(index!=correct) Mistake(key,Properties[g,index]+" "+Properties[g,correct]);
                else RecordChange(()=>{
                    if(voucher) State.receipts.Add(key);
                    else State.discoveries.Add(key);
                });
                return true;
            }
            return false;
        }

        void PartLesson(string id,LessonCard card,GUIStyle s)
        {
            int g=id[0]-'A';
            GUILayout.Label(card.Site+" · "+Functions[IndexOfPart(id)],s);
            if(State.lessons.Contains(id))
            {
                GUILayout.Label("✓ "+card.Reason+" "+card.Example,s);
                return;
            }
            bool both=true;
            for(int i=0;i<2;i++)
            {
                string sample="tray."+g+"."+i;
                bool taken=State.discoveries.Contains(sample);
                if(taken) GUILayout.Label("✓ "+Materials[g,i]+" · "+Properties[g,i],s);
                else
                {
                    both=false;
                    if(GUILayout.Button((i==0?"◇ ":"△ ")+Materials[g,i]+" · 0 SC",s))
                    {
                        RecordChange(()=>State.discoveries.Add(sample));
                        return;
                    }
                }
            }
            if(!both) return;
            if(!State.discoveries.Contains("match."+id)) { PickSample(id,card,s,false); return; }
            GUILayout.Label(Demonstrations[g],s);
            if(!State.discoveries.Contains("seen."+id))
            {
                if(GUILayout.Button("→ "+TextFor("continue"),s))
                    RecordChange(()=>State.discoveries.Add("seen."+id));
                return;
            }
            CardQuiz(id,card,s,id);
        }

        void CardQuiz(string id,LessonCard card,GUIStyle s,string stamp)
        {
            GUILayout.Label(card.Prompt,s);
            int attempts=retryFor==stamp?wrongAnswers:0;
            if(attempts>0) GUILayout.Label("Zara · "+card.Reason,s);
            if(GUILayout.Button(Say("اشارہ","Hint"),s)) Caption(card.Example,4);
            for(int j=0;j<2;j++)
            {
                bool correct=(IndexOfPart(id)+j)%2==0;
                if(!correct && attempts>=2) continue;
                if(!GUILayout.Button(correct?card.Correct:card.Contrast,s)) continue;
                if(!correct) Mistake(stamp,card.Reason);
                else if(RecordChange(()=>State.lessons.Add(stamp)))
                {
                    retryFor=null;
                    Caption("✓ "+card.Reason,4);
                }
                return;
            }
        }
    }
}
