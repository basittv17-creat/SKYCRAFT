using UnityEngine;
using System.Collections.Generic;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        [System.Serializable] sealed class CircuitData
        {
            public List<Vector3> nodes=new List<Vector3>();
            public float best;
            public int symbol;
        }
        CircuitData route;
        string routeKey;
        int targetNode;
        float elapsed;
        bool racing;
        void RoutePanel(Rect area)
        {
            float h=area.height*.095f;
            float w=area.width*.25f;
            Rect r=new Rect(area.x,area.yMax-h,w,h);
            bool Key(string label) { bool b=GUI.Button(r,label); r.x+=w; return b; }
            if(Key("+ "+route.nodes.Count+"/6") && !racing && route.nodes.Count<6 && ReadPin(out var p))
            {
                if(route.nodes.TrueForAll(x=>Vector3.Distance(x,p)>1.5f))
                {
                    route.nodes.Add(p);
                    route.best=0;
                    KeepRoute();
                }
            }
            if(Key(new[]{"★","▲","◆"}[route.symbol])) { route.symbol=(route.symbol+1)%3; KeepRoute(); }
            if(Key(racing?"Stop":"Go") && route.nodes.Count>=3)
            {
                racing=!racing;
                targetNode=0; elapsed=0;
                if(racing) localMap=false;
            }
            if(Key("Reset")) { racing=false; route=new CircuitData(); KeepRoute(); }
            for(int i=0;i<route.nodes.Count;i++)
            {
                var q=Project(area,route.nodes[i]);
                if(i>0) Art.MapInk.Route(Project(area,route.nodes[i-1]),q);
                GUI.Label(new Rect(q.x-12,q.y-12,48,28),new[]{"★","▲","◆"}[route.symbol]+Number(i+1));
            }
            GUI.Label(new Rect(area.x+8,area.y+4,160,32),"Best "+route.best.ToString("0.0")+" s");
        }
        void KeepRoute()=>PlayerPrefs.SetString(routeKey,JsonUtility.ToJson(route));
        void LoadRoute()
        {
            routeKey="sky.route."+Slot+"."+currentPlace;
            route=PlayerPrefs.HasKey(routeKey)?JsonUtility.FromJson<CircuitData>(PlayerPrefs.GetString(routeKey)):new CircuitData();
            racing=false;
        }
        void AdvanceRoute()
        {
            if(!racing) return;
            elapsed+=Time.deltaTime;
            Vector3 d=walker.transform.position-route.nodes[targetNode];
            d.y=0;
            if(d.sqrMagnitude>3.24f) return;
            if(++targetNode<route.nodes.Count) return;
            racing=false;
            if(route.best<=0 || elapsed<route.best) { route.best=elapsed; KeepRoute(); }
            Caption("★ "+elapsed.ToString("0.0")+" s",4);
        }
    }
}