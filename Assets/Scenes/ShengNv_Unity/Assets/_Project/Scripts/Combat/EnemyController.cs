using System;
using UnityEngine;
using ShengNv.Items;

namespace ShengNv
{
    /// <summary>
    /// 成员 C 的基础敌人：索敌/仇恨、追击、带前摇的攻击、受击韧性、脱战与击杀事件。
    /// 这是可运行的灰盒实现；成员 B 提供正式 ICharacterStatsProvider/装备数据、
    /// 成员 D 提供动画与特效实现时，只需替换数据或 ICombatPresentation，不改这里的状态机。
    /// </summary>
    public class EnemyController : MonoBehaviour, IDamageable
    {
        [Header("依赖（可留空，运行时按当前对象自动查找）")]
        public MonoBehaviour statsBehaviour;
        public MonoBehaviour presentationBehaviour;

        [Header("攻击与移动（占位数值，可直接在 Inspector 改）")]
        public AttackDefinition attack;
        public float aggroRange = 8f;
        public float disengageRange = 16f;
        public float attackRange = 2f;
        public float attackCooldown = 2f;
        [Tooltip("攻击前摇（秒）：开始出手到实际判定伤害的间隔，给玩家闪避/招架反应时间。")]
        public float attackWindup = 0.35f;
        [Range(0f, 360f)] public float attackAngle = 100f;
        public float moveSpeed = 2f;

        [Header("受击/仇恨")]
        public bool aggroOnDamage = true;
        public float maxPoise = 30f;
        public float staggerDuration = 0.35f;
        public float poiseRecoveryPerSecond = 12f;

        [Header("成员 B 对接：击杀掉落与 StatusTable")]
        [Tooltip("成员 B DropTable.tableId；留空不掉落。")]
        public string memberBDropTableId = "";
        public bool autoGrantMemberBDrops = true;
        public bool acceptStatusEffects = true;

        protected ICharacterStatsProvider stats;
        protected ICombatPresentation presentation;
        protected Transform player;
        protected float cooldown;
        protected bool invulnerable;

        protected Vector3 homePosition;
        protected Quaternion homeRotation;
        protected float poise;
        protected float staggerTimer;
        protected float attackWindupRemaining;
        protected AttackDefinition pendingAttack;
        protected Transform pendingTarget;
        protected bool attackWindupActive;
        private bool deathHandled;
        private string dotStatusId = "";
        private float dotRemaining;
        private float dotTickTimer;
        private float dotTickInterval = 1f;
        private float dotValuePerTick;
        private int dotStacks;

        public ICharacterStatsProvider Stats => stats;
        public Team Team => stats != null ? stats.Team : Team.Enemy;
        public bool IsAlive => stats != null && stats.IsAlive;
        public bool IsAggro { get; protected set; }
        public bool IsInvulnerable => invulnerable;
        public float Poise => poise;
        public bool IsAttackWindingUp => attackWindupActive;
        public event Action<EnemyController> Defeated;

        protected virtual float OutgoingDamageMultiplier => 1f;
        protected virtual float AttackCooldownMultiplier => 1f;
        protected virtual bool BypassMemberBDropWeightLimit => false;

        protected virtual void Awake()
        {
            homePosition = transform.position;
            homeRotation = transform.rotation;

            stats = statsBehaviour as ICharacterStatsProvider;
            presentation = presentationBehaviour as ICombatPresentation;

            if (stats == null)
                stats = GetComponent<ICharacterStatsProvider>();

            if (presentation == null)
                presentation = GetComponent<ICombatPresentation>();

            poise = 0f;
        }

        /// <summary>供运行时装配/成员 B 绑定属性实现使用。</summary>
        public void BindRuntimeStats(ICharacterStatsProvider provider)
        {
            stats = provider;
            if (statsBehaviour == null && provider is MonoBehaviour mb)
                statsBehaviour = mb;
        }

        public void BindRuntimePresentation(ICombatPresentation value)
        {
            presentation = value;
            if (presentationBehaviour == null && value is MonoBehaviour mb)
                presentationBehaviour = mb;
        }

        public void SetInvulnerable(bool value)
        {
            invulnerable = value;
        }

        public virtual void SetAggroTarget(Transform target)
        {
            if (target == null) return;
            bool changed = !IsAggro || player != target;
            player = target;
            IsAggro = true;
            if (changed && cooldown > 0f && !attackWindupActive)
                cooldown *= 0.5f;
        }

        public virtual void ClearAggro()
        {
            IsAggro = false;
            player = null;
            attackWindupActive = false;
            pendingAttack = null;
            pendingTarget = null;
            attackWindupRemaining = 0f;
        }

        protected virtual void Update()
        {
            if (stats == null || !stats.IsAlive)
                return;

            float dt = Time.deltaTime;
            TickStatusEffects(dt);
            if (stats == null || !stats.IsAlive) return;

            if (cooldown > 0f)
                cooldown -= dt;

            if (staggerTimer > 0f)
            {
                staggerTimer -= dt;
                return;
            }

            if (!attackWindupActive && poise > 0f && poiseRecoveryPerSecond > 0f)
                poise = Mathf.Max(0f, poise - poiseRecoveryPerSecond * dt);

            if (attackWindupActive)
            {
                attackWindupRemaining -= dt;
                if (attackWindupRemaining <= 0f)
                {
                    attackWindupActive = false;
                    ResolveAttackImpact();
                }
                return;
            }

            UpdateAI();
        }

        /// <summary>
        /// 读取成员 B StatusTable。当前灰盒支持两类通用字段：
        /// controlFlag=Stun 禁止行动；valuePerTick&gt;0 的持续伤害（pas_bleed）。未知/无配置安全忽略。
        /// </summary>
        public virtual void ApplyStatus(string statusId)
        {
            if (!acceptStatusEffects || stats == null || !stats.IsAlive ||
                string.IsNullOrEmpty(statusId) || statusId == "-" ||
                !ConfigDb.IsLoaded || ConfigDb.Statuses == null)
                return;

            StatusDef def;
            if (!ConfigDb.Statuses.TryGetValue(statusId, out def) || def == null) return;

            if (def.controlFlag == ControlFlag.Stun && def.duration > 0f)
            {
                staggerTimer = Mathf.Max(staggerTimer, def.duration);
                attackWindupActive = false;
                pendingAttack = null;
                pendingTarget = null;
                cooldown = Mathf.Max(cooldown, def.duration);
            }

            if (def.valuePerTick > 0f && def.duration > 0f)
            {
                int maxStacks = Mathf.Max(1, def.maxStacks);
                if (dotStatusId == def.id && dotStacks > 0)
                    dotStacks = Mathf.Min(maxStacks, dotStacks + 1);
                else
                    dotStacks = 1;
                dotStatusId = def.id;
                dotValuePerTick = def.valuePerTick;
                dotTickInterval = Mathf.Max(0.05f, def.tickInterval > 0f ? def.tickInterval : 1f);
                dotRemaining = def.duration;
                dotTickTimer = dotTickInterval;
            }
        }

        protected void TickStatusEffects(float dt)
        {
            if (dotStacks <= 0 || string.IsNullOrEmpty(dotStatusId)) return;
            dotRemaining -= dt;
            dotTickTimer -= dt;

            if (dotTickTimer <= 0f)
            {
                dotTickTimer += dotTickInterval;
                stats.TakeDamage(dotValuePerTick * dotStacks);
                presentation?.PlayHit(AttackId.None, transform.position + Vector3.up * 0.9f);
                if (!stats.IsAlive)
                {
                    Die();
                    return;
                }
            }

            if (dotRemaining <= 0f)
            {
                dotStacks = 0;
                dotRemaining = 0f;
                dotStatusId = "";
            }
        }

        protected virtual void UpdateAI()
        {
            EnsurePlayerTarget();
            if (player == null) return;

            float distance = HorizontalDistance(transform.position, player.position);

            if (!IsAggro)
            {
                if (distance <= aggroRange)
                    SetAggroTarget(player);
                else
                    return;
            }

            float stopDistance = Mathf.Max(disengageRange, aggroRange + 0.01f);
            if (distance > stopDistance)
            {
                ClearAggro();
                return;
            }

            if (distance <= attackRange)
            {
                if (cooldown <= 0f && staggerTimer <= 0f)
                    Attack();
            }
            else
            {
                MoveTo(player);
            }
        }

        protected void EnsurePlayerTarget()
        {
            if (player != null) return;
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null) player = go.transform;
        }

        protected static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            Vector3 delta = a - b;
            delta.y = 0f;
            return delta.magnitude;
        }

        protected virtual void MoveTo(Transform target)
        {
            if (target == null) return;
            Vector3 dir = target.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) return;

            dir.Normalize();
            transform.position += dir * moveSpeed * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(dir);
        }

        /// <summary>开始攻击前摇；真正伤害在 ResolveAttackImpact 中判定。</summary>
        protected virtual void Attack()
        {
            if (attack == null || player == null)
            {
                cooldown = Mathf.Max(0.1f, attackCooldown);
                return;
            }

            cooldown = Mathf.Max(0.05f, attackCooldown * Mathf.Max(0.1f, AttackCooldownMultiplier));
            pendingAttack = attack;
            pendingTarget = player;
            attackWindupRemaining = Mathf.Max(0.01f, attackWindup);
            attackWindupActive = true;

            Vector3 dir = pendingTarget.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(dir.normalized);

            presentation?.PlayAttack(attack.id, 0);
        }

        protected virtual void ResolveAttackImpact()
        {
            AttackDefinition def = pendingAttack;
            Transform target = pendingTarget;
            pendingAttack = null;
            pendingTarget = null;

            if (def == null || target == null) return;

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            if (distance > attackRange + 0.75f) return;
            if (def.angle < 359f && distance > 0.001f &&
                Vector3.Angle(transform.forward, toTarget) > def.angle * 0.5f)
                return;

            IDamageable damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null)
                damageable = target.GetComponentInChildren<IDamageable>();
            if (damageable == null || !damageable.IsAlive) return;

            Vector3 hitPoint = target.position + Vector3.up * 0.8f;
            DamageService.DealDamage(gameObject, def, damageable, hitPoint, OutgoingDamageMultiplier);
            presentation?.SpawnVfx(def.id, hitPoint, transform.rotation);
        }

        public virtual void ReceiveDamage(DamageInfo info)
        {
            if (info == null || invulnerable || stats == null || !stats.IsAlive)
                return;

            stats.TakeDamage(info.finalDamage);
            poise += Mathf.Max(0f, info.poiseDamage);
            presentation?.PlayHit(info.attackId, info.hitPoint);

            if (!stats.IsAlive)
            {
                Die();
                return;
            }

            if (aggroOnDamage && info.source != null)
                SetAggroTarget(info.source.transform);

            if (maxPoise > 0f && poise >= maxPoise)
            {
                poise = 0f;
                staggerTimer = Mathf.Max(staggerTimer, staggerDuration);
                attackWindupActive = false;
                cooldown = Mathf.Max(cooldown, staggerDuration);
            }
        }

        /// <summary>玩家在招架窗口挡住攻击时调用：打断前摇并施加短暂硬直。</summary>
        public virtual void OnParried()
        {
            if (stats == null || !stats.IsAlive) return;
            attackWindupActive = false;
            pendingAttack = null;
            pendingTarget = null;
            staggerTimer = Mathf.Max(staggerTimer, staggerDuration * 1.5f);
            cooldown = Mathf.Max(cooldown, attackCooldown * 0.75f);
        }

        protected virtual void Die()
        {
            if (deathHandled) return;
            deathHandled = true;
            attackWindupActive = false;
            IsAggro = false;

            presentation?.PlayDeath();

            foreach (var col in GetComponentsInChildren<Collider>())
                col.enabled = false;

            dotStacks = 0;
            dotStatusId = "";

            if (autoGrantMemberBDrops && !string.IsNullOrEmpty(memberBDropTableId) &&
                GameManager.Instance != null)
                LootDropService.GrantToInventory(memberBDropTableId, BypassMemberBDropWeightLimit, true);

            Defeated?.Invoke(this);
        }
    }
}
