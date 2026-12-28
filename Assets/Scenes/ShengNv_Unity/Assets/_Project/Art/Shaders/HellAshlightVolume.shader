Shader "ShengNv/Hell/AshlightVolume"
{
    Properties
    {
        [HDR] _BeamColor ("Scattering color", Color) = (1, 0.63, 0.3, 1)
        _Density ("Scattering density", Range(0,0.2)) = 0.06
        _NearRadius ("Entrance radius", Range(0.05,0.5)) = 0.22
        _FarRadius ("Exit radius", Range(0.05,0.5)) = 0.48
        _NoiseScale ("Dust scale", Float) = 0.65
    }
    SubShader
    {
        Tags { "Queue"="Transparent-30" "RenderType"="Transparent" "DisableBatching"="True" }
        Cull Front ZWrite Off ZTest Always Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            float4 _BeamColor;
            float _Density, _NearRadius, _FarRadius, _NoiseScale;
            float _AshRenderingMirror;
            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 wp : TEXCOORD0; float4 screen : TEXCOORD1; };
            v2f vert (appdata v)
            {
                v2f o; o.pos=UnityObjectToClipPos(v.vertex);
                o.wp=mul(unity_ObjectToWorld,v.vertex).xyz; o.screen=ComputeScreenPos(o.pos); return o;
            }
            float rand(float2 p){return frac(sin(dot(p,float2(12.9898,78.233)))*43758.5453);}
            float4 frag(v2f i) : SV_Target
            {
                if(_AshRenderingMirror>.5) return 0;
                float3 ray=normalize(i.wp-_WorldSpaceCameraPos);
                float3 ro=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz;
                float3 rd=mul((float3x3)unity_WorldToObject,ray);
                float3 safeRd=(step(0.0,rd)*2.0-1.0)*max(abs(rd),0.00001);
                float3 a=(-0.5-ro)/safeRd,b=(0.5-ro)/safeRd;
                float3 mn=min(a,b),mx=max(a,b);
                float t0=max(0.0,max(mn.x,max(mn.y,mn.z)));
                float t1=min(mx.x,min(mx.y,mx.z));
                float rawDepth=SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture,UNITY_PROJ_COORD(i.screen));
                float eyeDepth=LinearEyeDepth(rawDepth);
                float viewZ=max(0.0001,-mul((float3x3)UNITY_MATRIX_V,ray).z);
                t1=min(t1,eyeDepth/viewZ-0.035);
                if(t1<=t0) return 0;
                const int N=15;
                float stepLen=(t1-t0)/N;
                float jitter=rand(floor(i.screen.xy/i.screen.w*_ScreenParams.xy));
                float accum=0;
                float3 axis=normalize(mul((float3x3)unity_ObjectToWorld,float3(0,0,1)));
                float mu=dot(-ray,axis);
                float phase=0.58+1.23*pow(saturate(0.5+0.5*mu),4);
                [loop] for(int k=0;k<N;k++)
                {
                    float t=t0+(k+jitter)*stepLen;
                    float3 p=ro+rd*t;
                    float z=saturate(p.z+0.5);
                    float r=lerp(_NearRadius,_FarRadius,z);
                    float radial=exp(-3.3*dot(p.xy,p.xy)/(r*r))*(1-smoothstep(.76,1.0,length(p.xy)/r));
                    float ends=smoothstep(0,.14,z)*(1.0-smoothstep(.50,1,z));
                    float3 w=_WorldSpaceCameraPos+ray*t;
                    float n=sin(w.x*_NoiseScale*2.7+w.z*_NoiseScale*1.1+sin(w.y*1.37+_Time.y*.17))*0.5+0.5;
                    float stripe=p.x*54+p.y*7+sin(p.x*23+.18*_Time.y)*1.6;
                    float dust=(.66+.34*n)*(.82+.24*sin(stripe)+.14*sin(stripe*2.7));
                    accum+=radial*ends*dust*_Density*stepLen;
                }
                float scatter=(1.0-exp(-accum))*phase;
                return float4(_BeamColor.rgb*scatter,0);
            }
            ENDCG
        }
    }
    Fallback Off
}
