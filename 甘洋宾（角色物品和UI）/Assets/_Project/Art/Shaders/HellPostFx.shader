Shader "Hidden/ShengNv/HellPostFx"
{
    // 地狱关电影感后处理：HDR 泛光(Bloom) + ACES 色调映射 + 冷暖染色 + 对比度/饱和度 + 暗角。
    // Pass 0 预过滤高光   Pass 1 高斯模糊   Pass 2 合成与调色
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        CGINCLUDE
        #include "UnityCG.cginc"

        sampler2D _MainTex;
        float4 _MainTex_TexelSize;
        sampler2D _BloomTex;
        float4 _BlurDir;
        float _Threshold, _SoftKnee, _BloomIntensity, _Exposure, _Saturation, _Contrast, _Vignette;
        fixed4 _Tint;

        struct v2f
        {
            float4 pos : SV_POSITION;
            float2 uv : TEXCOORD0;
        };

        v2f vert(appdata_img v)
        {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = v.texcoord;
            return o;
        }
        ENDCG

        // Pass 0：预过滤（软阈值提取高光）
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            fixed4 frag(v2f i) : SV_Target
            {
                fixed3 c = tex2D(_MainTex, i.uv).rgb;
                float br = max(c.r, max(c.g, c.b));
                float knee = max(_SoftKnee, 0.0001);
                float soft = clamp(br - _Threshold + knee, 0.0, 2.0 * knee);
                soft = soft * soft / (4.0 * knee);
                float contrib = max(soft, br - _Threshold) / max(br, 0.0001);
                return fixed4(c * contrib, 1.0);
            }
            ENDCG
        }

        // Pass 1：单向高斯模糊（9 tap）
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            fixed4 frag(v2f i) : SV_Target
            {
                float2 d = _MainTex_TexelSize.xy * _BlurDir.xy;
                fixed3 c = tex2D(_MainTex, i.uv).rgb * 0.227027;
                c += (tex2D(_MainTex, i.uv + d).rgb + tex2D(_MainTex, i.uv - d).rgb) * 0.1945946;
                c += (tex2D(_MainTex, i.uv + d * 2.0).rgb + tex2D(_MainTex, i.uv - d * 2.0).rgb) * 0.1216216;
                c += (tex2D(_MainTex, i.uv + d * 3.0).rgb + tex2D(_MainTex, i.uv - d * 3.0).rgb) * 0.054054;
                c += (tex2D(_MainTex, i.uv + d * 4.0).rgb + tex2D(_MainTex, i.uv - d * 4.0).rgb) * 0.016216;
                return fixed4(c, 1.0);
            }
            ENDCG
        }

        // Pass 2：泛光合成 + ACES + 调色 + 暗角
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            fixed3 aces(fixed3 x)
            {
                return saturate((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed3 src = tex2D(_MainTex, i.uv).rgb;
                fixed3 bloom = tex2D(_BloomTex, i.uv).rgb;
                fixed3 c = src + bloom * _BloomIntensity;

                c = aces(c * _Exposure);

                float l = dot(c, fixed3(0.2126, 0.7152, 0.0722));
                c = lerp(fixed3(l, l, l), c, _Saturation);
                c *= _Tint.rgb;
                c = (c - 0.5) * _Contrast + 0.5;

                float2 q = i.uv - 0.5;
                float vig = 1.0 - smoothstep(0.34, 0.92, length(q) * 1.22) * _Vignette;
                c *= vig;

                return fixed4(saturate(c), 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
