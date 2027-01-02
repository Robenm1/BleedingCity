Shader "Capital/Print" {
Properties { _MainTex("Scene",2D)="white"{} }
SubShader {
 Tags { "Queue"="Overlay" }
 Pass {
 ZTest Always Cull Off ZWrite Off
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _MainTex_TexelSize;
 #pragma target 3.5
 UNITY_DECLARE_DEPTH_TEXTURE(_WorldDepth);
 float4 _Storm,_StormTime;
 float3 _Eye,_Ray,_CamRight,_CamUp;
 float hash21(float2 p){return frac(52.982*frac(dot(p,float2(.06711,.005837))));}
 float dustNoise(float2 p){
    float2 f=frac(p);p=floor(p);f=f*f*(3-2*f);
    return lerp(lerp(hash21(p),hash21(p+float2(1,0)),f.x),lerp(hash21(p+float2(0,1)),hash21(p+1),f.x),f.y);
 }
 float2 spin(float2 p,float a){float s,c;sincos(a,s,c);return float2(c*p.x-s*p.y,s*p.x+c*p.y);}
 float band(float d,float w){return 1-smoothstep(w,w+.032,abs(d));}
 float3 Storm(float3 scene,float2 uv){
    float raw=SAMPLE_DEPTH_TEXTURE(_WorldDepth,uv);
    #if defined(UNITY_REVERSED_Z)
    raw=1-raw;
    #endif
    float depth=lerp(_StormTime.z,_StormTime.w,raw);
    float t=_StormTime.x;
    float fade=smoothstep(0,.18,t)*smoothstep(0,.24,_StormTime.y);
    float2 xy=uv*2-1;
    float3 origin=_Eye-_Storm.xyz+_CamRight*xy.x+_CamUp*xy.y;
    float3 p=origin+_Ray*depth;
    float R=_Storm.w;
    float r=length(p.xz);
    float mask=1-smoothstep(R-.028,R+.028,r);
    float gray=dot(scene,float3(.27,.65,.08));
    float3 col=lerp(scene,gray.xxx,mask);
    float3 amber=float3(1,.61,.17),straw=float3(1,.87,.49);
    float a=atan2(p.z,p.x);
    float edge=band(r-R,.022)+.48*band(r-R+.18,.008);
    float tick=step(.97,cos(48*a))*(1-smoothstep(.10,.19,abs(r-R+.09)));
    float floorMask=1-smoothstep(.13,.33,abs(p.y));
    col+=floorMask*(straw*(edge*.72+tick*.38)+amber*.21*exp(-abs(r-R)*5));
    // Swirling layers are sampled only in front of the visible surface.
    float veil=0,grit=0;
    [unroll] for(int j=0;j<5;j++){
        float y=.11+j*.45;
        float dst=(y-origin.y)/_Ray.y;
        float2 h=origin.xz+dst*_Ray.xz;
        float radius=length(h);
        float envelope=smoothstep(.15,.83,radius/R)*(1-smoothstep(.88,1.05,radius/R))*step(dst,depth);
        if(envelope>0){
            float2 q=spin(h,t*(.85+.08*j)+radius*.24+2*j);
            float n=dustNoise(q*1.12);
            float ridge=radius*1.72+.57*n-t*.68+j;
            veil+=envelope*(.016+.105*n*n+.133*band(frac(ridge)-.5,.06)*n);
            float2 cell=q*5;
            float seed=hash21(floor(cell));
            grit+=envelope*step(.94,seed)*(1-smoothstep(.09,.24,length(frac(cell)-.5)));
        }
    }
    col=lerp(col,float3(.95,.74,.43),min(.32,veil));
    col+=straw*grit*.89;
    // Floating, camera-facing gold hourglass. The fill drains with zone lifetime.
    float3 center=float3(0,3.06+.105*sin(t*3.4),0);
    float z=dot(center-origin,_Ray);
    float3 d=origin+z*_Ray-center;
    float2 g=float2(dot(d,normalize(_CamRight)),dot(d,normalize(_CamUp)));
    if(z<depth && dot(g,g)<2.56){
        float2 b=abs(g);
        float len=length(g);
        float dFrame=min(max(abs(b.y-.61)-.047,b.x-.45),max(abs(b.x-.394)-.024,b.y-.59));
        float width=.034+.287*smoothstep(.0,.54,b.y);
        float bulb=max(b.x-width,b.y-.536);
        float frame=1-smoothstep(0,.035,dFrame);
        float glass=band(bulb,.008);
        float remain=_StormTime.y/max(.01,t+_StormTime.y);
        float fill=step(bulb,-.026)*step(g.y,(g.y>0?.49*remain:-.23-.29*remain));
        float stream=band(g.x,.008)*step(b.y,.5);
        float halo=band(len-.89,.003)*(.4+.3*cos(4*atan2(g.y,g.x)-2*t));
        float marks=step(.944,cos(12*atan2(g.y,g.x)-t))*band(len-.804,.033);
        float glow=exp(-len*len*2.6);
        col*=1-.73*step(max(b.x-.39,b.y-.55),0);
        col+=amber*(.39*glow+.48*exp(-abs(dFrame)*11)+halo+.72*marks);
        col=lerp(col,amber,fill*.95);
        col+=straw*(frame*.87+glass*.64+stream*.72+fill*.26);
    }
    return lerp(scene,col,fade);
 }
 float4 _Pulse,_PulseTime;
 float3 Repulse(float3 color,float2 uv){
    float raw=SAMPLE_DEPTH_TEXTURE(_WorldDepth,uv);
    #if defined(UNITY_REVERSED_Z)
    raw=1-raw;
    #endif
    float depth=lerp(_StormTime.z,_StormTime.w,raw);
    float2 xy=uv*2-1;
    float3 origin=_Eye-_Pulse.xyz+_CamRight*xy.x+_CamUp*xy.y;
    float3 pos=origin+depth*_Ray;
    float t=_PulseTime.x;
    float travel=saturate(t/_PulseTime.y);
    float decay=saturate((t-_PulseTime.y)/(_PulseTime.z-_PulseTime.y));
    float front=_Pulse.w*(1-(1-travel)*(1-travel)+.19*decay);
    float fade=1-smoothstep(.04,.94,decay);
    float3 gold=float3(1,.68,.22), bright=float3(1,.9,.57);
    float r=length(pos.xz);
    float2 dir=pos.xz/max(.001,r);
    float breakup=smoothstep(.12,.98,travel+decay);
    float n=dustNoise(dir*6.4+float2(0,1.25*t));
    float arc=lerp(1,smoothstep(.28+.26*decay,.55+.23*decay,n),breakup);
    float gap=front-r+(.52*n-.26)*travel;
    float ground=1-smoothstep(.13,.41,abs(pos.y));
    float streak=dustNoise(dir*32+gap*1.6);
    float tail=smoothstep(-.18,.18,gap)*(1-smoothstep(.24,1.35,gap));
    float3 col=lerp(color,float3(.64,.36,.115),ground*fade*tail*(.26+.41*streak)*arc);
    col+=ground*fade*arc*gold*(.45*band(gap,.036)+.19*exp(-abs(gap)*4));
    // Irregular billows separate into independently moving banks as the wave expands.
    [unroll] for(int j=0;j<7;j++){
        float y=.06+j*.155;
        float dst=(y-origin.y)/_Ray.y;
        float2 h=origin.xz+dst*_Ray.xz;
        float dist=length(h);
        float2 radial=h/max(dist,.001);
        float bank=dustNoise(radial*6.4+float2(0,1.25*t));
        float lobes=lerp(1,smoothstep(.24+.27*decay,.54+.20*decay,bank),breakup);
        float grain=dustNoise(radial*16+float2(2*t,j*.31));
        float d=front-dist+(.74*bank+.38*grain-.56)*travel-.38*y;
        float cloud=step(dst,depth)*smoothstep(-.28,.12,d)*(1-smoothstep(.28,1.08,d));
        float lift=smoothstep(.04,.65,travel)*(1-smoothstep(.31,.98,y+.35*(.5-grain)-decay*.38));
        float density=cloud*fade*lift*lobes*(.43+.56*grain);
        float3 tint=lerp(float3(.51,.255,.072),float3(1,.824,.49),saturate(.6*y+.57*grain-.14*d));
        col=lerp(col,tint,density*.8);
        float2 cell=(h-radial*(travel*1.4+decay*1.25))*7+j*14;
        float fleck=step(.876,hash21(floor(cell)))*(1-smoothstep(.12,.31,length(frac(cell)-.5)));
        col+=bright*fleck*step(dst,depth)*fade*smoothstep(-.61,.12,d)*(1-smoothstep(.3,1.28,d))*(.15+.62*lobes);
    }
    return col;
 }
 float Bayer(float2 p){
    float2 q=fmod(p,2.0);
    return 2*q.x+3*q.y-4*q.x*q.y;
 }
 float4 frag(v2f_img i):SV_Target {
    float2 p=floor(i.uv*_MainTex_TexelSize.zw);
    float3 c=tex2D(_MainTex,i.uv).rgb;
    #ifndef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    float d=(4*Bayer(p)+Bayer(floor(p/2)) -7.5)/16;
    c=saturate((c-.38)*1.09+.38+float3(.008,.002,.013));
    [branch] if(_Storm.w>0)c=Storm(c,(p+.5)/_MainTex_TexelSize.zw);
    [branch] if(_Pulse.w>0)c=Repulse(c,(p+.5)/_MainTex_TexelSize.zw);
    c=floor(c*31+.5+d*.84)/31;
    #ifndef UNITY_COLORSPACE_GAMMA
    c=GammaToLinearSpace(c);
    #endif
    return float4(c,1);
 }
 ENDCG
 }
}
}
