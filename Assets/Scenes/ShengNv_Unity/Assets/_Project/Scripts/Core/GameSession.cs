using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShengNv.Core
{
    /// <summary>
    /// 跨场景的轻量会话状态：出生点、检查点、剧情旗标、已收集碎片。
    /// 只依赖 UnityEngine，不引用任何关卡/数据资产，便于单独测试与后续替换为存档实现。
    /// </summary>
    public static class GameSession
    {
        public static Vector3 SpawnPosition = new Vector3(0f, 0.1f, 0f);
        public static float SpawnYaw = 0f;
        public static bool HasSpawnOverride = false;

        public static Vector3 CheckpointPosition = new Vector3(0f, 0.1f, 0f);
        public static float CheckpointYaw = 0f;

        public static readonly HashSet<string> Flags = new HashSet<string>();
        public static readonly HashSet<string> Collected = new HashSet<string>();

        public static event Action<string> OnFlagSet;

        public static void ResetForNewGame()
        {
            Flags.Clear();
            Collected.Clear();
            OnFlagSet = null;
            HasSpawnOverride = false;
        }

        public static void SetSpawn(Vector3 position, float yaw)
        {
            SpawnPosition = position;
            SpawnYaw = yaw;
            HasSpawnOverride = true;
        }

        public static void SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return;
            if (Flags.Add(flag))
            {
                Action<string> handler = OnFlagSet;
                if (handler != null) handler(flag);
            }
        }

        public static bool HasFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return true;
            return Flags.Contains(flag);
        }
    }
}
