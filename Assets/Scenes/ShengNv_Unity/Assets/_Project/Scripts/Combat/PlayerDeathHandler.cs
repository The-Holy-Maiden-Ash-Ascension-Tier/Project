using System.Collections;
using UnityEngine;
using ShengNv.Core;

namespace ShengNv
{
    /// <summary>
    /// 玩家死亡 → 保存当前进度 → 失败重试（最近检查点）。
    /// retryDelay 是给死亡表现/镜头留的占位时间，可由成员 D 的演出节奏直接替换。
    /// </summary>
    public class PlayerDeathHandler : MonoBehaviour
    {
        public MonoBehaviour statsBehaviour;
        [Tooltip("死亡到重载之间的占位延迟（秒，不受 timeScale 影响）；0 表示立即重试。")]
        public float retryDelay = 0.35f;

        private ICharacterStatsProvider stats;
        private bool handled;

        private void Awake()
        {
            stats = statsBehaviour as ICharacterStatsProvider;
            if (stats == null)
                stats = GetComponentInParent<ICharacterStatsProvider>();

            if (stats != null)
                stats.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (stats != null)
                stats.Died -= OnDied;
        }

        private void OnDied()
        {
            if (handled) return;
            handled = true;

            if (retryDelay <= 0f)
                RetryNow();
            else
                StartCoroutine(RetryAfterDelay());
        }

        private IEnumerator RetryAfterDelay()
        {
            yield return new WaitForSecondsRealtime(retryDelay);
            RetryNow();
        }

        /// <summary>给动画事件/死亡演出结束回调使用的公开入口。</summary>
        public void RetryNow()
        {
            SaveCoordinator.Instance?.SaveNow(true);
            if (GameFlowDirector.Instance != null && GameFlowDirector.Instance.IsSessionActive)
                GameFlowDirector.Instance.FailAndRetry();
            else
                GameSessionPersistence.RespawnAtCheckpoint();
        }
    }
}
