using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Core;
using ShengNv.Data;

namespace ShengNv.Interaction
{
    /// <summary>
    /// 传送门 / 双印门触发器：满足 requiredFlag 后，按 targetLevel 的场景名与出生点读盘。
    /// 场景名与落点都来自 LevelDef，不在传送门上硬编码。
    /// </summary>
    public class PortalTrigger : MonoBehaviour
    {
        public LevelDef targetLevel;
        public string requiredFlag = "";
        public string secondRequiredFlag = "";
        public string lockedHint = "门还未开启。";
        public string portalName = "传送门";

        bool loading;

        void OnTriggerEnter(Collider other)
        {
            TryUse(other);
        }

        void OnTriggerStay(Collider other)
        {
            TryUse(other);
        }

        void TryUse(Collider other)
        {
            if (loading || other == null || !other.CompareTag("Player")) return;

            if (!GameSession.HasFlag(requiredFlag) || !GameSession.HasFlag(secondRequiredFlag))
            {
                Hud.SetPrompt(lockedHint);
                return;
            }

            if (targetLevel == null || string.IsNullOrWhiteSpace(targetLevel.sceneName))
            {
                Hud.SetPrompt(portalName + " 未绑定目标关卡。");
                return;
            }

            // Enter and Stay can both run before the next scene becomes active.
            // Never change the spawn point when the destination isn't in the build.
            if (!Application.CanStreamedLevelBeLoaded(targetLevel.sceneName))
            {
                Hud.SetPrompt("无法进入 " + targetLevel.sceneName + "，请检查 Build Settings 中的场景列表。");
                return;
            }

            loading = true;
            GameSession.SetSpawn(targetLevel.spawnPosition, targetLevel.spawnYaw);
            Hud.Clear();
            SceneManager.LoadScene(targetLevel.sceneName);
        }
    }
}
