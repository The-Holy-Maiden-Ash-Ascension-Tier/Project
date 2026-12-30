Shader "ShengNv/MortalAtelier"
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
 #include "Weathered.cginc"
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
   slope*=1.68;
   c*=mineralTint(rock,field.g);
   rough=.89-.32*rock.a;
   c*=lerp(float3(.54,.62,.48),float3(1,1,1),smoothstep(.02,.84,p.y+(rock.a-.38)*.6));
  }
  float valley=1-smoothstep(-10,26,p.z);

  float canopy=valley*step(.22,kind)*(1-step(.28,kind));
  if(canopy>.01){
    float2 barkCoord=float2(p.x*.88+p.z*.72,p.y*.19);
    float4 grainB=tex2D(_Heartwood,barkCoord*float2(2.4,.74));
    float crack=smoothstep(.22,.53,grainB.a*.63+.37*field.r);
    float moss=smoothstep(.39,.75,.49*field.g+.41*dust.r+.18*n.y);
    c=max(c,float3(.033,.023,.016))*(.79+.65*crack);
    c=lerp(c,float3(.092,.091,.045)*(.45+grainB.b),moss*.71);
    slope+=reliefVector(grainB.rg-.5,an)*.98;
  }
  if(kind>.9&&valley>.0){
    float4 fissure=tex2D(_Quarry,float2(q.x*.62,p.y*1.78+q.x*.117)+field.gr*.029);
    float moss=smoothstep(.26,.64,fissure.a*.47+field.g*.32+n.y*.25);
    c*=.77+.39*fissure.b;
    c=lerp(c,float3(.094,.108,.056)*(.59+fissure.b),moss*.71);
  }
  n=planeNormal(n,slope);
  float3 L=normalize(_WorldSpaceLightPos0.xyz);

  float direct=SHADOW_ATTENUATION(i);
  float nd=saturate(dot(L,n));
  float3 h=normalize(v+L);
  float3 env=lerp(float3(.29,.344,.45),float3(.158,.159,.186),smoothstep(215,228,p.z));
  float3 sky=env*(.76+.32*n.y);
  float3 diffuse=sky+nd*direct*_LightColor0.rgb;
  diffuse+=valley*float3(.158,.191,.209)*pow(saturate(.31+.68*dot(n,normalize(float3(-.64,.52,-.72)))),2);
  diffuse+=float3(.149,.113,.079)*saturate(dot(n,normalize(float3(.51,.29,-.74))))*(.18+.82*canopy);
  float3 reflected=reflect(-v,n);
  float rim=pow(1-saturate(dot(n,v)),4);
  float spec=pow(saturate(dot(h,n)),lerp(132,14,rough))*direct*(1.12-.82*rough);
  float3 light=(diffuse*c+spec*(.042+metal*.52)*_LightColor0.rgb)*mottling;
  light+=metal*(.18+.65*rim)*(.55+reflected.y*.42)*(.14+c*1.6)*float3(.82,.89,1);
  light*=lerp(.53,1,smoothstep(0,.39,p.y));
  light+=c*emit*(1.12+.05*sin(_Time.y*3.1+p.z));
  UNITY_APPLY_FOG(i.fogCoord,light);
  return half4(light,1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
 Fallback "Diffuse"
}

