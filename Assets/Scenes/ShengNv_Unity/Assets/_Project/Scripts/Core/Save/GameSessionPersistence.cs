using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShengNv.Core
{
    /// <summary>
    /// 成员 C 的会话/存档适配层。
    /// 当前工程的基础 GameSession 不是 partial，也没有 ResetAll/Collect/HasCollected；
    /// 因此这些能力集中放在本文件，用基础类已公开的字段与方法实现，避免改动成员 B/A 的 Core 文件。
    /// 以后若基础 GameSession 升级，只需替换这里的适配实现。
    /// </summary>
    public static class GameSessionPersistence
    {
        public static void ResetAll()
        {
            // 基础实现会清空 Flags、Collected、OnFlagSet 和 HasSpawnOverride。
            GameSession.ResetForNewGame();

            // 基础 ResetForNewGame 不重置检查点和出生点，这里补齐，保证新游戏不会继承上一局位置。
            GameSession.SpawnPosition = new Vector3(0f, 0.1f, 0f);
            GameSession.SpawnYaw = 0f;
            GameSession.HasSpawnOverride = false;
            GameSession.CheckpointPosition = GameSession.SpawnPosition;
            GameSession.CheckpointYaw = 0f;
        }

        public static void SetCheckpoint(Vector3 position, float yaw)
        {
            GameSession.CheckpointPosition = position;
            GameSession.CheckpointYaw = yaw;
        }

        public static void Collect(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            GameSession.Collected.Add(id);
        }

        public static bool HasCollected(string id)
        {
            return !string.IsNullOrEmpty(id) && GameSession.Collected.Contains(id);
        }

        public static string GetSelectedEnding()
        {
            if (GameSession.HasFlag(FlagIds.EndingBurn)) return FlagIds.EndingBurn;
            if (GameSession.HasFlag(FlagIds.EndingStop)) return FlagIds.EndingStop;
            return "";
        }

        public static SaveData Capture(string sceneName, SaveData data = null)
        {
            data ??= new SaveData();
            data.version = SaveData.CurrentVersion;
            data.sceneName = sceneName ?? "";
            data.flags = new List<string>(GameSession.Flags);
            data.collectedIds = new List<string>(GameSession.Collected);
            data.checkpointPosition = GameSession.CheckpointPosition;
            data.checkpointYaw = GameSession.CheckpointYaw;
            data.selectedEnding = GetSelectedEnding();
            PlayerItemsPersistence.Capture(data);
            return data;
        }

        public static void Restore(SaveData data)
        {
            if (data == null) return;

            ResetAll();

            if (data.flags != null)
            {
                for (int i = 0; i < data.flags.Count; i++)
                    GameSession.SetFlag(data.flags[i]);
            }

            if (data.collectedIds != null)
            {
                for (int i = 0; i < data.collectedIds.Count; i++)
                    Collect(data.collectedIds[i]);
            }

            // 旧存档可能只有 flags，没有显式 selectedEnding。
            if (!string.IsNullOrEmpty(data.selectedEnding) &&
                !GameSession.HasFlag(data.selectedEnding))
            {
                GameSession.SetFlag(data.selectedEnding);
            }

            SetCheckpoint(data.checkpointPosition, data.checkpointYaw);

            // 让基础 ThirdPersonController.Start 把玩家放到恢复出的检查点。
            // HasSpawnOverride 会被它在 Start 中消费一次。
            GameSession.SetSpawn(data.checkpointPosition, data.checkpointYaw);

            // v3：恢复成员 B 的背包/装备/词条；v1/v2 旧存档没有物品字段，会保留 B 当前初始状态。
            PlayerItemsPersistence.Restore(data);
        }

        /// <summary>
        /// 失败重试 / 场景重载后从检查点继续。先写入一次性出生覆盖，再重载当前场景。
        /// 快速重试（R）仍由基础 ThirdPersonController 原地 Respawn 处理。
        /// </summary>
        public static void RespawnAtCheckpoint()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid() || string.IsNullOrEmpty(active.name))
            {
                Debug.LogWarning("[GameSessionPersistence] 当前没有可重载的场景。");
                return;
            }

            GameSession.SetSpawn(GameSession.CheckpointPosition, GameSession.CheckpointYaw);
            SceneManager.LoadScene(active.name);
        }
    }
}
