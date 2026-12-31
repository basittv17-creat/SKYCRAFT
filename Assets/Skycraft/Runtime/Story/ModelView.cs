using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        float modelTurn=24;
        void InspectModel(string id,GUIStyle style)
        {
            if (Cards.ContainsKey(id)) { ShowPart(id,style); return; }
            var rect=GUILayoutUtility.GetRect(120,Mathf.Clamp(Screen.height*.28f,112,300),GUILayout.ExpandWidth(true));
            modelTurn=GUILayout.HorizontalSlider(modelTurn,-180,180);
            if(Event.current.type!=EventType.Repaint) return;
            MapInk.Frame(rect);
            Quaternion rotation=Quaternion.Euler(18,modelTurn,0);
            Vector2 ProjectPoint(Vector3 v)
            {
                var q=rotation*v;
                return rect.center+new Vector2(q.x,-q.y)*Mathf.Min(rect.width,rect.height)*.29f;
            }
            void Draw(Vector3 a,Vector3 b,Paint paint)=>MapInk.Line(ProjectPoint(a),ProjectPoint(b),2,paint);
            void Cuboid(Vector3 c,Vector3 size,Paint paint)
            {
                for(int i=0;i<8;i++)
                {
                    var a=c+Vector3.Scale(size,new Vector3((i&1)-.5f,((i>>1)&1)-.5f,((i>>2)&1)-.5f));
                    if((i&1)==0) Draw(a,a+Vector3.right*size.x,paint);
                    if((i&2)==0) Draw(a,a+Vector3.up*size.y,paint);
                    if((i&4)==0) Draw(a,a+Vector3.forward*size.z,paint);
                }
            }
            int segments=SystemInfo.systemMemorySize<=2048?10:22;
            void Beam(float x,float y,float z,float a,float b,float c) =>
                Cuboid(new Vector3(x,y,z),new Vector3(a,b,c),Paint.Sky);
            void Line3(float x,float y,float z,float a,float b,float c) =>
                Draw(new Vector3(x,y,z),new Vector3(a,b,c),Paint.Gold);
            void Frame(float x,float y,float a,float b)
            {
                for(int i=-1;i<=1;i+=2)
                {
                    Beam(x+i*a/2,y,0,.055f,b,.11f);
                    Beam(x,y+i*b/2,0,a,.055f,.11f);
                }
            }
            void Ring(float x,float y,float z,float a,float b)
            {
                Vector3 last=new Vector3(x+a,y,z);
                for(int i=1;i<=segments;i++)
                {
                    float t=2*Mathf.PI*i/segments;
                    Vector3 v=new Vector3(x+a*Mathf.Cos(t),y+b*Mathf.Sin(t),z);
                    Draw(last,v,Paint.Gold);
                    last=v;
                }
            }
            void Wheel(float x,float y,float a)
            {
                Ring(x,y,0,a,a); Ring(x,y,0,a*.48f,a*.48f);
                Ring(x,y,.25f,a,a);
                Line3(x-a,y,0,x+a,y,0); Line3(x,y-a,0,x,y+a,0);
            }
            void Wing(int sign)
            {
                for(int j=0;j<5;j++)
                    Beam(sign*(j+.5f)*.26f,0,j*.035f,.25f,.12f,.88f-.09f*j);
            }
            switch(id)
            {
                case "A01": { for(int j=-2;j<=2;j++) Ring(0,0,j*.55f,.6f,.5f); for(int i=-1;i<=1;i+=2) Beam(i*.6f,0,0,.04f,.05f,2.3f); break; }
                case "A02": { Ring(0,0,0,1,.95f); Ring(0,0,0,.72f,.68f); Beam(0,-.33f,0,1.65f,.09f,.08f); break; }
                case "A03": { for(int i=-1;i<=1;i++) Beam(0,i*.36f,0,2.6f,.08f,.11f); break; }
                case "A04": { for(int i=-1;i<=1;i++) Beam(0,i*.45f,-.18f*i*i,2.1f,.43f,.08f); break; }
                case "A05": { Beam(0,0,0,1.5f,.08f,2.2f); for(int i=-1;i<=1;i++) Beam(0,-.1f,i*.88f,1.45f,.1f,.12f); break; }
                case "A06": { Frame(-.53f,0,.8f,1.75f);Frame(.59f,.33f,.82f,.74f); break; }
                case "B01": { Wing(-1);Beam(.85f,0,0,.15f,.48f,1); break; }
                case "B02": { Wing(1);Beam(-.85f,0,0,.15f,.48f,1); break; }
                case "B03": { Beam(0,0,0,2.6f,.35f,.07f);for(int i=-1;i<=1;i+=2) Beam(0,i*.18f,0,2.6f,.04f,.27f); break; }
                case "B04": { for(int i=-1;i<=1;i++) Ring(0,0,i*.55f,1.13f,.28f); break; }
                case "B05": { for(int i=-2;i<=2;i++) Beam(i*.5f,0,0,.49f,.065f,1.2f-.09f*i*i); break; }
                case "B06": { Line3(-1,-.6f,0,1,.6f,0);Line3(-1,-.5f,0,1,.7f,0);Ring(-1,-.55f,0,.1f,.1f);Ring(1,.65f,0,.1f,.1f); break; }
                case "C01": { Wing(1);Wing(-1); break; }
                case "C02": { for(int i=-1;i<=1;i+=2) Beam(i*.62f,0,0,1.14f,.11f,.53f);Beam(0,0,-.31f,2.52f,.06f,.06f); break; }
                case "C03": { Line3(-.85f,-.8f,0,.3f,1,0);Line3(.3f,1,0,.65f,1,0);Line3(.65f,1,0,.65f,-.8f,0);Beam(0,-.8f,0,1.8f,.1f,.22f); break; }
                case "C04": { Beam(.12f,0,0,.55f,1.9f,.1f);for(int j=-1;j<=1;j++) Beam(-.25f,j*.73f,0,.2f,.08f,.1f); break; }
                case "C05": { for(int i=-1;i<=1;i+=2) Beam(i*.76f,i*.17f,0,1,.16f,.42f); break; }
                case "C06": { for(int j=-1;j<=1;j+=2) {Beam(j*.61f,0,0,1.05f,.09f,.66f);Beam(j*.61f,-.21f,.46f,1.05f,.07f,.26f);} break; }
                default: Frame(0,0,1,1); break;
            }
        }
    }
}
