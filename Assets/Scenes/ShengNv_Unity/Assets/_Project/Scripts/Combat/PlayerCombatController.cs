using System.Collections.Generic;
using UnityEngine;
using ShengNv.Items;

namespace ShengNv
{
    /// <summary>
    /// 成员 C 的玩家战斗控制器（不接管移动，空格仍归基础 ThirdPersonController 跳跃）。
    /// 覆盖：普攻连段/技能/翻滚无敌帧/输入缓存/扇形多目标命中，以及可开关的格挡-招架占位窗口。
    /// 设计大纲 v3.3 明确"不做盾牌/格挡动作"，因此 enableGuard 默认关闭；
    /// 等成员 D 给出可用动画后把 enableGuard 勾上并替换 guardKey/招架时机即可，无需改结算路径。
    /// </summary>
    public class PlayerCombatController : MonoBehaviour
    {
        [Header("依赖（留空时自动查找）")]
        public MonoBehaviour statsBehaviour;
        public MonoBehaviour presentationBehaviour;

        [Header("攻击数据（留空则自动使用灰盒默认连段/技能）")]
        public AttackDefinition[] comboAttacks;
        public AttackDefinition skillAttack;

        [Header("输入（占位，后续可替换为 Input System）")]
        public KeyCode dodgeKey = KeyCode.Q;
        public KeyCode guardKey = KeyCode.F;

        [Header("翻滚")]
        public float dodgeStaminaCost = 20f;
        public float dodgeInvulnerableTime = 0.35f;
        public float dodgeCooldown = 0.35f;

        [Header("格挡/招架占位（默认关闭：工程暂未接入对应动画）")]
        public bool enableGuard = false;
        [Range(0f, 360f)] public float guardFrontAngle = 110f;
        public float parryWindow = 0.18f;
        [Range(0f, 1f)] public float blockDamageMultiplier = 0.35f;
        public float blockStaminaCost = 15f;
        public float parryStaminaCost = 10f;

        [Header("节奏")]
        public bool useAnimationEvents = false;
        [Tooltip("非动画事件模式：从按下攻击到命中判定的占位延迟（秒）。")]
        public float autoHitTime = 0.25f;
        public float attackTimeout = 1.2f;
        public float inputBufferTime = 0.25f;
        public float comboResetTime = 0.8f;
        [Tooltip("没有填写 comboAttacks/skillAttack 时，运行时生成灰盒默认数据。")]
        public bool autoCreateDefaultAttacks = true;
        [Tooltip("使用成员 B 当前装备武器的攻速、连段倍率、范围、破甲、削韧、被动与掉落品质数据来生成占位攻击；只接管自动生成的默认数据，不覆盖手填资产。")]
        public bool useMemberBWeaponProfile = true;

        private ICharacterStatsProvider stats;
        private ICombatPresentation presentation;

        private int comboIndex;
        private AttackDefinition currentAttack;
        private bool attacking;
        private bool hitWindowOpen;
        private bool hitDone;
        private float invulnerableTimer;
        private float attackTimer;
        private float dodgeCooldownTimer;
        private float bufferedAttackUntil = -1f;
        private float comboResetTimer;
        private bool guarding;
        private float guardStartedAt = -999f;
        private readonly HashSet<int> hitTargetsThisSwing = new HashSet<int>();
        private float baseAutoHitTime = 0.25f;
        private float baseAttackTimeout = 1.2f;
        private bool timingBaselineCaptured;
        private bool defaultsOwnedByController;
        private CharacterManager memberBCharacter;
        private string lastMemberBWeaponId = "";
        private int lastMemberBWeaponEnhance = -1;

        public bool IsInvulnerable => invulnerableTimer > 0f;
        public bool IsAttacking => attacking;
        public bool IsGuarding => guarding && enableGuard;
        public float InvulnerableRemaining => Mathf.Max(0f, invulnerableTimer);
        public AttackDefinition CurrentAttack => currentAttack;

        private void Awake()
        {
            if (!timingBaselineCaptured)
            {
                baseAutoHitTime = Mathf.Max(0.02f, autoHitTime);
                baseAttackTimeout = Mathf.Max(0.1f, attackTimeout);
                timingBaselineCaptured = true;
            }
            RebindServices();
        }

        private void OnDestroy()
        {
            if (memberBCharacter != null)
                memberBCharacter.StatsChanged -= HandleMemberBStatsChanged;
            memberBCharacter = null;
        }

        /// <summary>重新解析依赖；按需补齐默认攻击数据，不重置当前战斗状态。</summary>
        public void RebindServices()
        {
            stats = statsBehaviour as ICharacterStatsProvider;
            if (stats == null)
                stats = FindStats();

            presentation = presentationBehaviour as ICombatPresentation;
            if (presentation == null)
                presentation = CombatServices.PlayerPresentation;

            if (autoCreateDefaultAttacks)
            {
                if (comboAttacks == null || comboAttacks.Length == 0)
                {
                    comboAttacks = AttackDefinition.CreateDefaultPlayerCombo();
                    defaultsOwnedByController = true;
                }
                if (skillAttack == null)
                {
                    skillAttack = AttackDefinition.CreateDefaultPlayerSkill();
                    defaultsOwnedByController = true;
                }
            }
            TryBindMemberBWeaponProfile();
        }

        private void TryBindMemberBWeaponProfile()
        {
            if (!useMemberBWeaponProfile) return;
            GameManager gm = GameManager.Instance;
            CharacterManager cm = gm != null ? gm.Character : null;
            if (cm == null) return;

            if (memberBCharacter != cm)
            {
                if (memberBCharacter != null) memberBCharacter.StatsChanged -= HandleMemberBStatsChanged;
                memberBCharacter = cm;
                memberBCharacter.StatsChanged += HandleMemberBStatsChanged;
            }
            RefreshMemberBWeaponProfile(true);
        }

        private void HandleMemberBStatsChanged()
        {
            RefreshMemberBWeaponProfile(false);
        }

        /// <summary>
        /// 成员 B 穿脱武器后，把 WeaponDef 的 attackSpeed / combo1..3 / range / armorPen / stagger / passiveId
        /// 映射到 C 的临时 AttackDefinition。基础伤害仍来自 CharacterManager.Stats.attack，不在两处重复相加。
        /// 仅当攻击数据是 C 自动生成（defaultsOwnedByController）时覆盖；手填 comboAttacks/skillAttack 保持原样。
        /// </summary>
        public void RefreshMemberBWeaponProfile(bool force = false)
        {
            if (!useMemberBWeaponProfile || !defaultsOwnedByController) return;
            GameManager gm = GameManager.Instance;
            ItemInstance weaponItem = gm != null && gm.Equipment != null
                ? gm.Equipment.Get(EquipSlot.Weapon)
                : null;
            WeaponDef weapon = weaponItem != null ? ItemView.Weapon(weaponItem.defId) : null;
            string weaponId = weaponItem != null ? weaponItem.defId : "";
            int enhance = weaponItem != null ? weaponItem.enhanceLevel : 0;
            if (!force && weaponId == lastMemberBWeaponId && enhance == lastMemberBWeaponEnhance) return;
            lastMemberBWeaponId = weaponId;
            lastMemberBWeaponEnhance = enhance;

            if (weapon == null)
            {
                comboAttacks = AttackDefinition.CreateDefaultPlayerCombo();
                skillAttack = AttackDefinition.CreateDefaultPlayerSkill();
                autoHitTime = baseAutoHitTime;
                attackTimeout = baseAttackTimeout;
                return;
            }

            float normalizedSpeed = Mathf.Clamp(Mathf.Max(0.1f, weapon.attackSpeed) / 1.4f, 0.2f, 3f);
            autoHitTime = Mathf.Max(0.05f, baseAutoHitTime / normalizedSpeed);
            attackTimeout = Mathf.Max(autoHitTime + 0.1f, baseAttackTimeout / normalizedSpeed);

            AttackDefinition[] combo = AttackDefinition.CreateDefaultPlayerCombo();
            float[] coefficients = { weapon.combo1, weapon.combo2, weapon.combo3 };
            for (int i = 0; i < combo.Length; i++)
            {
                float coef = i < coefficients.Length ? coefficients[i] : 1f;
                combo[i].damageMultiplier = Mathf.Max(0.05f, coef);
                combo[i].range = Mathf.Max(0.8f, weapon.range);
                combo[i].poiseDamage = Mathf.Max(1f, weapon.stagger * 10f);
                combo[i].armorPen = Mathf.Clamp01(weapon.armorPen);
                combo[i].passiveStatusId = NormalizePassive(weapon.passiveId);
                combo[i].displayName = weapon.name + " · " + (i + 1);
            }

            AttackDefinition skill = AttackDefinition.CreateDefaultPlayerSkill();
            skill.damageMultiplier = Mathf.Max(1f, weapon.combo3) * 1.15f;
            skill.range = Mathf.Max(2.5f, weapon.range + 0.5f);
            skill.poiseDamage = Mathf.Max(1f, weapon.stagger * 16f);
            skill.armorPen = Mathf.Clamp01(weapon.armorPen);
            skill.passiveStatusId = NormalizePassive(weapon.passiveId);
            skill.displayName = weapon.name + " · 旗帜技能";
            comboAttacks = combo;
            skillAttack = skill;
        }

        private static string NormalizePassive(string passiveId)
        {
            return string.IsNullOrEmpty(passiveId) || passiveId == "-" ? "" : passiveId;
        }

        private ICharacterStatsProvider FindStats()
        {
            foreach (var mb in GetComponentsInParent<MonoBehaviour>())
            {
                if (mb is ICharacterStatsProvider s)
                    return s;
            }
            return null;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (invulnerableTimer > 0f) invulnerableTimer -= dt;
            if (dodgeCooldownTimer > 0f) dodgeCooldownTimer -= dt;

            if (stats == null || !stats.IsAlive)
            {
                guarding = false;
                return;
            }

            if (comboResetTimer > 0f && !attacking)
            {
                comboResetTimer -= dt;
                if (comboResetTimer <= 0f) comboIndex = 0;
            }

            if (enableGuard && !attacking && Input.GetKey(guardKey))
            {
                if (!guarding)
                {
                    guarding = true;
                    guardStartedAt = Time.time;
                }
            }
            else
            {
                guarding = false;
            }

            if (Input.GetKeyDown(dodgeKey))
                TryDodge();

            if (Input.GetMouseButtonDown(0))
                bufferedAttackUntil = Time.time + Mathf.Max(0.01f, inputBufferTime);

            if (Input.GetMouseButtonDown(1) && !attacking)
                TrySkill();

            if (!attacking && bufferedAttackUntil >= 0f && Time.time <= bufferedAttackUntil)
            {
                bufferedAttackUntil = -1f;
                TryAttack();
            }

            if (attacking && currentAttack != null)
            {
                attackTimer += dt;

                if (!useAnimationEvents && !hitDone && attackTimer >= autoHitTime)
                {
                    hitDone = true;
                    PerformHit(currentAttack);
                }

                if (useAnimationEvents && hitWindowOpen && !hitDone)
                {
                    hitDone = true;
                    PerformHit(currentAttack);
                }

                if (attackTimer >= attackTimeout)
                    AnimEvent_AttackEnd();
            }
        }

        private void TryAttack()
        {
            if (attacking || comboAttacks == null || comboAttacks.Length == 0)
                return;

            int safeIndex = ((comboIndex % comboAttacks.Length) + comboAttacks.Length) % comboAttacks.Length;
            AttackDefinition def = comboAttacks[safeIndex];
            if (def == null) return;
            if (!stats.ConsumeStamina(def.staminaCost)) return;

            currentAttack = def;
            attacking = true;
            hitWindowOpen = false;
            hitDone = false;
            attackTimer = 0f;
            comboResetTimer = 0f;
            guarding = false;
            hitTargetsThisSwing.Clear();

            presentation?.PlayAttack(def.id, safeIndex);
            presentation?.SetBannerStance(IsBannerAttack(def.id));
            comboIndex = (safeIndex + 1) % comboAttacks.Length;
        }

        private void TrySkill()
        {
            if (attacking || skillAttack == null) return;
            if (!stats.ConsumeStamina(skillAttack.staminaCost)) return;

            currentAttack = skillAttack;
            attacking = true;
            hitWindowOpen = false;
            hitDone = false;
            attackTimer = 0f;
            comboResetTimer = 0f;
            guarding = false;
            hitTargetsThisSwing.Clear();

            presentation?.PlaySkill(skillAttack.id);
            presentation?.SetBannerStance(true);
        }

        private void TryDodge()
        {
            if (dodgeCooldownTimer > 0f || invulnerableTimer > 0f) return;
            if (!stats.ConsumeStamina(dodgeStaminaCost)) return;

            if (attacking) CancelCurrentAttack();
            invulnerableTimer = Mathf.Max(invulnerableTimer, dodgeInvulnerableTime);
            dodgeCooldownTimer = Mathf.Max(0.01f, dodgeCooldown);
            guarding = false;
            bufferedAttackUntil = -1f;
            presentation?.PlayDodge();
        }

        private static bool IsBannerAttack(AttackId id)
        {
            return id == AttackId.BannerThrust || id == AttackId.BannerSweep || id == AttackId.BannerSkill;
        }

        private void PerformHit(AttackDefinition def)
        {
            if (def == null || stats == null) return;

            hitTargetsThisSwing.Clear();
            int mask = def.hitMask.value != 0 ? def.hitMask.value : ~0;
            Collider[] hits = Physics.OverlapSphere(transform.position, def.range, mask);
            int maxTargets = Mathf.Max(1, def.maxTargets);
            int landed = 0;

            foreach (var col in hits)
            {
                if (col == null) continue;
                IDamageable target = col.GetComponentInParent<IDamageable>();
                if (target == null || !target.IsAlive) continue;
                if (target.Team == stats.Team) continue;
                if (target.Stats == stats) continue;

                Component targetComponent = target as Component;
                Renderer targetRenderer = targetComponent != null
                    ? targetComponent.GetComponentInChildren<Renderer>()
                    : null;
                Vector3 targetPoint = targetRenderer != null ? targetRenderer.bounds.center : col.bounds.center;
                Vector3 toTarget = targetPoint - transform.position;
                toTarget.y = 0f;
                if (def.angle < 359f && toTarget.sqrMagnitude > 0.001f &&
                    Vector3.Angle(transform.forward, toTarget) > def.angle * 0.5f)
                    continue;

                int rootId = targetComponent != null
                    ? targetComponent.transform.root.GetInstanceID()
                    : target.GetHashCode();
                if (!hitTargetsThisSwing.Add(rootId)) continue;

                Vector3 point = col.ClosestPoint(transform.position + Vector3.up * 0.9f);
                if (point == Vector3.zero) point = targetPoint;
                DamageResult hitResult = DamageService.DealDamage(gameObject, def, target, point);
                presentation?.SpawnVfx(def.id, point, transform.rotation);
                if (!hitResult.killed && !string.IsNullOrEmpty(def.passiveStatusId))
                {
                    EnemyController enemy = targetComponent != null
                        ? targetComponent.GetComponentInParent<EnemyController>()
                        : null;
                    if (enemy != null && enemy.IsAlive)
                        enemy.ApplyStatus(def.passiveStatusId);
                }

                landed++;
                if (landed >= maxTargets) break;
            }
        }

        /// <summary>
        /// 由 PlayerDamageReceiver 在实际扣血前调用。返回 Evaded/Parried 时不扣血；
        /// 返回 Blocked 时 info.finalDamage 已被削减；返回 Hit 则按原伤害结算。
        /// </summary>
        public HitMitigation EvaluateIncomingHit(DamageInfo info)
        {
            if (IsInvulnerable) return HitMitigation.Evaded;
            if (info == null || !info.blockable || !enableGuard ||
                !guarding || stats == null || !stats.IsAlive || info.source == null)
                return HitMitigation.Hit;

            Vector3 toSource = info.source.transform.position - transform.position;
            toSource.y = 0f;
            if (toSource.sqrMagnitude > 0.001f &&
                Vector3.Angle(transform.forward, toSource) > guardFrontAngle * 0.5f)
                return HitMitigation.Hit;

            if (info.parryable &&
                Time.time - guardStartedAt <= Mathf.Max(0f, parryWindow) &&
                stats.ConsumeStamina(parryStaminaCost))
            {
                return HitMitigation.Parried;
            }

            if (stats.ConsumeStamina(blockStaminaCost))
            {
                info.finalDamage = Mathf.Max(0f, info.finalDamage * Mathf.Clamp01(blockDamageMultiplier));
                return HitMitigation.Blocked;
            }

            guarding = false;
            return HitMitigation.Hit;
        }

        public void ResetCombatState()
        {
            CancelCurrentAttack();
            invulnerableTimer = 0f;
            dodgeCooldownTimer = 0f;
            guardStartedAt = -999f;
            guarding = false;
            comboIndex = 0;
        }

        private void CancelCurrentAttack()
        {
            attacking = false;
            hitWindowOpen = false;
            hitDone = false;
            attackTimer = 0f;
            currentAttack = null;
            ResetComboWindow();
            presentation?.SetBannerStance(false);
        }

        private void ResetComboWindow()
        {
            comboResetTimer = Mathf.Max(0.05f, comboResetTime);
        }

        public void AnimEvent_HitWindowOpen()
        {
            if (!attacking) return;
            hitWindowOpen = true;
            hitDone = false;
        }

        public void AnimEvent_HitWindowClose()
        {
            hitWindowOpen = false;
        }

        public void AnimEvent_AttackEnd()
        {
            attacking = false;
            hitWindowOpen = false;
            hitDone = false;
            currentAttack = null;
            attackTimer = 0f;
            ResetComboWindow();
            presentation?.SetBannerStance(false);
        }
    }
}
