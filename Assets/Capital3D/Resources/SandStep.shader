Shader "BleedingCity/SandStep"{
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Geometry+15"}
 Pass{
 Cull Off ZWrite On
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 pos:SV_POSITION;float4 tint:COLOR;float2 uv:TEXCOORD0;};
 V vert(float3 p:POSITION,float4 tint:COLOR,float2 uv:TEXCOORD0){
    V o;o.pos=TransformObjectToHClip(p);o.tint=tint;o.uv=uv;return o;
 }
 half4 frag(V i):SV_Target{
    float2 q=i.uv-.5;
    clip(.68-abs(q.x)-abs(q.y));
    return half4(i.tint.rgb*(.78+.34*step(q.x,q.y)),1);
 }
 ENDHLSL
 }
 }
}
