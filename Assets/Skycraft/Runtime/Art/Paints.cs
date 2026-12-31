using UnityEngine;
using System.Collections.Generic;

namespace Skycraft.Art
{
    public enum Paint { Sky, Ink, Gold, Cream, Pine, Sea, Copper, Slate, Sand, Snow }

    public sealed class Paints : System.IDisposable
    {
        static readonly Color32[] Colors = {
            new Color32(92,177,224,255), new Color32(22,41,66,255),
            new Color32(255,180,43,255), new Color32(255,237,197,255),
            new Color32(44,107,80,255), new Color32(19,142,157,255),
            new Color32(180,78,38,255), new Color32(77,96,118,255),
            new Color32(218,157,98,255), new Color32(236,249,255,255)
        };
        readonly Dictionary<Paint,Material> cache = new Dictionary<Paint,Material>();
        public static Color Tint(Paint p) => Colors[(int)p];

        public Material Shared(Paint p)
        {
            if(cache.TryGetValue(p,out var m)) return m;
            var shader=Resources.Load<Shader>("SkySurface");
            if(shader==null) throw new System.InvalidOperationException("SkySurface shader missing");
            m=new Material(shader){name=p.ToString()};
            m.SetColor("_Tint",Tint(p));
            m.SetFloat("_Bands",p==Paint.Sea ? .065f : .012f);
            cache.Add(p,m);
            return m;
        }

        public void Dispose()
        {
            foreach(var m in cache.Values) Object.Destroy(m);
            cache.Clear();
        }
    }
}
