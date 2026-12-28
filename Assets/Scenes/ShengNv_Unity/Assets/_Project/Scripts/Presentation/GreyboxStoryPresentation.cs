using System.Collections.Generic;
using UnityEngine;
using ShengNv.Core;

namespace ShengNv
{
    /// <summary>
    /// 成员 D 的 IStoryPresentation 接口之灰盒占位实现。
    /// 文案仅用于把 Boss 出场/退场、圣女？现身、主教真相、最终选择的消息通道跑通；
    /// 正式对白/镜头/过场由成员 D 替换此实现或 CombatServices.Story，成员 C 不需要改。
    /// </summary>
    public class GreyboxStoryPresentation : IStoryPresentation
    {
        public bool logToConsole = true;

        private static readonly Dictionary<string, string> BossNames =
            new Dictionary<string, string>
            {
                { CampaignIds.BossKeeperOfFire, "守火者" },
                { CampaignIds.BossBishop, "主教" },
                { CampaignIds.BossSaintQuestion, "圣女？" },
                { CampaignIds.BossJudgementAngel, "审判天使（神体）" }
            };

        private static readonly Dictionary<string, string> DialoguePlaceholders =
            new Dictionary<string, string>
            {
                { CampaignIds.DialogueSaintAppears, "圣女？：……主啊，这是您的意愿吗？" },
                { CampaignIds.DialogueBishopTruth, "主教：门一旦开了，教会还剩下什么？主从不回答，但总得有人替祂回答。" },
                { CampaignIds.DialogueSaintShield, "圣女？：主在试我。" }
            };

        private static readonly Dictionary<string, string> BossOutroPlaceholders =
            new Dictionary<string, string>
            {
                { CampaignIds.BossKeeperOfFire, "守火者：还差三天……主在看着我。" },
                { CampaignIds.BossBishop, "主教：我没有逼她。她从小就知道，圣女该怎么做。" },
                { CampaignIds.BossSaintQuestion, "圣女？：主会记得我。" },
                { CampaignIds.BossJudgementAngel, "审判天使（神体）：审判……到此为止。" }
            };

        public static string GetBossDisplayName(string bossId)
        {
            if (!string.IsNullOrEmpty(bossId) && BossNames.TryGetValue(bossId, out string name))
                return name;
            return string.IsNullOrEmpty(bossId) ? "未知敌人" : bossId;
        }

        public void ShowDialogue(string dialogueId)
        {
            if (string.IsNullOrEmpty(dialogueId)) return;
            if (!DialoguePlaceholders.TryGetValue(dialogueId, out string text))
                text = "【占位对白】" + dialogueId;
            Hud.ShowBanner(text, 5.5f);
            Log("Dialogue", dialogueId, text);
        }

        public void PlayBossIntro(string bossId)
        {
            string name = GetBossDisplayName(bossId);
            string text = "—— " + name + " ——";
            Hud.ShowBanner(text, 2.5f);
            Log("BossIntro", bossId, text);
        }

        public void PlayBossOutro(string bossId)
        {
            if (!BossOutroPlaceholders.TryGetValue(bossId, out string text))
                text = "【占位 Boss 退场】" + bossId;
            Hud.ShowBanner(text, 6f);
            Log("BossOutro", bossId, text);
        }

        public void ShowEndingChoice()
        {
            string text = "最终选择：焚天 / 止火\n（占位：由场景最终选择交互点或成员 D 的 UI 接管）";
            Hud.ShowBanner(text, 9999f);
            Log("EndingChoice", "", text);
        }

        public void ShowEnding(string endingFlag)
        {
            string text;
            if (endingFlag == FlagIds.EndingBurn)
                text = "结局 · 焚天：火焰顺着两界联系倒灌人间。";
            else if (endingFlag == FlagIds.EndingStop)
                text = "结局 · 止火：她没有原谅谁，但停止了复仇与循环。";
            else
                text = "结局已记录：" + endingFlag;
            Hud.ShowBanner(text, 9999f);
            Log("Ending", endingFlag, text);
        }

        private void Log(string kind, string id, string text)
        {
            if (logToConsole)
                Debug.Log("[Story占位/" + kind + "] " + id + " | " + text);
        }
    }
}
