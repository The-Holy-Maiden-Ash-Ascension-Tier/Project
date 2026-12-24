using System.Collections.Generic;
using UnityEngine;

namespace ShengNv.Items
{
    /// <summary>角色最终面板（基线 + 已穿戴装备/武器/饰品 + 词条，固定值先加、百分比后乘）。</summary>
    public class TotalStats
    {
        public float maxHp;
        public float attack;
        public float defense;
        public float critRate;    // 0–1
        public float critDmg;     // 1.5 = 150%
        public float lifeSteal;   // 0–1（击杀回血，占最大生命）
    }

    public struct StatDiff
    {
        public string label;
        public float delta;
        public bool percent;      // true：按百分点显示（暴击率 / 暴击伤害 / 击杀回血）
    }

    /// <summary>
    /// 唯一数值入口：任何穿脱/替换后都整体重算，绝不做增减。
    /// 顺序：① 固定值合计 → ② 百分比（全部加总后一次性乘算）→ ③ 封顶/下限。
    /// </summary>
    public static class StatCalculator
    {
        public static TotalStats Calculate(CharacterDef c, EquipmentSlots eq)
        {
            var r = new TotalStats();
            if (c == null) return r;

            float hp = c.maxHp, atk = c.attack, def = c.defense;
            float crit = c.critRate, cd = c.critDmg, ls = 0f;
            float pHp = 0f, pAtk = 0f, pDef = 0f;

            if (eq != null)
            {
                for (int i = 0; i < EquipmentSlots.SlotCount; i++)
                {
                    var it = eq[(EquipSlot)i];
                    if (it == null) continue;

                    if (it.isWeapon)
                    {
                        WeaponDef w = ItemView.Weapon(it.defId);
                        if (w != null)
                        {
                            // 强化暂未开放（enhanceLevel 恒 0）：开放时按品质表规则乘算基础伤害
                            atk += w.baseDamage;
                            crit += w.critRateBonus;
                        }
                    }
                    else
                    {
                        EquipmentDef d = ItemView.Equip(it.defId);
                        if (d != null)
                        {
                            hp += d.baseHp;
                            atk += d.baseAttack;
                            def += d.baseDefense;
                            crit += d.baseCritRate;
                            cd += d.baseCritDmg;
                        }
                    }

                    if (it.affixes != null)
                    {
                        for (int k = 0; k < it.affixes.Count; k++)
                        {
                            var a = it.affixes[k];
                            AffixDef ad;
                            if (a == null || !ConfigDb.IsLoaded || ConfigDb.Affixes == null || !ConfigDb.Affixes.TryGetValue(a.affixId, out ad)) continue;
                            float v = a.value;
                            if (ad.mode == AffixMode.Flat)
                            {
                                switch (ad.stat)
                                {
                                    case AffixStat.Attack: atk += v; break;
                                    case AffixStat.MaxHp: hp += v; break;
                                    case AffixStat.Defense: def += v; break;
                                    case AffixStat.CritRate: crit += v; break;
                                    case AffixStat.CritDamage: cd += v; break;
                                    case AffixStat.LifeSteal: ls += v; break;
                                }
                            }
                            else
                            {
                                switch (ad.stat)
                                {
                                    case AffixStat.Attack: pAtk += v; break;
                                    case AffixStat.MaxHp: pHp += v; break;
                                    case AffixStat.Defense: pDef += v; break;
                                    // MoveSpeed：移速固定，不参与任何加成
                                }
                            }
                        }
                    }
                }
            }

            r.maxHp = Mathf.Max(1f, hp * (1f + pHp));
            r.attack = Mathf.Max(0f, atk * (1f + pAtk));
            r.defense = Mathf.Max(0f, def * (1f + pDef));
            r.critRate = Mathf.Clamp(crit, 0f, 1f);
            r.critDmg = Mathf.Max(1f, cd);
            r.lifeSteal = Mathf.Max(0f, ls);
            return r;
        }

        /// <summary>假设把 candidate 装到 slot 后的面板（用于「对比当前装备」）。</summary>
        public static TotalStats CalculatePreview(CharacterDef c, EquipmentSlots eq, EquipSlot slot, ItemInstance candidate)
        {
            var temp = new EquipmentSlots();
            if (eq != null)
            {
                for (int i = 0; i < EquipmentSlots.SlotCount; i++)
                    temp.SetDirect((EquipSlot)i, eq[(EquipSlot)i]);
            }
            temp.SetDirect(slot, candidate);
            return Calculate(c, temp);
        }

        /// <summary>after − before 的逐项差值；只返回变化了的项。</summary>
        public static List<StatDiff> Diff(TotalStats before, TotalStats after)
        {
            var list = new List<StatDiff>();
            Add(list, "生命上限", after.maxHp - before.maxHp, false);
            Add(list, "攻击", after.attack - before.attack, false);
            Add(list, "防御", after.defense - before.defense, false);
            Add(list, "暴击率", after.critRate - before.critRate, true);
            Add(list, "暴击伤害", after.critDmg - before.critDmg, true);
            Add(list, "击杀回血", after.lifeSteal - before.lifeSteal, true);
            return list;
        }

        static void Add(List<StatDiff> list, string label, float delta, bool percent)
        {
            if (percent)
            {
                if (Mathf.Abs(delta) < 0.0005f) return;
            }
            else
            {
                if (Mathf.Abs(delta) < 0.005f) return;
            }
            list.Add(new StatDiff { label = label, delta = delta, percent = percent });
        }
    }
}
