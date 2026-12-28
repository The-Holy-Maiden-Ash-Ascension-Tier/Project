using System.Collections.Generic;
using UnityEngine;

namespace ShengNv.Items
{
    /// <summary>
    /// 物品的只读视图：屏蔽「装备表 vs 武器表」两张表的差异，给背包/面板/计算统一取名称、品质、部位、重量、售价等。
    /// </summary>
    public static class ItemView
    {
        public static bool IsWeapon(string defId)
        {
            return !string.IsNullOrEmpty(defId) && defId.StartsWith("wpn_");
        }

        public static EquipmentDef Equip(string defId)
        {
            EquipmentDef d;
            if (ConfigDb.IsLoaded && defId != null && ConfigDb.Equipments.TryGetValue(defId, out d)) return d;
            return null;
        }

        public static WeaponDef Weapon(string defId)
        {
            WeaponDef w;
            if (ConfigDb.IsLoaded && defId != null && ConfigDb.Weapons.TryGetValue(defId, out w)) return w;
            return null;
        }

        public static bool Exists(string defId)
        {
            return Equip(defId) != null || Weapon(defId) != null;
        }

        public static string Name(string defId)
        {
            if (IsWeapon(defId)) { var w = Weapon(defId); return w != null ? w.name : defId; }
            var e = Equip(defId);
            return e != null ? e.name : defId;
        }

        public static Quality QualityOf(string defId)
        {
            if (IsWeapon(defId)) { var w = Weapon(defId); return w != null ? w.quality : Quality.Common; }
            var e = Equip(defId);
            return e != null ? e.quality : Quality.Common;
        }

        public static QualityDef QualityInfo(string defId)
        {
            QualityDef qd;
            if (ConfigDb.IsLoaded && ConfigDb.Qualities.TryGetValue(QualityOf(defId), out qd)) return qd;
            return null;
        }

        public static string QualityName(string defId)
        {
            var qd = QualityInfo(defId);
            return qd != null ? qd.name : QualityOf(defId).ToString();
        }

        public static int GearLevel(string defId)
        {
            var qd = QualityInfo(defId);
            return qd != null ? qd.gearLevel : 1;
        }

        /// <summary>物品会落到哪个装备槽；未知返回 Accessory。</summary>
        public static EquipSlot SlotOf(string defId)
        {
            if (IsWeapon(defId)) return EquipSlot.Weapon;
            var e = Equip(defId);
            if (e == null) return EquipSlot.Accessory;
            switch (e.slot)
            {
                case SlotType.Head: return EquipSlot.Head;
                case SlotType.Chest: return EquipSlot.Chest;
                case SlotType.Legs: return EquipSlot.Legs;
                case SlotType.Boots: return EquipSlot.Boots;
                default: return EquipSlot.Accessory;
            }
        }

        public static string SlotLabel(EquipSlot s)
        {
            switch (s)
            {
                case EquipSlot.Weapon: return "武器";
                case EquipSlot.Head: return "头部";
                case EquipSlot.Chest: return "胸甲";
                case EquipSlot.Legs: return "护腿";
                case EquipSlot.Boots: return "战靴";
                default: return "饰品";
            }
        }

        public static string ArmorLabel(ArmorType t)
        {
            switch (t)
            {
                case ArmorType.Cloth: return "布甲";
                case ArmorType.Leather: return "皮甲";
                case ArmorType.Mail: return "锁甲";
                case ArmorType.Plate: return "板甲";
                default: return "";
            }
        }

        public static float Weight(string defId)
        {
            if (IsWeapon(defId)) { var w = Weapon(defId); return w != null ? w.weight : 0f; }
            var e = Equip(defId);
            return e != null ? e.weight : 0f;
        }

        public static int SellPrice(string defId)
        {
            if (IsWeapon(defId)) { var w = Weapon(defId); return w != null ? w.sellPrice : 0; }
            var e = Equip(defId);
            return e != null ? e.sellPrice : 0;
        }

        /// <summary>武器图标资源名（位于 Assets/Resources/ItemIcons/&lt;name&gt;.png）；非武器或未知类型返回 null。</summary>
        public static string WeaponIconName(string defId)
        {
            if (!IsWeapon(defId)) return null;
            var w = Weapon(defId);
            if (w == null) return null;
            switch (w.weaponType)
            {
                case WeaponType.Sword: return "icon_wpn_sword";
                case WeaponType.Axe: return "icon_wpn_axe";
                case WeaponType.Hammer: return "icon_wpn_hammer";
                case WeaponType.Bow: return "icon_wpn_bow";
                case WeaponType.Crossbow: return "icon_wpn_crossbow";
                default: return null;
            }
        }

        /// <summary>防具图标资源名（部位×甲类，四部位均已出图）；无图返回 null（回退占位汉字）。</summary>
        public static string EquipIconName(string defId)
        {
            if (IsWeapon(defId)) return null;
            var e = Equip(defId);
            if (e == null) return null;
            switch (e.slot)
            {
                case SlotType.Head:
                    switch (e.armorType)
                    {
                        case ArmorType.Cloth: return "icon_arm_head_cloth";
                        case ArmorType.Leather: return "icon_arm_head_leather";
                        case ArmorType.Mail: return "icon_arm_head_mail";
                        case ArmorType.Plate: return "icon_arm_head_plate";
                        default: return null;
                    }
                case SlotType.Chest:
                    switch (e.armorType)
                    {
                        case ArmorType.Cloth: return "icon_arm_chest_cloth";
                        case ArmorType.Leather: return "icon_arm_chest_leather";
                        case ArmorType.Mail: return "icon_arm_chest_mail";
                        case ArmorType.Plate: return "icon_arm_chest_plate";
                        default: return null;
                    }
                case SlotType.Legs:
                    switch (e.armorType)
                    {
                        case ArmorType.Cloth: return "icon_arm_legs_cloth";
                        case ArmorType.Leather: return "icon_arm_legs_leather";
                        case ArmorType.Mail: return "icon_arm_legs_mail";
                        case ArmorType.Plate: return "icon_arm_legs_plate";
                        default: return null;
                    }
                case SlotType.Boots:
                    switch (e.armorType)
                    {
                        case ArmorType.Cloth: return "icon_arm_boots_cloth";
                        case ArmorType.Leather: return "icon_arm_boots_leather";
                        case ArmorType.Mail: return "icon_arm_boots_mail";
                        case ArmorType.Plate: return "icon_arm_boots_plate";
                        default: return null;
                    }
                default: return null;
            }
        }

        /// <summary>物品图标资源名：武器按类型，防具按 部位×甲类；没有图返回 null（用占位汉字）。</summary>
        public static string IconName(string defId)
        {
            string w = WeaponIconName(defId);
            return w ?? EquipIconName(defId);
        }

        /// <summary>占位图标：建模/图标没到位前，用一个汉字代替。甲类/品质不做区分（品质只体现在数值）。</summary>
        public static string IconChar(string defId)
        {
            if (IsWeapon(defId))
            {
                var w = Weapon(defId);
                if (w == null) return "武";
                switch (w.weaponType)
                {
                    case WeaponType.Sword: return "剑";
                    case WeaponType.Axe: return "斧";
                    case WeaponType.Hammer: return "锤";
                    case WeaponType.Bow: return "弓";
                    default: return "弩";
                }
            }
            var e = Equip(defId);
            if (e == null) return "?";
            switch (e.slot)
            {
                case SlotType.Head: return "盔";
                case SlotType.Chest: return "铠";
                case SlotType.Legs: return "腿";
                case SlotType.Boots: return "靴";
                default: return "饰";
            }
        }

        public static string StatLabel(AffixStat s)
        {
            switch (s)
            {
                case AffixStat.Attack: return "攻击";
                case AffixStat.MaxHp: return "生命上限";
                case AffixStat.Defense: return "防御";
                case AffixStat.CritRate: return "暴击率";
                case AffixStat.CritDamage: return "暴击伤害";
                case AffixStat.LifeSteal: return "击杀回血";
                case AffixStat.MoveSpeed: return "移动速度";
                default: return s.ToString();
            }
        }

        /// <summary>词条一行文字，如「蛮力　攻击 +8.2%」。</summary>
        public static string AffixText(AffixRoll a)
        {
            AffixDef def;
            if (a == null || !ConfigDb.IsLoaded || !ConfigDb.Affixes.TryGetValue(a.affixId, out def))
                return a != null ? a.affixId : "";
            return def.name + "　" + StatLabel(def.stat) + " +" + (a.value * 100f).ToString("0.#") + "%";
        }

        /// <summary>详情面板里的基础数值行（不含词条）。</summary>
        public static void BaseLines(string defId, List<KeyValuePair<string, string>> lines)
        {
            lines.Clear();
            if (IsWeapon(defId))
            {
                var w = Weapon(defId);
                if (w == null) return;
                lines.Add(new KeyValuePair<string, string>("伤害", w.baseDamage.ToString("0.##")));
                lines.Add(new KeyValuePair<string, string>("攻速", w.attackSpeed.ToString("0.##") + " 次/秒"));
                lines.Add(new KeyValuePair<string, string>("距离", w.range.ToString("0.##")));
                if (w.armorPen > 0f) lines.Add(new KeyValuePair<string, string>("破甲", (w.armorPen * 100f).ToString("0.#") + "%"));
                if (w.stagger > 0f) lines.Add(new KeyValuePair<string, string>("削韧", w.stagger.ToString("0.##")));
                lines.Add(new KeyValuePair<string, string>("重量", w.weight.ToString("0.##")));
                var wt = ConfigDB_WeaponType(w.weaponType);
                string t = wt != null ? wt.name : w.weaponType.ToString();
                lines.Add(new KeyValuePair<string, string>("类型", t + " · " + (w.handType == HandType.TwoHand ? "双手" : "单手")));
                StatusDef st;
                if (ConfigDb.IsLoaded && ConfigDb.Statuses != null && !string.IsNullOrEmpty(w.passiveId) && w.passiveId != "-" && ConfigDb.Statuses.TryGetValue(w.passiveId, out st))
                    lines.Add(new KeyValuePair<string, string>("被动", st.name));
                return;
            }
            var e = Equip(defId);
            if (e == null) return;
            if (e.baseDefense > 0f) lines.Add(new KeyValuePair<string, string>("防御", e.baseDefense.ToString("0.##")));
            if (e.baseHp > 0) lines.Add(new KeyValuePair<string, string>("生命上限", "+" + e.baseHp));
            if (e.baseAttack > 0f) lines.Add(new KeyValuePair<string, string>("攻击", "+" + e.baseAttack.ToString("0.##")));
            if (e.baseCritRate > 0f) lines.Add(new KeyValuePair<string, string>("暴击率", "+" + (e.baseCritRate * 100f).ToString("0.#") + "%"));
            if (e.baseCritDmg > 0f) lines.Add(new KeyValuePair<string, string>("暴击伤害", "+" + (e.baseCritDmg * 100f).ToString("0.#") + "%"));
            if (e.weight > 0f) lines.Add(new KeyValuePair<string, string>("重量", e.weight.ToString("0.##")));
            string armor = ArmorLabel(e.armorType);
            lines.Add(new KeyValuePair<string, string>("部位", SlotLabel(SlotOf(defId)) + (string.IsNullOrEmpty(armor) ? "" : " · " + armor)));
        }

        static WeaponTypeDef ConfigDB_WeaponType(WeaponType t)
        {
            WeaponTypeDef d;
            if (ConfigDb.IsLoaded && ConfigDb.WeaponTypes.TryGetValue(t, out d)) return d;
            return null;
        }
    }
}
