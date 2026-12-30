Shader "ShengNv/Aureole/Sanctum" {
Properties {
 _Strata ("Strata",2D)="gray"{}
 _Quarry ("Marble relief",2D)="gray"{}
 _Foundry ("Gold leaf",2D)="gray"{}
 _Damask ("Linen",2D)="gray"{}
 _Tint ("Pigment",Color)=(1,1,1,1)
 _Finish ("Finish", Float)=-1
}
SubShader {
 Tags { "RenderType"="Opaque" }
 Cull Off
 Pass {
 Tags {"LightMode"="ForwardBase"}
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma multi_compile_instancing
 #pragma fragment frag
 #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
 #include "UnityCG.cginc"
 #include "Lighting.cginc"
 #include "../Art/Shaders/Weathered.cginc"
 #include "AutoLight.cginc"
 sampler2D _Strata;
 sampler2D _AureoleWater;
 float4x4 _AureoleProjection;
 float _AureoleLevel,_AureoleReady;
 float4 _Tint;
 float _Finish;
 struct app { float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct data { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 w:TEXCOORD1; float4 color:COLOR; SHADOW_COORDS(2) };
 data vert(app v){
 UNITY_SETUP_INSTANCE_ID(v);
 data o;
 o.pos=UnityObjectToClipPos(v.vertex);
 o.w=mul(unity_ObjectToWorld,v.vertex).xyz;
 o.n=UnityObjectToWorldNormal(v.normal);
 o.color=_Finish<0?float4(v.color.rgb*v.color.rgb,v.color.a):float4(_Tint.rgb,_Finish/255);
 TRANSFER_SHADOW(o)
 return o;
 }
 float lineAA(float d,float w,float aa){return 1-smoothstep(w-aa,w+aa,abs(d));}
 half4 frag(data i):SV_Target {
 float3 P=i.w,V=normalize(_WorldSpaceCameraPos-P);
 float3 N=normalize(i.n); N*=dot(V,N)<0?-1:1;
 float3 L=normalize(_WorldSpaceLightPos0.xyz);
 float f=round(i.color.a*255);
 float3 col=i.color.rgb;
 float3 nw=abs(N);
 float2 uv=nw.y>.65?P.xz:(nw.z>nw.x?P.xy:P.zy);
 float3 nt=tex2D(_Strata,uv*.079).rgb;
 float3 st=tex2D(_Strata,uv*.36+nt.g*.019).rgb;
 float vein=abs(nt.r+st.g*.115+.04*nt.b-.6);
 float metal=(f==1);
 float floorMask=(f==3 && N.y>.8);
 float ao=1;
 float2 q=uv/1.53; q.x+=.5;
 float2 cell=floor(q);
 float variation=frac(sin(dot(cell,float2(53.3,17.1)))*1874.4);
 float2 edge=.5-abs(frac(q)-.5);
 float dist=min(edge.x,edge.y);
 float aa=max(.0006,fwidth(dist));
 if(floorMask>.5){
   col*=.82+.24*variation;
   float gap=lineAA(dist,.0037,aa);
   col*=1-.76*gap;
   col+=lineAA(dist-.008,.0018,aa)*.055;
   col*=1-.25*(1-smoothstep(0,.044,dist));
   float4 pillars=float4(abs(P.x)-5.5,abs(P.x)-19.497,abs(P.x)-12.05,abs(P.x)-11.5);
   float dz=abs(P.z-6-round(clamp((P.z-6)/4,0,5))*4);
   dz=min(dz,abs(P.z-34-round(clamp((P.z-34)/8,0,3))*8));
   float ds=min(length(float2(pillars.x,dz)),min(length(float2(pillars.y,abs(P.z-98.5)-6.335)),length(float2(pillars.z,abs(P.z-98.5)-16.585))));
   ds=min(ds,length(float2(pillars.w,P.z-101.5)));
   ao*=.38+.62*smoothstep(.72,2.38,ds);
   ao*=.62+.38*smoothstep(0,1.3,abs(P.z-63.2));
 }
 col*=.76+.23*nt.g+.16*st.b+.076*nt.b;
 col*=1-.14*exp(-vein*19)-.18*exp(-vein*138);
 // Blend all three stone projections over round shafts so the vein never jumps at 45 degrees.
 float3 slope;
 float4 mineral=limestone(P*.57,nw,slope);
 float2 surface=uv;
 float4 goldWork=tex2D(_Foundry,surface*1.14);
 float4 linen=tex2D(_Damask,surface*1.76);
 float fabric=(f==0 && col.b>col.r*2.7 && col.b>.092 && _Finish<0 && nw.y<.72);
 float low=P.y-(P.z>79.41?5.4:0);
 float weather=1-smoothstep(.04,1.34,low+(mineral.a-.5)*.51);
 float tarnish=saturate(goldWork.a*.425+.29*nt.g+.105*weather);
 float dirt=smoothstep(.42,.76,nt.g*.4+mineral.a*.6);
 float3 viewNormal=N;
 float3 micro=lerp(slope*.83,reliefVector(goldWork.rg-.5,nw)*.79,metal);
 micro=lerp(micro,reliefVector(linen.rg-.5,nw)*1.13,fabric);
 N=planeNormal(N,micro*(.52+.39*mineral.a));
 col*=lerp(float3(1,1,1),mineralTint(mineral,nt.g),.61*(1-metal));
 col*=1-(.11+.17*weather)*dirt*(1-metal);
 col=lerp(col,col*(.41+linen.b*.9),fabric);
 col=lerp(col,col*float3(.88,.87,.94),floorMask);
 float3 R=reflect(-V,N);
 float sh=SHADOW_ATTENUATION(i);
 float ndl=saturate(dot(L,N));
 float3 sky=lerp(float3(.108,.129,.15),float3(.42,.525,.681),N.y*.5+.5);
 float side=saturate(dot(N,normalize(float3(-.72,.34,-.53))));
 float retro=saturate(dot(N,normalize(float3(.65,.12,-.66))));
 sky+=float3(.286,.314,.35)*side*side+float3(.154,.122,.084)*retro*retro;
 sky*=.84+.16*smoothstep(0,1.4,low);
 float stoneLight=dot(viewNormal,normalize(float3(.45,.32,-.84)));
 sky+=float3(.075,.054,.031)*saturate(stoneLight)*dirt;
 float3 sun=_LightColor0.rgb*sh*ndl;
 float3 h=normalize(L+V);
 float fre=pow(saturate(1-dot(N,V)),4);
 float spec=pow(saturate(dot(h,N)),metal?48:72);
 float3 light=col*(sky*.794+sun*.87)*ao;
 light+=float3(.029,.032,.038)*pow(saturate(1-dot(N,V)),3)*(1-metal)*(.35+.65*sh);
 float zpost=P.z<30?6+4*round(clamp((P.z-6)/4,0,5)):34+8*round(clamp((P.z-34)/8,0,3));
 float3 lamp=float3(sign(P.x)*5.5,1.86,zpost-.82)-P;
 float lampEnergy=step(P.z,28)*.97/(.35+dot(lamp,lamp)*2.7);
 light+=col*float3(1,.528,.163)*saturate(dot(N,normalize(lamp))+.09)*lampEnergy;
 float wicks=saturate(1-abs(abs(P.x)-4.5)*.7)*saturate(1-abs(zpost-.9-P.z)*.68)*saturate(1-P.y*.7);
 light+=col*float3(.32,.147,.044)*wicks;
 light+=spec*sh*(.06+.21*floorMask)*(st.b+.4);
 if(metal>.5){
  float3 brass=lerp(col,float3(.57,.276,.091),.28)*(.72+.43*goldWork.b);
  float mask=smoothstep(.34,.81,tarnish);
  brass=lerp(brass,float3(.134,.091,.052),mask*.48);
  float vertical=smoothstep(-.2,.26,R.y);
  float3 dome=lerp(float3(.114,.129,.15),float3(.68,.785,.99),vertical);
  float brightSide=pow(saturate(dot(R,normalize(float3(-.64,.42,-.57)))),8);
  float3 incident=dome*(.56+.44*sh)+float3(1,.868,.58)*brightSide*.75;
  float hot=pow(saturate(dot(h,N)),lerp(187,39,tarnish));
  light=brass*((.27+sky*.31)*(.45+.44*side)+incident*(.63-.32*mask)+sun*.54);
  light+=sh*hot*brass*3.4+fre*incident*.135+lampEnergy*brass*.036;
 }
 if(floorMask>.5){
  light+=fre*(.07+.06*sh)*float3(.68,.81,1)*(.45+st.g);
  if(_AureoleReady>.5 && abs(P.y-_AureoleLevel)<.155){
   float4 qh=mul(_AureoleProjection,float4(P.x,_AureoleLevel,P.z,1));
   float2 tc=qh.xy/max(.01,qh.w)*.5+.5;
   float fade=saturate((.5-max(abs(tc.x-.5),abs(tc.y-.5)))*22);
   float3 reflected=tex2Dlod(_AureoleWater,float4(tc+(st.gb-.5)*.003,0,1.1+nt.b)).rgb;
   light=lerp(light,reflected*(.64+.27*st.g),fade*saturate((abs(_WorldSpaceCameraPos.z-68)-7)*.29)*(.077+.285*fre)*ao);
  }
 }
 if(f==2){
    float facing=saturate(dot(N,V));
    light=col*lerp(1.05,4.76,pow(facing,.63))*(.72+.54*st.r);
    light*=float3(1,.815,.628);
 }
 float range=length(_WorldSpaceCameraPos-P);
 float fog=1-exp(-max(0,range-5)*(.0056+.000083*range));
 float3 haze=lerp(float3(.381,.499,.679),float3(.826,.722,.578),saturate(dot(-V,L)*.7+.15));
 fog=max(fog,smoothstep(1,28,-P.y));
 return half4(lerp(light,haze,fog),1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
}
Fallback "Diffuse"
}



