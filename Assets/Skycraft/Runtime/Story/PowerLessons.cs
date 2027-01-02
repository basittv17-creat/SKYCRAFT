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
        }
    }
}
