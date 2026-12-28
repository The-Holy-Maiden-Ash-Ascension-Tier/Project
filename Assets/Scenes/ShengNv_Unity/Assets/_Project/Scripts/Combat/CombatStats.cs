using System;
using UnityEngine;
using ShengNv.Items;

namespace ShengNv
{
    /// <summary>
    /// 成员 C 的默认属性实现，满足 ICharacterStatsProvider；成员 B 换正式角色/装备数据时
    /// 可直接提供自己的 ICharacterStatsProvider，本组件只作为灰盒占位和敌人默认值。
    /// </summary>
    public class CombatStats : MonoBehaviour, ICharacterStatsProvider, ICombatStatsDetails
    {
        public Team team = Team.Enemy;
        public float maxHP = 100f;
        public float attack = 15f;
        public float defense = 5f;
        public float maxStamina = 100f;

        [Header("暴击 / 韧性 / 吸血（成员 B CharacterDef 或 TotalStats 可覆盖）")]
        [Range(0f, 1f)] public float critRate = 0.05f;
        public float critDmg = 1.5f;
        [Range(0f, 1f)] public float lifeSteal = 0f;
        public float staggerResist = 0f;

        [Header("成员 B 装备面板同步")]
        [Tooltip("玩家自动挂载时由 GameCombatBootstrap 打开；正式 Prefab 也可直接勾选。")]
        public bool readFromItemGameManager = false;

        [Header("耐力恢复（玩家/敌人共用，可关掉）")]
        public float staminaRegenPerSecond = 20f;
        public float staminaRegenDelay = 0.8f;

        public Team Team => team;
        public bool IsAlive => HP > 0f;
        public float HP { get; private set; }
        public float MaxHP => maxHP;
        public float Attack => attack;
        public float Defense => defense;
        public float Stamina { get; private set; }
        public float MaxStamina => maxStamina;
        public float CritRate => Mathf.Clamp01(critRate);
        public float CritDamage => Mathf.Max(1f, critDmg);
        public float LifeSteal => Mathf.Clamp01(lifeSteal);
        public float StaggerResist => Mathf.Max(0f, staggerResist);

        public event Action<float, float> HpChanged;
        public event Action Died;
        public event Action<float, float> StaminaChanged;

        private bool dead;
        private float staminaRegenBlockedUntil;
        private CharacterManager memberBCharacter;

        private void Awake()
        {
            ResetVitals();
            if (readFromItemGameManager)
                BindToMemberBCharacterStats();
        }

        private void OnDestroy()
        {
            UnbindMemberBCharacterStats();
        }

        /// <summary>
        /// 把玩家最终面板（角色基线 + 首装/防具/饰品/词条）同步到战斗属性。
        /// 监听成员 B CharacterManager.StatsChanged；不修改成员 B 的代码或数据。
        /// </summary>
        public void BindToMemberBCharacterStats()
        {
            readFromItemGameManager = true;
            GameManager gm = GameManager.Instance;
            CharacterManager source = gm != null ? gm.Character : null;
            if (source == null) return;

            if (memberBCharacter != source)
            {
                if (memberBCharacter != null) memberBCharacter.StatsChanged -= SyncFromMemberB;
                memberBCharacter = source;
                memberBCharacter.StatsChanged += SyncFromMemberB;
            }
            SyncFromMemberB();
        }

        public void UnbindMemberBCharacterStats()
        {
            if (memberBCharacter != null)
                memberBCharacter.StatsChanged -= SyncFromMemberB;
            memberBCharacter = null;
        }

        public void SyncFromMemberB()
        {
            if (memberBCharacter == null || memberBCharacter.Stats == null) return;
            TotalStats source = memberBCharacter.Stats;

            float oldMax = Mathf.Max(1f, maxHP);
            float healthRatio = Mathf.Clamp01(HP / oldMax);

            maxHP = Mathf.Max(1f, source.maxHp);
            attack = Mathf.Max(0f, source.attack);
            defense = Mathf.Max(0f, source.defense);
            critRate = Mathf.Clamp01(source.critRate);
            critDmg = Mathf.Max(1f, source.critDmg);
            lifeSteal = Mathf.Max(0f, source.lifeSteal);
            if (memberBCharacter.BaseDef != null)
                staggerResist = Mathf.Max(0f, memberBCharacter.BaseDef.staggerResist);

            // 装备变更导致上限变化时保持当前生命百分比；死亡状态不在装备时恢复。
            if (!dead)
            {
                HP = Mathf.Clamp(healthRatio * maxHP, 1f, maxHP);
                HpChanged?.Invoke(HP, maxHP);
            }
        }

        /// <summary>新游戏/重试/运行时补挂组件时重置；保留原有事件订阅。</summary>
        public void ResetVitals()
        {
            dead = false;
            HP = Mathf.Max(1f, maxHP);
            Stamina = Mathf.Max(0f, maxStamina);
            staminaRegenBlockedUntil = 0f;
            HpChanged?.Invoke(HP, maxHP);
            StaminaChanged?.Invoke(Stamina, maxStamina);
        }

        public bool ConsumeStamina(float amount)
        {
            if (amount <= 0f) return true;
            if (dead || Stamina < amount) return false;

            Stamina = Mathf.Max(0f, Stamina - amount);
            staminaRegenBlockedUntil = Time.time + Mathf.Max(0f, staminaRegenDelay);
            StaminaChanged?.Invoke(Stamina, maxStamina);
            return true;
        }

        public void TakeDamage(float amount)
        {
            if (dead || amount <= 0f) return;

            HP = Mathf.Max(0f, HP - amount);
            HpChanged?.Invoke(HP, maxHP);

            if (HP <= 0f && !dead)
            {
                dead = true;
                Died?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (dead || amount <= 0f) return;

            HP = Mathf.Min(maxHP, HP + amount);
            HpChanged?.Invoke(HP, maxHP);
        }

        private void Update()
        {
            if (dead || Stamina >= maxStamina || staminaRegenPerSecond <= 0f) return;
            if (Time.time < staminaRegenBlockedUntil) return;

            Stamina = Mathf.Min(maxStamina, Stamina + staminaRegenPerSecond * Time.deltaTime);
            StaminaChanged?.Invoke(Stamina, maxStamina);
        }
    }
}
