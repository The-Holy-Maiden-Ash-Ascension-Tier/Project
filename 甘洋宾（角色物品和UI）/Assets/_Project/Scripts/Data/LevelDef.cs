using UnityEngine;

namespace ShengNv.Data
{
    /// <summary>
    /// 关卡定义：场景名、HUD 标题、氛围资产、默认出生点。
    /// 传送门与主菜单都引用 LevelDef，而不是硬编码场景名字符串。
    /// </summary>
    [CreateAssetMenu(menuName = "ShengNv/Level Def", fileName = "Level_New")]
    public class LevelDef : ScriptableObject
    {
        public string sceneName;
        public string displayTitle;
        public string displaySubtitle;
        public AtmosphereDef atmosphere;
        public Vector3 spawnPosition = new Vector3(0f, 0.1f, 0f);
        public float spawnYaw = 0f;
    }
}
