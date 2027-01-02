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
        }
    }
}
