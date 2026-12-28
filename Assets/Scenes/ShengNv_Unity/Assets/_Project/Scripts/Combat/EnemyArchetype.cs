using UnityEngine;

namespace ShengNv
{
    public enum EnemyArchetypeKind
    {
        Bandit = 0,      // 强盗：低血量、快速近战
        Mercenary = 1,   // 雇佣兵：均衡
        HeavyKnight = 2, // 重甲骑士：高防御/高韧性、慢
        Custom = 3
    }

    /// <summary>
    /// 成员 C 的敌人配置模板（可替换占位）：
    /// 可新建 Asset 并填写数值/引用 AttackDefinition，再交给 EncounterDirector 或 EnemyArchetype.ApplyTo。
    /// 未建资产时使用 CreateBuiltin(kind) 生成临时占位数据。
    /// </summary>
    [CreateAssetMenu(menuName = "ShengNv/Combat/Enemy Archetype", fileName = "Enemy_New")]
    public class EnemyArchetype : ScriptableObject
    {
        [Header("身份占位（可替换）")]
        public EnemyArchetypeKind kind = EnemyArchetypeKind.Bandit;
        public string archetypeId = "bandit";
        public string displayName = "强盗";

        [Header("成员 B 数据对接（可选）")]
        [Tooltip("填写 CharacterTable.id（如 mob_hell_wraith / boss_*）后，开启 prefer 则用配置表基线覆盖下方占位数值。")]
        public string memberBCharacterId = "";
        public bool preferMemberBCharacterData = true;
        [Tooltip("留空则使用 CharacterDef.dropTableId；内置占位敌人默认 drop_mob_normal / drop_mob_elite。")]
        public string dropTableIdOverride = "";

        [Header("属性（对接成员 B 的数据表）")]
        public float maxHP = 55f;
        public float attackDamage = 10f;
        public float defense = 2f;
        public float maxStamina = 100f;

        [Header("AI / 攻击")]
        public AttackDefinition attack;
        public float aggroRange = 8f;
        public float disengageRange = 15f;
        public float attackRange = 2f;
        public float attackCooldown = 1.8f;
        public float attackWindup = 0.35f;
        [Range(0f, 360f)] public float attackAngle = 100f;
        public float moveSpeed = 2.3f;
        public float maxPoise = 24f;
        public float staggerDuration = 0.35f;
        public float poiseRecoveryPerSecond = 12f;

        public void ApplyTo(EnemyController enemy)
        {
            if (enemy == null) return;

            CharacterDef bdef = null;
            if (preferMemberBCharacterData && !string.IsNullOrEmpty(memberBCharacterId) &&
                ConfigDb.IsLoaded && ConfigDb.Characters != null)
                ConfigDb.Characters.TryGetValue(memberBCharacterId, out bdef);

            float finalMaxHp = bdef != null ? bdef.maxHp : maxHP;
            float finalAttack = bdef != null ? bdef.attack : attackDamage;
            float finalDefense = bdef != null ? bdef.defense : defense;
            float finalMoveSpeed = bdef != null ? bdef.moveSpeed : moveSpeed;
            float finalPoise = bdef != null ? bdef.staggerResist : maxPoise;

            CombatStats combatStats = enemy.GetComponent<CombatStats>();
            if (combatStats != null)
            {
                combatStats.team = Team.Enemy;
                combatStats.maxHP = Mathf.Max(1f, finalMaxHp);
                combatStats.attack = Mathf.Max(0f, finalAttack);
                combatStats.defense = Mathf.Max(0f, finalDefense);
                combatStats.maxStamina = Mathf.Max(0f, maxStamina);
                combatStats.critRate = bdef != null ? bdef.critRate : 0f;
                combatStats.critDmg = bdef != null ? bdef.critDmg : 1.5f;
                combatStats.staggerResist = bdef != null ? bdef.staggerResist : 0f;
                combatStats.ResetVitals();
                enemy.BindRuntimeStats(combatStats);
            }

            AttackDefinition runtimeAttack = attack != null
                ? attack
                : AttackDefinition.CreateRuntimeDefault(
                    AttackId.EnemyMelee,
                    Mathf.Max(1f, finalAttack),
                    1f,
                    Mathf.Max(1f, finalPoise * 0.6f),
                    0f,
                    Mathf.Max(0.5f, attackRange),
                    Mathf.Max(1f, attackAngle),
                    false,
                    AttackDefinition.Animation_EnemyMelee);

            enemy.attack = runtimeAttack;
            enemy.aggroRange = Mathf.Max(0.1f, aggroRange);
            enemy.disengageRange = Mathf.Max(enemy.aggroRange + 0.1f, disengageRange);
            enemy.attackRange = Mathf.Max(0.1f, attackRange);
            enemy.attackCooldown = Mathf.Max(0.05f, attackCooldown);
            enemy.attackWindup = Mathf.Max(0.01f, attackWindup);
            enemy.attackAngle = attackAngle;
            enemy.moveSpeed = Mathf.Max(0f, finalMoveSpeed);
            enemy.maxPoise = Mathf.Max(0f, finalPoise);
            enemy.staggerDuration = Mathf.Max(0f, staggerDuration);
            enemy.poiseRecoveryPerSecond = Mathf.Max(0f, poiseRecoveryPerSecond);
            enemy.memberBDropTableId = !string.IsNullOrEmpty(dropTableIdOverride)
                ? dropTableIdOverride
                : (bdef != null ? bdef.dropTableId : (kind == EnemyArchetypeKind.HeavyKnight ? "drop_mob_elite" : "drop_mob_normal"));
        }

        /// <summary>三个文档要求的普通敌人占位：强盗 / 雇佣兵 / 重甲骑士。</summary>
        public static EnemyArchetype CreateBuiltin(EnemyArchetypeKind kind)
        {
            EnemyArchetype data = CreateInstance<EnemyArchetype>();
            data.hideFlags = HideFlags.HideAndDontSave;
            data.kind = kind;

            switch (kind)
            {
                case EnemyArchetypeKind.Mercenary:
                    data.archetypeId = "mercenary";
                    data.displayName = "雇佣兵";
                    data.maxHP = 95f; data.attackDamage = 15f; data.defense = 6f;
                    data.aggroRange = 9f; data.disengageRange = 17f;
                    data.attackRange = 2.2f; data.attackCooldown = 2.1f;
                    data.attackWindup = 0.45f; data.moveSpeed = 2.1f;
                    data.maxPoise = 40f; data.staggerDuration = 0.45f;
                    break;

                case EnemyArchetypeKind.HeavyKnight:
                    data.archetypeId = "heavy_knight";
                    data.displayName = "重甲骑士";
                    data.maxHP = 165f; data.attackDamage = 22f; data.defense = 12f;
                    data.aggroRange = 7.5f; data.disengageRange = 15f;
                    data.attackRange = 2.4f; data.attackCooldown = 2.8f;
                    data.attackWindup = 0.7f; data.moveSpeed = 1.45f;
                    data.maxPoise = 75f; data.staggerDuration = 0.6f;
                    data.poiseRecoveryPerSecond = 20f;
                    data.dropTableIdOverride = "drop_mob_elite";
                    break;

                default:
                    data.kind = EnemyArchetypeKind.Bandit;
                    data.archetypeId = "bandit";
                    data.displayName = "强盗";
                    data.maxHP = 55f; data.attackDamage = 10f; data.defense = 2f;
                    data.aggroRange = 8f; data.disengageRange = 15f;
                    data.attackRange = 2f; data.attackCooldown = 1.8f;
                    data.attackWindup = 0.35f; data.moveSpeed = 2.3f;
                    data.maxPoise = 24f; data.staggerDuration = 0.35f;
                    break;
            }

            data.attackAngle = 105f;
            return data;
        }
    }
}
