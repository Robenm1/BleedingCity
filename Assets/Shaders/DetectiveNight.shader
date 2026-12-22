Shader "BleedingCity/Detective Night"
{
    Properties
    {
        _Stars ("Star brightness", Range(0, 2)) = 1

    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "HubHorizon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Stars;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings vert(float4 vertex : POSITION)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(vertex.xyz);
                o.ray = vertex.xyz;
                return o;
            }
            float3 randomCell(float3 p)
            {
                p = frac(p * float3(.1031,.1030,.0973));
                p += dot(p,p.yxz + 33.33);
                return frac((p.xxy + p.yxx)*p.zyx);
            }
            float hazeNoise(float3 p)
            {
                float3 i = floor(p), f = frac(p);
                f = f*f*(3-2*f);
                float2 n = 0;
                for(int k=0;k<2;k++)
                {
                    float3 q = i + float3(0,0,k);
                    n[k] = lerp(lerp(randomCell(q).x, randomCell(q+float3(1,0,0)).x, f.x),
                                lerp(randomCell(q+float3(0,1,0)).x, randomCell(q+float3(1,1,0)).x, f.x), f.y);
                }
                return lerp(n.x,n.y,f.z);
            }
            // Wrap longitude so stars meet cleanly across the skybox seam.
            float3 stars(float2 uv, float count, float chance, float radius)
            {
                float2 p = uv * float2(count,count*.5);
                float2 cell = floor(p);
                cell.x -= count * floor(cell.x/count);
                float3 r = randomCell(float3(cell,count));
                float2 delta = frac(p) - (.23 + .54*r.xy);
                float d2 = dot(delta,delta)/(radius*radius);
                float power = saturate(1-r.z/chance);
                float3 tint = lerp(float3(.48,.69,1),float3(1,.84,.69),r.x*r.x);
                return tint * power*power * (exp2(-2*d2) + .065*exp2(-.35*d2));
            }
            float4 frag(Varyings input) : SV_Target
            {
                float3 d = normalize(input.ray);
                float2 uv = float2(atan2(d.z,d.x)*.15915494+.5, asin(clamp(d.y,-1,1))*.31830989+.5);
                float3 p = d * float3(4,15,4);
                float cloud = .58*hazeNoise(p)+.29*hazeNoise(p*2.35)+.13*hazeNoise(p*5.7);
                float veil = smoothstep(.34,.72,cloud);
                float mist = exp2(-5.2*max(0,d.y));
                float3 sky = lerp(float3(.002,.005,.012),float3(.052,.068,.087),mist);
                sky += _Stars * .44 * stars(uv,143,.21,.084) * (1-veil)
                    * smoothstep(.12,.49,d.y)*(1-smoothstep(.86,.99,d.y));
                sky = lerp(sky,float3(.019,.028,.041)+mist*.012,veil*.72);
                // Red mist collects in the low streets, below the cold cloud cover.
                float smoke = hazeNoise(d*float3(19,5,19)+cloud*.38);
                float drift = d.y-.043-.07*(smoke-.5);
                float redFog = exp2(-145*drift*drift)*(.28+.72*smoke);
                sky = lerp(sky,float3(.105,.022,.021),redFog*.82);
                float2 ruins = hubRuins(uv.x,d.y);
                if (ruins.x>.5)
                    sky = float3(.014,.019,.026)+redFog*float3(.042,.005,.003);
                if (ruins.y>.5)
                    sky = float3(.003,.005,.008)+redFog*float3(.009,.001,.001);
                sky *= smoothstep(-.19,.015,d.y)*.86+.14;
                return float4(sky,1);
            }
            ENDHLSL
        }
    }
}
