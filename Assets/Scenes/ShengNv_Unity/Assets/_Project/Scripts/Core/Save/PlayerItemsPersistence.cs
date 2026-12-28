using System.Collections.Generic;
using UnityEngine;
using ShengNv.Items;

namespace ShengNv.Core
{
    /// <summary>
    /// 成员 C 的存档 ↔ 成员 B 背包/装备 的桥。
    /// 只调用 GameManager.Inventory / Equipment 的公开接口；不改 B 的管理器或配置。
    /// v3 存档携带完整 ItemInstance（defId、实例 id、强化等级、随机词条）。
    /// </summary>
    public static class PlayerItemsPersistence
    {
        public static void StartNewGame()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null) gm.NewGame();
        }

        public static void Capture(SaveData data)
        {
            if (data == null) return;
            data.inventoryItems = new List<ItemInstance>();
            data.equippedItems = new List<SavedEquipmentEntry>();

            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Inventory == null || gm.Equipment == null) return;

            IReadOnlyList<ItemStack> stacks = gm.Inventory.Stacks;
            if (stacks != null)
            {
                for (int i = 0; i < stacks.Count; i++)
                {
                    ItemStack stack = stacks[i];
                    if (stack == null || stack.sample == null) continue;
                    for (int n = 0; n < stack.count; n++)
                        data.inventoryItems.Add(stack.sample.Clone());
                }
            }

            for (int slot = 0; slot < EquipmentSlots.SlotCount; slot++)
            {
                ItemInstance item = gm.Equipment.Get((EquipSlot)slot);
                if (item == null) continue;
                data.equippedItems.Add(new SavedEquipmentEntry { slotIndex = slot, item = item.Clone() });
            }
        }

        /// <summary>恢复背包/装备。返回 false 表示旧存档没有物品数据，保留 B 当前状态。</summary>
        public static bool Restore(SaveData data)
        {
            if (data == null) return false;
            if (data.inventoryItems == null && data.equippedItems == null) return false;

            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Inventory == null || gm.Equipment == null) return false;

            gm.NewGame(false); // 清背包/装备/重新计算并重置 B 的 UI 选中态，不发放演示初始装。

            if (data.inventoryItems != null)
            {
                for (int i = 0; i < data.inventoryItems.Count; i++)
                {
                    ItemInstance item = data.inventoryItems[i];
                    if (item == null) continue;
                    gm.Inventory.TryAdd(item, true); // 存档是事实来源；演示初始背包本身就可能超过 60。
                }
            }

            if (data.equippedItems != null)
            {
                for (int i = 0; i < data.equippedItems.Count; i++)
                {
                    SavedEquipmentEntry entry = data.equippedItems[i];
                    if (entry == null || entry.item == null) continue;
                    if (entry.slotIndex < 0 || entry.slotIndex >= EquipmentSlots.SlotCount) continue;
                    gm.Equipment.SetDirect((EquipSlot)entry.slotIndex, entry.item);
                }
            }

            if (gm.Character != null) gm.Character.Recalculate();
            return true;
        }
    }
}
