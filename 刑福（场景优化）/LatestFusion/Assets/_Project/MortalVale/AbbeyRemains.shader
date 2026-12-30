Shader "ShengNv/Mortal/AbbeyRemains"
{
 Properties {
  [NoScaleOffset] _Quarry ("Cut stone", 2D) = "gray" {}
  [NoScaleOffset] _Heartwood ("Seasoned oak", 2D) = "gray" {}
  [NoScaleOffset] _Foundry ("Hammered metal", 2D) = "gray" {}
  [NoScaleOffset] _Damask ("Woven fibres", 2D) = "gray" {}
  _Surface ("Substrate",Float)=0
  _Color ("Pigment",Color)=(1,1,1,1)
  _Grain ("Mineral, grain, height",2D)="gray"{}
  _Contact ("Ground contact",2D)="white"{}
  _Abbey ("Old sanctuary",Float)=0
  _Kind ("Finish",Float)=0
  _Glow ("Radiance",Float)=0
 }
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
 sampler2D _Grain, _Contact;
 float4 _Color;
 float _Surface;
 float _Kind,_Glow,_Abbey;
 struct data {float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR;};
 struct v2f {float4 pos:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; half3 col:TEXCOORD2; float2 board:TEXCOORD5; SHADOW_COORDS(3) UNITY_FOG_COORDS(4) };
 v2f vert(data v) {
  v2f o; o.pos=UnityObjectToClipPos(v.vertex); o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
  o.n=UnityObjectToWorldNormal(v.normal); o.col=GammaToLinearSpace(v.color.rgb);
  // Use the longest object axis, including tilted braces. Work in metres.
  float3 sx=unity_ObjectToWorld._m00_m10_m20;
  float3 sy=unity_ObjectToWorld._m01_m11_m21;
  float3 sz=unity_ObjectToWorld._m02_m12_m22;
  float3 dims=float3(length(sx),length(sy),length(sz));
  float3 loc=v.vertex.xyz*dims;
  float3 axis=abs(v.normal);
  o.board=dims.y>=max(dims.x,dims.z)?float2(axis.x>axis.z?loc.z:loc.x,loc.y):
          dims.z>=dims.x?float2(axis.x>axis.y?loc.y:loc.x,loc.z):
                         float2(axis.z>axis.y?loc.y:loc.z,loc.x);
  o.board+=frac(unity_ObjectToWorld._m03_m23*.281);
  TRANSFER_SHADOW(o)
  UNITY_TRANSFER_FOG(o,o.pos);
  return o;
 }
 float hash(float2 u){float3 p=frac(u.xyx*float3(.1031,.103,.0973));p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
 half4 frag(v2f i,fixed facing:VFACE):SV_Target {
  float3 p=i.p+float3(82,0,212), n=normalize(i.n)*(facing>0?1:-1), a=abs(n);
  bool top=a.y>.69;
  float2 uv=top?p.xz:(a.x>a.z?p.zy:p.xy);
  float3 l=normalize(_WorldSpaceLightPos0.xyz), v=normalize(_WorldSpaceCameraPos-i.p);
  float3 c=_Color.rgb;
  float3 g=tex2D(_Grain,uv*.43).rgb, m=tex2D(_Grain,uv*.075).rgb;
  float grain=tex2D(_Grain,uv*2.7).g;
  float ao=1, shine=0, glow=_Glow;
  float3 refl=0;
  if(_Kind<.5) { c*=i.col; shine=.13; }
  else if(_Kind<3.5){
   // World-aligned courses with staggered lengths, battered arrises and shallow runoff.
   bool paving=(_Kind<1.5 || _Kind>2.5) && top;
   bool nave=_Kind>2.5;
   float2 tile=paving?(nave?float2(.92,.9):float2(.64,.385)):float2(.79,.358);
   float3 grit;
   float4 rock=limestone(p*.68,a,grit);
   float erosion=smoothstep(.28,.65,rock.a*.66+grain*.34);
   float2 q=(uv+(rock.ba-.5)*(nave?.003:.012)+(g.rg-.5)*(nave?.006:.026)+(grain-.5)*.005)/tile;
   float row=floor(q.y);
   float h=hash(float2(row,6));
   q.x=q.x*(nave?1:lerp(.77,1.3,h))+(nave?0:h*4);
   float brick=hash(floor(q));
   float2 xy=frac(q)-.5;
   float2 d=(.5-abs(xy))*tile;
   float edge=min(min(d.x,d.y),.69*(d.x+d.y)-.018);
   float aa=min(.05,.4*max(fwidth(uv.x),fwidth(uv.y)));
   float joint=smoothstep(.0008-aa,.006+.011*erosion+aa,edge);
   float edgeFade=1-smoothstep(.005,.028+aa,edge);
   float4 cut=tex2Dgrad(_Quarry,uv*.354+float2(brick,hash(floor(q)+8)),ddx(uv)*.354,ddy(uv)*.354);
   c*=mineralTint(rock,m.r)*(.67+.66*cut.b);
   c*=1+edgeFade*joint*.22;
   float run=tex2D(_Quarry,float2(uv.x*.88,p.y*.085)).b;
   float damp=(1-smoothstep(.12,1.53,p.y+.73*(run-.5)))*smoothstep(.19,.62,run*.52+rock.a*.48);
   float grime=(1-smoothstep(.23,.52,run*.61+cut.b*.39));
   if(!top){
    c*=lerp(float3(1,1,1),float3(.42,.506,.36),saturate(damp+.28*grime));
    c*=1-.19*grime;
   }
   float2 bevel=(d.x<d.y?float2(sign(xy.x),0):float2(0,sign(xy.y)))*.44;
   float2 bump=(g.gb-.5)*.17+(grain-.5)*.046+bevel*(1-smoothstep(.005,.037+aa,edge))*saturate(1-aa*21);
   float wet=smoothstep(.437,.635,m.r*.72+g.r*.15+cut.a*.13);
   if(paving) {
    ao*=tex2D(_Contact,(p.xz+float2(24,8))/float2(48,288)).r;
    if(!nave) {
     float lane=abs(abs(p.x)-1.32);
     wet=saturate(wet*.8+.33*(1-smoothstep(.07,.38,lane)));
     ao*=1-.45*saturate((abs(p.x)-2.65)*.75)*smoothstep(38,44,p.z)*(1-smoothstep(137,144,p.z))*(1-smoothstep(76,80,p.z)+smoothstep(89,93,p.z));
     c*=lerp(float3(1.09,1,.91),float3(.63,.73,.79),wet);
     c*=lerp(.95,.46,1-smoothstep(2.5,6.8,length(p.xz-float2(0,159))));
    }else{
     wet=.45;
     float inlay=abs(abs(p.x)-1.06);
     c*=lerp(1,.54,step(abs(p.x),1.04));
     c=lerp(c,float3(.50,.29,.085),1-smoothstep(.014,.028,abs(inlay-.055)));
    }
    bump*=1-.76*wet;
    shine=(.045+wet*.37)*joint;
    float grazing=pow(1-saturate(dot(v,n)),4);
    refl=lerp(float3(.14,.20,.27),float3(.68,.75,.81),smoothstep(.21,.6,m.r)) * wet*(.017+grazing*.245)*(nave?.24:1);
   }
   n=normalize(n+(top?float3(bump.x,0,bump.y):(a.x>a.z?float3(0,bump.y,bump.x):float3(bump,0))));
   n=planeNormal(n,(grit*1.74+reliefVector(cut.rg-.5,a)*.88)*(paving?1-.67*wet:1));
   ao*=lerp(.49,1,joint);
   c*=lerp(.84,1.14,brick)*lerp(float3(.92,.97,1.025),float3(1.08,1,.91),hash(floor(q)+3));
   if(!top) ao*=lerp(.49,1,smoothstep(0,1.65,p.y+(m.r-.5)*2));
  }
  else if (_Kind<4.5) {
   float4 wood=tex2D(_Heartwood,i.board*float2(.86,.417));
   c*=oakTint(wood)*(.81+.36*m.g);
   n=planeNormal(n,reliefVector(wood.rg-.5,a)*1.6);
   shine=.036+.052*wood.a;
  }
  else if (_Kind<5.5) {
   float2 pane=mul(float2x2(1,1,-1,1),uv)*2.1;
   float2 b=abs(frac(pane)-.5);
   float glass=hash(floor(pane));
   c*=lerp(float3(.22,.47,.68),float3(1,.76,.39),smoothstep(.32,.68,glass));
   c*=lerp(1,.055,smoothstep(.435,.49,max(b.x,b.y)));
  }
  else if (_Kind<6.5) {c*=i.col; glow*=.92+.08*sin(_Time.y*2+p.y); }
  else if(_Surface>2.5) {
    float4 detail=tex2D(_Damask,uv*2.7);
    c*=.52+.91*detail.b;
    n=planeNormal(n,reliefVector(detail.rg-.5,a));
  } else if(_Surface>1.5) {
    float4 ferrous=tex2D(_Foundry,uv*1.43);
    c=lerp(c,float3(.042,.083,.073),ferrous.a*.59)*(.45+ferrous.b);
    n=planeNormal(n,reliefVector(ferrous.rg-.5,a)*1.3);
    shine=.47-.32*ferrous.a;
  } else {
    float3 grit;
    float4 stone=limestone(p*.723,a,grit);
    float plaster=step(.5,_Surface);
    float streak=tex2D(_Quarry,float2(uv.x*.71,p.y*.103)).a;
    float wash=smoothstep(.25,.68,.39*streak+.33*m.r+.28*stone.b);
    c*=lerp(mineralTint(stone,m.g),.76+stone.b*.46,plaster);
    c*=lerp(float3(.57,.532,.51),float3(1.04,1.01,.964),wash);
    n=planeNormal(n,grit*(1.68-.86*plaster));
    ao*=.7+.3*saturate(p.y*.35);
  }
  c*=max(.25,.36+g.r*.57+m.g*.52+grain*.22);
  // The R8 atlas is baked from actual projections of reveals, joinery and foliage.
  if((_Kind>1.5 && _Kind<2.5)||(_Kind>6.5 && _Surface>.5 && _Surface<1.5)){
    float abscissa=abs(p.x);
    float facade=(p.z>=77 && p.z<=91?7:4)-(_Surface>.5?.22:0);
    float sideWall=(1-smoothstep(.011,.044,abs(abscissa-facade)))*step(40,p.z)*step(p.z,141)*step(p.y,10)*step(.97,a.x);
    float last=step(150,p.z);
    float westWall=(1-smoothstep(.008,.04,abs(p.z-lerp(29.7,217.4,last))))*step(abscissa,17.92)*step(.97,a.z)*step(p.y,19.5);
    float2 wallUV=float2((p.z-40)*20,218*step(0,p.x)+p.y*20);
    float2 frontUV=float2(last*1024+(p.x+18)*28,456+p.y*28);
    float2 st=(lerp(wallUV,frontUV,westWall)+.5)/float2(2048,1024);
    float occluded=1-tex2D(_Contact,st).r;
    ao*=1-.88*occluded*max(sideWall,westWall);
  }
  float indoor=smoothstep(217,227,p.z);
  float atten=SHADOW_ATTENUATION(i);
  float3 amb=lerp(float3(.286,.345,.46),float3(.118,.149,.209),indoor)*(.85+.21*n.y);
  float3 key=_LightColor0.rgb*atten*saturate(dot(n,l));
  float3 H=normalize(v+l);
  float spec=pow(saturate(dot(H,n)),66)*shine*atten;
  float3 localLight=0;
  if(indoor>0) {
   float2 dist=float2(abs(p.x)-5.25,p.z-244.5);
   localLight=float3(1,.52,.185)*(.48/(1+dot(dist,dist)*.17+pow(abs(p.y-2.6),2)*.10)+.9/(1+dot(p-float3(-2,3,262),p-float3(-2,3,262))*.084));
   localLight+=float3(.16,.29,.47)*saturate((abs(p.x)-4)/4)*saturate(p.y/6);
   float bands=abs(frac((p.z+.48*p.x-1.6)/7)-.5)*7;
   localLight+=float3(.62,.54,.39)*(1-smoothstep(.15,1.24,bands))*saturate((p.z-224)/6)*saturate((265-p.z)/4)*saturate(1-p.y*.27);
  }
  if(_Abbey>.5){
   float grime=smoothstep(.33,.74,m.r*.79+g.g*.21);
   float ground=1-smoothstep(0,4.2,p.y);
   c*=lerp(float3(1,.97,.9),float3(.32,.33,.31),grime*(.37+.57*ground));
   float r=distance(p.xz,float2(0,8));
   float burn=1-smoothstep(1.4,5.75,r+2*(m.g-.5)+.57*(g.r-.5));
   if(top&&p.y<.2) c*=lerp(1,float3(.26,.205,.18),burn);
   float lane=abs(frac((p.z-3.98-p.x*.366)/10)-.5)*10;
   float mask=(1-smoothstep(1.25,2.4,lane))*(1-smoothstep(6,14,abs(p.x-2)))*smoothstep(-9,-5,p.z)*(1-smoothstep(19,24,p.z));
   float band=abs(frac((p.z-p.x*.366)*1.02)-.5);
   float panes=(1-smoothstep(.32,.47,band))*(.8+.2*sin(p.x*3.1));
   float3 sunpatch=float3(1,.78,.48)*mask*(.54+1.24*panes)*(1-smoothstep(0,2.9,p.y));
   float door=1-smoothstep(.6,6,length(float2(p.x,(p.z-33)*.42)));
   float3 bounce=float3(.094,.119,.17)+sunpatch+float3(.91,.67,.39)*door*(1-smoothstep(2,7,p.y));
   bounce+=float3(.18,.29,.41)*smoothstep(3,14,p.y);
   bounce+=float3(1,.48,.12)*1.7/(1+dot(p-float3(7,1.3,-7),p-float3(7,1.3,-7))*.55);
   localLight+=bounce;amb*=.34;
  }
  float4 salt=tex2D(_Quarry,uv*.28);
  float mask=smoothstep(.31,.67,m.b*.34+salt.a*.48+grain*.18);
  float trail=tex2D(_Quarry,float2(uv.x*.44,p.y*.039)).a;
  float soot=smoothstep(.32,.68,.45*mask+.28*trail+.27*g.r);
  float damp=(1-smoothstep(.43,5.9,p.y+2*(trail-.6)))*(1-abs(n.y));
  float moss=saturate(.91*damp+.26*mask+.24*top)*smoothstep(.22,.62,salt.a+.24*(grain-.5));
  c*=lerp(float3(.86,.814,.751),float3(.21,.207,.19),soot*.87);
  c=lerp(c,float3(.052,.067,.028)*(.55+salt.b),moss*.87);
  c*=.81+.38*salt.b;
  refl*=.34;spec*=.44;
  float windowZone=smoothstep(36,45,p.z)*(1-smoothstep(139,145,p.z));
  float fromSky=saturate(.38+dot(n,normalize(float3(-.36,.79,-.56)))*.62);
  float facingStreet=saturate(n.x*(-sign(p.x)));
  float heightShade=smoothstep(.22,4.6,p.y);
  float3 scattered=float3(.177,.199,.218)*fromSky*(.64+.47*facingStreet)*(.58+.42*heightShade);
  amb=amb*(.65+.24*fromSky)+scattered;
  float shopBay=abs(frac((p.z-47.4)/12+.5)-.5)*12;
  float3 pool=float3(1,.51,.209)*(.61/(1+.53*shopBay*shopBay+.85*pow(abs(abs(p.x)-3.4),2)+.32*pow(abs(p.y-2.52),2)));
  localLight+=windowZone*pool;
  if(top && _Kind>.5 && _Kind<1.5){
    float coat=smoothstep(.31,.67,.34*grain+.39*m.r+.27*g.g);
    float grazing=pow(saturate(1-dot(v,n)),3);
    float3 reflectRay=reflect(-v,n);
    float reach=abs(reflectRay.x)*(5/max(.18,reflectRay.y));
    float lane=1-smoothstep(2.5,4.7,reach);
    float3 cloudy=lerp(float3(.064,.061,.052),float3(.35,.391,.407),lane);
    refl+=windowZone*coat*(cloudy*(.045+.25*grazing)+pool*.118);
    c*=1-.164*coat;
  }
  float3 result=(c*(amb+key+localLight)+spec*_LightColor0.rgb+refl)*ao+c*glow;
  UNITY_APPLY_FOG(i.fogCoord,result);
  return half4(result,1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
 Fallback "Diffuse"
}


