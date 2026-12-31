using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Skycraft.Art
{
    public static class Surfaces
    {
        // Samples in normalized parameter space. The caller owns the returned mesh.
        public static Mesh Grid(string title,int columns,int rows,Func<float,float,Vector3> sample,
            bool loop=false, bool reverse=false)
        {
            if (sample == null) throw new ArgumentNullException(nameof(sample));
            if (columns < (loop ? 3 : 1) || rows < 1 || (columns+1L)*(rows+1L)>262144)
                throw new ArgumentOutOfRangeException(nameof(columns));
            int stride=columns+1;
            var points=new Vector3[stride*(rows+1)];
            var uv=new Vector2[points.Length];
            var indices=new int[6*columns*rows];
            int k=0;
            for(int y=0;y<=rows;y++)
            for(int x=0;x<=columns;x++)
            {
                int a=y*stride+x;
                float u=(float)x/columns,v=(float)y/rows;
                points[a]=loop && x==columns ? points[a-columns] : sample(u,v);
                uv[a]=new Vector2(u,v);
                if(x==columns || y==rows) continue;
                int b=a+1,c=a+stride,d=c+1;
                indices[k++]=a; indices[k++]=reverse?c:b; indices[k++]=reverse?b:c;
                indices[k++]=b; indices[k++]=reverse?c:d; indices[k++]=reverse?d:c;
            }
            var mesh=new Mesh { name=title, indexFormat=points.Length>65535 ?
                IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.vertices=points;
            mesh.uv=uv;
            mesh.triangles=indices;
            mesh.RecalculateNormals();
            if(loop)
            {
                var n=mesh.normals;
                for(int a=0;a<points.Length;a+=stride)
                    n[a]=n[a+columns]=(n[a]+n[a+columns]).normalized;
                mesh.normals=n;
            }
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Vector3 Curve(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t)
        {
            t=Mathf.Clamp01(t);
            float s=1-t;
            return s*s*s*a+3*s*s*t*b+3*s*t*t*c+t*t*t*d;
        }

        public static Mesh Revolve(string title,int sides,int rings,Func<float,Vector2> radiusHeight)
        {
            return Grid(title,sides,rings,(u,v)=>{
                var p=radiusHeight(v);
                float angle=2*Mathf.PI*u;
                return new Vector3(p.x*Mathf.Cos(angle),p.y,-p.x*Mathf.Sin(angle));
            },true);
        }

        public static Mesh Oval(Vector3 extent,int sides)
        {
            var mesh=Revolve("Oval",sides,Mathf.Max(4,sides/2),t=>{
                float a=(t-.5f)*Mathf.PI;
                return new Vector2(Mathf.Max(0,Mathf.Cos(a)),Mathf.Sin(a));
            });
            var p=mesh.vertices;
            var n=mesh.normals;
            for(int i=0;i<p.Length;i++)
            {
                n[i]=new Vector3(p[i].x/Mathf.Max(.001f,extent.x),
                    p[i].y/Mathf.Max(.001f,extent.y),p[i].z/Mathf.Max(.001f,extent.z)).normalized;
                p[i]=Vector3.Scale(p[i],extent);
            }
            mesh.vertices=p;
            mesh.normals=n;
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
