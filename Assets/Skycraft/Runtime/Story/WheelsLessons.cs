using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        sealed partial class LessonBoard
        {
            void Circle(float x,float y,float radius,Paint ink=Paint.Cream,float weight=.27f)=>
                TraceBulkhead(At(x,y),radius*scale,0,ink,Mathf.Max(1,weight*scale));

            public void Fork()
            {
                Paint p=choice<0?Paint.Gold:Paint.Sky;
                float width=choice==1?0:choice==2?3.4f:1.1f;
                Stroke(0,-4,0,-.86f,p,.65f);
                if(choice==3) { Stroke(0,-.86f,0,3.3f,p,.62f); return; }
                for(int i=-1;i<=1;i+=2)
                {
                    Stroke(0,-.86f,i*width,-.43f,p,.4f);
                    Stroke(i*width,-.43f,i*width,1.9f,p,.43f);
                }
                if(choice==1) Circle(0,1.93f,1.69f,p,.49f);
                else if(choice==2)
                    for(int i=-1;i<=1;i+=2) Stroke(i*width,1,i*width,3,p,1.5f);
                else
                {
                    Stroke(0,.65f,0,3.22f,Paint.Cream,1.23f);
                    if(choice<0) Arrow(6-2*t,1.6f,2,1.6f);
                }
            }
        }
    }
}
