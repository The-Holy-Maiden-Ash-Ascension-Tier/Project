using UnityEngine;
using ShengNv.Core;

namespace ShengNv
{
    /// <summary>
    /// 人间第二阶段 Boss："圣女？"（全角问号是显示名的一部分）。
    /// 她不会悔改；受教会/教义塑造，血越少攻势越强。阶段数值为占位，可替换。
    /// </summary>
    public class SaintQuestionBoss : BossBase
    {
        [Header("圣女？ · 阶段强度占位")]
        public float attackBonusPerPhase = 0.15f;

        protected override void Awake()
        {
            base.Awake();
            if (string.IsNullOrEmpty(bossId)) bossId = CampaignIds.BossSaintQuestion;
            if (string.IsNullOrEmpty(displayName)) displayName = "圣女？";
            if (string.IsNullOrEmpty(bossFlag)) bossFlag = FlagIds.BossSaint;
            if (string.IsNullOrEmpty(memberBCharacterId)) memberBCharacterId = MemberBCharacterIds.SaintQuestion;
            ApplyMemberBCharacterBaseline();
        }

        protected override float OutgoingDamageMultiplier =>
            1f + Mathf.Max(0, currentPhase) * Mathf.Max(0f, attackBonusPerPhase);
    }
}
