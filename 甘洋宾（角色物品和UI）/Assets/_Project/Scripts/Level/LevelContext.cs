using UnityEngine;
using UnityEngine.Rendering;
using ShengNv.Data;

namespace ShengNv.Level
{
    /// <summary>
    /// 场景级上下文：把 LevelDef 的氛围数据应用到 RenderSettings 与相机背景。
    /// 每个关卡场景只有一个 LevelContext，挂在场景根 "Level" 对象上。
    /// </summary>
    public class LevelContext : MonoBehaviour
    {
        public LevelDef level;

        void Awake()
        {
            if (level == null) return;
            ApplyAtmosphere(level.atmosphere);
            Camera cam = Camera.main;
            if (cam != null && level.atmosphere != null)
            {
                ApplyCameraSky(cam, level.atmosphere);
            }
        }

        /// <summary>编辑器生成器与运行时共用同一套氛围应用逻辑。</summary>
        public static void ApplyAtmosphere(AtmosphereDef a)
        {
            if (a == null) return;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = a.ambientColor;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = a.fogColor;
            RenderSettings.fogDensity = a.fogDensity;
            RenderSettings.skybox = a.skybox;
        }

        /// <summary>有天空盒材质时用 Skybox 清屏，否则退回纯色背景。</summary>
        public static void ApplyCameraSky(Camera cam, AtmosphereDef a)
        {
            if (cam == null || a == null) return;
            if (a.skybox != null)
            {
                cam.clearFlags = CameraClearFlags.Skybox;
            }
            else
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = a.cameraBackground;
            }
        }
    }
}
