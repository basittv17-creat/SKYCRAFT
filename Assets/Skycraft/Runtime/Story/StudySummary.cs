using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool studySummary,studyFromAlbum,remainingOnly;
        int summaryGroup;
        string studyVisit;

        void OpenStudySummary(bool fromAlbum)
        {
            OpenStudy();
            studySummary=true;
            studyFromAlbum=fromAlbum;
            summaryGroup=-1;
            remainingOnly=false;
        }

        string SummaryTitle()=>Say("لیول ۱ کا خلاصہ","Level 1 study summary");

        void StudySummary(GUIStyle s)
        {
            if(studyVisit!=null)
            {
                if(ActionButton(Say("خلاصے پر واپس","Back to summary"),s))
                {
                    visitingPart=studyVisit=null;
                    if(remainingOnly) summaryGroup=-1;
                    bookScroll=Vector2.zero;
                    return;
                }
                Readout(studyVisit+" · "+JournalIndex[studyVisit],s);
                VisitorPanel(studyVisit,s);
                Exhibit(studyVisit,s);
                return;
            }

            if(ActionButton(studyFromAlbum?Say("البم پر واپس","Back to album"):Say("فہرست","Index"),s))
            {
                if(studyFromAlbum) inspectionPage=InspectionPage.Ending;
                else OpenStudy();
                bookScroll=Vector2.zero;
                return;
            }
            Readout(SummaryTitle(),s);
            int remaining=0;
            foreach(string id in StudyNotes.Keys)
                if(!State.lessons.Contains(id)) remaining++;
            Readout(Say("باقی سبق","Remaining lessons")+" · "+Number(remaining)+"/48",s);
            if(ActionButton(remainingOnly?Say("تمام اسباق","All lessons"):Say("صرف باقی سبق","Only remaining lessons"),s))
            {
                remainingOnly=!remainingOnly;
                summaryGroup=-1;
                bookScroll=Vector2.zero;
                return;
            }
            if(remainingOnly && remaining==0)
            {
                Readout(Say("تمام اسباق مکمل ہیں۔ آزاد مطالعے کے لیے تمام اسباق کھولیں۔",
                    "All lessons complete. Choose All lessons to revisit any topic."),s);
                return;
            }

            for(int group=0;group<8;group++)
            {
                if(summaryGroup>=0 && summaryGroup!=group) continue;
                string prefix=((char)('A'+group))+"0";
                int seen=0,left=0;
                for(int n=1;n<=6;n++)
                {
                    string id=prefix+n;
                    if(State.discoveries.Contains("study.seen."+id)) seen++;
                    if(!State.lessons.Contains(id)) left++;
                }
                if(remainingOnly && left==0) continue;
                bool expanded=summaryGroup==group;
                if(ActionButton((expanded?"− ":"+ ")+Zones[group]+" · "+ComparisonTitle(group),s))
                {
                    summaryGroup=expanded?-1:group;
                    bookScroll=Vector2.zero;
                    return;
                }
                Readout(Say("دیکھا","Seen")+" "+Number(seen)+"/6 · "+Say("باقی سبق","Remaining lessons")+" "+Number(left),s);
                string Mark(string kind)=>State.discoveries.Contains("study."+kind+"."+group)?"✓ ":"— ";
                Readout(Mark("guided")+Say("مدد سے سمجھا","Understood with help")+" · "+
                    Mark("independent")+Say("خود سمجھایا","Explained independently"),s);
                if(!expanded) continue;
                if(ActionButton(Say("مختصر مشق","Short practice"),s)) { OpenPractice(group); return; }
                if(ActionButton(Say("موازنہ","Compare"),s)) { OpenComparison(group); return; }
                for(int n=1;n<=6;n++)
                {
                    string id=prefix+n;
                    bool complete=State.lessons.Contains(id);
                    if(remainingOnly && complete) continue;
                    Readout((complete?"✓ ":"○ ")+id+" · "+JournalIndex[id],s);
                    if(ActionButton(Say("آزاد مطالعہ","Free study")+" · "+id,s))
                    {
                        OpenStudy(id);
                        studySummary=true;
                        return;
                    }
                    int site=WorkshopSite(id);
                    if(ActionButton(Say("سبق اور نمائش","Lesson and exhibit")+" · "+
                        (site==7?CabinSite(id):VisitorTitle(site))+" · 0 SC",s))
                    {
                        studyVisit=id;
                        StartTour(id);
                        bookScroll=Vector2.zero;
                        return;
                    }
                }
            }
        }
    }
}
