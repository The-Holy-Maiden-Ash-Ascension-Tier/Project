using UnityEngine;

namespace ShengNv.Rendering
{
    /// <summary>
    /// 电影感后处理（Built-in RP，OnRenderImage）：HDR 泛光 + ACES 色调映射 + 冷暖染色 + 对比度/饱和度 + 暗角。
    /// 只挂在需要的主相机上（当前仅 01_Hell），材质引用 Assets/_Project/Art/Materials/VFX/hell_postfx.mat，
    /// 确保 Hidden/ShengNv/HellPostFx 着色器被打进包体。
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CinematicPost : MonoBehaviour
    {
        public Material effectMaterial;

        [Header("Bloom")]
        public float threshold = 1.0f;
        public float softKnee = 0.6f;
        [Range(0f, 3f)] public float intensity = 0.9f;
        [Range(1, 6)] public int iterations = 4;
        public float spread = 1.15f;

        [Header("Grade")]
        public float exposure = 1.05f;
        [Range(0f, 2f)] public float saturation = 1.12f;
        [Range(0.5f, 1.5f)] public float contrast = 1.07f;
        public Color tint = new Color(1.04f, 0.97f, 0.92f, 1f);

        [Header("Vignette")]
        [Range(0f, 1f)] public float vignette = 0.42f;

        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            if (effectMaterial == null)
            {
                Graphics.Blit(src, dst);
                return;
            }

            effectMaterial.SetFloat("_Threshold", threshold);
            effectMaterial.SetFloat("_SoftKnee", Mathf.Max(softKnee, 0.001f));
            effectMaterial.SetFloat("_BloomIntensity", intensity);
            effectMaterial.SetFloat("_Exposure", exposure);
            effectMaterial.SetFloat("_Saturation", saturation);
            effectMaterial.SetFloat("_Contrast", contrast);
            effectMaterial.SetColor("_Tint", tint);
            effectMaterial.SetFloat("_Vignette", vignette);

            int w = Mathf.Max(1, src.width / 2);
            int h = Mathf.Max(1, src.height / 2);
            RenderTexture a = RenderTexture.GetTemporary(w, h, 0, src.format);
            RenderTexture b = RenderTexture.GetTemporary(w, h, 0, src.format);
            a.filterMode = FilterMode.Bilinear;
            b.filterMode = FilterMode.Bilinear;

            // 1) 提取高光到半分辨率
            Graphics.Blit(src, a, effectMaterial, 0);

            // 2) 多次高斯模糊（范围逐轮放大）
            for (int i = 0; i < iterations; i++)
            {
                float s = spread * (1f + i * 0.75f);
                effectMaterial.SetVector("_BlurDir", new Vector4(s, 0f, 0f, 0f));
                Graphics.Blit(a, b, effectMaterial, 1);
                effectMaterial.SetVector("_BlurDir", new Vector4(0f, s, 0f, 0f));
                Graphics.Blit(b, a, effectMaterial, 1);
            }

            // 3) 合成与调色
            effectMaterial.SetTexture("_BloomTex", a);
            Graphics.Blit(src, dst, effectMaterial, 2);

            RenderTexture.ReleaseTemporary(a);
            RenderTexture.ReleaseTemporary(b);
        }
    }
}
