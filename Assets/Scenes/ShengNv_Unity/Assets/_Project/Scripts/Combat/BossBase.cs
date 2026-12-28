using System;
using UnityEngine;
using ShengNv.Core;

namespace ShengNv
{
    /// <summary>
    /// 成员 C 的 Boss 基类：进入战区触发、血条、阶段阈值、奖励物、Boss 旗标、存档和演出回调。
    /// 具体四个 Boss 在 Boss/ 目录各自的同名脚本里实现，Unity 才能把脚本正确挂到 Prefab 上。
    /// </summary>
    public abstract class BossBase : EnemyController
    {
        [Header("Boss 身份（占位可替换；正式名称/旗标由配置决定）")]
        public string bossId = "";
        public string displayName = "";
        public string bossFlag = "";

        [Header("成员 B CharacterTable 对接（留空/关闭则用自身占位数值）")]
        public string memberBCharacterId = "";
        public bool useMemberBCharacterData = true;
        [Tooltip("B 的演示初始背包可能已超重；开启时 Boss 奖励无视负重保底进背包。")]
        public bool deliverRewardsEvenIfOverweight = true;

        [Header("阶段阈值（从高到低；1 表示满血阶段 0）")]
        public float[] phaseHpRatios = { 1f, 0.6f, 0.3f };
        public GameObject[] rewardObjectsOnDeath;

        [Header("开战触发")]
        public bool autoStartOnProximity = true;
        public float activationRange = 10f;

        protected int currentPhase;
        private bool memberBCharacterApplied;
        public bool FightStarted { get; private set; }
        public event Action<BossBase> BossDefeated;
        protected override bool BypassMemberBDropWeightLimit => deliverRewardsEvenIfOverweight;

        protected override void Awake()
        {
            base.Awake();
        }

        protected override void Update()
        {
            if (stats == null || !stats.IsAlive)
                return;

            if (!FightStarted)
            {
                EnsurePlayerTarget();
                if (autoStartOnProximity && player != null &&
                    HorizontalDistance(transform.position, player.position) <= activationRange)
                    StartBossFight();
                return;
            }

            base.Update();
        }

        public virtual void StartBossFight()
        {
            if (FightStarted || stats == null || !stats.IsAlive) return;

            ApplyMemberBCharacterBaseline();
            FightStarted = true;
            currentPhase = 0;
            CombatServices.Story?.PlayBossIntro(bossId);
            CombatServices.UI?.ShowBossBar(bossId, displayName, stats.HP, stats.MaxHP);
            OnPhaseChanged(0);
        }

        /// <summary>
        /// 从成员 B CharacterTable 读取角色基线（Boss 不穿戴玩家装备，直接用 CharacterDef）。
        /// 找不到配置或关闭 useMemberBCharacterData 时沿用 Inspector 的占位数值。
        /// </summary>
        protected void ApplyMemberBCharacterBaseline()
        {
            if (memberBCharacterApplied || !useMemberBCharacterData ||
                string.IsNullOrEmpty(memberBCharacterId) || !ConfigDb.IsLoaded ||
                ConfigDb.Characters == null)
                return;

            CharacterDef def;
            if (!ConfigDb.Characters.TryGetValue(memberBCharacterId, out def) || def == null)
                return;

            CombatStats cs = GetComponent<CombatStats>();
            if (cs == null) return;

            cs.maxHP = Mathf.Max(1f, def.maxHp);
            cs.attack = Mathf.Max(0f, def.attack);
            cs.defense = Mathf.Max(0f, def.defense);
            cs.critRate = def.critRate;
            cs.critDmg = def.critDmg;
            cs.lifeSteal = 0f;
            cs.staggerResist = def.staggerResist;
            cs.ResetVitals();
            BindRuntimeStats(cs);

            maxPoise = Mathf.Max(0f, def.staggerResist);
            moveSpeed = Mathf.Max(0f, def.moveSpeed);
            if (string.IsNullOrEmpty(memberBDropTableId) && !string.IsNullOrEmpty(def.dropTableId))
                memberBDropTableId = def.dropTableId;

            memberBCharacterApplied = true;
        }

        public override void ReceiveDamage(DamageInfo info)
        {
            if (info == null || stats == null || !stats.IsAlive) return;
            if (!FightStarted) StartBossFight();

            base.ReceiveDamage(info);

            if (stats != null && stats.IsAlive)
            {
                CombatServices.UI?.UpdateBossBar(stats.HP, stats.MaxHP, currentPhase);
                UpdatePhase();
            }
        }

        protected virtual void UpdatePhase()
        {
            if (stats == null || stats.MaxHP <= 0f || phaseHpRatios == null) return;

            float ratio = stats.HP / stats.MaxHP;
            int newPhase = 0;
            for (int i = 0; i < phaseHpRatios.Length; i++)
            {
                if (ratio <= phaseHpRatios[i])
                    newPhase = i;
            }

            if (newPhase != currentPhase)
            {
                currentPhase = newPhase;
                OnPhaseChanged(currentPhase);
            }
        }

        protected virtual void OnPhaseChanged(int phase) { }

        protected override void Die()
        {
            base.Die();
            invulnerable = true;

            if (rewardObjectsOnDeath != null)
            {
                foreach (var go in rewardObjectsOnDeath)
                    if (go != null) go.SetActive(true);
            }

            if (!string.IsNullOrEmpty(bossFlag))
                GameSession.SetFlag(bossFlag);

            SaveCoordinator.Instance?.SaveNow(true);
            CombatServices.UI?.HideBossBar();
            CombatServices.Story?.PlayBossOutro(bossId);
            BossDefeated?.Invoke(this);
        }
    }
}
