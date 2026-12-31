using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly string[] Zones={"Fuselage","Wing","Tail and surfaces","Landing gear","Powerplant","Energy systems","Cockpit","Cabin"};
        void RackSummary(GUIStyle s)
        {
            GUILayout.Label(Say("موصول","Received")+" "+Number(State.received.Count)+"/48   "+
                Say("نصب","Fitted")+" "+Number(State.fitted.Count)+"/48",s);
            var r=GUILayoutUtility.GetRect(100,132,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            var c=r.center;
            Art.MapInk.Plane(c,55,Art.Paint.Slate);
            for(int g=0;g<8;g++)
            {
                int fitted=GroupCount(g,State.fitted);
                var pos=c+new Vector2(new[]{0,36,0,-22,0,20,0,-9}[g],new[]{0,12,42,22,-45,6,-18,10}[g]);
                for(int j=0;j<6;j++) Fill(new Rect(pos.x+(j-3)*4,pos.y,3,5),j<fitted?Art.Paint.Gold:Art.Paint.Ink);
            }
        }
        void Inspection(GUIStyle s)
        {
            for(int g=0;g<8;g++)
            {
                string stamp="review."+g;
                if(GroupCount(g,State.fitted)<6 || State.lessons.Contains(stamp)) continue;
                GUILayout.Label(Zones[g]+" · "+Functions[g*6],s);
                for(int j=0;j<2;j++)
                {
                    int option=(g+(g+j)%2)%8;
                    if(GUILayout.Button(JournalIndex[((char)('A'+option))+"01"],s))
                    {
                        if(option==g) RecordChange(()=>State.lessons.Add(stamp));
                        else Caption(Demonstrations[g],3);
                        return;
                    }
                }
                return;
            }
            if(!State.pageRecovered || State.fitted.Count!=48) return;
            if(State.receipts.Contains("inspection")) { if(walker && GUILayout.Button("✓ 48/48 · "+Say("میرا جہاز","My plane"),s)) { journal=false; LaunchClub(true); }
                return; }
            GUILayout.Label(Say("لفٹ کس سے بنتی ہے؟","Which surface produces lift?"),s);
            if(GUILayout.Button("Landing gear",s)) Caption("Ground support",3);
            if(GUILayout.Button("Wing",s)) RecordChange(()=>State.receipts.Add("inspection"));
        }
        void FitPanel(string part,GUIStyle s)
        {
            if(State.fitted.Contains(part)) { GUILayout.Label("✓ "+Zones[part[0]-'A'],s); return; }
            GUILayout.Label(Say("پرزے کا حصہ منتخب کریں","Select an aircraft zone"),s);
            for(int i=0;i<Zones.Length;i++)
                if(GUILayout.Button(Zones[i],s))
                {
                    if(i!=part[0]-'A') Caption(Zones[i]+" → "+Demonstrations[i],4);
                    else if(RecordChange(()=>State.fitted.Add(part)))
                    {
                        installedView=true;
                        snapTime=Time.unscaledTime;
                        Caption("✓ "+part+" · "+Functions[IndexOfPart(part)],3);
                    }
                    return;
                }
        }
    }
}