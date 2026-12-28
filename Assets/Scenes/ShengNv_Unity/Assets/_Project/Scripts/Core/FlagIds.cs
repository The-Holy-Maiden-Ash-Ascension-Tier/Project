namespace ShengNv.Core
{
    /// <summary>
    /// 剧情旗标 ID 常量：所有旗标读写都从这里取，禁止在场景/脚本里散落魔法字符串。
    /// 命名规则：boss_*（击败 Boss 占位）、seal_*（取得神印）、ending_*（最终选择）。
    /// </summary>
    public static class FlagIds
    {
        public const string BossGuardian = "boss_guardian";
        public const string SealHell = "seal_hell";

        public const string BossBishop = "boss_bishop";
        public const string BossSaint = "boss_saint";
        public const string SealHeaven = "seal_heaven";

        public const string BossAngel = "boss_angel";
        public const string EndingBurn = "ending_burn";
        public const string EndingStop = "ending_stop";
    }
}
