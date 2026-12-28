using System;
using UnityEngine;

namespace ShengNv
{
    public enum Team
    {
        Player = 0,
        Enemy = 1,
        Neutral = 2
    }

    public enum AttackId
    {
        None = 0,
        Sword1 = 1,
        Sword2 = 2,
        BannerThrust = 3,
        BannerSweep = 4,
        BannerSkill = 5,
        EnemyMelee = 6,
        BossSpecial = 7
    }

    /// <summary>一次受击的防御结果；格挡/招架为占位接口，默认仍可被关闭。</summary>
    public enum HitMitigation
    {
        Hit = 0,
        Blocked = 1,
        Parried = 2,
        Evaded = 3
    }

    public class DamageInfo
    {
        public float baseDamage;
        public float multiplier = 1f;
        public float finalDamage;
        public float poiseDamage;
        public GameObject source;
        public AttackId attackId;
        public Vector3 hitPoint;
        public bool isSkill;
        public bool isCritical;
        // 由 AttackDefinition 传入；敌人招式可单独设为不可格挡/不可招架。
        public bool blockable = true;
        public bool parryable = true;
        // 成员 B 武器的破甲比例（0–1），在护甲减伤前扣减防御。
        [Range(0f, 1f)] public float armorPen;
    }

    public struct DamageResult
    {
        public float finalDamage;
        public bool critical;
        public bool killed;
    }

    public interface ICharacterStatsProvider
    {
        Team Team { get; }
        bool IsAlive { get; }
        float HP { get; }
        float MaxHP { get; }
        float Attack { get; }
        float Defense { get; }
        float Stamina { get; }
        float MaxStamina { get; }

        bool ConsumeStamina(float amount);
        void TakeDamage(float amount);
        void Heal(float amount);

        event Action<float, float> HpChanged;
        event Action Died;
    }

    /// <summary>
    /// 可选的扩展面板信息。成员 B 的正式角色/装备数据可由适配器实现；
    /// 未实现时 DefaultDamageCalculator 继续使用自身的默认暴击配置。
    /// </summary>
    public interface ICombatStatsDetails
    {
        float CritRate { get; }
        float CritDamage { get; }
        float LifeSteal { get; }
        float StaggerResist { get; }
    }

    public interface IDamageable
    {
        Team Team { get; }
        bool IsAlive { get; }
        ICharacterStatsProvider Stats { get; }
        void ReceiveDamage(DamageInfo info);
    }

    public interface IDamageCalculator
    {
        DamageResult Calculate(
            DamageInfo info,
            ICharacterStatsProvider attacker,
            ICharacterStatsProvider defender);
    }

    // 成员 D 实现：战斗动画、受击、VFX
    public interface ICombatPresentation
    {
        void PlayAttack(AttackId id, int comboIndex);
        void PlaySkill(AttackId id);
        void PlayDodge();
        void PlayHit(AttackId id, Vector3 hitPoint);
        void PlayDeath();
        void SetBannerStance(bool inFront);
        void SpawnVfx(AttackId id, Vector3 point, Quaternion rotation);
    }

    // 成员 D 实现：Boss 演出、结局
    public interface IStoryPresentation
    {
        void ShowDialogue(string dialogueId);
        void PlayBossIntro(string bossId);
        void PlayBossOutro(string bossId);
        void ShowEndingChoice();
        void ShowEnding(string endingFlag);
    }

    // 成员 D 实现：Boss 血条、结局选择 UI
    public interface IUIPresenter
    {
        void ShowBossBar(string bossId, string displayName, float hp, float maxHp);
        void UpdateBossBar(float hp, float maxHp, int phase);
        void HideBossBar();
        void ShowEndingChoiceUI();
    }

    public static class CombatServices
    {
        public static ICombatPresentation PlayerPresentation;
        public static IStoryPresentation Story;
        public static IUIPresenter UI;
        public static IDamageCalculator Calculator;
    }
}
