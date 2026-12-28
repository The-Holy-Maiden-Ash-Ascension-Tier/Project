Shader "ShengNv/WallLava"
{
    // 墙面下淌熔岩：贴墙竖直 Quad 上，拉伸噪声沿 -y 方向滚动，形成向下流淌的岩流 + 炽热亮核。
    // 加色混合（SrcAlpha One），左右 / 顶部 / 底部淡出，不产生暗色矩形底；世界高度驱动流动，缩放后流速一致。
    Properties
    {
        _LavaColor ("Lava Color", Color) = (0.90, 0.15, 0.03, 1)
        _HotColor ("Hot Core Color", Color) = (1.0, 0.60, 0.20, 1)
        _StreamCount ("Stream Count", Float) = 2.4
        _FlowScale ("Vertical Flow Scale", Float) = 0.48
        _FlowSpeed ("Flow Speed", Float) = 0.55
        _Cut ("Stream Threshold", Range(0.15, 0.7)) = 0.43
        _Glow ("Glow Intensity", Float) = 1.3
        _EdgeFade ("Side Fade", Range(0.02, 0.35)) = 0.18
        _TopFade ("Top Fade", Range(0.02, 0.5)) = 0.12
        _BottomFade ("Bottom Fade", Range(0.02, 0.4)) = 0.05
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

            fixed4 _LavaColor, _HotColor;
            float _StreamCount, _FlowScale, _FlowSpeed, _Cut, _Glow, _EdgeFade, _TopFade, _BottomFade;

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

            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y * _FlowSpeed;
                // 横向分股 + 纵向拉长：q 的 y 取 -wpos.y，+t 使花纹随时间向下移动
                float2 q = float2(i.uv.x * _StreamCount, i.wpos.y * _FlowScale + t);
                float n1 = fbm(q);
                float n2 = fbm(q * float2(2.3, 1.7) + float2(13.1, 4.7));
                // 更细的竖向流纹，让流动方向更明确
                float streak = fbm(float2(i.uv.x * _StreamCount * 3.1, i.wpos.y * _FlowScale * 0.9 + t * 1.6) + 3.7);
                float flow = n1 * 0.58 + n2 * 0.27 + streak * 0.15;

                float u = i.uv.x + .028*(n2-.5) + .014*sin(i.wpos.y*3.1+3.0*streak);
                float threads = fbm(float2(u*19, i.wpos.y*.16+t*.31));
                float coreFall = 1-smoothstep(.04,.40,abs(u-.5));
                float stream = smoothstep(.39,.61,flow*.34+threads*.55+coreFall*.245);
                float core = smoothstep(_Cut + 0.13, _Cut + 0.32, flow);

                float side = smoothstep(0.0, _EdgeFade, i.uv.x) * smoothstep(0.0, _EdgeFade, 1.0 - i.uv.x);
                float top = smoothstep(1.0, 1.0 - _TopFade, i.uv.y);
                float bottom = smoothstep(0.0, _BottomFade, i.uv.y);
                float mask = top * bottom * (1-smoothstep(.26,.5,abs(u-.5)));

                fixed3 col = lerp(_LavaColor.rgb, _HotColor.rgb, pow(core, 1.5));
                col *= _Glow * (.62 + 2.4 * core + 1.1 * streak);
                col*=float3(1,.66,.33); float alpha = stream * mask * saturate(side * 1.35) * 0.94;
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
    Fallback Off
}
