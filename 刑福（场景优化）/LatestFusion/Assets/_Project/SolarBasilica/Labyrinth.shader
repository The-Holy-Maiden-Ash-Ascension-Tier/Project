Shader "ShengNv/SolarBasilica/Labyrinth" {
 Properties{ _Quarry("Veined limestone",2D)="gray"{} _Grain("Tarnish",2D)="gray"{} }
 SubShader{
 Tags{"RenderType"="Opaque"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #pragma multi_compile_fog
 #include "UnityCG.cginc"
 sampler2D _Quarry,_Grain;
 struct v2f{float4 pos:SV_POSITION;float3 w:TEXCOORD0;UNITY_FOG_COORDS(1)};
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.w=mul(unity_ObjectToWorld,v.vertex).xyz;UNITY_TRANSFER_FOG(o,o.pos);return o;}
 float Stripe(float d,float w){float f=max(fwidth(d)*.7,.002);return 1-smoothstep(w-f,w+f,abs(d));}
 float rnd(float2 p){return frac(sin(dot(p,float2(17.634,47.129)))*19417.53);}
 half4 frag(v2f i):SV_Target{
  float2 q=i.w.xz-float2(0,248);
  float4 m=tex2D(_Quarry,q*.211);
  float4 b=tex2D(_Grain,q*.74);
  float4 vein=tex2D(_Quarry,(q+b.ga*.13+m.aa*.5)*.51);
  float r=length(q);
  float angle=atan2(q.x,q.y);
  float2 grid=q/1.53;float2 seam=abs(frac(grid)-.5);
  float joint=Stripe(.5-max(seam.x,seam.y),.005);
  float shade=.68+.41*rnd(floor(grid))+.28*(m.b-.5);
  float3 stone=lerp(float3(.106,.109,.115),float3(.226,.213,.186),m.a)*shade;
  float dark=max(Stripe(r-13.25,.78),Stripe(r-9.78,.44));
  float axes=min(abs(abs(q.x)-16.55),abs(abs(q.y)-18.44));
  dark=max(dark,Stripe(axes,.67));
  float sector=frac(angle*2.546479+ .5)-.5;
  float tip=lerp(11.98,3.8,abs(sector)*2);
  float petal=step(r,tip)*smoothstep(1.7,2.4,r);
  dark=max(dark,petal*.85);
  stone=lerp(stone,float3(.027,.051,.056),dark*.9);
  stone*=.86+vein.b*.28;
  stone*=1-.23*Stripe(vein.a+.23*m.b-.72,.025);
  float gold=max(max(Stripe(axes-.63,.046),Stripe(axes-.44,.022)),max(Stripe(abs(r-13.25)-.69,.048),Stripe(abs(r-9.78)-.39,.039)));
  gold=max(gold,Stripe(r-2.02,.08));
  gold=max(gold,Stripe(r-tip,.103)*smoothstep(1.7,3.3,r));
  gold=max(gold,Stripe(sector,.014)*petal);
  float small=frac(angle*1.27324+.5)-.5;
  gold=max(gold,Stripe(r-1.65,.043));
  gold=max(gold,Stripe(r-.544,.068));
  gold=max(gold,Stripe(r-lerp(1.52,.244,abs(small)*2),.052));
  float band=Stripe(r-13.25,.48);
  gold=max(gold,band*Stripe(abs(frac(angle*15.2789)-.5)+abs(r-13.25)-.36,.046));
  float3 albedo=lerp(stone,float3(.53,.295,.084)*(.7+.5*b.g),gold);
  albedo*=1-.53*joint;
  float3 eye=normalize(_WorldSpaceCameraPos-i.w);
  float3 n=normalize(float3((b.r-.5)*.083,1,(b.g-.5)*.083));
  float3 refl=reflect(-eye,n);
  float2 hit=q+refl.xz*(15/max(.15,refl.y));
  float scatter=abs(frac((q.y+q.x*.47-5.3)/8.8)-.5)*8.8;
  float beam=1-smoothstep(.22,2.23,scatter);
  float rim=abs(frac((q.y+21.3)/8.8)-.5)*8.8;
  float lamp=1/(1+.38*pow(abs(abs(q.x)-18.5),2)+.32*rim*rim);
  float3 l=float3(.28,.338,.44)+float3(.67,.61,.489)*beam*(.17+.77*smoothstep(-18,10,q.x));
  l+=float3(2.18,1.09,.34)*lamp+float3(1.22,.686,.227)/(1+.064*dot(q-float2(0,26),q-float2(0,26)));
  float3 col=albedo*l;
  // Glass reflected in worn floors, diffuse spills across the side aisles.
  float2 nearest=float2(abs(q.x)-19.95,abs(frac((q.y+21.3)/8.8+.5)-.5)*8.8);
  float contact=smoothstep(1.22,2.75,length(nearest));
  col*=lerp(.37,1,contact);
  float lightPath=abs(frac((q.y+.32*q.x-1.6)/8.8)-.5)*8.8;
  float lit=(1-smoothstep(1.24,2.38,lightPath))*smoothstep(-2,17,q.x);
  float bars=smoothstep(.01,.19,abs(frac(lightPath*.91+.5)-.5));
  float3 stained=lerp(float3(.114,.242,.411),float3(.77,.39,.118),smoothstep(.33,.72,vein.a*.38+.62*abs(sin(lightPath*2.13+q.x*.63))));
  col+=lit*bars*stained*(albedo*.92+.016)*(1-.64*joint)*contact;
  float window=(1-smoothstep(.5,5,abs(abs(hit.x)-22)))*(1-smoothstep(.18,.5,abs(frac((hit.y+21.3)/8.8)-.5)));
  float halo=1-smoothstep(1,7,abs(length((hit-float2(0,29))*float2(1,.59))-5.1));
  float gloss=(.17+.71*m.a)*(.38+.81*vein.b)*(1-.83*joint);
  col+=gloss*(float3(.153,.216,.247)*window+float3(.18,.112,.05)*halo+gold*float3(.146,.09,.028));
  col*=1-.47*smoothstep(17.85,21.63,abs(q.x));
  UNITY_APPLY_FOG(i.fogCoord,col);
  return half4(col,1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
 Fallback "Diffuse"
}
