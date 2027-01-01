Shader "BleedingCity/OwlWater" {
 Properties { _Freeze("Freeze",Float)=0 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float _Freeze;
 struct V {float4 pos:SV_POSITION; float2 p:TEXCOORD0;};
 V vert(float3 p:POSITION){V o;o.pos=TransformObjectToHClip(p);o.p=p.xz;return o;}
 half4 frag(V i):SV_Target {
    float2 p=i.p;
    float t=_Time.y*3;
    float a=atan2(p.y,p.x+.00001);
    float r=length(p)+.038*sin(a*5+t)+.021*sin(a*9-t*.8)+.014*cos(a*14+t);
    float edge=.81-r;
    float wave=frac(r*2.35-t*.36);
    float ring=smoothstep(.88,.98,wave)*(1-wave*.56);
    float light=saturate(.6+.4*sin(3*a-t+r*4));
    float foam=1-smoothstep(.015,.06,abs(edge));
    float drops=step(.82,r)*step(r,.96)*step(.979,sin(11*a+t))*step(.72,cos(40*r-t));
    clip(max(edge,drops-.5));
    float3 c=lerp(float3(.008,.045,.16),float3(.025,.43,.65),saturate(.22+r*.6+ring));
    c+=float3(.44,.9,1)*(foam*(.45+light)+ring*light+1.1*drops);
    c+=float3(.18,.55,.72)*smoothstep(.76,.97,cos(18*r+t))*light;
    c=lerp(c,float3(.55,1,1.4),saturate(_Freeze*3));
    return half4(c,(.82+.17*foam)*(1-smoothstep(.4,1,_Freeze)));
 }
 ENDHLSL
 }
 }
}
