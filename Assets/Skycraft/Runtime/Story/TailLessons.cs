using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        sealed partial class LessonBoard
        {
            public void Pitch()
            {
                for(int i=-9;i<=8;i+=2) Stroke(i,0,i+1,0,Paint.Slate,.14f);
                float angle=.44f*Mathf.Sin(1.5f*Mathf.PI*t);
                float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                void Side(float x,float y,float u,float v,Paint p,float w)=>
                    Stroke(c*x-s*y,s*x+c*y,c*u-s*v,s*u+c*v,p,w);
                Side(-5,0,5,0,Paint.Sky,.85f);
                Side(-4,-.5f,-2,-.98f,Paint.Sea,.86f);
                Side(-5,0,-6,0,Paint.Snow,1.08f);
                Side(-2,.04f,1,.04f,Paint.Cream,.45f);
                Side(3.9f,0,5,-1.8f,Paint.Sky,.6f);
                Side(4,0,6,.62f*Mathf.Sin(1.5f*Mathf.PI*t),Paint.Gold,.49f);
                Arrow(-8,0,-8,-3);
                Arrow(-8,0,-8,3);
            }

            public void Fin()
            {
                float y=choice==2?-1:1;
                float x=choice==3?-1:1;
                float h=choice==1?.65f:4.6f;
                float half=choice==1?4.5f:2.25f;
                float baseY=2.3f*y;
                if(choice<0)
                {
                    Stroke(-9,baseY,3,baseY,Paint.Sky,.9f);
                    Stroke(-7,1,-5,1,Paint.Cream,.56f);
                    Arrow(-7,-1.1f,-6+3*t,-1.1f,Paint.Sky);
                }
                Paint ink=choice<0?Paint.Gold:Paint.Snow;
                Stroke(-half*x,baseY,half*x,baseY,ink,.4f);
                Stroke(-half*x,baseY,(half-1.4f)*x,baseY-y*h,ink,.4f);
                Stroke((half-1.4f)*x,baseY-y*h,half*x,baseY-y*h,ink,.4f);
                Stroke(half*x,baseY-y*h,half*x,baseY,ink,.4f);
            }

            void ToyAbove(float x,float y,float size,float rotation)
            {
                float c=size*Mathf.Cos(rotation),s=size*Mathf.Sin(rotation);
                void Top(float a,float b,float u,float v,Paint p,float w)=>
                    Stroke(x+c*a-s*b,y+s*a+c*b,x+c*u-s*v,y+s*u+c*v,p,w*size);
                Top(0,-3,0,3,Paint.Sky,.77f);
                Top(-4,-.6f,4,-.6f,Paint.Cream,.94f);
                Top(-1.6f,2.7f,1.6f,2.7f,Paint.Sea,.63f);
                Top(0,-3,0,-3.8f,Paint.Snow,.69f);
                Top(0,2.8f,0,3.85f,Paint.Gold,.42f);
            }

            public void Yaw()
            {
                if(choice>=0)
                {
                    float angle=choice==0?.83f:choice==1?-.83f:choice==2?0:Mathf.PI;
                    ToyAbove(0,0,.62f,0);
                    Arrow(0,0,4.2f*Mathf.Sin(angle),-4.2f*Mathf.Cos(angle));
                    return;
                }
                for(int n=-4;n<=4;n++) Stroke(0,n-.2f,0,n+.2f,Paint.Slate,.16f);
                ToyAbove(0,0,1,.83f*Mathf.SmoothStep(0,1,t*1.45f));
            }

            void Bank(float x,float y,float span,float tilt)
            {
                float dx=span*Mathf.Cos(tilt),dy=span*Mathf.Sin(tilt);
                Stroke(x-span,y,x+span,y,Paint.Slate,.14f);
                Stroke(x-dx,y-dy,x+dx,y+dy,Paint.Sky,.64f);
                Stroke(x,y,x+dy*.35f,y-dx*.35f,Paint.Cream,.37f);
                for(int i=-1;i<=1;i+=2)
                    Stroke(x+dx*i*.68f,y+dy*i*.68f,x+dx*i,y+dy*i,Paint.Gold,.73f);
                Stroke(x-.22f,y,x+.22f,y,Paint.Snow,1.18f);
            }

            public void Roll()
            {
                Bank(0,0,7.6f,.47f*Mathf.Sin(t*Mathf.PI*1.5f));
                Arrow(9,-1,9,1.9f);
                Arrow(-9,1,-9,-1.9f);
            }

            public void Flow()
            {
                if(choice>=0)
                {
                    Stroke(-6,-.45f,0,-.45f,Paint.Sky,.48f);
                    Arrow(0,-.45f,choice==3?-4:5,choice==0?2:choice==1?-.45f:choice==2?-2.9f:2);
                    return;
                }
                for(int row=0;row<2;row++)
                {
                    float y=-2.2f+row*4;
                    float bend=row*Mathf.SmoothStep(0,1,t*1.7f);
                    Stroke(-6,y,-4,y-.45f,Paint.Sky,.72f);
                    Stroke(-4,y-.45f,0,y,Paint.Sky,.72f);
                    Stroke(-6,y,0,y,Paint.Sky,.49f);
                    Stroke(0,y,2.65f,y+bend,Paint.Gold,.48f);
                    Stroke(-9,y-1.42f,0,y-1.42f);
                    Arrow(0,y-1.42f,8,y-1.42f+3*bend);
                    float x=Mathf.Lerp(-8,7,t);
                    float h=y-1.42f+Mathf.Max(0,x)*.375f*bend;
                    Stroke(x-.25f,h,x+.25f,h,Paint.Gold,.48f);
                }
            }
        }
    }
}
