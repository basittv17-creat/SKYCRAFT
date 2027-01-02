using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        sealed partial class LessonBoard
        {
            public void View()
            {
                if(choice<0) { DrawCabin("H01",t,centre,scale); return; }
                Box(0,0,10,7,Paint.Sky,.43f);
                if(choice==0 || choice==2)
                {
                    Stroke(-4,2.42f,-1,-1.1f,Paint.Sea,.66f);
                    if(choice==0)
                    {
                        Stroke(-1,-1.1f,0,-2.35f,Paint.Snow,.67f);
                        Stroke(0,-2.35f,1,-1.1f,Paint.Snow,.67f);
                        Stroke(1,-1.1f,4,2.42f,Paint.Sea,.66f);
                    }
                    else Stroke(1.97f,-.55f,1.97f,.55f,Paint.Slate,5.36f);
                }
                else
                {
                    Stroke(-1.56f,0,1.56f,0,Paint.Slate,6.23f);
                    if(choice==3) for(int i=-1;i<=1;i++) Stroke(i*2-1,1.96f,i*2+1,-1.96f,Paint.Snow,.4f);
                }
            }

            public void Seating()
            {
                if(choice<0) { DrawCabin("H02",t,centre,scale); return; }
                Stroke(-9,3.64f,9,3.64f,Paint.Slate,.42f);
                Stroke(-9,3.64f,-9,-2,Paint.Sea,.48f);
                Stroke(-9,-2,-5.7f,-4,Paint.Sea,.48f);
                Stroke(-5.7f,-4,9,-4,Paint.Sea,.48f);
                int side=choice==1?-1:1;
                if(choice!=3) Stroke(side*(choice==2?-2:-4),-3,side*-2,2,Paint.Sky,.51f);
                float end=choice==2?2:5;
                Stroke(side*-2,2,side*end,2,Paint.Sky,.51f);
                Stroke(-side,2,-side,3.44f,Paint.Cream,.5f);
                Stroke(side*(end-1),2,side*(end-1),3.44f,Paint.Cream,.5f);
            }

            public void Harness()
            {
                if(choice<0) { DrawCabin("H03",t,centre,scale); return; }
                Box(0,0,8,8,Paint.Slate,.43f);
                if(choice==0)
                {
                    for(int side=-1;side<=1;side+=2) Stroke(3*side,-3,.67f*side,.36f,Paint.Sky,.58f);
                    Stroke(-1.3f,1.25f,-.26f,2.33f,Paint.Snow,.5f);
                    Stroke(-.26f,2.33f,1.6f,.54f,Paint.Snow,.5f);
                }
                else if(choice==1) Box(0,1.2f,5.1f,1.66f,Paint.Cream,.64f);
                else if(choice==2) for(int i=-1;i<=1;i+=2) Arrow(-2,i,2,i,Paint.Sky);
                else Emblem(0,0,true,Paint.Gold);
            }

            void Watch(float x,float y)
            {
                for(int i=-1;i<=1;i+=2)
                {
                    Stroke(x-2.4f,y,x,y+i*1.46f);
                    Stroke(x,y+i*1.46f,x+2.4f,y);
                }
                Circle(x,y,.71f,Paint.Sky,.47f);
            }

            public void Visibility()
            {
                if(choice==1) { Box(0,0,6,4); Arrow(-8,0,-4,0); Arrow(4,0,8,0); return; }
                if(choice==2) { Spokes(0,0,3,.68f,Paint.Sky); Stroke(3.27f,-1,3.27f,1,Paint.Copper,.91f); return; }
                if(choice==3) { Box(0,0,7,5); Box(0,0,2,2,Paint.Gold); return; }
                Watch(-6,0);
                MapInk.Plane(At(3,0),scale*3.87f,Paint.Slate);
                float power=choice==0?1:Mathf.SmoothStep(.12f,1,t*1.6f);
                for(int i=-1;i<=1;i++)
                    Burst(3+3.8f*i,i==0?3.2f:1.12f,power,Paint.Gold);
            }

            public void Vent()
            {
                if(choice<0) { DrawCabin("H05",t,centre,scale); return; }
                Box(2.5f,0,12,7,Paint.Slate,.46f);
                for(int i=-2;i<=2;i++) Stroke(-4.32f,i,-2.72f,i,Paint.Cream,.29f);
                Circle(6,-1,.85f,Paint.Sky);
                Stroke(6,.1f,6,2,Paint.Sky,.58f);
                if(choice==0) Arrow(-9,0,3,0);
                if(choice==1) Arrow(3,0,-9,0);
                if(choice==2) Arrow(-7,3,-7,-3);
                if(choice==3) { Arrow(-1,1,3,1); Arrow(3,-1,-1,-1); }
            }

            public void Supplies()=>DrawCabin("H06",t,centre,scale);
        }
    }
}
