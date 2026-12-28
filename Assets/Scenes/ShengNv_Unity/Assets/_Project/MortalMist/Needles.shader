Shader "ShengNv/Mortal/Needles" {
 Properties {
  _MainTex("Spruce",2D)="white"{}
  _Cutoff("Edge",Range(0,1))=.34
 }
 SubShader {
 Tags{"Queue"="AlphaTest" "RenderType"="TransparentCutout" "DisableBatching"="True"}
 Cull Off
 CGPROGRAM
 #pragma surface surf Lambert alphatest:_Cutoff vertex:vert addshadow noforwardadd
 #pragma target 3.0
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct Input{float2 uv_MainTex;float4 tint:COLOR;};
 void vert(inout appdata_full v) {
    float2 x=v.vertex.xz;
    float t=_Time.y*1.41+dot(x,float2(.32,.23));
    float wind=.041*sin(t)+.018*sin(2.61*t);
    v.vertex.xyz+=float3(wind,.46*wind,.22*wind)*v.texcoord.y;
    v.normal=normalize(float3(v.normal.x*.3,1,v.normal.z*.3));
    v.color.rgb=GammaToLinearSpace(v.color.rgb);
 }
 void surf(Input i,inout SurfaceOutput o){
    fixed4 f=tex2D(_MainTex,i.uv_MainTex);
    float3 col=f.rgb*i.tint.rgb*(.54+.62*i.uv_MainTex.y);
    o.Albedo=col;
    o.Emission=col*.19;
    o.Alpha=f.a;
 }
 ENDCG
 }
 FallBack "Transparent/Cutout/VertexLit"
}
