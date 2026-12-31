using UnityEngine;
using System.Collections.Generic;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        // Sample the current district on demand. Only an explicit tap runs a
        // search. Character movement and gravity still own the final position.
        const int GridSide=77;
        const int Centre=GridSide/2;
        const int GroundMask=~(1<<2);
        readonly int[] parentCell=new int[GridSide*GridSide];
        readonly float[] floorLevel=new float[GridSide*GridSide];
        readonly Queue<int> frontier=new Queue<int>();
        readonly Stack<Vector3> steps=new Stack<Vector3>();
        static readonly int[] Adjacent={1,-1,GridSide,-GridSide};
        static int Cell(Vector3 point) =>
            Mathf.Clamp(Centre+Mathf.RoundToInt(2*point.x),0,GridSide-1)+
            GridSide*Mathf.Clamp(Centre+Mathf.RoundToInt(2*point.z),0,GridSide-1);
        static Vector3 CellPoint(int index,float y) =>
            new Vector3((index%GridSide-Centre)*.5f,y,(index/GridSide-Centre)*.5f);

        bool PlanWalk(Vector3 point)
        {
            steps.Clear();
            frontier.Clear();
            walkingTo=false;
            if(!walker || Flying || OnWater || Mathf.Abs(point.x)>19.5f || Mathf.Abs(point.z)>19.5f) return false;
            int start=Cell(walker.transform.position),end=Cell(point);
            System.Array.Clear(parentCell,0,parentCell.Length);
            parentCell[start]=start+1;
            floorLevel[start]=walker.transform.position.y;
            frontier.Enqueue(start);
            int best=start;
            float distance=(CellPoint(start,point.y)-point).sqrMagnitude;
            while(frontier.Count>0)
            {
                int cell=frontier.Dequeue();
                if(cell==end) break;
                foreach(int delta in Adjacent)
                {
                    int to=cell+delta;
                    if(to<0 || to>=parentCell.Length || parentCell[to]!=0 ||
                        Mathf.Abs(cell%GridSide-to%GridSide)>1) continue;
                    Vector3 top=CellPoint(to,floorLevel[cell]+.32f);
                    if(!Physics.Raycast(top,Vector3.down,out var hit,1.55f,GroundMask,QueryTriggerInteraction.Ignore)
                        || hit.normal.y<.82f) continue;
                    Vector3 p=hit.point;
                    if(Physics.CheckCapsule(p+Vector3.up*.53f,p+Vector3.up*1.33f,.265f,GroundMask,
                        QueryTriggerInteraction.Ignore)) continue;
                    parentCell[to]=cell+1;
                    floorLevel[to]=p.y;
                    float d=(p-point).sqrMagnitude;
                    if(d<distance) { distance=d; best=to; }
                    frontier.Enqueue(to);
                }
            }
            if(distance>4) return false;
            if(best==end && Mathf.Abs(point.y-floorLevel[best])<.3f) steps.Push(point);
            for(int cell=best;cell!=start;cell=parentCell[cell]-1)
                steps.Push(CellPoint(cell,floorLevel[cell]));
            if(steps.Count==0) return false;
            walkingTo=true;
            goal=steps.Pop();
            stalledFor=0;
            return true;
        }

        float stalledFor;
        Vector3 previousFoot;
        void GuideWalk()
        {
            var d=walker.transform.position-previousFoot;
            previousFoot=walker.transform.position;
            stalledFor=d.sqrMagnitude<.000001f?stalledFor+Time.deltaTime:0;
            if(stalledFor>.9f)
            {
                walkingTo=false;
                Caption(Say("قریب کی کھلی جگہ چنیں۔","Pick a clear spot nearby."),3);
            }
        }
    }
}
