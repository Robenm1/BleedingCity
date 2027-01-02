Shader "BleedingCity/Dune" {
 Properties { [HideInInspector] _SandStep("Sand",Vector)=(0,0,0,0) _Paint("Desert cloth and eyes",2D)="white"{} _Amber("Hourglass glow",Range(0,3))=1.15 }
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
 float4 _SandStep;
 float _Amber;
 CBUFFER_END
 struct V {float4 pos:SV_POSITION;float4 tint:COLOR;float2 uv:TEXCOORD0;float light:TEXCOORD1;float3 world:TEXCOORD2;};
 V vert(float3 p:POSITION,float4 tint:COLOR,float3 n:NORMAL,float2 uv:TEXCOORD0){
    V o;
    o.pos=TransformObjectToHClip(p);o.world=TransformObjectToWorld(p);
    o.uv=uv;o.tint=tint;
    float3 normal=TransformObjectToWorldNormal(n);
    o.light=.79+.35*abs(dot(normal,normalize(float3(-.32,.86,-.4))));
    return o;
 }
 half4 frag(V i, FRONT_FACE_TYPE face:FRONT_FACE_SEMANTIC):SV_Target {
    float3 paint=SAMPLE_TEXTURE2D(_Paint,sampler_Paint,i.uv).rgb;
    if(i.uv.x<.5 && !IS_FRONT_VFACE(face,true,false))paint=float3(.195,.019,.042)*(.74+paint.r*.6);
    float3 col=paint*i.tint.rgb*(i.light+(1-i.tint.a)*_Amber);
    if(_SandStep.x>0){
        float3 cell=floor((i.world-float3(0,_SandStep.y,0))*20);
        float grit=frac(sin(dot(cell,float3(12.9898,78.233,37.719)))*43758.54);
        float edge=.74*(1-saturate((i.world.y-_SandStep.y)/1.94))+.26*grit-_SandStep.x;
        clip(edge-.001);
        col=lerp(col,float3(1,.51,.074),1-smoothstep(0,.14,edge));
    }
    return half4(col,1);
 }
 ENDHLSL
 }
 }
}
