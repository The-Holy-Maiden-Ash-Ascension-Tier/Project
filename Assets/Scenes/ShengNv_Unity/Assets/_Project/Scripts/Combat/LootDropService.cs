using System;
using System.Collections.Generic;
using UnityEngine;
using ShengNv.Core;
using ShengNv.Items;

namespace ShengNv
{
    /// <summary>
    /// 成员 C 的战斗奖励 → 成员 B 的掉落表/物品系统适配。
    /// 只读 ConfigDb.DropTables 与 GameManager.Instance；不修改配置资产。
    /// 规则按 ConfigData：同一张表先按 chance 做一次表级判定；Weighted 按 weight 抽 1 件；
    /// Guaranteed 每条按自身 chance 发 1 件。没有 B 模块/配置时直接返回空列表。
    /// </summary>
    public static class LootDropService
    {
        public static List<string> RollDefIds(string tableId, System.Random rng = null)
        {
            List<string> result = new List<string>();
            if (string.IsNullOrEmpty(tableId) || !ConfigDb.IsLoaded || ConfigDb.DropTables == null)
                return result;

            List<DropDef> rows;
            if (!ConfigDb.DropTables.TryGetValue(tableId, out rows) || rows == null || rows.Count == 0)
                return result;

            if (rng == null) rng = new System.Random();

            float tableChance = Mathf.Clamp01(rows[0].chance);
            if (rng.NextDouble() > tableChance)
                return result; // 表级 chance 未触发

            float totalWeight = 0f;
            for (int i = 0; i < rows.Count; i++)
            {
                DropDef row = rows[i];
                if (row == null || row.dropMode != DropMode.Weighted) continue;
                totalWeight += Mathf.Max(0, row.weight);
            }

            if (totalWeight > 0f)
            {
                double pick = rng.NextDouble() * totalWeight;
                float accumulated = 0f;
                for (int i = 0; i < rows.Count; i++)
                {
                    DropDef row = rows[i];
                    if (row == null || row.dropMode != DropMode.Weighted) continue;
                    accumulated += Mathf.Max(0, row.weight);
                    if (pick <= accumulated)
                    {
                        if (!string.IsNullOrEmpty(row.itemId)) result.Add(row.itemId);
                        break;
                    }
                }
            }

            for (int i = 0; i < rows.Count; i++)
            {
                DropDef row = rows[i];
                if (row == null || row.dropMode != DropMode.Guaranteed || string.IsNullOrEmpty(row.itemId))
                    continue;
                if (rng.NextDouble() <= Mathf.Clamp01(row.chance))
                    result.Add(row.itemId);
            }

            return result;
        }

        /// <summary>抽取并尝试放入成员 B 背包，返回真正放入的 ItemInstance；超重时未放入的不会强行塞入。</summary>
        public static List<ItemInstance> GrantToInventory(
            string tableId,
            bool ignoreWeight = false,
            bool notifyHud = false,
            System.Random rng = null)
        {
            List<ItemInstance> granted = new List<ItemInstance>();
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Items == null || gm.Inventory == null)
                return granted;

            List<string> ids = RollDefIds(tableId, rng);
            for (int i = 0; i < ids.Count; i++)
            {
                ItemInstance item = gm.Items.Roll(ids[i], rng);
                if (item == null) continue;
                if (!gm.Inventory.TryAdd(item, ignoreWeight))
                {
                    Debug.Log("[Loot] 背包超重/拒收，未获得：" + ids[i]);
                    continue;
                }
                granted.Add(item);
            }

            if (notifyHud && granted.Count > 0)
            {
                string names = "";
                for (int i = 0; i < granted.Count; i++)
                {
                    if (i > 0) names += "、";
                    names += ItemView.Name(granted[i].defId);
                }
                Hud.Toast("获得：" + names, 4f);
            }
            return granted;
        }
    }
}
