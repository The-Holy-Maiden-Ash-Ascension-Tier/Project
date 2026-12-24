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

            fixed4 _ZenithColor, _MidColor, _HorizonColor, _GlowColor, _SunColor, _MoonColor;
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

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float h = d.y;
                float t = _Time.y;

                // 垂直渐变：地平线橙红 -> 中空深红 -> 天顶近黑
                fixed3 col = lerp(_HorizonColor.rgb, _MidColor.rgb, smoothstep(0.0, 0.32, h));
                col = lerp(col, _ZenithColor.rgb, smoothstep(0.18, 0.8, h));
                if (h < 0.0)
                {
                    col = lerp(_HorizonColor.rgb * 0.35, fixed3(0.02, 0.008, 0.008), saturate(-h * 3.5));
                }

                // 云层：把方向投影到地平面上做 fbm
                float2 uv = d.xz / max(d.y + 0.28, 0.09);
                float2 cuv = uv * _CloudScale;
                float2 wind = float2(t * _CloudSpeed, t * _CloudSpeed * 0.35);
                float n1 = fbm(cuv + wind);
                float n2 = fbm(cuv * 2.35 - wind * 1.6 + 7.3);
                float cloud = n1 * 0.68 + n2 * 0.32;
                // 云边锐度受 _CloudContrast 驱动（cc=2.4 时边宽约 0.22，与原表现一致）
                float cc = max(_CloudContrast, 0.4);
                float cloudMask = smoothstep(_CloudCover, _CloudCover + 0.52 / cc, cloud);
                float cloudCore = smoothstep(_CloudCover + 0.24 / cc, _CloudCover + 0.96 / cc, cloud);

                float3 sunDir = normalize(_SunDir.xyz);
                float sunDot = saturate(dot(d, sunDir));
                float horizon = saturate(1.0 - abs(h) * 1.7);

                fixed3 cloudShade = fixed3(0.032, 0.006, 0.007) + _MidColor.rgb * 0.28;
                fixed3 cloudLight = lerp(_HorizonColor.rgb, _GlowColor.rgb, saturate(horizon * 0.55 + sunDot * 0.75));
                // 云缝与云边被下方的熔光从底部打亮
                float underLight = saturate(cloudMask - cloudCore * 0.55);
                fixed3 cloudCol = lerp(cloudShade, cloudLight, saturate(underLight * (0.35 + horizon * 0.95)));

                float skyMask = smoothstep(-0.04, 0.12, h);
                col = lerp(col, cloudCol, cloudMask * skyMask * (0.55 + 0.35 * horizon));

                // 太阳与地平线光晕
                float sunGlow = pow(sunDot, _SunSize) * 0.34
                              + pow(sunDot, _SunSize * 6.0) * 0.55
                              + pow(sunDot, 600.0) * 1.4;
                col += _SunColor.rgb * sunGlow * (0.6 + 0.4 * cloudMask);
                col += _GlowColor.rgb * horizon * horizon * 0.16;
                col += _GlowColor.rgb * pow(horizon, 4.0) * 0.22;

                // 血月：清晰的暗红月盘 + 外圈月晕 + 月周熔光（云层部分遮挡）
                float cloudOccl = 1.0 - cloudMask * saturate(0.5 + 0.5 * cloudCore);
                float moon = smoothstep(_MoonRadius - 0.00016, _MoonRadius + 0.00005, sunDot);
                float moonRim = saturate(smoothstep(_MoonRadius - 0.00062, _MoonRadius - 0.00004, sunDot) - moon);
                col = lerp(col, _MoonColor.rgb * 1.15, moon * cloudOccl * 0.92);
                col += _MoonColor.rgb * moonRim * 0.35 * cloudOccl;
                col += _GlowColor.rgb * pow(sunDot, 26.0) * 0.22 * cloudOccl;

                col *= _Exposure;
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
