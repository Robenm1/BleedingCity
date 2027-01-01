Shader "BleedingCity/SharkSand" {
 SubShader {
 Tags { "Queue"="Geometry+10" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Cull Off ZWrite On Offset -1,-1
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(float3 p:POSITION){
    V o;o.pos=TransformObjectToHClip(p);o.uv=p.xz;return o;
 }
 half4 frag(V i):SV_Target {
    float2 p=i.uv;
    float t=floor(_Time.y*12)*.49;
    float a=atan2(p.y,p.x);
    float r=length(p)+.047*sin(5*a+t)+.031*sin(9*a-2*t)+.019*sin(15*a+t);
    clip(.864-r);
    float wave=frac(2.1*r-.135*t+.07*sin(3*a+t));
    half3 col=half3(.145,.082,.035);
    if(r<.71+.055*sin(3*a-t)) col=half3(.33,.19,.071);
    if(r<.53)col=half3(.54,.318,.096);
    if(r<.28)col=half3(.226,.111,.031);
    if(wave>.72 && sin(3*a+t+4*r)>.08)col*=1.53;
    if(wave>.88 && r<.78 && cos(2*a-t)>.42)col=half3(.84,.566,.192);
    return half4(col,1);
 }
 ENDHLSL
 }
 }
}
