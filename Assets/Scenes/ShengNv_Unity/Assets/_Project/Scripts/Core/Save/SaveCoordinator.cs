using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Core;

namespace ShengNv
{
    /// <summary>
    /// 常驻自动存档器：只在玩法场景激活；变化时写盘，未变化不重复写。
    /// force=true 用于 Boss 击败、玩家死亡等必须立刻落盘的节点。
    /// </summary>
    public class SaveCoordinator : MonoBehaviour
    {
        public static SaveCoordinator Instance { get; private set; }

        public float autoSaveInterval = 1f;
        [Tooltip("发生事件时是否输出调试日志，可关闭。")]
        public bool verboseLog = false;

        private bool autoSaveEnabled;
        private float timer;
        private string lastJson = "";

        public bool IsActive => autoSaveEnabled;
        public event Action<SaveData> Saved;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Activate()
        {
            autoSaveEnabled = true;
            timer = 0f;
            lastJson = "";
            SaveNow();
        }

        public void Deactivate()
        {
            autoSaveEnabled = false;
            timer = 0f;
        }

        public void InvalidateCache()
        {
            lastJson = "";
        }

        /// <summary>
        /// 立即抓取当前会话状态。force=true 时即使自动存档尚未激活也会写入一次。
        /// </summary>
        public void SaveNow(bool force = false)
        {
            if (!autoSaveEnabled && !force) return;

            Scene active = SceneManager.GetActiveScene();
            string sceneName = active.IsValid() ? active.name : "";
            if (string.IsNullOrEmpty(sceneName)) return;

            SaveData data = GameSessionPersistence.Capture(sceneName);
            string json = JsonUtility.ToJson(data, true);
            if (!force && json == lastJson) return;

            SaveService.Save(data);
            lastJson = json;
            if (verboseLog)
                Debug.Log("[SaveCoordinator] 已保存：" + sceneName);
            Saved?.Invoke(data);
        }

        private void Update()
        {
            if (!autoSaveEnabled) return;

            timer += Time.unscaledDeltaTime;
            if (timer < autoSaveInterval) return;

            timer = 0f;
            SaveNow();
        }

        private void OnApplicationQuit()
        {
            if (autoSaveEnabled)
                SaveNow();
        }
    }
}
