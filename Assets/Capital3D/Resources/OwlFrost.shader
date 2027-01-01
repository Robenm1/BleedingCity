Shader "BleedingCity/OwlFrost" {
 Properties { _Rise("Crystallization",Float)=1 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Cull Back ZWrite On
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float _Rise;
 struct V {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 world:TEXCOORD1;};
 V vert(float3 p:POSITION){
    V o;o.p=p;
    p.y-=1.95*(1-_Rise);
    o.world=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.world);return o;
 }
 half4 frag(V i):SV_Target{
    float3 n=normalize(cross(ddy(i.world),ddx(i.world)));
    float3 v=GetWorldSpaceNormalizeViewDir(i.world);
    float h=i.p.y-1.95*(1-_Rise);
    clip(h);
    float rim=pow(1-saturate(abs(dot(n,v))),2);
    float shine=saturate(dot(n,normalize(float3(-.4,.85,-.35))));
    float3 c=lerp(float3(.013,.085,.24),float3(.16,.64,.92),saturate(.22*i.p.y+.6*shine));
    float band=frac(i.p.y*2.7+i.p.x*1.6+i.p.z*.72);
    c+=float3(.3,.57,.67)*(smoothstep(.91,1,band)*.35+rim+step(.86,shine)*.62);
    c+=float3(.44,.82,1)*((1-smoothstep(0,.14,h))*(1-smoothstep(.72,1,_Rise)));
    return half4(c,1);
 }
 ENDHLSL
 }
 }
}
