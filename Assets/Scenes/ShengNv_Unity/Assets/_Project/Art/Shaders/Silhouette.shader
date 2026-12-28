Shader "ShengNv/Silhouette"
{
    // 远景剪影：不受场景雾影响；底部被熔光打亮成暗红，向顶部过渡为近黑剪影。
    Properties
    {
        _TopColor ("Top Color", Color) = (0.022, 0.008, 0.008, 1)
        _BaseColor ("Base Color", Color) = (0.20, 0.045, 0.025, 1)
        _GlowColor ("Base Glow Color", Color) = (1.0, 0.36, 0.08, 1)
        _GlowStrength ("Base Glow Strength", Range(0, 2)) = 0.55
        _HeightFalloff ("Height Falloff (m)", Float) = 38.0
        _NoiseScale ("Noise Scale", Float) = 0.08
        _NoiseSpeed ("Noise Speed", Float) = 0.06
        _NoiseStrength ("Noise Strength", Range(0, 1)) = 0.22
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+10" }
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            fixed4 _TopColor, _BaseColor, _GlowColor;
            float _GlowStrength, _HeightFalloff, _NoiseScale, _NoiseSpeed, _NoiseStrength;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 wpos : TEXCOORD0;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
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

            fixed4 frag(v2f i) : SV_Target
            {
                float y = i.wpos.y;
                float t = saturate(y / max(_HeightFalloff, 1.0));
                fixed3 col = lerp(_BaseColor.rgb, _TopColor.rgb, pow(t, 0.55));

                // 底部受下方熔光照射的暖色辉光
                float glow = pow(saturate(1.0 - y / max(_HeightFalloff * 0.9, 1.0)), 3.0);
                float n = vnoise(float2(i.wpos.x + i.wpos.z, y) * _NoiseScale + float2(_Time.y * _NoiseSpeed, 0.0));
                col += _GlowColor.rgb * glow * _GlowStrength * (0.75 + _NoiseStrength * (n - 0.5) * 2.0);

                float haze = 1-exp(-length(i.wpos-_WorldSpaceCameraPos)*.006);
                float3 dust = lerp(float3(.153,.024,.009),float3(.064,.021,.033),saturate(y/39));
                return fixed4(lerp(col, dust, haze*.77), 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
