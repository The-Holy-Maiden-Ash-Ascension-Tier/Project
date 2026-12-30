Shader "ShengNv/MortalRays" {
 Properties { _Grain ("Dust",2D)="gray"{} }
 SubShader {
 Tags { "Queue"="Transparent+5" "RenderType"="Transparent" "IgnoreProjector"="True" }
 Pass {
 ZWrite Off Cull Off Blend One One
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _Grain;
 struct app { float4 vertex:POSITION; float4 tint:COLOR; float2 uv:TEXCOORD0; };
 struct v2f { float4 pos:SV_POSITION; float4 tint:COLOR; float2 uv:TEXCOORD0; float3 wp:TEXCOORD1; };
 v2f vert(app v) {
  v2f o; o.pos=UnityObjectToClipPos(v.vertex); o.wp=mul(unity_ObjectToWorld,v.vertex).xyz; o.uv=v.uv; o.tint=v.tint;return o;
 }
 half4 frag(v2f i):SV_Target {
  float2 q=i.uv;
  float noise=tex2D(_Grain,float2(q.x*.68+_Time.y*.002,q.y*.04)).r;
  float shafts=tex2D(_Grain,float2(q.x*1.6,q.y*.022+_Time.y*.003)).g;
  float alpha=pow(saturate(4*q.x*(1-q.x)),2.3)*smoothstep(0,.16,q.y)*(1-smoothstep(.15,1,q.y));
  float d=distance(_WorldSpaceCameraPos,i.wp);
  alpha*=smoothstep(.85,4,d)*(1-smoothstep(26,65,d));
  return half4(i.tint.rgb*i.tint.a*alpha*(.052+1.5*noise*shafts),0);
 }
 ENDCG
 }
 }
}
