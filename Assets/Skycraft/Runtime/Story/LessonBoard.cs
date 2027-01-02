using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        // A twenty by ten classroom drawing. Positive Y points down, as on the map.
        // Each still uses the very same strokes as the corresponding animation.
        sealed partial class LessonBoard
        {
            readonly Vector2 centre;
            readonly float scale,t;
            readonly int choice;
            public LessonBoard(Rect r,float progress,int option)
            {
                centre=r.center;
                scale=Mathf.Min(r.width/21,r.height/10);
                t=progress;
                choice=option;
            }
            Vector2 At(float x,float y)=>centre+new Vector2(x,y)*scale;

            void Stroke(float x,float y,float u,float v,Paint p=Paint.Cream,float w=.27f)=>
                MapInk.Line(At(x,y),At(u,v),Mathf.Max(1,w*scale),p);

            void Arrow(float x,float y,float u,float v,Paint p=Paint.Gold)
            {
                Vector2 d=new Vector2(u-x,v-y).normalized;
                Stroke(x,y,u,v,p);
                for(int i=-1;i<=1;i+=2)
                    Stroke(u,v,u-.82f*d.x+i*.57f*d.y,v-.82f*d.y-i*.57f*d.x,p);
            }

            public void HorizontalTail()
            {
                // Looking from above and slightly behind the toy.
                Stroke(0,-4,0,3.1f,choice==3?Paint.Gold:Paint.Cream,.84f);
                Stroke(-7,-1.4f,7,-1.4f,choice==2?Paint.Gold:Paint.Sky,1.36f);
                Stroke(0,3,0,.45f,choice==1?Paint.Gold:Paint.Sea,.54f);
                float reach=choice<0?Mathf.SmoothStep(.6f,3,t*1.4f):3;
                Stroke(-reach,3,reach,3,choice<=0?Paint.Gold:Paint.Sky,.73f);
                if(choice<0) Arrow(6,1.3f,reach+.6f,3);
            }
        }

        static void DrawBoard(LessonCard card,float time,int option=-1)
        {
            float height=option<0?Mathf.Clamp(Screen.height*.28f,132,290):94;
            var r=GUILayoutUtility.GetRect(100,height,GUILayout.ExpandWidth(true));
            if(Event.current.type!=EventType.Repaint) return;
            Fill(r,Paint.Ink);
            card.Draw(new LessonBoard(r,time,option));
            MapInk.Frame(r);
        }

        string activeDrawing;
        float drawingStart,drawingTime;
        bool drawingHeld;

        void Demonstrate(string key,LessonCard card,GUIStyle s)
        {
            if(activeDrawing!=key)
            {
                activeDrawing=key;
                drawingStart=Time.unscaledTime;
                drawingHeld=Option("reduce");
                drawingTime=drawingHeld?1:0;
            }
            if(Option("reduce")) drawingHeld=true;
            if(!drawingHeld)
            {
                drawingTime=Mathf.Clamp01((Time.unscaledTime-drawingStart)/5);
                if(drawingTime>=1) drawingHeld=true;
            }
            DrawBoard(card,drawingTime);
            float frame=GUILayout.HorizontalSlider(drawingTime,0,1);
            if(!Mathf.Approximately(frame,drawingTime)) { drawingTime=frame; drawingHeld=true; }
            if(Option("reduce"))
            {
                if(ActionButton(Say("اگلا منظر","Next frame"),s))
                    drawingTime=drawingTime>=1?0:Mathf.Min(1,drawingTime+.25f);
            }
            else if(ActionButton(!drawingHeld?Say("روکیں","Pause"):
                drawingTime>=1?Say("دوبارہ","Replay"):Say("جاری رکھیں","Resume"),s))
            {
                if(drawingTime>=1) drawingTime=0;
                drawingHeld=!drawingHeld;
                drawingStart=Time.unscaledTime-drawingTime*5;
            }
        }
    }
}
