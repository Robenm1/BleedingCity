Shader "BleedingCity/OwlGameplay" {
Properties {
    _BaseMap("Paint",2D)="white"{}
    _EmissionMap("Feathers",2D)="black"{}
}
SubShader {
    Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
    Pass {
        Tags { "LightMode"="SRPDefaultUnlit" }
        ZWrite On Cull Back
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_EmissionMap); SAMPLER(sampler_EmissionMap);
        float4 _OwlBend;
        float2 RotateJoint(float2 yz, float sn, float cs){
            return float2(yz.x*cs-yz.y*sn,yz.x*sn+yz.y*cs);
        }
        struct Input { float4 pos:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; };
        struct Output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half light:TEXCOORD1; };
        Output vert(Input i){
            Output o;
            // The walker meshes share model-space coordinates. Blend across the joint.
            float2 joint=float2(_OwlBend.x,0);
            float angle=_OwlBend.y*(1-smoothstep(-.075,.075,i.pos.y-joint.x));
            float sn,cs;
            sincos(angle,sn,cs);
            i.pos.yz=joint+RotateJoint(i.pos.yz-joint,sn,cs);
            i.normal.yz=RotateJoint(i.normal.yz,sn,cs);
            o.pos=TransformObjectToHClip(i.pos.xyz);
            o.uv=i.uv;
            float3 n=TransformObjectToWorldNormal(i.normal);
            o.light=.57+.55*saturate(dot(n,normalize(float3(-.4,.65,-.75))));
            return o;
        }
        half4 frag(Output i):SV_Target {
            half3 paint=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
            half3 glow=SAMPLE_TEXTURE2D(_EmissionMap,sampler_EmissionMap,i.uv).rgb;
            return half4(paint*i.light+glow*1.65,1);
        }
        ENDHLSL
    }
}
}
