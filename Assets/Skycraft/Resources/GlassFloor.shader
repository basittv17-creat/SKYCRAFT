Shader "Skycraft/GlassFloor"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct VertexData { float4 vertex : SV_POSITION; half edge : TEXCOORD0; };
            VertexData Vertex(float3 pos:POSITION,float3 normal:NORMAL)
            {
                VertexData o;
                o.vertex=TransformObjectToHClip(pos);
                half3 eye=GetWorldSpaceNormalizeViewDir(TransformObjectToWorld(pos));
                o.edge=1-saturate(dot(TransformObjectToWorldNormal(normal),eye));
                return o;
            }
            half4 Fragment(VertexData i):SV_Target
            {
                return half4(.4h,.92h,1,.15h+i.edge*.36h);
            }
            ENDHLSL
        }
    }
}
