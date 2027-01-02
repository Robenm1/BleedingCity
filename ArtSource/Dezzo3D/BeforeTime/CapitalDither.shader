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
