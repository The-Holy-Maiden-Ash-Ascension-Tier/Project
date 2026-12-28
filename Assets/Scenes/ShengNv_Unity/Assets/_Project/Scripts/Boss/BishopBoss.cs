using UnityEngine;
using ShengNv.Core;

namespace ShengNv
{
    /// <summary>
    /// 人间连续 Boss 的第一阶段：主教（仪式/法系占位，不靠纯肉搏）。
    /// 按设计大纲 5.1：主教将死时锁血并让"圣女？"登场保护；击败圣女？后主教解除庇护、
    /// 说出真相，玩家再击败主教取得天界印。saintBoss/saintPrefab/saintSpawnPoint 均可替换。
    /// </summary>
    public class BishopBoss : BossBase
    {
        [Header("人间连续 Boss：主教的圣女？阶段")]
        [Tooltip("场景里已放置的圣女？Boss；留空会尝试找场景对象或实例化 saintPrefab。")]
        public SaintQuestionBoss saintBoss;
        [Tooltip("可选的圣女？Prefab 占位；也可以由成员 A/D 在场景中手工摆好并赋给 saintBoss。")]
        public SaintQuestionBoss saintPrefab;
        public Transform saintSpawnPoint;
        [Range(0.05f, 0.8f)] public float saintAppearHpRatio = 0.25f;
        [Tooltip("关闭仅用于调试：主教直接按普通 Boss 打；正式流程保持开启。")]
        public bool requireSaintPhase = true;

        public bool SaintPhaseStarted { get; private set; }
        public bool SaintDefeated { get; private set; }
        public bool WaitingForSaint => SaintPhaseStarted && !SaintDefeated;

        private bool saintSubscribed;
        private bool truthAnnounced;

        protected override void Awake()
        {
            base.Awake();
            if (string.IsNullOrEmpty(bossId)) bossId = CampaignIds.BossBishop;
            if (string.IsNullOrEmpty(displayName)) displayName = "主教";
            if (string.IsNullOrEmpty(bossFlag)) bossFlag = FlagIds.BossBishop;
            if (string.IsNullOrEmpty(memberBCharacterId)) memberBCharacterId = MemberBCharacterIds.Bishop;
            ApplyMemberBCharacterBaseline();
        }

        public override void ReceiveDamage(DamageInfo info)
        {
            if (info == null || stats == null || !stats.IsAlive) return;
            if (!FightStarted) StartBossFight();

            if (requireSaintPhase && SaintPhaseStarted && !SaintDefeated)
                return;

            if (requireSaintPhase && !SaintPhaseStarted)
            {
                float floor = Mathf.Max(1f, stats.MaxHP * Mathf.Clamp(saintAppearHpRatio, 0.05f, 0.95f));
                if (stats.HP <= floor || info.finalDamage >= stats.HP - floor)
                {
                    // 这次伤害最多只把主教打到阈值，不允许直接杀死或跳过圣女？。
                    info.finalDamage = Mathf.Max(0f, stats.HP - floor);
                    base.ReceiveDamage(info);
                    if (stats != null && stats.IsAlive)
                        BeginSaintPhase();
                    return;
                }
            }

            base.ReceiveDamage(info);
            if (stats != null && stats.IsAlive)
            {
                CombatServices.UI?.UpdateBossBar(stats.HP, stats.MaxHP, currentPhase);
                UpdatePhase();
            }
        }

        protected override void UpdateAI()
        {
            if (WaitingForSaint) return;
            base.UpdateAI();
        }

        private void BeginSaintPhase()
        {
            if (SaintPhaseStarted) return;
            SaintPhaseStarted = true;
            invulnerable = true;

            GameSession.SetFlag(CampaignFlags.SaintAppeared);
            CombatServices.Story?.ShowDialogue(CampaignIds.DialogueSaintAppears);
            ResolveSaintBoss();

            if (saintBoss == null)
            {
                // 没有场景安排时的占位回退：不让流程卡死；正式验收应补 saintBoss 或 saintPrefab。
                Debug.LogWarning("[BishopBoss] 未配置圣女？Boss/Prefab，已使用占位回退解除主教锁血。", this);
                FallbackWithoutSaint();
                return;
            }

            if (!saintSubscribed)
            {
                saintBoss.BossDefeated += OnSaintDefeated;
                saintSubscribed = true;
            }

            if (!saintBoss.FightStarted)
                saintBoss.StartBossFight();
            if (stats != null)
                CombatServices.UI?.UpdateBossBar(stats.HP, stats.MaxHP, currentPhase);
        }

        private void ResolveSaintBoss()
        {
            if (saintBoss != null) return;

            if (saintPrefab != null)
            {
                Transform point = saintSpawnPoint != null ? saintSpawnPoint : transform;
                saintBoss = Instantiate(saintPrefab, point.position, point.rotation);
                saintBoss.transform.SetParent(null, true);
                return;
            }

            SaintQuestionBoss[] candidates = FindObjectsOfType<SaintQuestionBoss>(true);
            for (int i = 0; i < candidates.Length; i++)
            {
                if (candidates[i] == null) continue;
                saintBoss = candidates[i];
                break;
            }
        }

        private void FallbackWithoutSaint()
        {
            SaintDefeated = true;
            invulnerable = false;
            AnnounceTruth();
            if (stats != null && stats.IsAlive)
                CombatServices.UI?.ShowBossBar(bossId, displayName, stats.HP, stats.MaxHP);
        }

        private void OnSaintDefeated(BossBase defeated)
        {
            SaintDefeated = true;
            invulnerable = false;
            AnnounceTruth();
            if (stats != null && stats.IsAlive)
            {
                CombatServices.UI?.ShowBossBar(bossId, displayName, stats.HP, stats.MaxHP);
                CombatServices.UI?.UpdateBossBar(stats.HP, stats.MaxHP, currentPhase);
            }
        }

        private void AnnounceTruth()
        {
            if (truthAnnounced) return;
            truthAnnounced = true;
            GameSession.SetFlag(CampaignFlags.BishopTruthRevealed);
            CombatServices.Story?.ShowDialogue(CampaignIds.DialogueBishopTruth);
        }

        private void OnDestroy()
        {
            if (saintSubscribed && saintBoss != null)
                saintBoss.BossDefeated -= OnSaintDefeated;
            saintSubscribed = false;
        }
    }
}
