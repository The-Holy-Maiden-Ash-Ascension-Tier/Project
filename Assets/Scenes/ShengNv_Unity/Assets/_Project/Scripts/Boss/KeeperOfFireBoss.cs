using UnityEngine;
using ShengNv.Core;

namespace ShengNv
{
    /// <summary>
    /// 地狱 Boss：守火者。占位机制按设计大纲 4.4："赎罪计时"拖得越久越狂热。
    /// 锁链限制/火环等可选机制可通过 UnityEvent/后续子类或正式 Prefab 补充，不强制全做。
    /// </summary>
    public class KeeperOfFireBoss : BossBase
    {
        [Header("守火者 · 赎罪计时占位（可整体替换）")]
        public bool useZealTimer = true;
        public float zealInterval = 5f;
        [Range(0f, 2f)] public float attackBonusPerStack = 0.08f;
        [Range(0f, 1f)] public float cooldownReductionPerStack = 0.05f;
        [Min(0)] public int maxZealStacks = 5;

        public int ZealStacks { get; private set; }
        public float FightElapsed { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            if (string.IsNullOrEmpty(bossId)) bossId = CampaignIds.BossKeeperOfFire;
            if (string.IsNullOrEmpty(displayName)) displayName = "守火者";
            if (string.IsNullOrEmpty(bossFlag)) bossFlag = FlagIds.BossGuardian;
            if (string.IsNullOrEmpty(memberBCharacterId)) memberBCharacterId = MemberBCharacterIds.KeeperOfFire;
            ApplyMemberBCharacterBaseline();
        }

        protected override float OutgoingDamageMultiplier =>
            1f + Mathf.Max(0, ZealStacks) * Mathf.Max(0f, attackBonusPerStack);

        protected override float AttackCooldownMultiplier =>
            1f / Mathf.Max(0.2f, 1f + Mathf.Max(0, ZealStacks) * Mathf.Max(0f, cooldownReductionPerStack));

        protected override void Update()
        {
            base.Update();
            if (!FightStarted || stats == null || !stats.IsAlive) return;

            FightElapsed += Time.deltaTime;
            if (!useZealTimer || ZealStacks >= maxZealStacks || zealInterval <= 0f) return;

            int targetStacks = Mathf.Min(maxZealStacks, Mathf.FloorToInt(FightElapsed / zealInterval));
            if (targetStacks != ZealStacks)
            {
                ZealStacks = targetStacks;
                OnZealChanged();
            }
        }

        protected virtual void OnZealChanged()
        {
            if (stats != null && stats.IsAlive)
                CombatServices.UI?.UpdateBossBar(stats.HP, stats.MaxHP, currentPhase);
        }
    }
}
