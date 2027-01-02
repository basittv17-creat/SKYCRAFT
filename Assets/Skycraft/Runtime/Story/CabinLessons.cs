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
        }
    }
}
