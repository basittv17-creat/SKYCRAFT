using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly Vector3 DeskPoint=new Vector3(11,0,13);
        static readonly Vector3 BenchPoint=new Vector3(13,0,12);
        static readonly Vector3 RackPoint=new Vector3(8.8f,0,12);
        Transform deskLamp;

        void District1()
        {
            Peak(0,24,13);
            Peak(-16,24,10);
            Peak(17,25,15);
            for(int i=0;i<4;i++)
            {
                float x=-14+i*5;
                House(x,-13,Paint.Cream,Paint.Copper);
                Piece(yard.transform,"Village door",new Vector3(x,1,-10.94f),new Vector3(1,2,.14f),Paint.Sea);
                for(int side=-1;side<=1;side+=2)
                    Piece(yard.transform,"Window",new Vector3(x+side*1.3f,1.45f,-10.94f),
                        new Vector3(.9f,.84f,.1f),Paint.Sky);
            }
            Bridge();
            for(int i=-3;i<=3;i++) Tree(i*5,18);
            PathStrip(-10,-9,0,0);
            PathStrip(0,0,6,-4);
            PathStrip(6,-4,11,10);
            PathStrip(0,0,-13,9);
            PathStrip(7,9,11,9);
            Workshop();
            Box("Square post",3,.97f,-3,.14f,1.94f,.14f,Paint.Slate);
            Box("Bus sign",3,2,-3,1,.72f,.1f,Paint.Sea);
            Box("Fair table",9,.5f,1,1,1,2.5f,Paint.Sand);
            Box("Fair tent",9,2.5f,1,2.6f,.24f,3,Paint.Gold);
            for(int j=-1;j<=1;j+=2)
                Box("Fair pole",9,1.2f,1+j*1.4f,.1f,2.4f,.1f,Paint.Copper);
            Box("Runway",-13,.014f,7,4,.028f,16,Paint.Slate);
            for(int i=0;i<6;i++) Piece(yard.transform,"Centre stripe",new Vector3(-13,.034f,i*2.5f),
                new Vector3(.15f,.009f,1),Paint.Snow);
            PhotoTargets("Bridge","Workshop roof","Peak");
        }

        void PathStrip(float x,float z,float endX,float endZ)
        {
            var start=new Vector3(x,.022f,z);
            var end=new Vector3(endX,.022f,endZ);
            Piece(yard.transform,"Path",(start+end)*.5f,new Vector3(1.65f,.015f,Vector3.Distance(start,end)),
                Paint.Sand).localRotation=Quaternion.LookRotation(end-start);
        }

        void Workshop()
        {
            Box("Timber wall",11,1.85f,15.9f,8,3.7f,.16f,Paint.Sand);
            for(int side=-1;side<=1;side+=2)
            {
                float x=11+side*3.92f;
                Box("Wainscot",x,.58f,13,.16f,1.16f,6,Paint.Copper);
                Box("Clerestory",x,3.14f,13,.16f,1.1f,6,Paint.Sand);
                for(int i=0;i<4;i++) Box("Column",x,1.83f,10+i*1.95f,.24f,3.66f,.24f,Paint.Copper);
                Box("Workshop shutters",11+side*3,1.8f,10,1.94f,3.6f,.2f,Paint.Sea);
                Box("Workshop roof",11+side*2,4.34f,13,4.74f,.26f,6.8f,Paint.Slate)
                    .localRotation=Quaternion.Euler(0,0,-side*19);
                Box("Eaves",11+side*4.18f,3.54f,13,.21f,.28f,6.8f,Paint.Gold);
            }
            Box("Hangar lintel",11,3.29f,10,4.2f,.78f,.24f,Paint.Copper);
            Piece(yard.transform,"Club badge",new Vector3(11,3.31f,9.82f),new Vector3(.31f,.31f,.1f),Paint.Gold,true);
            Box("Writing desk",11,.86f,14.5f,2.8f,.18f,1.14f,Paint.Copper);
            for(int i=-1;i<=1;i+=2)
            {
                Box("Desk legs",11+i*1.19f,.41f,14.5f,.16f,.82f,.9f,Paint.Copper);
                Piece(yard.transform,"Page",new Vector3(11+i*.205f,1,14.32f),new Vector3(.42f,.045f,.57f),
                    Paint.Cream).localRotation=Quaternion.Euler(0,0,i*8);
            }
            for(int i=0;i<3;i++)
                Piece(yard.transform,"Ink dot",new Vector3(10.73f+i*.07f,1.045f,14.27f),
                    Vector3.one*.022f,Paint.Ink,true);
            Piece(yard.transform,"Brass lamp",new Vector3(12,1.21f,14.56f),new Vector3(.06f,.58f,.06f),Paint.Gold);
            deskLamp=Piece(yard.transform,"Lamplight",new Vector3(12,1.53f,14.56f),new Vector3(.21f,.15f,.21f),
                Paint.Gold,true);
            Box("Bench",14.22f,.47f,12,1.1f,.94f,3,Paint.Slate);
            Piece(yard.transform,"Trainer",new Vector3(14.2f,1.14f,12),new Vector3(.17f,.19f,.8f),Paint.Cream,true);
            Piece(yard.transform,"Wing",new Vector3(14.2f,1.27f,12),new Vector3(1.55f,.06f,.32f),Paint.Sea);
            for(int shelfIndex=0;shelfIndex<3;shelfIndex++)
            {
                Box("Rack",7.74f,.21f+shelfIndex*.71f,12,1,.12f,3,Paint.Copper);
                for(int i=-1;i<=1;i++)
                    Box("Manifest",7.75f,.54f+shelfIndex*.71f,12+.81f*i,.8f,.54f,.72f,
                        (i+shelfIndex)%2==0?Paint.Sea:Paint.Sand);
            }
        }

        bool WorkshopAction(Rect safe,float unit,GUIStyle style)
        {
            if(currentPlace!="W1" || !walker || ride || showTasks) return false;
            if(deskLamp) deskLamp.localScale=Vector3.one*(.21f+(Option("reduce")?0:.012f*Mathf.Sin(Time.time*4)));
            var p=walker.transform.position;
            int station=(p-DeskPoint).sqrMagnitude<2.56f?1:(p-BenchPoint).sqrMagnitude<2.56f?2:
                (p-RackPoint).sqrMagnitude<2.56f?3:(p-new Vector3(8,0,1)).sqrMagnitude<3?4:0;
            if(station==0) return false;
            string label=station switch
            {
                1=>Say("ڈائری دیکھیں","Inspect journal"),2=>Say("ورچوئل بینچ","Virtual bench"),
                3=>Say("سامان کا ریک","Cargo rack"),_=>Say("سائنس میلہ","Science fair")
            };
            if(!HudButton(new Rect(safe.center.x-2*unit,Screen.height-safe.yMax+2.3f*unit,4*unit,unit),label,style))
                return true;
            if(station==1 && !State.discoveries.Contains("desk") &&
                !RecordChange(()=>State.discoveries.Add("desk"))) return true;
            storeOpen=station==2 || station==3;
            ledger=station==3;
            journal=true;
            atCounter=walkingTo=false;
            movement=lookInput=bookScroll=Vector2.zero;
            return true;
        }
    }
}
