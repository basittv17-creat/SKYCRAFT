using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        // Index pairs are stable. Only the loose cards are shuffled for display.
        sealed class SortingSet
        {
            public readonly string[] Targets,Tiles;
            public SortingSet(string[] targets,string[] tiles) { Targets=targets; Tiles=tiles; }
        }

        string sortingKey;
        int sortingSlot=-1,sortingRow;
        int[] placements;
        string SortingSpeech(string id,string stamp,SortingSet set)
        {
            bool active=sortingSlot==Slot && sortingKey==stamp;
            string text=" · "+Say("خانے","Spaces");
            for(int i=0;i<set.Targets.Length;i++)
            {
                string target=set.Targets[i];
                if(id=="E06")
                    target=i==0?Say("دائرہ ڈبے کی طرف","Circle moving toward the box"):
                        Say("مربع ڈبے سے دور","Square moving away from the box");
                text+=" · "+target;
                if(active && placements[i]>=0) text+=" · "+set.Tiles[placements[i]];
            }
            text+=" · "+Say("دستیاب کارڈ","Available cards");
            for(int i=Mathf.Min(set.Tiles.Length,set.Targets.Length+Difficulty)-1;i>=0;i--)
                if(!active || System.Array.IndexOf(placements,i)<0) text+=" · "+set.Tiles[i];
            return text;
        }

        void SortTiles(string id,string stamp,LessonCard card,GUIStyle s,int attempts)
        {
            var set=card.Sorting;
            int n=set.Targets.Length;
            void ResetBoard()
            {
                sortingKey=stamp;
                sortingSlot=Slot;
                sortingRow=0;
                placements=new int[n];
                for(int i=0;i<n;i++) placements[i]=-1;
            }
            if(sortingSlot!=Slot || sortingKey!=stamp) ResetBoard();
            bool full=true;
            for(int i=0;i<n;i++)
            {
                int tile=placements[i];
                if(tile<0) full=false;
                string label=(i==sortingRow?"▶ ":"")+set.Targets[i]+"  ·  "+(tile<0?"▢":set.Tiles[tile]);
                if(ActionButton(label,s))
                {
                    placements[i]=-1;
                    sortingRow=i;
                    return;
                }
            }
            Readout(Say("خانہ منتخب کریں پھر کارڈ رکھیں۔ کارڈ اٹھانے کے لیے خانہ دوبارہ دبائیں۔",
                "Select a space, then a card. Tap a filled space to lift its card."),s);
            int size=Mathf.Min(set.Tiles.Length,n+Difficulty);
            for(int k=0;k<size;k++)
            {
                int index=(size-1-k)%size;
                if(System.Array.IndexOf(placements,index)>=0) continue;
                if(!ActionButton(set.Tiles[index],s)) continue;
                placements[sortingRow]=index;
                int next=System.Array.IndexOf(placements,-1);
                if(next>=0) sortingRow=next;
                return;
            }
            if(ActionButton(Say("دوبارہ ترتیب دیں","Reset cards"),s)) { ResetBoard(); return; }
            if(attempts>=2 && ActionButton(Say("زارا کے ساتھ حل کریں","Solve with Zara"),s))
            {
                for(int i=0;i<n;i++) placements[i]=i;
                return;
            }
            if(!full || !ActionButton(Say("جوڑ چیک کریں","Check matches"),s)) return;
            for(int i=0;i<n;i++)
            {
                if(placements[i]==i) continue;
                sortingRow=i;
                Mistake(stamp,set.Targets[i]+" · "+card.Reason);
                return;
            }
            if(RecordChange(()=>
            {
                State.lessons.Add(stamp);
                CompleteHint(stamp,id,attempts>0);
            }))
            {
                sortingKey=retryFor=null;
                Caption("✓ "+card.Reason,4);
            }
        }
    }
}
