Shader "ShengNv/SolarBasilica/Ivory"
{
 Properties {
  [NoScaleOffset] _Quarry ("Cut stone", 2D) = "gray" {}
  [NoScaleOffset] _Heartwood ("Seasoned oak", 2D) = "gray" {}
  [NoScaleOffset] _Foundry ("Hammered metal", 2D) = "gray" {}
  [NoScaleOffset] _Damask ("Woven fibres", 2D) = "gray" {}
 _Grain ("Surface",2D)="gray"{} }
 SubShader {
 Tags { "RenderType"="Opaque" }
 Pass {
 Tags {"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
 #pragma multi_compile_fog
 #include "UnityCG.cginc"
 #include "../Art/Shaders/Weathered.cginc"
 #include "Lighting.cginc"
 #include "AutoLight.cginc"
 sampler2D _Grain;
 struct app{float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR;};
 struct v2f{float4 pos:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; half4 col:TEXCOORD2; SHADOW_COORDS(3) UNITY_FOG_COORDS(4) };
 v2f vert(app v){
  v2f o; o.pos=UnityObjectToClipPos(v.vertex);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
  o.n=UnityObjectToWorldNormal(v.normal);o.col=half4(GammaToLinearSpace(v.color.rgb),v.color.a);
  TRANSFER_SHADOW(o)
  UNITY_TRANSFER_FOG(o,o.pos);
  return o;
 }
 half4 frag(v2f i,fixed facing:VFACE):SV_Target {
  float3 n=normalize(i.n)*(facing>0?1:-1),p=i.p,an=abs(n),v=normalize(_WorldSpaceCameraPos-p);
  float2 q=an.y>.7?p.xz:(an.x>an.z?p.zy:p.xy);
  float3 field=tex2D(_Grain,q*.65).rgb, dust=tex2D(_Grain,q*4.4).rgb;
  float kind=i.col.a,metal=0,emit=0;
  float3 c=i.col.rgb;
  float mottling=.44+.67*field.r+.34*dust.r+.24*(dust.g-.5);
  float3 slope=0;
  float rough=.64;
  if(kind<.32){
   float2 wood=kind<.18?q.yx:q;
   float4 fibres=tex2D(_Heartwood,wood*float2(.96,.43));
   c*=oakTint(fibres);
   slope=reliefVector((kind<.18?fibres.gr:fibres.rg)-.5,an)*1.63;
   rough=.82-.29*fibres.a;
  } else if(kind<.48){
   float4 alloy=tex2D(_Foundry,q*1.62);
   float patina=alloy.a*smoothstep(.35,.68,field.r*.7+dust.g*.3);
   metal=.89-.62*patina;
   rough=.34+alloy.a*.39;
   slope=reliefVector(alloy.rg-.5,an)*1.41;
   c=lerp(c,c.r>c.b*1.6?float3(.035,.105,.083):float3(.132,.043,.019),patina*.78);
   c*=.51+alloy.b;
  } else if(kind<.6){
   float4 cloth=tex2D(_Damask,q*2.31);
   mottling*=.46+cloth.b;
   slope=reliefVector(cloth.rg-.5,an);
   rough=.92;
  } else if(kind<.73){
   float glass=tex2D(_Quarry,q*3.1).b;
   emit=2.2*(.68+.54*glass);
   c*=lerp(float3(1,.76,.56),float3(1,1,1),glass);
  }
  else if(kind<.85)c*=.85+.22*field.g;
  else {
   float4 rock=limestone(p*.68,an,slope);
   slope*=.876;
   c*=mineralTint(rock,field.g);
   rough=.89-.32*rock.a;
   c*=lerp(float3(.54,.62,.48),float3(1,1,1),smoothstep(.02,.84,p.y+(rock.a-.38)*.6));
  }
  n=planeNormal(n,slope);
  float3 L=normalize(_WorldSpaceLightPos0.xyz);

  float direct=SHADOW_ATTENUATION(i);
  float nd=saturate(dot(L,n));
  float3 h=normalize(v+L);
  float3 env=lerp(float3(.29,.344,.45),float3(.158,.159,.186),smoothstep(215,228,p.z));
  float3 sky=env*(.76+.32*n.y);
  // Lateral clerestory bounce is strongest on the window-facing flutes.
  float bay=round((p.z-231.1)/8.8)*8.8+231.1;
  float3 toGlass=float3((p.x>=0?21.75:-21.75)-p.x,8.7-p.y,bay-p.z);
  float3 toWax=float3((p.x>=0?19.33:-19.33)-p.x,2.77-p.y,bay-p.z);
  float bounceSky=pow(saturate(dot(n,normalize(toGlass))*.89+.15),1.37);
  float waxWeight=1/(1+dot(toWax,toWax)*.475);
  float candleLight=saturate(dot(n,normalize(toWax))*.87+.18)*waxWeight;
  float interior=smoothstep(216,224,p.z);
  float3 softKey=float3(.287,.366,.49)*bounceSky+float3(2.81,1.31,.41)*candleLight;
  float3 softFill=float3(.218,.176,.107)*saturate(dot(n,normalize(float3(-.72,.35,-.64))));
  float3 diffuse=sky*(.68+.26*saturate(n.y))+nd*direct*_LightColor0.rgb+interior*(softKey+softFill);
  float3 reflected=reflect(-v,n);
  float rim=pow(1-saturate(dot(n,v)),4);
  float spec=pow(saturate(dot(h,n)),lerp(132,14,rough))*direct*(1.12-.82*rough);
  float3 light=(diffuse*c+spec*(.042+metal*.52)*_LightColor0.rgb)*mottling;
  float mirrorWindow=pow(saturate(dot(reflected,normalize(toGlass))),14);
  float wickSpec=pow(saturate(dot(reflected,normalize(toWax))),27)*waxWeight;
  light+=metal*(.097+.45*rim)*(.55+reflected.y*.42)*(.14+c*1.42)*float3(.81,.87,.94);
  light+=(.032+metal*.68)*((.09+c)*mirrorWindow*float3(.94,1.04,1.33)+wickSpec*float3(2.65,1.39,.4));
  light+=float3(.006,.007,.009)*smoothstep(.85,1,kind);
  light*=lerp(.53,1,smoothstep(0,.39,p.y));
  light+=c*emit*(1.12+.05*sin(_Time.y*3.1+p.z));
  float sculpt=smoothstep(268,271,p.z)*(1-smoothstep(11,17,abs(p.x)))*smoothstep(5,9,p.y);
  float3 sun=normalize(float3(-.57,.82,-.53));
  float soft=pow(saturate(.17+.86*dot(sun,n)),1.44);
  float bounce=pow(saturate(dot(n,normalize(float3(.82,.31,.48)))),2);
  float3 edge=float3(1,.59,.22)*(.27+1.23*bounce)*rim;
  float sheen=pow(saturate(dot(n,normalize(sun+v))),32);
  float3 lit=c*(float3(.22,.235,.284)+float3(1.13,.862,.54)*soft+float3(.31,.372,.398)*bounce);
  lit+=edge*.39+sheen*(.047+.47*metal)*float3(1,.76,.44);
  lit+=metal*c*(.57+rim*.43)+c*emit;
  float space=abs(frac((p.z-226.7)/8.8)-.5)*8.8;
  float pool=1/(1+pow(abs(abs(p.x)-18.9),2)+pow(abs(p.y-2.7),2)+space*space);
  light+=c*(float3(.083,.103,.154)+float3(1.27,.68,.26)*pool);
  light=lerp(light,lit*lerp(1,mottling,.62),sculpt);
  UNITY_APPLY_FOG(i.fogCoord,light);
  return half4(light,1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
 Fallback "Diffuse"
}

