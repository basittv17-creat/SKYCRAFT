using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        sealed partial class LessonBoard
        {
            public void Reserve()
            {
                if(choice==1) { Spokes(0,0,3,.28f,Paint.Sky); return; }
                if(choice==2) { Arrow(-5,0,5,0); return; }
                if(choice==3) { Circle(2,0,2); Arrow(-6,0,-1,0,Paint.Sky); return; }
                Box(0,0,9,6,Paint.Sky,.5f);
                for(int i=-1;i<=1;i++) Box(2.52f*i,.91f,1.39f,1.39f,Paint.Gold,.51f);
                if(choice<0)
                {
                    Stroke(6,-3,6,3,Paint.Cream);
                    float y=Mathf.SmoothStep(-3,.23f,t);
                    Arrow(9,y,6.5f,y);
                }
            }

            public void Supply()
            {
                Box(-6,0,5.4f,5.6f,Paint.Sky,.47f);
                for(int i=-1;i<=1;i+=2) Box(-6,1.7f*i,.86f,.86f,Paint.Gold,.5f);
                float x=Mathf.SmoothStep(-6,6,t*1.5f);
                Arrow(-2,1.7f,2,1.7f,Paint.Cream);
                Spokes(6,0,2.52f,Mathf.Max(0,t-.65f)*8,Paint.Copper);
                Box(x,0,.86f,.86f,Paint.Gold,.54f);
            }

            void Burst(float x,float y,float r,Paint p)
            {
                for(int i=0;i<8;i++)
                {
                    float a=i*Mathf.PI/4;
                    float dx=r*Mathf.Cos(a),dy=r*Mathf.Sin(a);
                    Stroke(x+dx*.26f,y+dy*.26f,x+dx,y+dy,p,.43f);
                }
            }

            public void Ignition()
            {
                if(choice==1) { Box(0,0,6,5); return; }
                if(choice==2) { Arrow(-1,0,-6,0,Paint.Copper); Arrow(1,0,6,0,Paint.Copper); return; }
                if(choice==3) { Spokes(0,0,3,.48f,Paint.Sky); return; }
                if(choice==0) { Burst(0,0,3.2f,Paint.Gold); return; }
                Box(-5,0,7,7,Paint.Sea);
                Burst(-5,0,Mathf.SmoothStep(.3f,2.55f,t*3),Paint.Gold);
                if(t>.34f) Arrow(-1,0,1,0);
                Spokes(5,0,2.9f,9*Mathf.Max(0,t-.5f),Paint.Sky);
            }
        }
    }
}
