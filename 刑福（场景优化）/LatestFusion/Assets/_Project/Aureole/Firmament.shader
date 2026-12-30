Shader "ShengNv/Aureole/Firmament" {
Properties { _Strata ("Strata",2D)="gray"{} }
SubShader {
 Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 sampler2D _Strata;
 struct v2f{float4 pos:SV_POSITION;float3 d:TEXCOORD0;};
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.d=v.vertex;return o;}
 half4 frag(v2f i):SV_Target{
 float3 d=normalize(i.d);
 float3 sun=normalize(float3(.58,.52,.7));
 float s=saturate(dot(d,sun));
 float h=max(0,d.y);
 float3 rim=lerp(float3(.61,.72,.879),float3(1.28,1.08,.82),pow(s,3));
 float3 sky=lerp(float3(.174,.333,.514),float3(.041,.107,.226),smoothstep(.2,.82,h));
 float3 col=lerp(rim,sky,smoothstep(.015,.39,h));
 float2 uv=d.xz/(abs(d.y)+.18)*.126+_Time.y*float2(.00068,.00021);
 float3 a=tex2D(_Strata,uv).rgb;
 float3 b=tex2D(_Strata,uv*2.31+a.g*.038).rgb;
 float f=a.r+.24*b.r+.13*a.g+.065*b.b;
 float3 streak=tex2D(_Strata,uv*5.9+b.rg*.07).rgb;
 f+=.11*(streak.r-.5);
 float cloud=smoothstep(.545,.83,f-.13*h);
 float3 pearl=lerp(float3(.48,.6,.8),float3(1.45,1.08,.7),s*s);
 col=lerp(col,pearl*(.82+.6*smoothstep(.6,.81,f)-.36*smoothstep(.84,1,f)),cloud);
 col+=float3(1,.72,.44)*(pow(s,14)*.5+pow(s,140)*.94+pow(s,1850)*6);
 if(d.y<0)col=lerp(rim,lerp(float3(.27,.42,.71),float3(1.21,1.09,.92),smoothstep(.39,.92,f)),smoothstep(0,.2,-d.y));
 return half4(col,1);
 }
 ENDCG
 }
}
}
