Shader "BleedingCity/Ash Court"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct OutData { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 tint:COLOR; };
            OutData vert(float3 p:POSITION,float3 n:NORMAL,float4 color:COLOR)
            {
                OutData o;
                o.world = TransformObjectToWorld(p);
                o.pos = TransformWorldToHClip(o.world);
                Light moon = GetMainLight();
                float lambert = saturate(dot(TransformObjectToWorldNormal(n),moon.direction));
                o.tint = color.rgb*(float3(.48,.53,.66)+moon.color*lambert*2.7);
                return o;
            }
            half4 frag(OutData i):SV_Target
            {
                float3 view = i.world-GetCameraPositionWS();
                float rangeXZ = length(view.xz);
                float lowMist = exp2(-.45*abs(i.world.y+.8));
                float ash = .5+.25*sin(i.world.z*.38+i.world.x*.17)+.25*sin(i.world.x*.61);
                float3 haze = float3(.014,.019,.026) + float3(.037,.005,.004)*lowMist*(.36+.64*ash);
                float3 tint = lerp(i.tint,haze,smoothstep(4,44,rangeXZ)*.86);
                float3 horizon = float3(.007,.0056,.009)*(.14+.86*smoothstep(-.19,.015,normalize(view).y));
                return half4(lerp(tint,horizon,smoothstep(42,84,rangeXZ)),1);
            }
            ENDHLSL
        }
    }
}