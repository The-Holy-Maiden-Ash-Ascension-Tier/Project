using UnityEngine;

namespace ShengNv
{
    /// <summary>
    /// 成员 D 的 IUIPresenter 接口之状态占位：只存 Boss 条/结局选择状态并打日志。
    /// 正式血条、结局选择面板由 D 实现 IUIPresenter 后通过 PresentationSceneBinder 替换。
    /// </summary>
    public class GreyboxUIPresenter : IUIPresenter
    {
        public bool logToConsole = true;

        public bool BossBarVisible { get; private set; }
        public string BossId { get; private set; } = "";
        public string BossDisplayName { get; private set; } = "";
        public float BossHp { get; private set; }
        public float BossMaxHp { get; private set; }
        public int BossPhase { get; private set; }
        public bool EndingChoiceVisible { get; private set; }

        public void ShowBossBar(string bossId, string displayName, float hp, float maxHp)
        {
            BossBarVisible = true;
            BossId = bossId ?? "";
            BossDisplayName = string.IsNullOrEmpty(displayName)
                ? GreyboxStoryPresentation.GetBossDisplayName(bossId)
                : displayName;
            BossHp = hp;
            BossMaxHp = maxHp;
            BossPhase = 0;
            Log("ShowBossBar " + BossDisplayName + " " + hp + "/" + maxHp);
        }

        public void UpdateBossBar(float hp, float maxHp, int phase)
        {
            BossHp = hp;
            BossMaxHp = maxHp;
            BossPhase = phase;
            Log("UpdateBossBar " + BossDisplayName + " " + hp + "/" + maxHp + " phase=" + phase);
        }

        public void HideBossBar()
        {
            BossBarVisible = false;
            BossPhase = 0;
            Log("HideBossBar");
        }

        public void ShowEndingChoiceUI()
        {
            EndingChoiceVisible = true;
            Log("ShowEndingChoiceUI");
        }

        public void HideEndingChoiceUI()
        {
            EndingChoiceVisible = false;
        }

        private void Log(string message)
        {
            if (logToConsole) Debug.Log("[UI占位] " + message);
        }
    }
}
