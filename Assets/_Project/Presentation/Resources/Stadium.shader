Shader "Touchline/Stadium"
{
    Properties { _Tint("Tint", Color)=(1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            CBUFFER_END
            struct V { float4 clip:SV_POSITION; half3 color:COLOR; };
            V vert(float3 pos:POSITION,float3 normal:NORMAL)
            {
                V o;
                o.clip=TransformObjectToHClip(pos);
                float light=.62+.38*saturate(dot(TransformObjectToWorldNormal(normal),normalize(float3(-.3,1,-.5))));
                o.color=_Tint.rgb*light;
                return o;
            }
            half4 frag(V i):SV_Target { return half4(i.color,1); }
            ENDHLSL
        }
    }
}
