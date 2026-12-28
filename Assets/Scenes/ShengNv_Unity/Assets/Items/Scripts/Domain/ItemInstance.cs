using System;
using System.Collections.Generic;

namespace ShengNv.Items
{
    /// <summary>装备槽：武器 + 4 个防具部位 + 饰品（共 6 个）。</summary>
    public enum EquipSlot { Weapon = 0, Head = 1, Chest = 2, Legs = 3, Boots = 4, Accessory = 5 }

    /// <summary>一条随机词条（引用 AffixTable.id + 本件随机出来的数值）。</summary>
    [Serializable]
    public class AffixRoll
    {
        public string affixId;
        public float value;
    }

    /// <summary>
    /// 装备/武器的“实例”：背包与装备槽里存的都是它，而不是配置表行。
    /// 品质不存进实例（查 defId → 配置）；随机词条只写在这里，绝不写回 SO。
    /// </summary>
    [Serializable]
    public class ItemInstance
    {
        public string instanceId;     // 唯一实例 id
        public string defId;          // EquipmentTable.id 或 WeaponTable.id
        public bool isWeapon;         // 冗余标记，UI/存档/读档方便
        public int enhanceLevel;      // 强化等级，先恒为 0
        public List<AffixRoll> affixes = new List<AffixRoll>();

        public ItemInstance Clone()
        {
            var c = new ItemInstance
            {
                instanceId = Guid.NewGuid().ToString("N"),
                defId = defId,
                isWeapon = isWeapon,
                enhanceLevel = enhanceLevel,
                affixes = new List<AffixRoll>(affixes != null ? affixes.Count : 0)
            };
            if (affixes != null)
            {
                for (int i = 0; i < affixes.Count; i++)
                    c.affixes.Add(new AffixRoll { affixId = affixes[i].affixId, value = affixes[i].value });
            }
            return c;
        }
    }
}
