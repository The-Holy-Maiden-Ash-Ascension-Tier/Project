using System;
using System.Collections.Generic;

namespace ShengNv.Items
{
    /// <summary>
    /// 物品管理器（原 ItemFactory）：生成物品实例、按品质抽随机词条、后续的掉落生成也放这里。
    /// 结果只写进新的 ItemInstance，绝不改配置/SO。
    /// </summary>
    public class ItemManager : IGameManager
    {
        GameManager _root;

        public void Init(GameManager root)
        {
            _root = root;
        }

        public void Shutdown()
        {
            _root = null;
        }

        /// <summary>生成一件该定义的新实例（随机词条）；同一 rng 种子结果可复现。</summary>
        public ItemInstance Roll(string defId, Random rng)
        {
            var item = new ItemInstance
            {
                instanceId = Guid.NewGuid().ToString("N"),
                defId = defId,
                isWeapon = ItemView.IsWeapon(defId),
                enhanceLevel = 0
            };
            RollAffixes(item, rng);
            return item;
        }

        /// <summary>没有随机源时的便捷重载。</summary>
        public ItemInstance Roll(string defId)
        {
            return Roll(defId, new Random());
        }

        /// <summary>按品质重新抽词条（会先清空现有词条）：条数查 QualityTable.affixCount，池子查 AffixTable.allowedSlots。</summary>
        public void RollAffixes(ItemInstance item, Random rng)
        {
            if (item == null) return;
            item.affixes.Clear();
            if (!ConfigDb.IsLoaded || ConfigDb.Affixes == null) return;
            if (rng == null) rng = new Random();

            QualityDef qd = ItemView.QualityInfo(item.defId);
            int want = qd != null ? qd.affixCount : 0;
            if (want <= 0) return;

            string slotKey = item.isWeapon ? "Weapon" : ItemView.SlotOf(item.defId).ToString();
            var pool = new List<AffixDef>();
            foreach (var a in ConfigDb.Affixes.Values)
            {
                // 移速固定且不展示：疾行不参与随机（表里仍留着的 aff_move_p 不会出现）
                if (a.stat == AffixStat.MoveSpeed) continue;
                if (!Allows(a.allowedSlots, slotKey)) continue;
                pool.Add(a);
            }
            if (pool.Count == 0) return;
            if (want > pool.Count) want = pool.Count;

            // 不放回抽 want 条（Fisher–Yates 前 want 个）
            for (int i = 0; i < want; i++)
            {
                int j = rng.Next(i, pool.Count);
                var tmp = pool[i]; pool[i] = pool[j]; pool[j] = tmp;
                var def = pool[i];
                float raw = def.minValue + (float)rng.NextDouble() * (def.maxValue - def.minValue);
                float val = (float)Math.Round(raw, 3);
                if (val < def.minValue) val = def.minValue;
                if (val > def.maxValue) val = def.maxValue;
                item.affixes.Add(new AffixRoll { affixId = def.id, value = val });
            }
        }

        static bool Allows(string allowedSlots, string slotKey)
        {
            if (string.IsNullOrEmpty(allowedSlots)) return true;
            if (allowedSlots == "Any") return true;
            foreach (var part in allowedSlots.Split('|'))
            {
                var t = part.Trim();
                if (t == "Any" || t == slotKey) return true;
            }
            return false;
        }
    }
}
