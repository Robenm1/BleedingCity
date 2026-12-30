Shader "Bleeding City/Dead Shores Tide"
{
 Properties {
  _MainTex("Shore tiles",2D)="white"{}
  _Speed("Wave speed",Range(0,2))=1
  _Runup("Shore reach",Range(0,0.27))=0.185
  _Swell("Ripple strength",Range(0,1))=0.63
  [HideInInspector] _Color("Tint",Color)=(1,1,1,1)
  [HideInInspector] _PreviewTime("Preview",Float)=-1
 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
 Cull Off ZWrite Off
 Pass {
 Tags {"LightMode"="SRPDefaultUnlit"}
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #pragma target 3.0
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 CBUFFER_START(UnityPerMaterial)
 half4 _Color;
 float _Speed,_Runup,_Swell,_PreviewTime;
 CBUFFER_END
 struct Input { float3 pos:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
 struct PointData { float4 clipPos:SV_POSITION; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; float2 lightUV:TEXCOORD2; half4 color:COLOR; };
 PointData Vert(Input v){
    PointData o;
    float3 world=TransformObjectToWorld(v.pos);
    o.world=world.xy;
    o.clipPos=TransformWorldToHClip(world);
    o.lightUV=ComputeScreenPos(o.clipPos/o.clipPos.w).xy;
    o.uv=v.uv;o.color=v.color*_Color;return o;
 }
 float grain(float2 p){
    float3 q=frac(p.xyx*float3(.1031,.1030,.0973));
    q+=dot(q,q.yzx+33.33);
    return frac((q.x+q.y)*q.z);
 }
 half4 Frag(PointData i):SV_Target {
    half4 col=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
    clip(col.a-.001);
    // Dead Shores is a 16 by 8 sheet. Rows 3 and 4 use corner masks.
    float2 pixel=floor(float2(i.uv.x,1-i.uv.y)*float2(1024,512));
    float2 tile=floor(pixel/64);
    float2 local=pixel-64*tile+.5;
    bool surf=tile.y==3 || tile.y==4;
    if(surf || tile.y==2 || (tile.y==0 && tile.x<12)){
        float t=(_PreviewTime>=0?_PreviewTime:_Time.y)*_Speed;
        float2 p=floor(i.world*(32.0/3.0));
        float bend=sin(p.x*.033+p.y*.021+t*.63)+.5*sin(p.x*.077-t*.48);
        float wave=sin(p.y*.51-t*2.7+bend*1.6)+.61*sin(p.y*.93+p.x*.087-t*1.82)+.33*sin(p.y*1.33-p.x*.18-t*3.1);
        float flicker=grain(p);
        float2 shift=round(float2(2.4*sin(t*1.2+p.y*.27+bend),wave));
        float2 sampleUV=i.uv+shift/float2(1024,512);
        half4 water=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,sampleUV,0);
        if(water.a<.5)water=col;
        float depth=1;
        if(surf){
            float2 uv=(local.y-32)/32+float2(1,-1)*(local.x-32)/64;
            float4 corners=fmod(floor(tile.x/float4(1,2,4,8)),2);
            float z=lerp(lerp(corners.x,corners.y,uv.x),lerp(corners.w,corners.z,uv.x),uv.y);
            float crest=sin(t*1.51+p.x*.047+p.y*.031+.54*bend);
            float detail=.029*sin(p.x*.45+p.y*.27+t)+.021*sin(p.y*.79-t*1.3)+.032*(flicker-.5);
            depth=.5+_Runup*(.78*crest+.22*sin(t*2.31-p.x*.082))+detail-z;
            // Under the baked foam, use clean shallow water and wet sand from row zero.
            float2 baseUV=float2(local.x/1024,1-local.y/512);
            water=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,baseUV+float2(6.0/16,0),0);
            half3 sand=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,baseUV+float2(12.0/16,0),0).rgb;
            col.rgb=sand*lerp(.72,1.0,saturate(-depth*4));
        }
        if(depth>0){
            float shade=floor(wave*2.1)*.119+.68*step(1.48,wave);
            col.rgb=water.rgb*(1+shade*_Swell);
            if(surf){
                float band=.036+.017*sin(p.x*.22+p.y*.48+t)+.014*sin(t*1.51+p.x*.047+p.y*.031);
                float froth=step(depth,band)+step(.68,flicker)*step(depth,.118)+step(.62,flicker)*step(abs(depth-.164),.017);
                col.rgb=lerp(col.rgb,half3(.76,.71,.60),saturate(froth)*(.63+.32*flicker));
            }
        }
    }
    col*=i.color;
    return col;
 }
 ENDHLSL
 }

 }
}
