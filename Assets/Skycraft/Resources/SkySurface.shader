Shader "Skycraft/SkySurface"
{
    Properties
    {
        _Tint("Tint", Color) = (1,1,1,1)
        _Bands("Surface detail", Range(0,0.1)) = 0.02
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Bands;
            CBUFFER_END
            half4 _SkyDaylight;
            half _SkyBrightness;
            struct OutVertex
            {
                float4 position : SV_POSITION;
                half3 shade : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };
            OutVertex Vert(float3 pos:POSITION, float3 normal:NORMAL, float2 uv:TEXCOORD0)
            {
                OutVertex o;
                o.position=TransformObjectToHClip(pos);
                half3 n=TransformObjectToWorldNormal(normal);
                half d=saturate(dot(n,normalize(half3(.4,.8,-.35))));
                o.shade=lerp(half3(.43,.51,.65),half3(1.1,1.04,.93),smoothstep(.05,.82,d));
                o.uv=uv;
                return o;
            }
            half4 Frag(OutVertex i):SV_Target
            {
                half pattern=1.0h-_Bands*abs(frac(i.uv.y*12.0+i.uv.x*2.0)-.5h)*2.0h;
                // Camera galleries and boot scenes have a neutral fallback.
                half3 light = lerp(half3(1,1,1),_SkyDaylight.rgb,_SkyDaylight.a);
                return half4(i.shade*_Tint.rgb*pattern*light*(_SkyBrightness>0 ? _SkyBrightness : 1.0h),1);
            }
            ENDHLSL
        }
    }
}
