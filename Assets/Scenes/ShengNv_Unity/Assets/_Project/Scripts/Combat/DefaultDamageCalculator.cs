using UnityEngine;

namespace ShengNv
{
    /// <summary>
    /// 成员 C 的默认伤害/暴击结算，实现成员 B 约定的 IDamageCalculator。
    /// 正式数值公式可替换 CombatServices.Calculator，无需改调用方。
    /// </summary>
    public class DefaultDamageCalculator : IDamageCalculator
    {
        public static readonly DefaultDamageCalculator Instance =
            new DefaultDamageCalculator();

        public float defenseFactor = 0.5f;
        public float critChance = 0.05f;
        public float critMultiplier = 1.5f;

        public DamageResult Calculate(
            DamageInfo info,
            ICharacterStatsProvider attacker,
            ICharacterStatsProvider defender)
        {
            float atk = info.baseDamage > 0f
                ? info.baseDamage
                : (attacker != null ? attacker.Attack : 0f);
            float def = defender != null ? defender.Defense : 0f;
            def *= 1f - Mathf.Clamp01(info.armorPen);

            float final = Mathf.Max(1f, atk * Mathf.Max(0f, info.multiplier) - def * defenseFactor);

            float chance = critChance;
            float multiplier = critMultiplier;
            ICombatStatsDetails details = attacker as ICombatStatsDetails;
            if (details != null)
            {
                // 成员 B 的最终面板：CharacterManager.Stats.critRate / critDmg。
                chance = details.CritRate;
                multiplier = details.CritDamage;
            }
            bool crit = Random.value < Mathf.Clamp01(chance);
            if (crit) final *= Mathf.Max(1f, multiplier);

            bool killed = defender != null && final >= defender.HP;
            info.isCritical = crit;

            return new DamageResult
            {
                finalDamage = final,
                critical = crit,
                killed = killed
            };
        }
    }
}
