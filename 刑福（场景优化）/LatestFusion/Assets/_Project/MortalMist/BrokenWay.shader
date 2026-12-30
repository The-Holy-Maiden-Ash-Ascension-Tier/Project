Shader "ShengNv/Mortal/BrokenWay" {
 Properties {
  _Contact ("Shelter and shade",2D)="white"{}
  _Quarry ("Weathered stone",2D)="gray"{}
  _Soil ("Silt",2D)="gray"{}
 }
 SubShader {
 Tags {"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows addshadow vertex:vert
 #pragma target 3.5
 #include "UnityCG.cginc"
 sampler2D _Contact,_Quarry,_Soil;
 struct Input{float3 worldPos;float4 field;float3 slope;};
 void vert(inout appdata_full v,out Input o){
   UNITY_INITIALIZE_OUTPUT(Input,o);
   o.field=v.color;
   o.slope=UnityObjectToWorldNormal(v.normal);
   v.tangent=float4(normalize(cross(v.normal,float3(0,0,1))),-1);
 }
 void surf(Input i,inout SurfaceOutputStandard o){
   float2 x=i.worldPos.xz;
   float4 a=tex2D(_Quarry,x*.184);
   float4 b=tex2D(_Quarry,x*.87+float2(.12,.42));
   float4 m=tex2D(_Soil,x*.046);
   float4 c=tex2D(_Soil,x*.384);
   float r=i.field.r*12+(a.a-.5)*.49+(c.b-.5)*.25;
   float path=1-smoothstep(1.76,3.54,r+(m.r-.5)*1.17);
   float wheel=1-smoothstep(.053,.21+fwidth(r)*.33,abs(r-.876));
   float scratch=(1-smoothstep(.19,.62,abs(r-.89)))*smoothstep(.26,.65,c.r);
   float mud=path*smoothstep(.52,.71,m.r*.47+a.a*.34+c.b*.19+.14*scratch);
   float3 soil=lerp(float3(.060,.041,.028),float3(.231,.171,.112),smoothstep(.14,.81,.62*a.b+.38*m.b));
   float3 dry=lerp(float3(.043,.048,.029),float3(.162,.133,.066),smoothstep(.3,.74,m.b*.6+c.r*.4));
   float3 albedo=lerp(dry,soil,path);
   float scree=saturate((.924-i.slope.y)*3.2+.67*smoothstep(.6,.81,c.r*.54+a.a*.46));
   albedo=lerp(albedo,lerp(float3(.048,.047,.045),float3(.214,.202,.171),a.a),scree);
   albedo*=.38+.86*b.b+.42*c.g;
   albedo*=1-.18*wheel-.12*scratch-.35*mud;
   albedo*=.6+.4*i.field.b;
   float2 tile=(x+float2(128,192))/float2(192,256);
   float shade=tex2D(_Contact,tile).r;
   float4 chips=tex2D(_Quarry,x*3.71);
   float grit=smoothstep(.22,.71,lerp(m.b,b.b,.53));
   float ruts=(1-smoothstep(.09,.24,abs(r-.86)))*path;
   float ditch=smoothstep(1.7,3.8,r)*(1-smoothstep(3,7,r));
   float stains=smoothstep(.38,.77,m.b*.74+a.b*.26);
   albedo=lerp(albedo,albedo*float3(.54,.691,.47),ditch*stains);
   albedo*=lerp(float3(.82,.77,.71),float3(1,1,1),saturate(shade+.14));
   albedo*=lerp(.63,1.32,chips.b)*lerp(.68,1.06,grit)*(1-.23*ruts-.17*ditch);
   albedo*=.5+.5*shade;
   o.Albedo=albedo;
   o.Normal=normalize(float3(((b.rg-.5)*2.34+(a.rg-.5)*1.46+(chips.rg-.5)*.84*grit)*(1-mud*.53),1));
   float film=smoothstep(.34,.72,.72*mud+.25*ruts+.18*m.b);
   o.Smoothness=.115+mud*.42+.078*b.a+.153*ruts+.15*film;
   o.Occlusion=(.55+.45*i.field.b)*(.45+.55*shade);
   float3 eye=normalize(_WorldSpaceCameraPos-i.worldPos);
   o.Emission=albedo*float3(.079,.094,.12)+float3(.132,.169,.207)*film*pow(saturate(1-eye.y),3)*shade;
   o.Alpha=1;
 }
 ENDCG
 }
 FallBack "Diffuse"
}
