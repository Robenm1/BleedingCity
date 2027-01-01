Shader "BleedingCity/OwlEcho" {
 Properties {
  _Paint("Paint",2D)="white"{}
  _Core("Core",Color)=(1,.1,.4,1)
  _Rim("Rim",Color)=(.3,.8,1,1)
  _Opacity("Opacity",Float)=.4
 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
  Pass {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off ZTest LEqual Cull Back
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_Paint); SAMPLER(sampler_Paint);
   CBUFFER_START(UnityPerMaterial)
   float4 _Core,_Rim;
   float _Opacity;
   CBUFFER_END
   struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half edge:TEXCOORD1;};
   V vert(float4 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
      V o;
      o.pos=TransformObjectToHClip(p.xyz);
      o.uv=uv;
      o.edge=1-saturate(dot(TransformObjectToWorldNormal(n),GetWorldSpaceNormalizeViewDir(TransformObjectToWorld(p.xyz))));
      return o;
   }
   half4 frag(V i):SV_Target {
      half3 paint=SAMPLE_TEXTURE2D(_Paint,sampler_Paint,i.uv).rgb;
      half edge=smoothstep(.35,.91,i.edge);
      half3 color=lerp(_Core.rgb,_Rim.rgb,edge)*(.55+dot(paint,half3(.4,.6,.4)));
      return half4(color,_Opacity*(.65+.35*edge));
   }
   ENDHLSL
  }
 }
}
