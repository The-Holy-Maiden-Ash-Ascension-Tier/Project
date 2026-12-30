Shader "ShengNv/Hell/AshlightFlame"
{
    Properties
    {
        _Seed ("Seed", Float) = 0
        _Power ("Radiance", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent+15" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            float _Seed,_Power;
            struct appdata{float4 vertex:POSITION; float2 uv:TEXCOORD0;};
            struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
            v2f vert(appdata v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.uv;return o;}
            float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
            float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
            float4 frag(v2f i):SV_Target
            {
                float y=i.uv.y; float time=_Time.y*1.6+_Seed;
                float n=noise(float2(i.uv.x*4.4,y*5.5-time));
                float n2=noise(float2(i.uv.x*9,y*9.5-time*1.43));
                float sway=(noise(float2(y*2.8-time*.5,_Seed))-.5)*.24*y;
                float width=lerp(.44,.035,pow(saturate(y),.78));
                float edge=abs(i.uv.x-.5-sway)/(width+.001);
                float curl=noise(float2(i.uv.x*14+n*3,y*8-time*2));
                float tongue=noise(float2(i.uv.x*8+n2*1.3,y*4-time*2.7+curl));
                float shape=1-smoothstep(.35,1.02,edge+(n-.48)*.62+(curl-.5)*.24);
                float breakup=smoothstep(.16,.68,n*.68+n2*.32+(1-y)*.15);
                float mask=shape*breakup*(.53+.67*tongue)*smoothstep(0,.08,y)*(1-smoothstep(.67,1,y));
                float heat=saturate((1-y)*.72+(1-saturate(edge))*.45+n2*.18);
                float3 c=lerp(float3(1,.106,.017),float3(1.0,.33,.041),heat);
                c=lerp(c,float3(1,.69,.19),smoothstep(.77,1,heat)*.65);
                return float4(c*mask*_Power,0);
            }
            ENDCG
        }
    }
    Fallback Off
}
