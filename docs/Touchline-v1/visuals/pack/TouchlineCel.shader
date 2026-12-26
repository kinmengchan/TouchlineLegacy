Shader "Touchline/Cel"
{
 Properties { [MainColor] _BaseColor("Kit",Color)=(1,1,1,1) }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 half4 _BaseColor;
 CBUFFER_END
 struct V { float4 pos:SV_POSITION; half3 normal:TEXCOORD0; };
 V vert(float3 p:POSITION, float3 n:NORMAL) {
 V o; o.pos=TransformObjectToHClip(p); o.normal=TransformObjectToWorldNormal(n); return o;
 }
 half4 frag(V i):SV_Target {
 Light sun=GetMainLight();
 half d=dot(normalize(i.normal),sun.direction);
 half3 band=lerp(half3(.44,.53,.68),half3(1,1,1),smoothstep(.17,.21,d));
 return half4(_BaseColor.rgb*band,1);
 }
 ENDHLSL
 }
 }
}
