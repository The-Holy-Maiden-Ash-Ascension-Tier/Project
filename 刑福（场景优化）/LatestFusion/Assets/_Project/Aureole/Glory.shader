Shader "ShengNv/Aureole/Glory" {
Properties { _MainTex("Scene",2D)="white"{} }
SubShader {
 Cull Off ZWrite Off ZTest Always
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Bloom;
 UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
 #include "../Realism/Contact.cginc"
 float4 _MainTex_TexelSize,_Step,_Sun;
 half4 bright(v2f_img i):SV_Target {
 float2 dx=_MainTex_TexelSize.xy;
 float2 dy=dx*float2(-1,1);
 half3 c=(tex2D(_MainTex,i.uv+dx).rgb+tex2D(_MainTex,i.uv-dx).rgb+tex2D(_MainTex,i.uv+dy).rgb+tex2D(_MainTex,i.uv-dy).rgb)*.25;
 return half4(clamp(c-.72,0,3),1);
 }
 half4 blur(v2f_img i):SV_Target {
 float2 v=_Step.xy;
 return tex2D(_MainTex,i.uv)*.227028
  +(tex2D(_MainTex,i.uv+1.3846*v)+tex2D(_MainTex,i.uv-1.3846*v))*.316216
  +(tex2D(_MainTex,i.uv+3.23077*v)+tex2D(_MainTex,i.uv-3.23077*v))*.07027;
 }
 half4 film(v2f_img i):SV_Target {
 float2 uv=i.uv;
 half3 c=tex2D(_MainTex,uv).rgb;
 half3 glow=tex2D(_Bloom,uv).rgb;
 #if UNITY_UV_STARTS_AT_TOP
 if(_MainTex_TexelSize.y<0) uv.y=1-uv.y;
 #endif
 float z=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));
 float2 delta=_Sun.xy-uv;
 float dust=frac(52.982*frac(dot(i.pos.xy,float2(.06711056,.00583715))));
 float sun=0;
 if(_Sun.z>0 && length(delta)<1.36){
  [unroll]for(int k=0;k<16;k++){
   float2 q=uv+delta*(k+dust)*.028;
   float x=Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,saturate(q)));
   sun+=step(.92,x)*saturate((1-max(abs(q.x-.5),abs(q.y-.5))*2)*9);
  }
  sun*=saturate(1.36-length(delta))*_Sun.z*smoothstep(0,13,z);
 }
 c*=FieldShadow(uv);
 c+=glow*_Sun.w*.82+sun*float3(.021,.017,.011);
 float gray=dot(c,float3(.2126,.7152,.0722));
 c=lerp(c,gray,.105);
 c*=float3(1.022,.991,.969);
 float2 p=uv-.5;
 c*=1.08-.72*dot(p,p);
 c=max(0,c-.002);
 c=(c*(1.76*c+.25))/(c*(1.7*c+.74)+.24);
 return half4(saturate(c+(dust-.5)*.003),1);
 }
 ENDCG
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment bright
 ENDCG
 }
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment blur
 ENDCG
 }
 Pass {
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex vert_img
 #pragma fragment film
 ENDCG
 }
}
}

