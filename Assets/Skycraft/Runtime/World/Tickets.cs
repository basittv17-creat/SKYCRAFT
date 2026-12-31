using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        string destination;
        readonly string[] services={"shuttle","bus","train","pickup"};
        readonly int[] fares={0,20,40,70}, capacities={1,2,4,6};
        void ChooseTravel(string id)
        {
            if(id==State.region) { Enter(id,Page.Explore); return; }
            destination=id;
            menuScroll=Vector2.zero;
            View=Page.Transit;
        }
        bool RecordChange(System.Action change)
        {
            var snapshot=JsonUtility.ToJson(State);
            change();
            if(Save()) return true;
            State=Progress.Read(snapshot);
            Caption(TextFor(SaveError),4);
            return false;
        }
        void TicketPanel(GUIStyle style,float u)
        {
            if(GUILayout.Button("←",style)) { View=Page.Destinations; return; }
            GUILayout.Label(Destinations[destination]+" · "+Number(State.credits)+" SC",style);
            for(int i=0;i<services.Length;i++)
            {
                int fare=fares[i];
                string info=Catalog.Vehicles[services[i]]+" · "+Number(capacities[i])+" boxes · "
                    + Number(fare)+" SC → "+Number(State.credits-fare);
                GUI.enabled=State.credits>=fare;
                bool hit=GUILayout.Button(info,style,GUILayout.MinHeight(u));
                GUI.enabled=true;
                if(!hit) continue;
                if(RecordChange(()=>{
                    State.credits-=fare;
                    State.region=destination;
                    State.vehicle=services[i];
                })) { View=Page.Explore; Caption(info,3); }
                return;
            }
        }
    }
}