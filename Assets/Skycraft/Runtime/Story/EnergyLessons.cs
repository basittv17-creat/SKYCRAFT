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
        }
    }
}
