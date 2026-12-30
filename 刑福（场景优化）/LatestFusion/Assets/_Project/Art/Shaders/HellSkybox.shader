Shader "ShengNv/HellSkybox"
{
    // 地狱关天幕：暗红到橙黄的地平线渐变 + 流动的炽热云层 + 血色太阳光晕。
    Properties
    {
        _ZenithColor ("Zenith Color", Color) = (0.035, 0.006, 0.008, 1)
        _MidColor ("Mid Color", Color) = (0.26, 0.035, 0.025, 1)
        _HorizonColor ("Horizon Color", Color) = (0.85, 0.22, 0.04, 1)
        _GlowColor ("Horizon Glow", Color) = (1.0, 0.45, 0.1, 1)
        _SunDir ("Sun Direction", Vector) = (0.10, 0.20, 0.97, 0)
        _SunColor ("Sun Color", Color) = (1.0, 0.5, 0.16, 1)
        _SunSize ("Sun Glow Power", Float) = 6.0
        _CloudScale ("Cloud Scale", Float) = 1.15
        _CloudSpeed ("Cloud Speed", Float) = 0.015
        _CloudCover ("Cloud Cover", Range(0.2, 0.75)) = 0.46
        _CloudContrast ("Cloud Contrast", Float) = 1.6
        _Exposure ("Exposure", Float) = 1.0
        _MoonRadius ("Blood Moon Disc Cos", Range(0.995, 0.99995)) = 0.99945
        _MoonColor ("Blood Moon Color", Color) = (1.0, 0.16, 0.05, 1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            half4 _ZenithColor, _MidColor, _HorizonColor, _GlowColor, _SunColor, _MoonColor;
            float4 _SunDir;
            float _SunSize, _CloudScale, _CloudSpeed, _CloudCover, _CloudContrast, _Exposure, _MoonRadius;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float vnoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1.0, 0.0));
                float c = hash21(i + float2(0.0, 1.0));
                float d = hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float v = 0.0;
                float a = 0.5;
                for (int k = 0; k < 5; k++)
                {
                    v += a * vnoise(p);
                    p = p * 2.03 + float2(17.3, 9.1);
                    a *= 0.5;
                }
                return v;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 d=normalize(i.dir);
                float h=max(0,d.y), t=_Time.y*_CloudSpeed;
                float3 sun=normalize(_SunDir.xyz+float3(.045,.157,0));
                float dp=saturate(dot(d,sun));
                float dst=length(d-sun);
                float radius=sqrt(2*(1-_MoonRadius));
                float2 uv=d.xz*_CloudScale/max(h+.23,.12);
                float2 drift=float2(t,.28*t);
                float banks=fbm(uv*1.65+drift);
                float billow=fbm(uv*4.2-drift*.63+float2(12,2)+banks*1.86);
                float wisps=fbm(uv*10.4+drift*1.21+billow*2);
                float smoke=.47*banks+.37*billow+.16*wisps;
                float shroud=smoothstep(_CloudCover,_CloudCover+.97/_CloudContrast,smoke);
                float ridge=saturate(1-abs(smoke-.467)*13);
                float low=exp(-h*4.15);
                float halo=pow(dp,_SunSize);
                float3 sky=lerp(_HorizonColor.rgb,_MidColor.rgb,smoothstep(.03,.41,h));
                sky=lerp(sky,_ZenithColor.rgb,smoothstep(.28,.92,h));
                float3 soot=lerp(float3(.016,.002,.006),float3(.008,.002,.006),h);
                float3 col=lerp(sky,soot,shroud*.964);
                col+=_GlowColor.rgb*(low*low*.84+low*.11)*(1-.82*shroud);
                col+=_SunColor.rgb*halo*(.204+1.23*pow(dp,45))*(1-.97*shroud);
                col+=float3(1,.101,.012)*ridge*ridge*(.046+.36*halo+.28*low)*(.55+wisps);
                // Sunlit filaments around a soot-dark disc. A thinner veil crosses the corona.
                float sd=dst-radius;
                float eclipse=1-smoothstep(-.0012,.0012,sd);
                float veil=1-smoothstep(.465,.72,smoke)*.8;
                float fire=exp(-abs(sd)*212)*4.4+exp(-abs(sd)*55)*1.32;
                float3 disk=float3(.012,.002,.006)+float3(.21,.009,.001)*pow(saturate(dst/radius),6);
                col=lerp(col,disk,eclipse);
                col+=_MoonColor.rgb*fire*veil*(.58+wisps*.65);
                col+=float3(2.6,1.18,.34)*exp(-abs(sd)*694)*veil;
                col*=lerp(.87,1.05,low);
                col*=smoothstep(-.24,.0,d.y)*.95+.05;
                // Ash scatters pale light into the lower cloud deck. Leave the hot corona intact.
                float ash=(.35+.65*shroud)*(.42+.58*low);
                col=col*float3(.67,.89,1.03)+float3(.012,.017,.027)*ash;
                col.gb+=col.r*float2(.088,.031)*(1-saturate(fire));
                col+=float3(.029,.023,.019)*pow(saturate(1-smoke),3)*low;
                return half4(col*_Exposure,1);
            }
            ENDCG
        }
    }
    Fallback Off
}
