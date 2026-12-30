Shader "ShengNv/MortalSkybox"
{
    // 人间关暮色天幕（写实化 12-24）：
    // 蓝灰阴云夜空 + 地平线偏一侧的金色云缝夕照 + 流动云层 + 高空微弱星光。
    // 参考「中世纪城镇黄昏」氛围：整体偏冷偏暗，只有靠近日落方向的云边/天隙被暖金打亮。
    Properties
    {
        _ZenithColor ("Zenith Color", Color) = (0.028, 0.040, 0.072, 1)
        _MidColor ("Mid Color", Color) = (0.090, 0.110, 0.160, 1)
        _HorizonColor ("Horizon Color", Color) = (0.150, 0.165, 0.210, 1)
        _GlowColor ("Horizon Glow", Color) = (1.0, 0.66, 0.30, 1)
        _SunDir ("Sun Direction", Vector) = (0.38, 0.13, 0.92, 0)
        _SunColor ("Sun Color", Color) = (1.0, 0.72, 0.40, 1)
        _SunSize ("Sun Glow Power", Float) = 5.0
        _CloudDark ("Cloud Dark Color", Color) = (0.032, 0.042, 0.066, 1)
        _CloudScale ("Cloud Scale", Float) = 0.90
        _CloudSpeed ("Cloud Speed", Float) = 0.008
        _CloudCover ("Cloud Cover", Range(0.2, 0.75)) = 0.36
        _CloudContrast ("Cloud Contrast", Float) = 2.4
        _Exposure ("Exposure", Float) = 1.12
        _Stars ("Stars", Range(0, 1)) = 0.55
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

            fixed4 _ZenithColor, _MidColor, _HorizonColor, _GlowColor, _SunColor, _CloudDark;
            float4 _SunDir;
            float _SunSize, _CloudScale, _CloudSpeed, _CloudCover, _CloudContrast, _Exposure, _Stars;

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
                float3 sunDir = normalize(_SunDir.xyz);
                float sunDot = saturate(dot(d, sunDir));

                // 垂直渐变：地平线冷灰 -> 中空蓝灰 -> 天顶深蓝
                fixed3 col = lerp(_HorizonColor.rgb, _MidColor.rgb, smoothstep(0.0, 0.30, h));
                col = lerp(col, _ZenithColor.rgb, smoothstep(0.16, 0.78, h));
                if (h < 0.0)
                {
                    col = lerp(_HorizonColor.rgb * 0.45, fixed3(0.018, 0.022, 0.032), saturate(-h * 3.5));
                }

                // 云层：方向投影到地平面做 fbm，两层叠加
                float2 uv = d.xz / max(d.y + 0.26, 0.09);
                float2 cuv = uv * _CloudScale;
                float2 wind = float2(t * _CloudSpeed, t * _CloudSpeed * 0.35);
                float n1 = fbm(cuv + wind);
                float n2 = fbm(cuv * 2.35 - wind * 1.6 + 7.3);
                float cloud = n1 * 0.68 + n2 * 0.32;
                float cc = max(_CloudContrast, 0.4);
                float cloudMask = smoothstep(_CloudCover, _CloudCover + 0.52 / cc, cloud);
                float cloudCore = smoothstep(_CloudCover + 0.24 / cc, _CloudCover + 0.96 / cc, cloud);

                float horizon = saturate(1.0 - abs(h) * 1.7);

                // 暖光区域：朝向日落方向（水平方向）+ 靠近地平线
                float3 flatDir = normalize(float3(d.x, 0.0, d.z) + float3(1e-4, 0.0, 0.0));
                float3 flatSun = normalize(float3(sunDir.x, 0.0, sunDir.z));
                float azim = saturate(dot(flatDir, flatSun) * 0.5 + 0.5);      // 1 = 正对日落方位
                float warm = pow(azim, 3.0) * saturate(1.0 - abs(h) * 2.1) + sunDot * 0.85;

                // 云体：背光冷蓝灰，云边/云底被夕照打亮成暖金
                fixed3 cloudShade = _CloudDark.rgb + _MidColor.rgb * 0.35;
                fixed3 cloudLight = lerp(_HorizonColor.rgb, _GlowColor.rgb, saturate(warm * 1.25)) * (0.55 + 0.85 * warm);
                float underLight = saturate(cloudMask - cloudCore * 0.55);
                fixed3 cloudCol = lerp(cloudShade, cloudLight, saturate(underLight * (0.30 + 0.95 * warm) * 1.15));

                float skyMask = smoothstep(-0.04, 0.12, h);
                col = lerp(col, cloudCol, cloudMask * skyMask * (0.62 + 0.33 * horizon));

                // 日落辉光：地平线暖带 + 云缝透光 + 小太阳光晕
                float glowBand = pow(saturate(1.0 - abs(h) * 3.2), 2.0) * pow(azim, 3.5);
                col += _GlowColor.rgb * glowBand * 0.55 * (1.0 - cloudCore * 0.55);
                float sunGlow = pow(sunDot, _SunSize) * 0.30
                              + pow(sunDot, _SunSize * 5.0) * 0.55
                              + pow(sunDot, 500.0) * 1.1;
                col += _SunColor.rgb * sunGlow * (0.55 + 0.45 * cloudMask);
                // 透过云缝的暖金光柱
                col += _GlowColor.rgb * pow(sunDot, 7.0) * 0.30 * cloudMask * underLight;

                // 高空微弱星光（被云遮挡，远离地平线才有）
                float2 sp = d.xz / max(d.y + 0.35, 0.12) * 26.0;
                float starCell = hash21(floor(sp * 1.7));
                float starMask = step(0.994, starCell) * smoothstep(0.18, 0.55, h) * (1.0 - cloudMask) * (1.0 - saturate(warm * 1.4));
                col += fixed3(0.75, 0.82, 1.0) * starMask * _Stars * 0.9;

                col *= _Exposure;
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
