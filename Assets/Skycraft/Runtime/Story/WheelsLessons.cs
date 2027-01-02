using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        sealed partial class LessonBoard
        {
            void Circle(float x,float y,float radius,Paint ink=Paint.Cream,float weight=.27f)=>
                TraceBulkhead(At(x,y),radius*scale,0,ink,Mathf.Max(1,weight*scale));

            public void Fork()
            {
                Paint p=choice<0?Paint.Gold:Paint.Sky;
                float width=choice==1?0:choice==2?3.4f:1.1f;
                Stroke(0,-4,0,-.86f,p,.65f);
                if(choice==3) { Stroke(0,-.86f,0,3.3f,p,.62f); return; }
                for(int i=-1;i<=1;i+=2)
                {
                    Stroke(0,-.86f,i*width,-.43f,p,.4f);
                    Stroke(i*width,-.43f,i*width,1.9f,p,.43f);
                }
                if(choice==1) Circle(0,1.93f,1.69f,p,.49f);
                else if(choice==2)
                    for(int i=-1;i<=1;i+=2) Stroke(i*width,1,i*width,3,p,1.5f);
                else
                {
                    Stroke(0,.65f,0,3.22f,Paint.Cream,1.23f);
                    if(choice<0) Arrow(6-2*t,1.6f,2,1.6f);
                }
            }

            void Spokes(float x,float y,float radius,float spin,Paint p)
            {
                Circle(x,y,radius,p,.43f);
                for(int i=0;i<3;i++)
                {
                    float a=spin+i*2*Mathf.PI/3;
                    Stroke(x,y,x+radius*Mathf.Cos(a),y+radius*Mathf.Sin(a),p);
                }
            }

            public void Pair()
            {
                Stroke(0,-4,0,4,Paint.Slate);
                for(int side=-1;side<=1;side+=2)
                {
                    float r=choice==2 || (side>0 && choice==1)?1.46f:2.82f;
                    float x=side>0 && choice==3?6.46f:side*4;
                    Circle(side*4,0,3.23f,Paint.Gold,.14f);
                    Spokes(x,0,r,side*(choice<0?t*4:0),Paint.Sky);
                }
            }

            void Box(float x,float y,float w,float h,Paint p=Paint.Cream,float stroke=.25f)=>
                TraceOpening(At(x,y),w*.5f*scale,h*.5f*scale,p,Mathf.Max(1,scale*stroke));

            public void Receipt()
            {
                if(choice<0)
                {
                    Box(4,0,6,6,Paint.Copper,.5f);
                    Stroke(-9,3,8,3,Paint.Slate,.46f);
                    float x=Mathf.SmoothStep(-6,4,t);
                    Spokes(x,.87f,1.9f,(x+6)/1.9f,Paint.Gold);
                    return;
                }
                Box(0,0,13,7,Paint.Sky);
                if(choice==0 || choice==1 || choice==3) Circle(choice==0?0:-2.7f,0,1.8f);
                if(choice==1) Circle(2.7f,0,1.8f);
                if(choice>=2) Box(choice==2?0:2.7f,0,3.6f,3.6f);
            }

            public void Resistance()
            {
                for(int row=0;row<2;row++)
                {
                    float y=-1+5*row;
                    Stroke(-9,y,9,y,Paint.Cream,.22f);
                    if(row==1)
                        for(int i=-9;i<9;i++) Stroke(i,y,i+.46f,y+.57f,Paint.Copper,.24f);
                    // Constant starting speed, different deceleration and stopping times.
                    float stop=row==0?.91f:.43f;
                    float elapsed=Mathf.Min(t,stop);
                    float distance=30*elapsed*(1-.5f*elapsed/stop);
                    float x=-7+distance;
                    Spokes(x,y-1.56f,1.26f,distance/1.26f,Paint.Gold);
                    if(t>=stop) Stroke(x+1.87f,y-2.8f,x+1.87f,y-.2f,Paint.Sky,.42f);
                }
            }

            public void Grip()
            {
                float press=choice<0?Mathf.SmoothStep(0,1,t*1.6f):1;
                bool flexible=choice<=0 || choice==2;
                bool slips=choice==1 || choice==2;
                Stroke(-9,2.25f,9,2.25f,Paint.Cream,.26f);
                for(int i=-8;i<=8;i+=2) Stroke(i,2.2f,i,1.63f,Paint.Slate,.69f);
                float y=-1.15f+2.12f*press;
                float shift=slips?2:0;
                for(int i=-5;i<5;i++)
                {
                    float notch=flexible?press*.65f:0;
                    Stroke(i+shift,y+(i%2!=0?notch:0),i+1+shift,y+(i%2==0?notch:0),
                        choice<0?Paint.Gold:Paint.Sky,.59f);
                }
                if(choice==3) for(int i=-5;i<=5;i+=2) Stroke(i,y,i,y+.9f,Paint.Sky,.46f);
                if(slips) Arrow(-3,-2,4,-2);
                else Arrow(0,-4,0,y-.97f);
            }
        }
    }
}
