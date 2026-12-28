using UnityEngine;

namespace ShengNv
{
    /// <summary>成员 C 的统一命中结算入口：攻击数据 → 成员 B 的 IDamageCalculator → IDamageable。</summary>
    public static class DamageService
    {
        public static DamageResult DealDamage(
            GameObject attacker,
            AttackDefinition attack,
            IDamageable target,
            Vector3 hitPoint,
            float damageScale = 1f)
        {
            if (attack == null || target == null || !target.IsAlive)
                return default;

            ICharacterStatsProvider attackerStats =
                FindStats(attacker);

            var info = new DamageInfo
            {
                baseDamage = attackerStats != null
                    ? attackerStats.Attack
                    : attack.baseDamage,
                multiplier = attack.damageMultiplier * Mathf.Max(0f, damageScale),
                poiseDamage = attack.poiseDamage,
                source = attacker,
                attackId = attack.id,
                hitPoint = hitPoint,
                isSkill = attack.isSkill,
                blockable = attack.blockable,
                parryable = attack.parryable,
                armorPen = Mathf.Clamp01(attack.armorPen)
            };

            IDamageCalculator calc =
                CombatServices.Calculator ?? DefaultDamageCalculator.Instance;

            DamageResult result = calc.Calculate(info, attackerStats, target.Stats);
            info.finalDamage = result.finalDamage;
            info.isCritical = result.critical;

            target.ReceiveDamage(info);

            // 成员 B 的 AffixStat.LifeSteal：击杀回血（按最大生命比例），只治疗仍存活的攻击者。
            if (!target.IsAlive && attackerStats != null && attackerStats.IsAlive)
            {
                ICombatStatsDetails details = attackerStats as ICombatStatsDetails;
                float lifeSteal = details != null ? details.LifeSteal : 0f;
                if (lifeSteal > 0f)
                    attackerStats.Heal(attackerStats.MaxHP * lifeSteal);
            }
            return result;
        }

        private static ICharacterStatsProvider FindStats(GameObject go)
        {
            if (go == null) return null;

            foreach (var mb in go.GetComponentsInParent<MonoBehaviour>())
            {
                if (mb is ICharacterStatsProvider stats)
                    return stats;
            }

            return null;
        }
    }
}
