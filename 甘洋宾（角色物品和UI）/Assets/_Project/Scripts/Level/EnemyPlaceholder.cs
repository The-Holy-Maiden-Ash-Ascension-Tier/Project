using UnityEngine;

namespace ShengNv.Level
{
    /// <summary>敌人层级：小怪（沿路杂兵） / 精英怪（有独立战斗空间的小首领）。</summary>
    public enum EnemyTier
    {
        Mob,
        Elite
    }

    /// <summary>
    /// 敌人位置占位标记：当前阶段只用灰盒物体标出「这里以后站什么怪、属于哪组」，
    /// 不包含任何 AI / 战斗逻辑。正式接入战斗时，生成器/战斗管理器读取本组件替换为真实敌人。
    /// </summary>
    public class EnemyPlaceholder : MonoBehaviour
    {
        public EnemyTier tier = EnemyTier.Mob;
        [Tooltip("占位名称（中文显示名）")]
        public string title = "小怪";
        [Tooltip("同一遭遇组（一起触发/清完才开门）的编号；空 = 单独游荡")]
        public string groupId = "";
        [Tooltip("组内顺序，从 0 开始")]
        public int order = 0;
    }
}
