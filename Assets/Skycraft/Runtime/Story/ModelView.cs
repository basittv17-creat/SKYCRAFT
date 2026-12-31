using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        float modelTurn=24;
        void InspectModel(string id,GUIStyle style)
        {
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
            float ratio=(id[2]-'0')*.06f;
            Cuboid(Vector3.zero,new Vector3(2,.35f+ratio,.8f),Paint.Sky);
            Cuboid(Vector3.up*.3f,new Vector3(1.1f,ratio,.5f),Paint.Gold);
        }
    }
}