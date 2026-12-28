using UnityEngine;

namespace ShengNv
{
    /// <summary>
    /// 可替换的攻击数据。既有字段不变，新增字段用于成员 C 的命中限制与防御标签。
    /// 灰盒阶段由 AttackDefinition.CreateRuntimeDefault 生成临时默认值；
    /// 正式阶段由成员 B 的武器/敌人数据表提供 ScriptableObject 即可覆盖。
    /// </summary>
    [CreateAssetMenu(menuName = "ShengNv/Combat/Attack Definition")]
    public class AttackDefinition : ScriptableObject
    {
        public AttackId id;
        public string displayName = "";
        public float baseDamage = 10f;
        public float damageMultiplier = 1f;
        public float poiseDamage = 10f;
        public float staminaCost = 10f;
        public float range = 2f;
        public float angle = 60f;
        public bool isSkill;
        public LayerMask hitMask;
        public string animationTrigger;

        [Header("命中限制 / 防御标签")]
        [Min(1)] public int maxTargets = 3;
        public bool blockable = true;
        public bool parryable = true;
        [Range(0f, 1f)] public float armorPen;
        [Tooltip("成员 B StatusTable.id；空或 '-' 表示无状态。目前用于武器 pas_bleed / pas_stun。")]
        public string passiveStatusId = "";

        // ---- 占位默认值（成员 B/D 换正式数据和动画时可整体替换或忽略） ----
        public const string Animation_Sword1 = "Sword1";
        public const string Animation_Sword2 = "Sword2";
        public const string Animation_BannerThrust = "BannerThrust";
        public const string Animation_BannerSweep = "BannerSweep";
        public const string Animation_BannerSkill = "BannerSkill";
        public const string Animation_EnemyMelee = "EnemyMelee";

        public static AttackDefinition CreateRuntimeDefault(
            AttackId id,
            float baseDamage,
            float damageMultiplier,
            float poiseDamage,
            float staminaCost,
            float range,
            float angle,
            bool isSkill,
            string animationTrigger = "")
        {
            AttackDefinition def = CreateInstance<AttackDefinition>();
            def.hideFlags = HideFlags.HideAndDontSave;
            def.name = "Runtime_" + id;
            def.id = id;
            def.displayName = id.ToString();
            def.baseDamage = baseDamage;
            def.damageMultiplier = damageMultiplier;
            def.poiseDamage = poiseDamage;
            def.staminaCost = staminaCost;
            def.range = range;
            def.angle = angle;
            def.isSkill = isSkill;
            def.hitMask = ~0;
            def.animationTrigger = animationTrigger;
            def.maxTargets = 3;
            def.blockable = true;
            def.parryable = !isSkill; // 占位：旗帜技能视为霸体，可按正式设计改
            return def;
        }

        /// <summary>
        /// 成员 C 的灰盒普攻连段占位：右手剑斩 → 旗枪横扫 → 交叉终结。
        /// 名字/数值/动画 trigger 都可直接改；接入成员 D 的 Animation Event 时沿用这些 id。
        /// </summary>
        public static AttackDefinition[] CreateDefaultPlayerCombo()
        {
            return new[]
            {
                CreateRuntimeDefault(AttackId.Sword1, 12f, 1f, 12f, 10f, 2.15f, 75f, false, Animation_Sword1),
                CreateRuntimeDefault(AttackId.Sword2, 14f, 1f, 16f, 12f, 2.3f, 85f, false, Animation_Sword2),
                CreateRuntimeDefault(AttackId.BannerSweep, 18f, 1f, 24f, 16f, 2.7f, 130f, false, Animation_BannerSweep)
            };
        }

        /// <summary>成员 C 的灰盒旗帜技能占位（使用旗帜时另行接 PlaySkill/SetBannerStance）。</summary>
        public static AttackDefinition CreateDefaultPlayerSkill()
        {
            return CreateRuntimeDefault(
                AttackId.BannerSkill, 36f, 1.15f, 40f, 32f, 3.3f, 170f, true, Animation_BannerSkill);
        }
    }
}
