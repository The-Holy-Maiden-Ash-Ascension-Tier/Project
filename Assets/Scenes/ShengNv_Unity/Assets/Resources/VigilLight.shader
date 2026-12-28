Shader "ShengNv/Hell/VigilLight" {
 Properties{ _Quarry("Flow noise",2D)="gray"{} }
 SubShader{
    Tags {"Queue"="Transparent+26" "RenderType"="Transparent" "IgnoreProjector"="True"}
    Blend One One Cull Off ZWrite Off
    Pass {
    CGPROGRAM
    #include "UnityCG.cginc"
    #pragma vertex vert
    #pragma fragment frag
    #pragma target 3.5
    sampler2D _Quarry;
    float _AshRenderingMirror;
    struct app{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 data:TEXCOORD1;float4 tint:COLOR;};
    struct vary{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 data:TEXCOORD1;float4 tint:COLOR;};
    vary vert(app v){
        vary o;float t=_Time.y;
        float3 w=mul(unity_ObjectToWorld,v.vertex).xyz;
        float seed=v.data.z;
        float phase=seed+t*(1.55+frac(seed)*.79);
        float flare=.92+.124*sin(phase*3.1)+.094*cos(phase*1.7);
        float2 offset=v.uv*v.data.xy;
        float alpha=v.tint.w;
        if(v.data.w>1.5){
            float q=frac(seed+t*(.037+.038*frac(seed*19.4)));
            w+=float3(.411*sin(phase*.29)+.23*q,3.8*q,.42*sin(phase*.31+1));
            alpha*=sin(3.141593*q)*(.64+.36*sin(phase));
            offset*=1+.27*cos(phase);
        }else if(v.data.w>.5){
            float h=v.uv.y*.5+.5;
            offset.y=v.data.y*h*flare;
            offset.x+=v.data.x*.22*sin(phase*2+3.4*h)*h;
        }else alpha*=flare;
        float3 eye=UnityWorldToViewPos(w);
        alpha*=smoothstep(.19,.85,-eye.z);
        eye.xy+=offset;
        o.pos=mul(UNITY_MATRIX_P,float4(eye,1));o.uv=v.uv;
        o.data=float4(seed,v.data.w,phase,flare);
        o.tint=float4(v.tint.rgb*alpha,0);return o;
    }
    half4 frag(vary i):SV_Target{
        float d=dot(i.uv,i.uv);
        float3 radiance=i.tint.rgb;
        if(i.data.y<.5){
            float blur=saturate(1-d);
            radiance*=blur*blur/(1+17*d);
        }else if(i.data.y>1.5){
            radiance*=saturate(1-d)*2.6;
        }else{
            float y=i.uv.y*.5+.5;
            float2 uv=i.uv*float2(.26,.41)+float2(i.data.x,-i.data.z*.57);
            float2 a=tex2D(_Quarry,uv).ba;
            float n=tex2D(_Quarry,uv*1.76-float2(i.data.x,.05*i.data.z)).b;
            float dx=i.uv.x+(a.x-.5)*.51*y;
            float tip=1-y;
            float width=max(.021,.048+tip*(.51+.16*n)+.083*sin(y*5));
            float mask=saturate(1-abs(dx)/width);
            float fire=smoothstep(.06,.48,mask)*smoothstep(.02,.17,y)*smoothstep(.04,.44,tip+a.y-.49);
            fire*=1-smoothstep(.77,1,y);
            float core=saturate(mask*.67+.67*tip-.28+.45*(n-.5));
            float3 color=lerp(float3(1,.044,.002),float3(1,.417,.098),core*core);
            radiance*=color*fire*(.19+1.32*core)*(.53+.81*n);
        }
        return float4(radiance*(1-.83*_AshRenderingMirror),0);
    }
    ENDCG
    }
 }
}