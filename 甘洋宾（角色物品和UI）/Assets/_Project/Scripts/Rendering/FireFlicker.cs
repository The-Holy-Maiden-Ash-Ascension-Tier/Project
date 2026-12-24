using UnityEngine;

namespace ShengNv.Rendering
{
    /// <summary>
    /// 火光闪烁：用 Perlin 噪声调制 Light 强度并做轻微位置抖动，让硫磺火口 / 火把的光"活"起来。
    /// 只依赖自身 Light，无状态；挂在带 Light 的物体上即可（01_Hell 的 L_Sulfur_* 已挂）。
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class FireFlicker : MonoBehaviour
    {
        [Header("强度闪烁")]
        public float minFactor = 0.74f;
        public float maxFactor = 1.20f;
        public float speed = 5.2f;

        [Header("位置抖动（米）")]
        public float positionJitter = 0.25f;

        Light cachedLight;
        Vector3 basePosition;
        float baseIntensity;
        float seed;
        bool initialized;

        void Init()
        {
            if (initialized) return;
            cachedLight = GetComponent<Light>();
            basePosition = transform.localPosition;
            baseIntensity = cachedLight != null ? cachedLight.intensity : 1f;
            // 每个实例取不同相位，避免同亮度同节奏
            seed = Mathf.Abs(transform.position.x * 12.9898f + transform.position.z * 78.233f) % 97f;
            initialized = true;
        }

        void OnEnable()
        {
            Init();
        }

        void Update()
        {
            if (cachedLight == null) return;

            float t = Time.time * speed;
            float n1 = Mathf.PerlinNoise(t + seed, seed * 0.37f);
            float n2 = Mathf.PerlinNoise(t * 2.3f + seed * 1.7f, 3.1f);

            float factor = Mathf.Lerp(minFactor, maxFactor, n1) + (n2 - 0.5f) * 0.12f;
            cachedLight.intensity = Mathf.Max(0f, baseIntensity * factor);

            if (positionJitter > 0f)
            {
                Vector3 offset = new Vector3((n2 - 0.5f) * positionJitter, (n1 - 0.5f) * positionJitter * 0.5f, (n1 - 0.5f) * positionJitter);
                transform.localPosition = basePosition + offset;
            }
        }
    }
}
