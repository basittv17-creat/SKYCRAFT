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
        }
    }
}
