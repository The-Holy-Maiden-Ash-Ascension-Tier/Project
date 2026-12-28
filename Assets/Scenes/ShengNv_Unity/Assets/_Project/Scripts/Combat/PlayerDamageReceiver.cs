using UnityEngine;

namespace ShengNv
{
    /// <summary>玩家受击入口：先询问 PlayerCombatController 的翻滚/格挡/招架，再扣属性并通知表现层。</summary>
    public class PlayerDamageReceiver : MonoBehaviour, IDamageable
    {
        public MonoBehaviour statsBehaviour;
        public MonoBehaviour presentationBehaviour;
        public PlayerCombatController combat;

        private ICharacterStatsProvider stats;
        private ICombatPresentation presentation;

        public Team Team => stats != null ? stats.Team : Team.Player;
        public bool IsAlive => stats != null && stats.IsAlive;
        public ICharacterStatsProvider Stats => stats;
        public HitMitigation LastMitigation { get; private set; }

        private void Awake()
        {
            stats = statsBehaviour as ICharacterStatsProvider;
            if (stats == null)
                stats = GetComponentInParent<ICharacterStatsProvider>();

            presentation = presentationBehaviour as ICombatPresentation;
            if (presentation == null)
                presentation = CombatServices.PlayerPresentation;

            if (combat == null)
                combat = GetComponent<PlayerCombatController>();
            if (combat == null)
                combat = GetComponentInParent<PlayerCombatController>();
        }

        public void BindRuntimeStats(ICharacterStatsProvider provider)
        {
            stats = provider;
            if (statsBehaviour == null && provider is MonoBehaviour mb)
                statsBehaviour = mb;
        }

        public void RebindPresentation(ICombatPresentation value)
        {
            presentation = value;
            if (presentationBehaviour == null && value is MonoBehaviour mb)
                presentationBehaviour = mb;
        }

        public void ReceiveDamage(DamageInfo info)
        {
            if (info == null || stats == null || !stats.IsAlive)
                return;

            HitMitigation mitigation = combat != null
                ? combat.EvaluateIncomingHit(info)
                : HitMitigation.Hit;
            LastMitigation = mitigation;

            if (mitigation == HitMitigation.Evaded)
                return;

            if (mitigation == HitMitigation.Parried)
            {
                if (info.source != null)
                {
                    EnemyController enemy = info.source.GetComponentInParent<EnemyController>();
                    if (enemy != null) enemy.OnParried();
                }
                return;
            }

            stats.TakeDamage(Mathf.Max(0f, info.finalDamage));
            presentation?.PlayHit(info.attackId, info.hitPoint);

            if (!stats.IsAlive)
                presentation?.PlayDeath();
        }
    }
}
