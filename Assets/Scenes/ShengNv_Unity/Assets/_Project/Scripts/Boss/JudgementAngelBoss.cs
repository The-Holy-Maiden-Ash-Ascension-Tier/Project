using UnityEngine;
using ShengNv.Core;

namespace ShengNv
{
    /// <summary>
    /// 天界最终 Boss：审判天使（神体 / 主的代理）。
    /// 当前采用可选两阶段占位（设计大纲 6.1 不强制第二形态，但允许第二阶段）：
    /// 低血量后开启 secondPhaseObjects 并提高占位伤害；正式技能可由派生/演出数据替换。
    /// </summary>
    public class JudgementAngelBoss : BossBase
    {
        [Header("审判天使 · 二阶段占位")]
        public bool useSecondPhase = true;
        [Range(0f, 2f)] public float secondPhaseDamageBonus = 0.2f;
        public GameObject[] secondPhaseObjects;

        private bool secondPhaseActivated;

        protected override void Awake()
        {
            base.Awake();
            if (string.IsNullOrEmpty(bossId)) bossId = CampaignIds.BossJudgementAngel;
            if (string.IsNullOrEmpty(displayName)) displayName = "审判天使（神体）";
            if (string.IsNullOrEmpty(bossFlag)) bossFlag = FlagIds.BossAngel;
            if (string.IsNullOrEmpty(memberBCharacterId)) memberBCharacterId = MemberBCharacterIds.JudgementAngel;
            ApplyMemberBCharacterBaseline();
        }

        protected override float OutgoingDamageMultiplier =>
            useSecondPhase && currentPhase >= 1 ? 1f + Mathf.Max(0f, secondPhaseDamageBonus) : 1f;

        protected override void OnPhaseChanged(int phase)
        {
            if (!useSecondPhase || phase < 1 || secondPhaseActivated) return;
            secondPhaseActivated = true;
            if (secondPhaseObjects == null) return;
            foreach (var go in secondPhaseObjects)
                if (go != null) go.SetActive(true);
        }
    }
}
