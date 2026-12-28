namespace ShengNv
{
    /// <summary>
    /// 成员 C 新增的流程旗标。原有 Boss/神印/结局旗标仍来自 ShengNv.Core.FlagIds。
    /// 这里只补充"过程状态"，不改动其他成员维护的基础常量。
    /// </summary>
    public static class CampaignFlags
    {
        public const string SaintAppeared = "mortal_saint_appeared";
        public const string BishopTruthRevealed = "mortal_bishop_truth";
        public const string HeavenGateOpened = "gate_heaven_opened";
    }

    /// <summary>
    /// 可替换的占位标识：Boss id 用于演出接口/UI 状态，dialogue id 交给成员 D 的 IStoryPresentation。
    /// 接入正式资源时替换这里的字符串或在场景反序列化字段中覆盖即可。
    /// </summary>
    public static class CampaignIds
    {
        public const string BossKeeperOfFire = "boss.keeper_of_fire";
        public const string BossBishop = "boss.bishop";
        public const string BossSaintQuestion = "boss.saint_question";
        public const string BossJudgementAngel = "boss.judgement_angel";

        public const string DialogueSaintAppears = "mortal.saint_appears";
        public const string DialogueBishopTruth = "mortal.bishop_truth";
        public const string DialogueSaintShield = "mortal.saint_shield";
    }

    /// <summary>成员 B CharacterTable.csv 的 Boss id 映射（只读配置，不修改 B 的表）。</summary>
    public static class MemberBCharacterIds
    {
        public const string Player = "player_saint";
        public const string KeeperOfFire = "boss_firekeeper";
        public const string Bishop = "boss_bishop";
        public const string SaintQuestion = "boss_saint_q";
        public const string JudgementAngel = "boss_angel_judgment";
    }
}
