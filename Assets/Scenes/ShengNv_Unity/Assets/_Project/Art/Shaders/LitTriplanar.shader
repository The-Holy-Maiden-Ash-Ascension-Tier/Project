Shader "ShengNv/LitTriplanar"
{
    // 写实三向投影（Triplanar）受光材质：按世界坐标取样贴图，盒子/圆柱/球体无需 UV 即可获得统一纹理密度。
    // 基于 Built-in Surface Shader (Standard 光照模型)，支持阴影、雾、HDR 自发光。
    Properties
    {
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _TexScale ("World Tiling (1/m)", Float) = 0.25
        _Glossiness ("Smoothness", Range(0, 1)) = 0.15
        _Metallic ("Metallic", Range(0, 1)) = 0
        [HDR] _EmissionColor ("Emission", Color) = (0, 0, 0, 1)
        _BlendSharpness ("Triplanar Sharpness", Range(1, 16)) = 6
        _MacroScale ("Macro Variation Scale (1/m)", Float) = 0.035
        _MacroStrength ("Macro Variation Strength", Range(0, 1)) = 0.35
        _Wetness ("Wetness Darken", Range(0, 1)) = 0.0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _Color;
        fixed4 _EmissionColor;
        half _TexScale;
        half _Glossiness;
        half _Metallic;
        half _BlendSharpness;
        half _MacroScale;
        half _MacroStrength;
        half _Wetness;

        struct Input
        {
            float3 worldPos;
            float3 worldNormal;
        };

        fixed4 TriSample(float3 p, float3 bw, float scale)
        {
            fixed4 x = tex2D(_MainTex, p.zy * scale);
            fixed4 y = tex2D(_MainTex, p.xz * scale);
            fixed4 z = tex2D(_MainTex, p.xy * scale);
            return x * bw.x + y * bw.y + z * bw.z;
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float3 wn = normalize(IN.worldNormal);
            float3 bw = pow(abs(wn), _BlendSharpness);
            bw /= (bw.x + bw.y + bw.z + 1e-4);

            fixed4 c = TriSample(IN.worldPos, bw, _TexScale) * _Color;

            // 低频世界噪声：打破平铺感，同时驱动粗糙度变化
            fixed3 macro = TriSample(IN.worldPos, bw, _MacroScale).rgb;
            float lum = dot(macro, float3(0.299, 0.587, 0.114));
            float macroMul = lerp(1.0, 0.55 + lum * 0.9, _MacroStrength);
            c.rgb *= macroMul;

            // 潮湿/油亮区域：变暗且更光滑
            float wet = saturate((lum - 0.35) * 1.6) * _Wetness;
            c.rgb *= (1.0 - wet * 0.45);

            o.Albedo = c.rgb;
            o.Metallic = _Metallic;
            o.Smoothness = saturate(_Glossiness * (0.65 + lum * 0.7) + wet * 0.35);
            o.Emission = _EmissionColor.rgb;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
