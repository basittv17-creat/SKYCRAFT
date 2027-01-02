using UnityEngine;

namespace Skycraft.Art
{
    public static class MapInk
    {
        public static bool Contrast { get; internal set; }
        public static Color Colour(Paint ink)
        {
            if(!Contrast) return Paints.Tint(ink);
            return ink switch
            {
                Paint.Ink=>Color.black, Paint.Gold=>new Color32(255,218,26,255),
                Paint.Sky=>new Color32(93,216,255,255), Paint.Sea=>new Color32(0,202,166,255),
                Paint.Copper=>new Color32(255,127,78,255), Paint.Snow=>Color.white,
                Paint.Slate=>new Color32(106,119,137,255), _=>Paints.Tint(ink)
            };
        }

        static readonly Vector2[] Wing = {
            new Vector2(0,-1), new Vector2(.15f,-.35f), new Vector2(1,.2f),
            new Vector2(1,.38f), new Vector2(.13f,.2f), new Vector2(.09f,.7f),
            new Vector2(.4f,.92f), new Vector2(0,.8f), new Vector2(-.4f,.92f),
            new Vector2(-.09f,.7f), new Vector2(-.13f,.2f), new Vector2(-1,.38f),
            new Vector2(-1,.2f), new Vector2(-.15f,-.35f)
        };

        public static void Line(Vector2 a,Vector2 b,float width,Paint ink)
        {
            if(Event.current.type!=EventType.Repaint || width<=0) return;
            Vector2 delta=b-a;
            if(delta.sqrMagnitude<.01f) return;
            Matrix4x4 matrix=GUI.matrix;
            Color old=GUI.color;
            try
            {
                GUI.color=Colour(ink);
                if(Contrast) width=Mathf.Max(width,2);
                GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,a);
                GUI.DrawTexture(new Rect(a.x-width*.5f,a.y-width*.5f,delta.magnitude+width,width),
                    Texture2D.whiteTexture);
            }
            finally { GUI.color=old; GUI.matrix=matrix; }
        }

        public static void Plane(Vector2 center,float size,Paint ink)
        {
            for(int i=0;i<Wing.Length;i++)
                Line(center+Wing[i]*size,center+Wing[(i+1)%Wing.Length]*size,
                    Mathf.Max(1,size*.09f),ink);
        }

        public static void Marker(Vector2 point,float radius)
        {
            var center=point-Vector2.up*radius*1.6f;
            var prev=point;
            for(int i=0;i<=16;i++)
            {
                float angle=Mathf.Lerp(2.35f,7.07f,i/16f);
                var p=center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius;
                Line(prev,p,2,Paint.Gold);
                prev=p;
            }
            Line(prev,point,2,Paint.Gold);
        }

        public static void Route(Vector2 a, Vector2 b)
        {
            int steps=Mathf.Clamp(Mathf.CeilToInt(Vector2.Distance(a,b)/12),1,100);
            for(int i=0;i<steps;i++)
                Line(Vector2.Lerp(a,b,(float)i/steps),Vector2.Lerp(a,b,(i+.55f)/steps),2,Paint.Cream);
        }

        public static void Frame(Rect r)
        {
            var tr=new Vector2(r.xMax,r.yMin);
            var bl=new Vector2(r.xMin,r.yMax);
            Line(r.min,tr,2,Paint.Gold);
            Line(tr,r.max,2,Paint.Gold);
            Line(r.max,bl,2,Paint.Gold);
            Line(bl,r.min,2,Paint.Gold);
        }
    }
}
