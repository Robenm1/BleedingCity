Shader "Capital/Sightline" {
 Properties {
  _BaseMap("Atlas",2D)="white"{}
  _BaseColor("Tint",Color)=(1,1,1,1)
  _EmissionMap("Lights",2D)="black"{}
  _EmissionColor("Emission",Color)=(1,1,1,1)
  _Metallic("Metal",Range(0,1))=0
  _Smoothness("Smoothness",Range(0,1))=.09
  _Cull("Cull",Float)=2
  _ZWrite("Depth",Float)=1
 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _WalkerCut;
 float _Feather;
 float pattern(float2 p){
    float2 a=fmod(p,2);
    return 2*a.x+3*a.y-4*a.x*a.y;
 }
 void Cut(float3 world,float2 pixel){
    float3 delta=mul((float3x3)UNITY_MATRIX_V,world-_WalkerCut.xyz);
    float radius=length(delta.xy);
    float front=smoothstep(.03,.46,delta.z);
    float amount=front*(1-smoothstep(_WalkerCut.w,_WalkerCut.w+_Feather,radius));
    float threshold=(pattern(floor(pixel))*4+pattern(floor(pixel*.5))+.5)/16;
    clip(threshold-amount);
 }
 ENDHLSL
 Pass {
    Name "Lit"
    Tags { "LightMode"="UniversalForwardOnly" }
    HLSLPROGRAM
    #pragma vertex LitPassVertex
    #pragma fragment Fragment
    #pragma multi_compile_instancing
    #pragma multi_compile_fog
    #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
    #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
    #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
    #pragma multi_compile_fragment _ _SHADOWS_SOFT
    #define _EMISSION 1
    #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
    #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
    half4 Fragment(Varyings input):SV_Target {
        Cut(input.positionWS,input.positionCS.xy);
        half4 color;
        LitPassFragment(input,color);
        return color;
    }
    ENDHLSL
 }
 Pass {
    Name "ShadowCaster"
    Tags { "LightMode"="ShadowCaster" }
    ZWrite On ZTest LEqual ColorMask 0
    HLSLPROGRAM
    #pragma vertex ShadowPassVertex
    #pragma fragment ShadowPassFragment
    #pragma multi_compile_instancing
    #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
    #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
    #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
    ENDHLSL
 }
 Pass {
    Name "DepthOnly"
    Tags { "LightMode"="DepthOnly" }
    ColorMask R
    HLSLPROGRAM
    #pragma vertex DepthVertex
    #pragma fragment DepthFragment
    #pragma multi_compile_instancing
    struct VertexData {float3 p:POSITION;float3 n:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
    struct OutputData {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 normal:TEXCOORD1;};
    OutputData DepthVertex(VertexData v){
        UNITY_SETUP_INSTANCE_ID(v);
        OutputData o;
        o.world=TransformObjectToWorld(v.p);
        o.pos=TransformWorldToHClip(o.world);
        o.normal=TransformObjectToWorldNormal(v.n);
        return o;
    }
    half4 DepthFragment(OutputData i):SV_Target{
        Cut(i.world,i.pos.xy);
        return i.pos.zzzz;
    }
    ENDHLSL
 }
Pass {
    Name "DepthNormalsOnly"
    Tags { "LightMode"="DepthNormalsOnly" }
    
    HLSLPROGRAM
    #pragma vertex DepthVertex
    #pragma fragment DepthFragment
    #pragma multi_compile_instancing
    struct VertexData {float3 p:POSITION;float3 n:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
    struct OutputData {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 normal:TEXCOORD1;};
    OutputData DepthVertex(VertexData v){
        UNITY_SETUP_INSTANCE_ID(v);
        OutputData o;
        o.world=TransformObjectToWorld(v.p);
        o.pos=TransformWorldToHClip(o.world);
        o.normal=TransformObjectToWorldNormal(v.n);
        return o;
    }
    half4 DepthFragment(OutputData i):SV_Target{
        Cut(i.world,i.pos.xy);
        return half4(normalize(i.normal),0);
    }
    ENDHLSL
 }
 }
}

