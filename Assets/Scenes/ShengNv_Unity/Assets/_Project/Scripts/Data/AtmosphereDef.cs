using UnityEngine;

namespace ShengNv.Data
{
    /// <summary>
    /// 关卡氛围数据：环境光、雾、相机背景色。由 LevelContext 在运行时应用，
    /// 编辑器生成器也复用同一套数据预览，保证「数据即氛围」。
    /// </summary>
    [CreateAssetMenu(menuName = "ShengNv/Atmosphere Def", fileName = "Atmo_New")]
    public class AtmosphereDef : ScriptableObject
    {
        public Color ambientColor = new Color(0.3f, 0.3f, 0.3f);
        public Color fogColor = new Color(0.5f, 0.5f, 0.5f);
        public float fogDensity = 0.01f;
        public Color cameraBackground = new Color(0.5f, 0.55f, 0.6f);
        /// <summary>可选天空盒材质；非空时相机以 Skybox 方式清屏，运行时与编辑器共用。</summary>
        public Material skybox;
    }
}
