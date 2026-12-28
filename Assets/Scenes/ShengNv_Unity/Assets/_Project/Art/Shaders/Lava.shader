Shader "ShengNv/Lava"
{
    // 熔岩裂缝：贴地四边形上使用 UV 做不规则边缘淡出，世界坐标噪声生成冷却壳板 + 炽热裂缝网络。
    Properties
    {
        _CrustColor ("Crust Color", Color) = (0.028, 0.016, 0.014, 1)
        _LavaColor ("Lava Color", Color) = (0.80, 0.16, 0.03, 1)
        _HotColor ("Hot Core Color", Color) = (1.0, 0.58, 0.18, 1)
        _Scale ("Plate Scale", Float) = 0.55
        _FlowScale ("Flow Noise Scale", Float) = 0.35
        _Speed ("Flow Speed", Float) = 0.06
        _Glow ("Glow Intensity", Float) = 1.05
        _EdgeFade ("Edge Fade Width", Range(0.05, 0.45)) = 0.22
        _CrackWidth ("Crack Width", Range(0.02, 0.25)) = 0.085
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
        LOD 100
        Blend SrcAlpha One
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            fixed4 _CrustColor, _LavaColor, _HotColor;
            float _Scale, _FlowScale, _Speed, _Glow, _EdgeFade, _CrackWidth;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 wpos : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.uv = v.texcoord.xy;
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
                for (int k = 0; k < 4; k++)
                {
                    v += a * vnoise(p);
                    p = p * 2.07 + float2(11.7, 5.3);
                    a *= 0.5;
                }
                return v;
            }

            // 返回 f1 / f2 距离（xy）
            float2 worley(float2 p)
            {
                float2 ip = floor(p);
                float2 fp = frac(p);
                float f1 = 8.0, f2 = 8.0;
                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 g = float2(x, y);
                        float2 o = float2(hash21(ip + g), hash21(ip + g + 37.0));
                        float2 r = g + o - fp;
                        float d = dot(r, r);
                        if (d < f1) { f2 = f1; f1 = d; }
                        else if (d < f2) { f2 = d; }
                    }
                }
                return sqrt(float2(f1, f2));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 p = i.wpos.xz * _Scale;
                float t = _Time.y * _Speed;
                float2 flow = float2(t, t * 0.4);

                // 不规则边缘：UV 距离 + 噪声扰动
                float2 e = min(i.uv, 1.0 - i.uv);
                float edgeDist = min(e.x, e.y) * 2.0;
                float edgeNoise = fbm(i.wpos.xz * 0.45 + 3.1);
                float mask = smoothstep(0.0, _EdgeFade, edgeDist + (edgeNoise - 0.5) * 0.45);

                // 冷却壳板：worley 边界为发光裂缝
                float2 w = worley(p + flow * 0.08 + edgeNoise * 0.6);
                float border = w.y - w.x;
                float crack = 1.0 - smoothstep(0.0, _CrackWidth, border);
                // 流动热流：壳板内部仍有暗红余温
                float heat = fbm(p * _FlowScale * 2.2 - flow * 1.3 + 4.7);
                float ember = smoothstep(0.45, 0.85, heat);

                // 加色混合：只叠加炽热裂缝与余温，地面本身透出来，不会出现暗色矩形底
                fixed3 col = lerp(_LavaColor.rgb, _HotColor.rgb, pow(crack, 3.0) * 0.8);
                col *= _Glow * (0.7 + 0.9 * crack + 0.5 * ember);
                float alpha = mask * saturate(crack * 0.95 + ember * 0.07);
                alpha *= 0.43;
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
    Fallback Off
}
