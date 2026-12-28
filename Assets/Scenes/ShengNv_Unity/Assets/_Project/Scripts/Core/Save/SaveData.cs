using System;
using System.Collections.Generic;
using UnityEngine;
using ShengNv.Items;

namespace ShengNv
{
    [Serializable]
    public class SavedEquipmentEntry
    {
        public int slotIndex;
        public ItemInstance item;
    }

    /// <summary>
    /// 成员 C 的存档数据。保留 v1 的 sceneName / checkpoint / flags / collectedIds 字段，
    /// 因此旧版轻量存档仍可读取；新增字段只做向后兼容的增量信息。
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 3;

        public int version = CurrentVersion;

        public string sceneName = "";
        public Vector3 checkpointPosition;
        public float checkpointYaw;

        // 剧情旗标同时保存 Boss、神印、结局以及成员 C 的阶段旗标。
        public List<string> flags = new List<string>();
        // 已拾取/调查过的内容 ID；图鉴可直接复用该列表。
        public List<string> collectedIds = new List<string>();

        // 显式保存最终选择，方便成员 D 的结局/图鉴 UI 以后直接读取。
        // 空字符串表示尚未作出结局选择；可选值见 ShengNv.Core.FlagIds.EndingBurn / EndingStop。
        public string selectedEnding = "";

        // ---- v3：成员 B 的背包/装备。v2 旧存档中这两个字段为 null，读取时保留 B 当前初始装备。 ----
        [Tooltip("成员 B Inventory 的扁平化物品实例；堆叠数量由重复实例还原。")]
        public List<ItemInstance> inventoryItems;
        [Tooltip("成员 B EquipSlot 的槽位索引 + 物品实例，只保存非空槽。")]
        public List<SavedEquipmentEntry> equippedItems;
    }
}
