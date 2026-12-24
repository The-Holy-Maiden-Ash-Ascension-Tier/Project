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
        public string lockedHint = "门还未开启。";
        public string portalName = "传送门";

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
            if (other == null || !other.CompareTag("Player")) return;

            if (!string.IsNullOrEmpty(requiredFlag) && !GameSession.HasFlag(requiredFlag))
            {
                Hud.SetPrompt(lockedHint);
                return;
            }

            if (targetLevel == null)
            {
                Hud.SetPrompt(portalName + " 未绑定目标关卡。");
                return;
            }

            Hud.SetPrompt("[自动] " + portalName + " → " + targetLevel.displayTitle);
            GameSession.SetSpawn(targetLevel.spawnPosition, targetLevel.spawnYaw);
            Hud.Clear();
            SceneManager.LoadScene(targetLevel.sceneName);
        }
    }
}
