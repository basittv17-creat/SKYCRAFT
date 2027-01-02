using Skycraft.Art;
using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        // Toy exhibits share the visitor timeline. Scrubbing reconstructs the entire
        // frame from t without spending credits, moving cargo or advancing the story.
        static void DrawSystemsExhibit(int site,float t,Vector2 centre,float scale)
        {
            Vector2 Point(float x,float y)=>centre+new Vector2(x,y)*scale;
            void Stroke(Vector2 a,Vector2 b,Paint paint,float weight=.18f)=>
                MapInk.Line(a,b,Mathf.Max(1,scale*weight),paint);
            void Arrow(Vector2 start,Vector2 end,Paint paint)
            {
                var axis=(end-start).normalized*scale*.55f;
                var side=new Vector2(-axis.y,axis.x)*.65f;
                Stroke(start,end,paint,.23f);
                Stroke(end,end-axis+side,paint);
                Stroke(end,end-axis-side,paint);
            }
            void Ring(Vector2 origin,float radius,Paint paint)
            {
                Vector2 prev=origin+Vector2.right*(scale*radius);
                for(int i=1;i<=24;i++)
                {
                    float a=i*Mathf.PI/12;
                    var next=origin+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(radius*scale);
                    Stroke(prev,next,paint);
                    prev=next;
                }
            }
            void Tile(Vector2 origin,float size,Paint paint)
            {
                float width=size*scale;
                Fill(new Rect(origin.x-width/2,origin.y-width/2,width,width),paint);
            }
            if(site==4)
            {
                // The casing stays closed. Motion and heat have distinct visual cues.
                var hub=Point(0,0);
                var casing=new Rect(Point(-4,-3.7f),new Vector2(8,7.4f)*scale);
                Fill(casing,Paint.Slate);
                MapInk.Frame(casing);
                Ring(hub,2.8f,Paint.Cream);
                float angle=t*t*3.25f*Mathf.PI;
                for(int i=0;i<5;i++)
                {
                    float a=angle+i*2*Mathf.PI/5;
                    var ray=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                    Stroke(hub,hub+ray*2.6f*scale,i==0?Paint.Gold:Paint.Sky,.4f);
                }
                Tile(hub,.68f,Paint.Ink);
                for(int side=-1;side<=1;side+=2)
                    for(int row=-1;row<=1;row++)
                    {
                        float y=row*1.8f;
                        float distance=4.7f+2.7f*Mathf.Clamp01((t-.2f)*1.25f);
                        Arrow(Point(side*distance,y),Point(side*(distance+1.9f),y),Paint.Copper);
                    }
                return;
            }

            if(site==5)
            {
                // Two separate transfers, then one replenishment from the reserve tray.
                Vector2 SlotPoint(int i)=>Point(-8+1.65f*i,0);
                var lamp=Point(6,0);
                var tray=Point(-3.05f,3.25f);
                float Transfer(float start)=>Mathf.SmoothStep(0,1,Mathf.Clamp01((t-start)/.2f));
                float first=Transfer(.05f),second=Transfer(.3f),refill=Transfer(.7f);
                for(int i=0;i<5;i++)
                {
                    Tile(SlotPoint(i),1.42f,Paint.Slate);
                    if(i<3) Tile(SlotPoint(i),1,Paint.Gold);
                }
                if(first<1) Tile(Vector2.Lerp(SlotPoint(4),lamp,first),1,Paint.Gold);
                if(second<1) Tile(Vector2.Lerp(SlotPoint(3),lamp,second),1,Paint.Gold);
                Tile(tray,1.42f,Paint.Sea);
                Tile(Vector2.Lerp(tray,SlotPoint(3),refill),1,Paint.Gold);
                bool lit=first>=1;
                Ring(lamp,1.2f,lit?Paint.Gold:Paint.Cream);
                Stroke(Point(5.3f,1.55f),Point(6.7f,1.55f),Paint.Slate,.42f);
                if(lit)
                    for(int i=0;i<7;i++)
                    {
                        float a=(i-3)*Mathf.PI/6;
                        var ray=new Vector2(Mathf.Sin(a),-Mathf.Cos(a))*scale;
                        Stroke(lamp+ray*1.6f,lamp+ray*(second>=1?3.1f:2.3f),Paint.Gold);
                    }
                // The sensor trace rises with the two levels of light.
                Stroke(Point(1,3.5f),Point(3,3.5f),Paint.Cream);
                float level=second>=1?1.4f:lit?2.5f:3.5f;
                Stroke(Point(3,3.5f),Point(3,level),Paint.Sky);
                Stroke(Point(3,level),Point(4.5f,level),Paint.Sky);
                return;
            }

            var dial=Point(-5,0);
            var screen=Point(5,0);
            Ring(dial,3,Paint.Cream);
            for(int i=0;i<12;i++)
            {
                float a=i*Mathf.PI/6;
                var ray=new Vector2(Mathf.Sin(a),-Mathf.Cos(a))*scale;
                Stroke(dial+ray*2.6f,dial+ray*3,i==0?Paint.Gold:Paint.Slate);
            }
            float turn=Mathf.SmoothStep(0,Mathf.PI/2,Mathf.Clamp01(t/.45f));
            Arrow(dial,dial+new Vector2(Mathf.Sin(turn),-Mathf.Cos(turn))*2.15f*scale,Paint.Gold);
            var panel=new Rect(Point(2,-2.5f),new Vector2(6,5)*scale);
            Fill(panel,Paint.Slate);
            MapInk.Frame(panel);
            if(t>=.45f && t<.85f)
                Tile(Point(Mathf.Lerp(-1.5f,1.5f,(t-.45f)/.4f),0),.65f,Paint.Sky);
            if(t>=.85f) Arrow(screen-Vector2.right*1.7f*scale,screen+Vector2.right*1.7f*scale,Paint.Snow);
        }
    }
}
