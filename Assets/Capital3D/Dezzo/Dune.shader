Shader "BleedingCity/Dune" {
 Properties { _Paint("Desert cloth and eyes",2D)="white"{} _Amber("Hourglass glow",Range(0,3))=1.15 }
 SubShader {
 Tags { "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Cull Off ZWrite On
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Paint); SAMPLER(sampler_Paint);
 CBUFFER_START(UnityPerMaterial)
 float _Amber;
 CBUFFER_END
 struct V {float4 pos:SV_POSITION;float4 tint:COLOR;float2 uv:TEXCOORD0;float light:TEXCOORD1;};
 V vert(float3 p:POSITION,float4 tint:COLOR,float3 n:NORMAL,float2 uv:TEXCOORD0){
    V o;
    o.pos=TransformObjectToHClip(p);
    o.uv=uv;o.tint=tint;
    float3 normal=TransformObjectToWorldNormal(n);
    o.light=.79+.35*abs(dot(normal,normalize(float3(-.32,.86,-.4))));
    return o;
 }
 half4 frag(V i, FRONT_FACE_TYPE face:FRONT_FACE_SEMANTIC):SV_Target {
    float3 paint=SAMPLE_TEXTURE2D(_Paint,sampler_Paint,i.uv).rgb;
    if(i.uv.x<.5 && !IS_FRONT_VFACE(face,true,false))paint=float3(.195,.019,.042)*(.74+paint.r*.6);
    return half4(paint*i.tint.rgb*(i.light+(1-i.tint.a)*_Amber),1);
 }
 ENDHLSL
 }
 }
}
