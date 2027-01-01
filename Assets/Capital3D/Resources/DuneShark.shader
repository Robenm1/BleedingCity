Shader "BleedingCity/DuneShark" {
 Properties { _Floor("Ground",Float)=-10000 _Swim("Phase",Float)=0 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" }
 Pass {
 Cull Off ZWrite On
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float _Floor,_Swim,_Surface;
 CBUFFER_END
 struct V {float4 pos:SV_POSITION;float4 tint:COLOR;float height:TEXCOORD0;};
 V vert(float3 p:POSITION,float4 tint:COLOR,float3 n:NORMAL){
    V o;
    if(_Floor>-9999){
      p.y+=max(0,p.y-.30)*_Surface;
      float t=saturate(-p.z*.68);
      p.x+=t*t*.34*sin(_Swim+3*p.z);
      tint.rgb*=.71+.48*abs(dot(TransformObjectToWorldNormal(n),normalize(float3(.4,.8,-.4))));
    }
    float3 world=TransformObjectToWorld(p);
    o.height=world.y-_Floor;
    o.pos=TransformWorldToHClip(world);
    o.tint=tint;
    return o;
 }
 half4 frag(V i):SV_Target {clip(i.height);return half4(i.tint.rgb+float3(.78,.32,.035)*saturate(1-i.height*21),1);}
 ENDHLSL
 }
 }
}
