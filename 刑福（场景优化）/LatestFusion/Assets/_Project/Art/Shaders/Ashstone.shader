Shader "ShengNv/Hell/Ashstone"
{
    Properties
    {
        
  [NoScaleOffset] _Quarry ("Cut stone", 2D) = "gray" {}
  [NoScaleOffset] _Heartwood ("Seasoned oak", 2D) = "gray" {}
  [NoScaleOffset] _Foundry ("Hammered metal", 2D) = "gray" {}
  [NoScaleOffset] _Damask ("Woven fibres", 2D) = "gray" {}
        [HideInInspector] _SilkWind ("Banner motion", Float) = 0
        [HideInInspector] _Craft ("Carved relief", Float) = 0
        _Color ("Stone", Color) = (.5,.5,.5,1)
        _Caldera ("Fractures, heat, strata, pressure", 2D) = "black" {}
        _Mineral ("Micro slope RG, mineral B, moisture A", 2D) = "gray" {}
        _Course ("Slab size, stagger, joints", Vector) = (1.3, .64, .5, 1)
        _Glossiness ("Polish", Range(0,1)) = .5
        _Wetness ("Water film", Range(0,1)) = .4
        _Paving ("Paving", Range(0,1)) = 0
        _Metallic ("Metal",Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow vertex:makeBasis finalcolor:compressSun
        #pragma target 3.5
        #include "UnityCG.cginc"
 #include "Weathered.cginc"
        sampler2D _Mineral, _AshMirror, _Caldera;
        float4x4 _AshVP;
        float _AshPlane, _AshValid;
        float4 _Color,_Course;
        half _SilkWind,_Craft,_Glossiness,_Wetness,_Paving,_Metallic;
        struct Input {
            float3 worldPos;
            float4 pigment; float3 axisN;
            float3 axisT;
            float3 axisB; float2 plank;
        };
        void makeBasis(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input,o);
            // The embroidered hems share the movement of the silk, with a fixed suspension rod.
            if(_SilkWind>.5){
                float wave=saturate(v.texcoord.x);
                float breeze=unity_ObjectToWorld._m23>139?.051:.19;
                float phase=unity_ObjectToWorld._m03*.631+unity_ObjectToWorld._m23*.41;
                float roll=wave*6.6-_Time.y*1.72+phase;
                float bend=breeze*wave*wave;
                v.vertex.z+=bend*(sin(roll+v.vertex.x*4.44)+.42*cos(2.17*roll)+.51);
                v.vertex.x+=bend*.43*sin(.57*roll);
                v.vertex.y+=bend*.108*sin(roll*1.72);
            }
            float3 n = normalize(UnityObjectToWorldNormal(v.normal));
            float3 u = normalize(cross(abs(n.y)>.92 ? float3(0,0,-1):float3(0,1,0),n));
            v.tangent.xyz=normalize(mul((float3x3)unity_WorldToObject,u));
            v.tangent.w=unity_WorldTransformParams.w;
            o.plank=v.texcoord.xy; o.pigment=v.color; o.axisT=u; o.axisN=n; o.axisB=cross(n,u);
        }
        float hash(float2 p){
            float3 a=frac(float3(p.xyx)*float3(.1031,.1030,.0973));
            a+=dot(a,a.yzx+33.33);
            return frac((a.x+a.y)*a.z);
        }
        void compressSun(Input i, SurfaceOutputStandard o, inout fixed4 c)
        {
            #if defined(UNITY_PASS_FORWARDBASE) || defined(UNITY_PASS_FORWARDADD)
            half brightness=max(c.r,max(c.g,c.b));
            c.rgb/=1.0+_Paving*.48*max(0,brightness-.25);
            #endif
        }
        // Project the east clerestory down the same axis as its volumetric shafts.
        // Each opening is two lights with six leaded bays and a roundel over the split.
        float3 transmitted(float3 p, float aa){
            float along=(17.495-p.x);
            float z=p.z+along*.2403;
            float h=p.y+along*.505-6.42;
            float u=(frac((z-148)*.1)-.5)*10;
            float x=abs(u);
            float blur=.076+.006*along+aa;
            float lancet=abs(x-.745);
            float apex=5.66+.86*(1-pow(saturate(lancet/.59),2));
            float box=max(lancet-.59,max(-h,h-apex));
            float pane=1-smoothstep(-blur,blur,box);
            float row=h*1.06007;
            float bar=abs(abs(frac(row)-.5)*2-lancet/.60);
            float lead=smoothstep(.018,.064+blur*1.92,bar);
            float gold=1-smoothstep(.40,.54,abs(frac(row*.25-.249)-.114)*4);
            float3 glass=lerp(float3(.08,.423,.872),float3(1,.402,.074),gold*.88);
            float medallion=length(float2(u,h-6.93));
            float ring=1-smoothstep(.185,.34+blur,medallion);
            float edge=saturate(1.0-max(0,box)*.91);
            float fade=smoothstep(147.9,151.1,z)*(1-smoothstep(184.95,187.6,z));
            return fade*(glass*(pane*(.32+.68*lead)+edge*.092)+float3(1,.125,.024)*ring);
        }
        void surf(Input i, inout SurfaceOutputStandard o)
        {
            float3 n=normalize(i.axisN);
            float3 p=i.worldPos;
            float top=step(.94,n.y)*_Paving;
            float2 uv=abs(n.y)>.72 ? p.xz : float2(abs(n.z)>abs(n.x)?p.x:p.z,p.y);
            float2 dx=ddx(uv),dy=ddy(uv);
            float aa=clamp(.53*max(length(dx),length(dy)),.0006,.18);
            float4 climate=tex2D(_Mineral,uv*.046);
            float4 detail=tex2D(_Mineral,uv*.413);
            float4 fine=tex2D(_Mineral,uv*1.72);
            float2 worn=uv+(detail.ba-.5)*.043+(fine.ba-.5)*.019+(climate.rg-.5)*.038;
            // V8. The courtyard, processional roads and nave use distinct stone cuts.
            // Pattern coordinates are continuous across adjacent floor meshes and ramps.
            float2 course=_Course.xy;
            float2 unit=worn;
            float2 side=float2(1,0);
            float stagger=_Course.z;
            float border=0, gilt=0, inset=0, heatMask=1, patina=0, nave=0, diagonal=0;
            float2 q=p.xz;
            float2 jitter=worn-uv;
            float lineAA=max(.002,aa);
            if(top>.5){
                float track=abs(q.x);
                float2 tile=q;
                if(q.y<23.2 && q.x<24){
                    float rad=length(q);
                    float band=abs(rad-7.35);
                    float ang=atan2(q.y,q.x+.00001)*.15915494;
                    float spoke=abs(frac(ang*16+.5)-.5);
                    float petal=abs(band+spoke*2.35-.98);
                    float pin=min(abs(band-.99),abs(band-.83));
                    float motif=min(pin, max(petal,band-.82));
                    gilt=1-smoothstep(.017,.036+lineAA,motif);
                    border=1-smoothstep(.985,1.025+lineAA,band);
                    inset=1-smoothstep(6.26,6.34,rad);
                    heatMask=lerp(.076,.65,smoothstep(8.5,17,rad));
                    heatMask+=.26*(1-smoothstep(.2,2.4,rad));
                    course=float2(2.23,1.45);
                    stagger=.5;
                    if(rad>2.65 && rad<10.65){
                        float ring=floor((rad-2.65)*1.0);
                        float count=16+floor(ring*.5)*8;
                        course=float2(6.283185*(3.15+ring)/count,1);
                        unit=float2(ang*count*course.x,rad-2.65)+jitter*.4;
                        side=float2(-q.y,q.x)/rad;
                        diagonal=1;
                    }
                    patina=saturate(border+inset*.4);
                }else if(q.y<139.96){
                    // Long runner of dressed flags edged by small soldier courses.
                    // Match the direction and centre of each road on both slopes and terraces.
                    if(q.y>=35 && q.y<=48 && q.x>5.99 && q.x<24.01){
                        tile=float2(q.y-41,-q.x);track=abs(tile.x);side=float2(0,1);
                    }else if(q.x>=24 && q.y<=88){tile.x=q.x-33;track=abs(tile.x);}
                    else if(q.x< -24 && q.y>=98 && q.y<119){tile.x=q.x+33;track=abs(tile.x);}
                    else if(q.x< -5.98 && q.y>=119&&q.y<=129){
                        tile=float2(q.y-124,-q.x);track=abs(tile.x);side=float2(0,1);
                    }
                    float crossing=abs(q.y-93);
                    if(crossing<track && crossing<4.8){
                        track=crossing;
                        tile=float2(q.y-93,-q.x);
                        side=float2(0,1);
                    }
                    float strip=abs(track-2.58);
                    border=1-smoothstep(.273,.31+lineAA,strip);
                    if(strip<.29){
                        course=float2(.58,.34);
                        unit.y=tile.y+jitter.y*.49;
                        unit.x=track-2.29+jitter.x*.22;
                    }else if(track<2.29){
                        course=float2(1.525,1.05);
                        unit=tile+float2(2.2875,0)+jitter*.67;
                        stagger=.5;
                    }else{
                        course=float2(.84,.55);
                        unit=tile+jitter;
                        stagger=.5;
                    }
                    gilt=1-smoothstep(.008,.022+lineAA,abs(strip-.288));
                    inset=1-smoothstep(2.23,2.3,track);
                    heatMask=lerp(.039,.44,smoothstep(1.41,4.76,track));
                    patina=border*.72;
                    // Processional compass at the market and the high bridge.
                    float2 rosette=q-(q.y<62?float2(37,43):float2(0,93));
                    float r=length(rosette);
                    if(r<6.45){
                        float th=atan2(rosette.y,rosette.x+.00001)*.15915494;
                        float f=abs(frac(th*12+.5)-.5);
                        float rim=abs(r-5.8);
                        float key=abs(f*1.72+abs(r-5.8)-.47);
                        float tri=abs(f*4.85+abs(r-3.34)-1.52);
                        float borderR=min(abs(rim-.52),abs(rim-.43));
                        float ornament=min(min(borderR,abs(r-1.42)),min(key,tri));
                        gilt=1-smoothstep(.012,.029+lineAA,ornament);
                        border=1-smoothstep(.52,.56+aa,rim);
                        inset=1-smoothstep(1.4,1.43,r);
                        heatMask=.054+.18*smoothstep(5.3,6.45,r);
                        patina=.45*border+.31*inset;
                        diagonal=1;stagger=0;
                        if(r>=1.4){
                            float count=r>4.4?36:24;
                            course=float2(1,1);
                            unit=float2(th*count,r-1.4)+jitter*.34;
                            side=float2(-rosette.y,rosette.x)/r;
                        }
                    }
                }else{
                    nave=1;
                    course=float2(2.42,1.21);
                    unit=q+jitter*.33;
                    float edge=abs(track-3.1);
                    border=1-smoothstep(.305,.327+lineAA,edge);
                    inset=1-smoothstep(2.77,2.81,track);
                    float tooth=abs(frac((q.y-140)*1.25)-.5)*.8;
                    float pin=min(abs(edge-.305),abs(edge-.223));
                    float motif=max(abs(edge+tooth*.73-.192),edge-.216);
                    gilt=1-smoothstep(.011,.026+lineAA,min(pin,motif));
                    patina=saturate(border+inset*.33);
                    heatMask=.006+.083*smoothstep(8,16,track);
                    if(track<2.8){
                        side=float2(.7071068,.7071068);
                        unit=float2(q.x+q.y-140,q.y-140-q.x)*.7071068+jitter*.25;
                        course=float2(1.32,1.32);
                        stagger=0;
                        diagonal=1;
                    }
                    if(edge<.31){
                        course=float2(.62,.8);
                        unit=float2(track-2.79,q.y-140);
                        stagger=0;
                        diagonal=1;
                    }
                }
                gilt*=1-smoothstep(.017,.092,lineAA);
            }
            float2 cell=unit/course;
            float row=floor(cell.y);
            float randomRow=lerp(.83,1.32,hash(float2(row,21)));
            float freeCut=1-diagonal;
            if(top>.5)freeCut*=1-max(border,inset*.74);
            cell.x=cell.x*lerp(1,randomRow,freeCut)+hash(float2(row,-4))*freeCut;
            cell.x+=stagger*fmod(abs(floor(cell.y)),2);
            float2 id=floor(cell);
            float variation=hash(id);
            float2 local=(frac(cell)-.5)*course;
            float2 d=course*.5-abs(local);
            float groove=min(d.x,d.y);
            float edgeWidth=.006+.015*smoothstep(.42,.73,fine.b*.42+detail.b*.58);
            float seal=(1-smoothstep(edgeWidth-aa,edgeWidth+aa,groove))*_Course.w;
            float rim=(1-smoothstep(.004,.023+aa,groove))*_Course.w;
            float2 bevel=sign(local)*(1-smoothstep(.002,.016+aa,d))*_Course.w;
            float4 grain=tex2Dgrad(_Mineral,uv*.225+float2(variation,hash(id+25)),dx*.225,dy*.225);
            float strata=grain.b*.6+detail.b*.22+fine.b*.18;
            float vein=1-smoothstep(.002,.015+aa*.12,abs(grain.b+.115*detail.b-.607));
            float damp=climate.a*.62+climate.b*.23+detail.a*.15;
            float film=smoothstep(.399,.569,damp+(.5-variation)*.082);
            float water=saturate(_Wetness*(.07+1.05*film))*(1-seal*.95);
            float3 baseTone=_Color.rgb*(.66+.51*variation)*(.39+1.09*strata+.071*vein);
            baseTone*=1-.31*water;
            float ao=(1-.64*seal)*(1-.29*rim);
            // Damp footing on vertical masonry, fading into the upper courses.
            float base=exp(-max(0,p.y)*1.6)*(1-abs(n.y));
            ao*=1-.36*base;
            float2 slope=((detail.rg-.5)*.70+(grain.rg-.5)*.52+(fine.rg-.5)*.23)*lerp(.71,.13,water);
            slope+=bevel*.33*(1-seal)*saturate(.005/aa);
            float metal=_Metallic;
            float polish=_Glossiness-.09*_Paving;
            if(_Craft>.5){
                float3 tint=GammaToLinearSpace(i.pigment.rgb);
                float flecks=smoothstep(.56,.74,detail.b*.4+fine.b*.6);
                float dirt=saturate(.31+strata+climate.b*.31-flecks*.19);
                float streak=tex2D(_Mineral,float2((p.x+p.z)*.53,p.y*.064)).b;
                float age=lerp(.68,1.14,smoothstep(.30,.66,streak*.56+grain.b*.44));
                metal=step(.62,i.pigment.a)*i.pigment.a*(1-flecks*.66);
                float wood=step(.24,i.pigment.a)*(1-step(.4,i.pigment.a));
                float textile=step(.19,i.pigment.a)*(1-step(.24,i.pigment.a));
                float4 fibres=tex2D(_Heartwood,i.plank*float2(.96,.42));
                float4 alloy=tex2D(_Foundry,uv*1.37);
                float4 weave=tex2D(_Damask,uv*2.38);
                float tarnish=alloy.a*smoothstep(.24,.63,.54*grain.b+.27*streak+.19*fine.b);
                float3 oxide=tint.r>tint.b*1.64?float3(.035,.093,.076):float3(.134,.048,.017);
                tint=lerp(tint,oxide,tarnish*metal*.82);
                baseTone=tint*age*dirt;
                baseTone*=lerp(1,oakTint(fibres),wood);
                baseTone*=lerp(1,.48+alloy.b,metal)*lerp(1,.47+weave.b,textile);
                slope=lerp(slope,(fibres.rg-.5)*1.65,wood);
                slope=lerp(slope,(alloy.rg-.5)*1.42,metal);
                slope=lerp(slope,(weave.rg-.5)*1.15,textile);
                metal*=1-.73*tarnish;
                polish=lerp(.33,.64-.27*alloy.a,metal)-wood*.09-textile*.16;
                water*=.4*(1-.91*textile-.8*wood);
            }
            float isRock=1-step(.22,_Metallic);
            if(_Craft>.5) isRock=(1-step(.18,i.pigment.a))*(1-step(i.pigment.g*1.9,i.pigment.r));
            float3 facet;
            float4 mineral=limestone(p*.656,abs(n),facet);
            baseTone*=lerp(1,mineralTint(mineral,climate.b),isRock*.93);
            polish+=isRock*(mineral.a-.5)*.24;
            float2 coords=lerp(float2(uv.x,uv.y*.81)*.077+float2(.272,.35),uv*.053,top);
            if(top>.5){
                // Only bend fissures with broad undulations. Microtexture jitter breaks
                // hot edges into sparkling dots when the camera travels over an incline.
                float2 flow=sin(uv.yx*float2(.293,.228)+uv*float2(.085,-.124));
                coords+=.051*flow+.019*sin(uv*float2(.49,.54)+flow);
            }
            float4 fault=tex2D(_Caldera,coords);
            float4 scaleRock=tex2D(_Caldera,uv*.331+float2(.1,.45));
            float grit=saturate(.54*strata+.28*scaleRock.b+.18*fault.b);
            float cinder=smoothstep(.48,.75,grit);
            
            float scar=saturate(fault.g*.89+scaleRock.g*.24)*(1-.52*_Craft);
            scar*=lerp(1,.31+heatMask*.68,top);
            float2 rockN=(fine.rg-.5)*.37+(detail.rg-.5)*.19;
            slope+=isRock*(rockN*(.74+.68*scar)+float2(fine.b-.5,scaleRock.b-.5)*.13);
            float3 cooled=lerp(float3(.24,.262,.315),float3(.64,.568,.51),cinder);
            baseTone*=lerp(float3(1,1,1),cooled*(.81+grit*.56)*(1-.66*scar),isRock);
            water*=1-.93*scar*isRock;
            polish-=isRock*(.034+.18*scar);
            if(top>.5){
                // Split basalt, wet worn faces, old bronze inlays. Keep shadow detail in the nave.
                float pale=smoothstep(.22,.82,.59*variation+.41*grain.b);
                float2 rotated=side*bevel.x+float2(-side.y,side.x)*bevel.y;
                if(diagonal>.5 && nave<.5)rotated=side*bevel.x-float2(-side.y,side.x)*bevel.y;
                slope+=(rotated-bevel)*.33*(1-seal)*saturate(.005/aa);
                float3 basalt=lerp(float3(.59,.68,.86),float3(1.27,1.17,1.015),pale);
                float3 shale=lerp(float3(.68,.77,.97),float3(.97,.98,1.04),pale);
                baseTone*=lerp(basalt,shale,nave)*lerp(1.12,.58,patina);
                float ashDust=smoothstep(.42,.74,.53*climate.b+.31*grain.b+.16*fine.b);
                baseTone+=float3(.044,.036,.028)*ashDust*(1-water)*(.36+.64*rim);
                float frost=1-smoothstep(.003,.018+aa,abs(.61*detail.b+.39*grain.b-.581));
                baseTone+=float3(.024,.024,.021)*frost*(.25+.75*nave)*pale;
                float gold=gilt*smoothstep(.12,.48,detail.b*.46+fine.b*.54);
                baseTone=lerp(baseTone,float3(.41,.208,.056)*(.59+.7*grain.b),gold);
                metal=lerp(metal,.64,gold);
                water*=1-.78*gold;
                polish+=.14*nave*inset+.086*border-.11*ashDust;
                slope*=lerp(1,.48,nave*inset);
                slope+=float2(.055,-.052)*gold;
            }
            float3 offset=abs(n.y)>.72 ? float3(slope.x,0,slope.y) :
                 (abs(n.z)>abs(n.x)?float3(slope.xy,0):float3(0,slope.y,slope.x));
            offset+=facet*isRock*1.18*(1-.69*water);
            // Vellum and beeswax use the same fine fibres without a masonry joint or metal sheen.
            float wax=_Craft*step(.427,i.pigment.a)*(1-step(.447,i.pigment.a));
            if(wax>.5){
                baseTone=GammaToLinearSpace(i.pigment.rgb)*(.85+.27*detail.b+.16*fine.b);
                offset*=.16;water=0;polish=.247;metal=0;ao=1;
            }
            o.Normal=normalize(float3(dot(offset,i.axisT),dot(offset,i.axisB),1));
            float dampWall=(1-smoothstep(.3,2.1,p.y+(climate.b-.5)*1.9))*(1-abs(n.y))*isRock;
            float ashDust=smoothstep(.46,.79,grain.b*.6+climate.b*.4)*isRock;
            baseTone*=lerp(float3(1,1,1),float3(.66,.728,.765),dampWall);
            baseTone+=float3(.049,.046,.041)*ashDust*(.3+.7*saturate(n.y));
            o.Albedo=baseTone*ao;
            o.Metallic=metal;
            o.Smoothness=clamp(polish+(strata-.5)*.22+water*.22-.18*rim+.17*dampWall-.09*ashDust,.16,.945);
            o.Occlusion=ao;
            o.Emission=baseTone*ao*float3(.094,.128,.173)*(.45+.55*saturate(dot(n,float3(-.6,.64,-.42))+.31));
            #if defined(UNITY_PASS_FORWARDBASE)
            if(top>.5 && _AshValid>.5 && abs(p.y-_AshPlane)<.06){
                float3 view=normalize(_WorldSpaceCameraPos-p);
                float fresnel=pow(1-saturate(view.y),4);
                float4 clip=mul(_AshVP,float4(p,1));
                float2 st=clip.xy/max(.001,clip.w)*.5+.5;
                float2 distortion=slope*(.052-.027*water)+(climate.rg-.5)*.009;
                float2 suv=st+distortion;
                float fade=saturate(30*min(min(suv.x,suv.y),min(1-suv.x,1-suv.y)));
                float lod=lerp(4.1,1.1,water)+rim*1.7;
                float3 reflected=tex2Dlod(_AshMirror,float4(saturate(suv),0,lod)).rgb;
                reflected=reflected/(1+.37*max(reflected.r,max(reflected.g,reflected.b)));
                float amount=fade*(.095+.48*fresnel)*(.061+.939*water)*(1-.88*seal);
                o.Albedo*=1-amount*.78;
                o.Emission+=reflected*amount;
            }
            #endif
            #if !defined(UNITY_PASS_FORWARDADD)
            // Warm seams extend into the lower masonry. Wood, pennons and iron retain their own finish.
            float nearFloor=exp(-.51*max(0,p.y));
            float pressure=smoothstep(.275,.68,fault.a*.86+.14*detail.b);
            o.Emission+=wax*baseTone*float3(.29,.181,.076);
            float hot=lerp(.042+.94*pressure,.012+.92*smoothstep(.42,.87,fault.a),1-top);
            float wallHeat=(.128+.285*nearFloor+.18*smoothstep(.6,.81,climate.a))*(.21+.79*smoothstep(.22,.68,detail.a));
            float islands=smoothstep(.34,.645,.47*climate.a+.34*climate.b+.19*grain.b);
            float thermal=isRock*lerp(wallHeat*(.38+.52*nearFloor),.78*heatMask*(.058+1.23*islands)*(1-.91*border),top);
            hot*=lerp(1,.16+.84*smoothstep(.31,.67,climate.a+.17*(grain.b-.5)),top);
            float pulse=.91+.105*sin(_Time.y*1.15+fault.b*4+dot(uv,float2(.65,.39)));
            float fracture=fault.r*hot;
            float micro=hot*scaleRock.r*smoothstep(.52,.81,fault.g+.31*scaleRock.a)*.58;
            float bright=saturate(fracture+micro);
            float magma=(bright*(2.95+2.36*fault.b)+.22*fault.g*fault.g*hot)*pulse;
            magma*=lerp(1,.67+.33*smoothstep(.31,.82,grit),top);
            float3 coreColor=lerp(float3(1,.031,.001),float3(1,.335,.021),bright*bright);
            float3 seams=coreColor*magma+float3(.218,.017,.0007)*hot*fault.g;
            float pool=exp(-.11*dot(p.xz,p.xz));
            float3 bounce=float3(.047,.006,.001)*nearFloor*(.23+pressure)*(.72+.28*grit);
            bounce+=float3(.085,.012,.001)*pool*(.73+.27*sin(_Time.y*3.1));
            thermal*=lerp(1,lerp(.085,.36,nearFloor),_Craft);
            float church=smoothstep(136,146,p.z);
            float streets=smoothstep(24,38,p.z)*(1-church);
            thermal*=1-.86*church-.40*streets;
            o.Emission+=seams*thermal*.77+bounce*isRock*.93;
            float3 coalPoint=float3(0,1.31,4)-p;
            float emberFalloff=1/(1+.24*dot(coalPoint,coalPoint));
            o.Emission+=baseTone*ao*float3(2.42,.84,.29)*emberFalloff*saturate(dot(n,normalize(coalPoint))+.12);
            float3 indirect=normalize(float3(-.39,.69,-.61));
            float lightSide=saturate(dot(n,indirect));
            float sideGlow=pow(saturate(dot(n,normalize(float3(.82,.14,.53)))),3);
            o.Emission+=ao*baseTone*(float3(.119,.152,.19)*lightSide+float3(.165,.068,.025)*sideGlow);
            
            if(church>.02){
                float band=abs(frac((p.z-.24*p.x-3.85)/10.0)-.5)*10;
                float archLight=(1-smoothstep(.72,2.44,band))*smoothstep(-9,12,p.x)*(1-smoothstep(1,4,p.y));
                float bounceLight=exp(-.02*dot((p-float3(0,9,182)),(p-float3(0,9,182))));
                o.Emission+=church*baseTone*(float3(.09,.15,.19)*archLight+float3(.35,.152,.036)*bounceLight);
                if(p.z>145.99&&p.z<186.08&&p.x>-17.62&&p.x<17.45){
                    float3 stained=transmitted(p,aa);
                    float lambert=saturate(dot(n,float3(.869,.437,.208)));
                    float attenuation=1-smoothstep(10,15,p.y);
                    o.Emission+=stained*attenuation*ao*(baseTone*4.6+.134)*lambert*(.78+.22*detail.a);
                    float wick=saturate(1-abs(p.z-185.1)*.52)*smoothstep(2.6,3.8,abs(p.x))*(1-smoothstep(14.55,15.7,abs(p.x)));
                    o.Emission+=wick*wick*ao*(baseTone+.06)*float3(.43,.136,.021)*saturate(1.45-abs(p.y-.87));
                }
            }
            o.Emission+=top*ao*(baseTone*float3(.086,.119,.155)+float3(.064,.021,.003)*gilt);
            float enamel=_Craft*step(.5,i.pigment.a)*(1-step(.57,i.pigment.a));
            o.Emission+=_Craft*GammaToLinearSpace(i.pigment.rgb)*float3(.118,.132,.155)*(.28+grit)*ao*(1-enamel);
            o.Emission+=enamel*GammaToLinearSpace(i.pigment.rgb)*(.33+.89*detail.b+.46*fine.b)*(.68+.59*grain.b);
            o.Emission+=float3(.008,.010,.017)*isRock*ao*grit;
            float crust=_Craft*step(.585,i.pigment.a)*(1-step(.612,i.pigment.a));
            float heat=1-smoothstep(.011,.078+aa*.16,abs(grain.b+.33*mineral.b+.09*fine.b-.69));
            o.Emission+=crust*float3(1,.125,.009)*(.062+.25*mineral.a+2.42*heat*heat+1.62*scaleRock.r);
            if(_Craft>.5&&i.pigment.a>.404&&i.pigment.a<.42){
                float axis=p.x+p.z;
                float2 river=float2(axis*1.62,p.y*.29+_Time.y*.29);
                float body=tex2D(_Quarry,river*.64).b;
                float crustMask=tex2D(_Mineral,river*float2(1.12,1.61)+body*.22).a;
                float fleck=tex2D(_Caldera,river*.38+float2(0,_Time.y*.017)).g;
                float flow=smoothstep(.316,.693,body*.41+crustMask*.32+.31*i.pigment.r-.15*fleck);
                float veinHeat=tex2D(_Caldera,river*float2(.641,.177)).r;
                float3 hotStone=lerp(float3(.29,.012,.002),float3(2.51,.413,.023),flow*flow);
                o.Emission=hotStone*(.17+.91*flow+.21*veinHeat)+veinHeat*float3(1,.31,.06);
            }
            // Distinct hot refractory lining and pale sulphur deposits, local to the prop meshes.
            float forge=_Craft*step(.572,i.pigment.a)*(1-step(.582,i.pigment.a));
            float brimstone=_Craft*step(.47,i.pigment.a)*(1-step(.49,i.pigment.a));
            float clinker=smoothstep(.35,.68,.44*mineral.b+.29*grain.b+.27*detail.b);
            float fuel=clinker*clinker+heat*.39+fault.r*.46;
            float zone=saturate(1.19-abs(p.z-4)*.69-max(0,p.y-1.6)*.31);
            o.Emission+=forge*lerp(float3(1,.052,.002),float3(1,.49,.066),clinker)*(.22+3.46*fuel)*zone;
            o.Emission+=brimstone*lerp(float3(.028,.083,.086),float3(.27,.93,1.21),clinker)*(.31+1.53*fuel);
            #endif
            o.Alpha=1;
        }
        ENDCG
    }
    Fallback "Diffuse"
}


