Shader "ShengNv/Hell/CoalHorizon" {
 Properties{ _Quarry("Relief",2D)="gray"{} _Mode("Gate",Float)=0 _Open("Openness", Range(0,1))=0 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 sampler2D _Quarry; float _Mode, _Open;
 struct a2v{float4 vertex:POSITION;float3 normal:NORMAL;float4 tint:COLOR;};
 struct v2f{float4 pos:SV_POSITION;float3 wp:TEXCOORD0;float3 n:TEXCOORD1;float4 col:TEXCOORD2;};
 v2f vert(a2v i){v2f o;o.pos=UnityObjectToClipPos(i.vertex);o.wp=mul(unity_ObjectToWorld,i.vertex).xyz;o.n=UnityObjectToWorldNormal(i.normal);o.col=i.tint;return o;}
 half4 frag(v2f i):SV_Target{
  float3 p=i.wp;float3 n=normalize(i.n);
  if(_Mode>.5){
   float2 x=float2(p.x,(p.y-1.72)*.89);
   float a=atan2(x.y,x.x+.0001);float d=length(x);
   float u=_Time.y*.113;
   float2 q=float2(cos(a+d*1.7+u),sin(a+d*1.7+u))*d;
   float g=tex2D(_Quarry,float2(q.x*.62+u,q.y*.45-u)).b;
   float h=tex2D(_Quarry,q*.33+float2(-u,u*.21)).a;
   float halo=exp(-17*abs(d-.94-g*.084))+.5*exp(-54*abs(d-1.14));
   float r=frac(a*2.54648+.5);float spokes=smoothstep(.35,.5,abs(r-.5));
   float3 gate=float3(.031,.011,.029)+float3(.24,.081,.013)*(.68+sin(g*5+h+u))*.53;
   gate+=float3(2.4,.91,.17)*(halo*(.32+.81*h)+.83*pow(saturate(1-d),3)+.27*spokes*smoothstep(.54,.91,d)*saturate(1.38-d));
   gate+=float3(.19,.28,.31)*smoothstep(.42,.82,h)*saturate(1-d);
   gate+=float3(1,.31,.06)*smoothstep(.7,.82,g)*.5;
   float spokes2=abs(frac(a*3.819718+.5)-.5);
   float ep=exp(-38*abs(d-(.57+.56*spokes2)));
   float3 closed=float3(.012,.008,.021)+float3(.025,.055,.087)*(.48+g+.7*h);
   closed+=float3(.67,.17,.029)*(.27*ep+halo*.44+exp(-75*abs(d-1.42))*.27);
   float wave=sin(_Open*3.141593)*exp(-9*abs(d-_Open*1.8));
   float wake=smoothstep(.04,.21+min(d,.98)*.73,_Open);
   float3 opened=gate+float3(.22,.31,.36)*pow(saturate(1.16-d),3)*(.54+h);
   return float4(lerp(closed,opened,wake)+float3(1.6,.57,.13)*wave,1);
  }
  float2 uv=abs(n.y)>.65?p.xz:float2(abs(n.z)>abs(n.x)?p.x:p.z,p.y);
  float4 tex=tex2D(_Quarry,uv*.125);
  float dirt=tex2D(_Quarry,p.xz*.019+p.y*.045).a;
  float dist=length(p-_WorldSpaceCameraPos);
  float haze=1-exp(-max(0,dist-14)*.0076);
  float fire=pow(saturate(1-p.y*.056),2);
  float3 tone=GammaToLinearSpace(i.col.rgb);
  float rim=max(0,dot(n,float3(.43,.64,-.63)));
  float2 masonry=uv*float2(.73,1.66);
  masonry.x+=frac(floor(masonry.y)*.5);
  float2 seam=abs(frac(masonry)-.5);
  float mortar=smoothstep(.438,.499,max(seam.x,seam.y))*(1-smoothstep(29,70,dist));
  float3 result=tone*float3(.47,.415,.46)*(.46+rim*.81)*(.18+tex.b+.48*dirt)*(1-mortar*.32);
  result*=.78+.22*saturate(p.y*.13);
  result+=float3(.06,.018,.012)*fire*(.4+dirt);
  if(i.col.a>.50&&i.col.a<.565)result+=tone*1.68*(.98+sin(p.z*3+_Time.y*.93)*.12);
  result=lerp(result,float3(.185,.048,.036)*(.51+dirt*.31+fire*.52),haze);
  return float4(result,1);
 }
 ENDCG
 }
 }
}