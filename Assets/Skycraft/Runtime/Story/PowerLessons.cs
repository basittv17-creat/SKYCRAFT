using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        sealed partial class LessonBoard
        {
            public void Motor()
            {
                Box(1,0,8,7,Paint.Sea,.53f);
                float transfer=Mathf.SmoothStep(-8,-3.7f,t*4);
                if(t<.25f) Box(transfer,0,1,1,Paint.Gold,.49f);
                Arrow(-8,1.85f,-4,1.85f);
                float u=Mathf.Max(0,t-.25f);
                float a=u*u*18;
                Spokes(1,0,2.45f,a,Paint.Sky);
                Stroke(1,0,1+2.4f*Mathf.Cos(a),2.4f*Mathf.Sin(a),Paint.Snow,.54f);
                if(t>.25f)
                    for(int i=-1;i<=1;i++) Arrow(6,2*i,7.5f+2*u,2*i,Paint.Copper);
            }

            public void Thrust()
            {
                if(choice>=0)
                {
                    float thrust=choice==0 || choice==2?1:-1;
                    float air=choice==1 || choice==2?1:-1;
                    Arrow(-4*thrust,-1.6f,4*thrust,-1.6f);
                    Arrow(-4*air,1.6f,4*air,1.6f,Paint.Sky);
                    return;
                }
                float x=6*t;
                Stroke(x-6,0,x,0,Paint.Cream,1.24f);
                Stroke(x-5,0,x-6,-1.6f,Paint.Cream,.78f);
                Stroke(x-3,0,x-2,-1.3f,Paint.Sea,.98f);
                float h=2.16f*Mathf.Cos(6*Mathf.PI*t);
                Stroke(x+.65f,-h,x+.65f,h,Paint.Snow,.53f);
                Stroke(x,0,x+1.04f,0,Paint.Gold,.69f);
                for(int side=-1;side<=1;side+=2)
                {
                    float a=3-8*t,y=side*3.18f;
                    Arrow(a,y,a-4,y,Paint.Sky);
                }
            }

            public void Cradle()
            {
                if(choice==1) { Spokes(0,0,3,.49f,Paint.Sky); return; }
                if(choice==2) { Box(0,0,8,6,Paint.Cream,.63f); return; }
                if(choice==3) { for(int i=-1;i<=1;i++) Arrow(-3,i*2,3,i*2,Paint.Copper); return; }
                Stroke(-6,3,6,3,Paint.Cream,.61f);
                Stroke(-3,1,3,1,Paint.Gold,.51f);
                for(int side=-1;side<=1;side+=2)
                {
                    Stroke(3*side,1,3*side,-1,Paint.Gold,.51f);
                    Stroke(2*side,1,4*side,3,Paint.Gold,.51f);
                }
                if(choice<0)
                {
                    float y=Mathf.SmoothStep(-3.06f,-.84f,t*2);
                    Box(0,y,4.74f,2.78f,Paint.Sky,.56f);
                    Spokes(0,y,.94f,Mathf.Max(0,t-.5f)*5,Paint.Snow);
                    Arrow(-5,-2,-5,1.8f);
                }
            }

            public void Cover()
            {
                Box(0,0,4.7f,3,Paint.Sky,.52f);
                Circle(0,0,.72f,Paint.Sky);
                if(choice==1) Circle(0,0,1.31f,Paint.Cream,.47f);
                else if(choice==2) Box(0,0,7,7);
                else if(choice==3) Stroke(-7,-2.25f,7,-2.25f,Paint.Cream,.73f);
                else
                {
                    float y=choice<0?Mathf.SmoothStep(-1,0,t*1.9f):0;
                    TraceBulkhead(At(0,y),5.61f*scale,2,choice<0?Paint.Gold:Paint.Cream,.52f*scale);
                    if(choice<0) Arrow(9,0,6.45f,0);
                }
            }

            public void Cooling()
            {
                Stroke(0,-4,0,4,Paint.Slate);
                for(int panel=0;panel<2;panel++)
                {
                    float x=panel==0?-5:5;
                    float f=choice<0?t*(panel==0?1:.47f):.8f;
                    bool inward=choice==1 || choice==panel+2;
                    Box(x,0,3,5,Paint.Sky);
                    Stroke(x,1.48f,x,-1.36f+2*f,Paint.Copper,1.14f);
                    for(int i=-1;i<=1;i+=2)
                    {
                        float a=x+i*1.86f,b=x+i*(3.19f+1.05f*f);
                        Arrow(inward?b:a,0,inward?a:b,0,Paint.Copper);
                    }
                }
            }

            public void Exchange()
            {
                Box(0,0,4,6,Paint.Cream,.51f);
                Arrow(-9,-1,-3,-1,Paint.Sky);
                Arrow(3,-1,9,-1,Paint.Copper);
                for(int i=0;i<2;i++)
                {
                    Circle(-9+i*1.74f+4*t,1.15f,.56f,Paint.Sky);
                    Box(3.15f+i*1.74f+4*t,1.15f,1,1,Paint.Copper);
                }
            }
        }
    }
}
