using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        sealed partial class LessonBoard
        {
            public void Yoke()
            {
                float a=choice<0?.56f*Mathf.Sin(1.5f*Mathf.PI*t):-.56f;
                float c=Mathf.Cos(a),s=Mathf.Sin(a);
                Stroke(-5,0,-5,3.24f,Paint.Cream,.54f);
                for(int i=-1;i<=1;i+=2)
                {
                    float x=-5+2.8f*i*c,y=2.8f*i*s;
                    Stroke(-5,0,x,y,Paint.Gold,.58f);
                    Stroke(x-s,y+c,x+s,y-c,Paint.Sea,.73f);
                }
                if(choice<=0) Bank(4.8f,0,4,a);
                else if(choice==1)
                {
                    Stroke(2,1.38f,8,-1.38f,Paint.Cream,.94f);
                    Stroke(2,1.38f,1.44f,0,Paint.Sea,.54f);
                    Arrow(8,2,8,-.2f);
                }
                else if(choice==2) ToyAbove(5,0,.84f,.86f);
                else Burst(5,0,3.13f,Paint.Gold);
            }

            public void Pedals()
            {
                int moving=choice==1 || choice==3?1:-1;
                int direction=choice==1 || choice==2?1:-1;
                float slide=choice<0?Mathf.SmoothStep(0,1,t*1.5f):1;
                Stroke(0,-1,0,4.1f,Paint.Slate);
                for(int side=-1;side<=1;side+=2)
                {
                    bool selected=moving==side;
                    float h=2.2f-(selected?slide*1.41f:0);
                    Box(side*3,h,3,3,selected?Paint.Gold:Paint.Sky,.46f);
                    Stroke(side*3-.91f,h+.65f,side*3+.91f,h+.65f);
                }
                Arrow(0,-3,direction*(2+4*slide),-3);
            }

            public void Relay()
            {
                for(int row=0;row<3;row++)
                {
                    float y=3.15f*(row-1);
                    Paint p=row==0?Paint.Gold:row==1?Paint.Sky:Paint.Snow;
                    float u=Mathf.SmoothStep(0,1,3*t-row);
                    Box(-6,y,4,2.56f,p);
                    Box(6,y,4,2.56f,Paint.Slate);
                    Arrow(-3,y,3,y,p);
                    for(int i=0;i<=row;i++)
                    {
                        float offset=.89f*(i-row*.5f);
                        Stroke(-6+offset,y-.63f,-6+offset,y+.63f,p,.36f);
                        float x=-6+12*u+offset;
                        Stroke(x,y-.63f,x,y+.63f,p,.36f);
                    }
                }
            }

            public void PowerRequest()
            {
                Box(-5,0,8,7,Paint.Sea,.38f);
                Stroke(-7.46f,-2.34f,-7.46f,2.34f,Paint.Cream);
                float y=2.29f-4.58f*t;
                Stroke(-8.24f,y,-6.69f,y,Paint.Gold,.64f);
                for(int i=0;i<4;i++)
                    Stroke(-5.82f,2.12f-1.37f*i,-2.56f,2.12f-1.37f*i,t*4>=i?Paint.Gold:Paint.Slate,.73f);
                Spokes(5,0,3.23f,t*(1+12*t),Paint.Sky);
            }

            public void Altitude()
            {
                float rise=Mathf.SmoothStep(0,1,t);
                float y=1.98f-4.3f*rise;
                Stroke(-9,3.65f,-1,3.65f,Paint.Sky,.36f);
                Arrow(-8.57f,3.36f,-8.57f,y);
                Stroke(-6.3f,y,-2.1f,y,Paint.Snow,.77f);
                Stroke(-6.27f,y,-6.56f,y-1.29f,Paint.Cream,.43f);
                Stroke(-4.86f,y,-3.62f,y-.67f,Paint.Sea,.57f);
                Circle(5,0,3.72f,Paint.Gold,.43f);
                for(int i=-4;i<=4;i++)
                {
                    float a=i*.51f;
                    Stroke(5+2.94f*Mathf.Sin(a),-2.94f*Mathf.Cos(a),5+3.51f*Mathf.Sin(a),-3.51f*Mathf.Cos(a));
                }
                float angle=(rise-.5f)*4.08f;
                Arrow(5,0,5+2.59f*Mathf.Sin(angle),-2.59f*Mathf.Cos(angle));
            }

            public void DirectionMessage()
            {
                if(choice<0)
                {
                    DrawSystemsExhibit(6,t,centre,scale);
                    return;
                }
                Box(0,0,8,8,Paint.Sky,.46f);
                Stroke(-.64f,-3.67f,.64f,-3.67f,Paint.Gold,.53f);
                Arrow(0,0,choice==0?3:choice==1?-3:0,choice==2?-3:choice==3?3:0,Paint.Snow);
            }
        }
    }
}
