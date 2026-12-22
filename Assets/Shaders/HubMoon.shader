Shader "BleedingCity/Hub Moon"
{
    Properties
    {
        _Glow ("Halo strength", Range(0,2)) = 1
        _RedMoon ("Red moon", Range(0,1)) = 0
        [HideInInspector] _Eclipse ("Eclipse", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent-100" "RenderType"="Transparent" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "HubHorizon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Glow, _RedMoon, _Eclipse;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings vert(float3 vertex : POSITION)
            {
                Varyings o;
                // Expand the existing sphere only to give the halo room.
                float3 world = TransformObjectToWorld(vertex*2.85);
                o.pos = TransformWorldToHClip(world);
                o.ray = world - GetCameraPositionWS();
                return o;
            }
            float fractureDistance(float2 p, float2 a, float2 b)
            {
                float2 ab = b-a;
                return length(p-a-ab*saturate(dot(p-a,ab)/dot(ab,ab)));
            }

            float4 frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.ray);
                float3 center = TransformObjectToWorld(float3(0,0,0))-GetCameraPositionWS();
                float radius = length(TransformObjectToWorldDir(float3(.5,0,0),false));
                float r = length(cross(d,center))/max(radius,.001);
                // Keep the chipped rim fixed to the moon as the camera turns.
                float3 axis = normalize(center);
                float3 east = normalize(cross(float3(0,1,0),axis));
                float3 north = cross(axis,east);
                float2 p = float2(dot(d,east),dot(d,north))*length(center)/max(radius,.001);
                float2 normal = float2(.8,.6);
                float along = dot(p,normal);
                float across = dot(p,float2(-.6,.8));
                float cut = .793 + .64*abs(across) + .038*abs(sin(29*across))
                            + .023*sin(51*across);
                float broken = max(r-1,along-cut);
                broken = max(broken,dot(p,float2(-.94,-.341))-.943+.016*sin(34*p.y));
                broken = max(broken,dot(p,float2(.28,-.96))-.968);
                float boundary = lerp(r-1,broken,_RedMoon);
                float edge = max(fwidth(boundary)*.55,.012);
                float disc = 1-smoothstep(-edge,edge,boundary);
                float gap = max(0,boundary);
                float glow = (.48*exp2(-7*gap)+.135*exp2(-1.22*gap*gap))
                           * (1-smoothstep(2.15,2.7,r))*_Glow;
                float2 ruins = hubRuins(atan2(d.z,d.x)*.15915494+.5,d.y);
                clip(.5-max(ruins.x,ruins.y));
                float3 silver = lerp(float3(1.05,1.12,1.19),float3(.78,.89,1),saturate(r*r));
                float3 crimson = lerp(float3(.65,.009,.006),float3(1,.085,.025),saturate(r*r));
                crimson += float3(.38,.13,.035)*smoothstep(.85,1,r);
                if (_RedMoon > .5)
                {
                    float2 a = float2(.71,.53), b = float2(.51,.45);
                    float2 c = float2(.49,.31), e = float2(.29,.26);
                    float fault = min(fractureDistance(p,a,b),fractureDistance(p,b,c));
                    fault = min(fault,fractureDistance(p,c,e));
                    fault = min(fault,fractureDistance(p,e,float2(.19,.09)));
                    fault = min(fault,fractureDistance(p,c,float2(.54,.18)));
                    float fade = smoothstep(.19,.78,r);
                    float pixelWidth = max(.009,fwidth(p.x)*.58);
                    crimson *= 1-.72*fade*(1-smoothstep(.018,.035+pixelWidth,fault));
                    crimson += float3(1,.27,.055)*fade*(1-smoothstep(.003,.009+pixelWidth,fault));
                    crimson += float3(.36,.09,.014)*smoothstep(-.046,0,broken);
                }
                float rim = smoothstep(.5,.99,r);
                silver = lerp(silver,float3(.46,.052,.025)+rim*float3(.54,.083,.024),_Eclipse*.9);
                float3 surfaceColor = lerp(silver,crimson,_RedMoon);
                float3 halo = glow*lerp(float3(.52,.75,1),float3(1,.044,.012),_RedMoon);
                halo = lerp(halo,glow*float3(.78,.035,.012),_Eclipse);
                return float4(lerp(halo,surfaceColor,disc),disc);
            }
            ENDHLSL
        }
    }
}
