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

            void ChargeIcon(float x,int units)
            {
                Box(x,0,7,4,Paint.Snow,.37f);
                Stroke(x+3.74f,-.53f,x+3.74f,.53f,Paint.Snow,.48f);
                for(int i=0;i<units;i++)
                    Stroke(x-2.29f+1.53f*i,-.78f,x-2.29f+1.53f*i,.78f,Paint.Gold,.93f);
            }

            public void Battery()
            {
                if(choice==2) { Circle(0,0,3); Arrow(0,0,1,-1.8f); return; }
                if(choice==3) { Arrow(-4,0,4,0); return; }
                if(choice==0) { ChargeIcon(0,3); return; }
                bool lit=choice==1 || t>=.72f;
                float lamp=choice==1?0:5;
                if(choice<0)
                {
                    ChargeIcon(-5,t<.27f?4:3);
                    if(!lit && t>=.27f)
                    {
                        float x=Mathf.Lerp(-2.7f,lamp,(t-.27f)/.45f);
                        Box(x,0,.63f,.63f,Paint.Gold,.42f);
                    }
                }
                if(lit) Burst(lamp,0,3,Paint.Gold);
                Circle(lamp,0,1.54f,lit?Paint.Snow:Paint.Slate,.49f);
                Stroke(lamp-.62f,2.08f,lamp+.62f,2.08f,Paint.Cream,.5f);
            }

            public void Recharge()=>DrawSystemsExhibit(5,t,centre,scale);

            void Emblem(float x,float y,bool star,Paint p)
            {
                if(star)
                {
                    Vector2 Point(int i)
                    {
                        float r=i%2==0?1.61f:.78f;
                        float a=i*Mathf.PI/5;
                        return At(x+r*Mathf.Sin(a),y-r*Mathf.Cos(a));
                    }
                    for(int i=0;i<10;i++) MapInk.Line(Point(i),Point(i+1),scale*.22f,p);
                }
                else
                {
                    for(int i=0;i<12;i++)
                    {
                        float a=(i-6)*Mathf.PI/12,b=a+Mathf.PI/12;
                        foreach(float r in new[]{.68f,-.37f})
                            Stroke(x-.42f-r*Mathf.Cos(a)*1.5f,y+1.55f*Mathf.Sin(a),
                                x-.42f-r*Mathf.Cos(b)*1.5f,y+1.55f*Mathf.Sin(b),p);
                    }
                }
            }

            public void Distribution()
            {
                for(int row=0;row<2;row++)
                {
                    float y=row*4.6f-2.3f;
                    Emblem(6,y,row==0,Paint.Sky);
                    Emblem(Mathf.SmoothStep(-7,2,t*2-row),y,row==0,Paint.Gold);
                }
            }
        }
    }
}
