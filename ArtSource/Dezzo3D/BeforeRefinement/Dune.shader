Shader "BleedingCity/Dune" {
 SubShader {
 Tags { "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Cull Off ZWrite On
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 pos:SV_POSITION;float4 tint:COLOR;};
 V vert(float3 p:POSITION,float4 tint:COLOR,float3 n:NORMAL){
    V o;
    o.pos=TransformObjectToHClip(p);
    o.tint=tint;
    o.tint.rgb*=.68+.54*abs(dot(TransformObjectToWorldNormal(n),normalize(float3(.4,.8,-.4))));
    return o;
 }
 half4 frag(V i):SV_Target {return half4(i.tint.rgb*1.1,1);}
 ENDHLSL
 }
 }
}
