Shader "BleedingCity/ArchiveCRT"
{
 Properties { [PerRendererData] _MainTex("Texture",2D)="white"{} }
 SubShader
 {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "RenderPipeline"="UniversalPipeline" }
  Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
  Blend SrcAlpha OneMinusSrcAlpha
  Pass
  {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V { float4 position:SV_POSITION; float2 uv:TEXCOORD0; };
   V vert(float4 vertex:POSITION,float2 uv:TEXCOORD0)
   {
    V o;
    o.position=TransformObjectToHClip(vertex.xyz);
    o.uv=uv;
    return o;
   }
   half4 frag(V i):SV_Target
   {
    float2 p=abs(i.uv*2-1);
    float2 corner=max(p-float2(.91,.86),0)*float2(1,.64);
    float rim=smoothstep(.082,.091,length(corner));
    float edge=smoothstep(.46,1.35,dot(p,p)*.72);
    float y=i.position.y;
    float pitch=max(3,round(_ScreenParams.y/280));
    float scan=.5+.5*cos(y*6.2831853/pitch);
    float sweep=frac(i.uv.y+_Time.y*.115);
    float band=1-smoothstep(0,.085,abs(sweep-.5));
    float grain=frac(52.982*frac(dot(floor(i.position.xy*.5),float2(.06711,.00584))+floor(_Time.y*12)*.013));
    float noise=step(.967,grain);
    float opacity=.025+.115*scan+.22*edge+.043*band+.032*noise;
    float3 glass=float3(.012,.053,.046)+float3(.12,.29,.21)*band+noise*.043;
    return half4(lerp(glass,float3(.004,.008,.009),rim),lerp(opacity,1,rim));
   }
   ENDHLSL
  }
 }
}