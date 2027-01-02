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
                float angle=.44f*Mathf.Sin(2*Mathf.PI*t);
                float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                void Side(float x,float y,float u,float v,Paint p,float w)=>
                    Stroke(c*x-s*y,s*x+c*y,c*u-s*v,s*u+c*v,p,w);
                Side(-5,0,5,0,Paint.Sky,.85f);
                Side(-4,-.5f,-2,-.98f,Paint.Sea,.86f);
                Side(-5,0,-6,0,Paint.Snow,1.08f);
                Side(-2,.04f,1,.04f,Paint.Cream,.45f);
                Side(3.9f,0,5,-1.8f,Paint.Sky,.6f);
                Side(4,0,6,.62f*Mathf.Sin(2*Mathf.PI*t),Paint.Gold,.49f);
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
        }
    }
}
