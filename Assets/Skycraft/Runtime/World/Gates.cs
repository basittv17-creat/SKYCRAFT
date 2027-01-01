using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool course;
        GameObject ring;
        readonly Vector3[] gates={new Vector3(0,20,13),new Vector3(14,20,-4),new Vector3(-10,20,-12)};
        void ShowGate()
        {
            if(ring) Destroy(ring);
            int i=Mathf.Clamp(State.nextGate,0,2);
            ring=new GameObject("Gate");
            ring.transform.SetParent(yard.transform,false);
            ring.transform.position=gates[i];
            ring.transform.rotation=Quaternion.LookRotation(gates[i]-(i==0?Vector3.up*20:gates[i-1]));
            for(int j=0;j<20;j++)
            {
                float a=j*18*Mathf.Deg2Rad;
                Piece(ring.transform,"Arc",new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*4,
                    new Vector3(.22f,1.32f,.2f),Paint.Gold).localRotation=Quaternion.Euler(0,0,j*18);
            }
        }
        void Approach()
        {
            Vector3 delta=ring.transform.position-walker.transform.position;
            bearing=Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg;
            flightStick=Vector2.zero;
        }
        void GateStep()
        {
            if(!ring || (walker.transform.position-ring.transform.position).sqrMagnitude>16) return;
            if(State.nextGate>=2)
            {
                void FinishCourse()
                {
                    State.firstFlight=true;
                    State.nextGate=0;
                    if(medalRun && courseSeconds<=30 && !State.receipts.Contains("flight.medal"))
                        State.receipts.Add("flight.medal");
                }
                bool saved=State.receipts.Contains("flight")
                    ?RecordChange(FinishCourse)
                    :PayOnce("flight",300,FinishCourse);
                if(!saved) return;
                LandClub();
                journal=true;
                return;
            }
            if(RecordChange(()=>State.nextGate++)) { ShowGate(); Approach(); }
        }
    }
}