# 圣女：灰烬天阶 — 成员 C（战斗系统与关卡流程）动作包导出说明

导出时间：2026-12-28（第六轮：闪避接跑 + 原版旗帜/剑贴图 + E 键可选拾取；已含第五轮真实奔跑、第四轮接口式奔跑/怪物死亡模型消失、第三轮接口式普攻三连/普攻不耗耐力、第二轮玩家战斗精简与仇恨脱战修复）　引擎：Unity 2022.3.62f3c1（Built-in RP）

> **第六轮及贴图同步（最新，2026-12-28 晚；覆盖下方第五轮说明中的旧行为）**
> 1. **闪避接跑（瞬步接跑）**：新增 `Assets/_Project/Resources/Animations/Saint/黑圣女_D01_瞬步接跑_60fps.fbx`（GUID `8dc5060b12fc2454fad174811348912c`）。`SaintRunAnimationAdapter` 在奔跑中闪避时切到 `D01_Dash_RunOut` 本体 + `D01_Dash_RunOut_Banner`（0.3833s），末帧与 `C01_Run` 的 0.3833s 相位匹配（实测最大角度差 0.428°、位置差 0.000006），闪避结束后无缝回到 C01 循环；奔跑中普攻仍临时切回 VRM 程序化，结束后仍在奔跑则自动回真实奔跑；D01 缺失时告警并回退 VRM 程序化闪避，`useRealRunAnimation=false` 仍整体关闭，停止奔跑恢复 VRM 与 `SaintActionAnimator`。
> 2. **旗帜/剑贴图修复**：新增 `Assets/_Project/Art/Models/Saint/Textures/banner_atlas.png`（1920×1280，用户提供）、`wp_sword_base.png`（1024×1024，用户提供）、`wp_sword_normal.png`（512×512，NormalMap，用户提供）。重导入两个 FBX 后：`Banner_Atlas._MainTex`、4 个 `wp_sword` 材质的 `_MainTex`，以及 `mt_wp_sword_bud.001` / `mt_wp_sword_purple.001` 的 `_BumpMap` 均已绑定；旗帜与剑均不再是白模。
> 3. **打怪掉落改为 E 键可选拾取**：`EnemyController.autoGrantMemberBDrops` 默认由 true 改为 false；死亡时 `LootDropService.SpawnPickup` 在尸体位置生成独立的 `Interaction/LootPickup.cs` 世界光球，靠近显示 `[E] 拾取：…`，按 E 才放进成员 B 背包；不按走开留在原地，超重拒绝并保留，清负重后可再取。新增 `dropPickupInteractRadius`（默认 3.2）；旧自动入包保留为显式 `autoGrantMemberBDrops=true`。`EncounterDirector.clearRewardDropTableId` 清场额外奖励未改。`LootDropService` 新增 `GrantDefIdsToInventory` 与 `SpawnPickup`。
> 4. **未改 D 脚本**：`SaintActionAnimator.cs`、`SaintActionPoses.cs`、`SaintActionFeedbackAdapter.cs` 与改动前逐字节一致（SHA-256 已核对）；未改场景、Prefab。
> 5. **验证**：Unity 2022.3 批处理编译 0 error；状态机/接缝验证 0 失败；拾取（不自动入包、E 才入包、超重保留、显式旧开关）验证 0 失败；`ALL_SWORD_TEXTURES_BOUND=True`。验证记录在工作区 `验证记录/奔跑与拾取/`。
> 6. **本交付包（61 个 GUID 条目）**：38 个 C# 脚本 + 2 个 FBX（C01_Run、D01 瞬步接跑）+ 3 张 PNG（banner_atlas、wp_sword_base、wp_sword_normal）+ 18 个目录 `.meta`，共 43 个文件 + 18 个目录。相对第五轮旧包：更新 5 个条目（`SaintRunAnimationAdapter.cs`、`LootDropService.cs`、`EnemyController.cs`、`GameCombatBootstrap.cs`、C01 FBX 的 `.meta`），新增 10 个条目（`LootPickup.cs`、`Scripts/Interaction` 目录、`黑圣女_D01_瞬步接跑_60fps.fbx`、3 张 PNG、4 个 Art 目录 `.meta`）。包内每个文件与当前 SVT0023 工程逐字节一致；第五轮旧包/README 备份在工作区 `验证记录/交付同步_第五轮备份/`。


> **第五轮（历史）增量（部分行为已被上方第六轮覆盖）**：按最新提供的 `黑圣女_C01_Run_旗帜随风.fbx` 正式把接口式奔跑接到真实模型动作上，其他规则与 D 的既有脚本全部保持不变：
> 1. **奔跑 FBX 已导入工程并可运行时加载**：`Assets/_Project/Resources/Animations/Saint/黑圣女_C01_Run_旗帜随风.fbx`（与桌面源文件逐字节一致，GUID `ae085d6427c81894386ca9fe356dbafa`）。模型含完整黑圣女网格、剑/旗（`wp_banner`）和两段 1.0s / 60fps 的循环 clip：`CharaKit_Weights_4e079423_Rig|C01_Run`（本体）与 `BannerRig|C01_Run_Banner`（旗帜随风骨链）。
> 2. **新增 `Presentation/SaintRunAnimationAdapter.cs`，实现 `IRunActionHandler`**：`GameCombatBootstrap` 自动把它挂到 Player 并注册为 `ThirdPersonController.runHandlerBehaviour`（留空自动查找）。奔跑且没有普攻/闪避时：暂停 D 的 `SaintActionAnimator` → 隐藏原 VRM → 显示 FBX 奔跑模型，并在每帧用 `AnimationClip.SampleAnimation` 同时采样「本体 C01_Run + 旗帜 C01_Run_Banner」两段 clip（`Mathf.Repeat` 无缝循环，`playbackSpeed` 默认 1）。停止奔跑后隐藏 FBX、恢复 VRM 与程序化动画。
> 3. **动作优先级/容错**：奔跑中触发普攻或闪避时临时切回原 VRM + 程序化动作（不覆盖既有攻击/闪避表现）；动作结束且仍在奔跑时再切回 FBX 奔跑。`useRealRunAnimation=false` 可关闭真实奔跑回退旧程序化动画；资源缺失只告警一次并自动回退，不空引用。FBX 的预览 Camera/AudioListener/Light/Collider 都会在实例上禁用，不影响正式场景。
> 4. **位移仍由 C 的 CharacterController 按 `runSpeed` 驱动**：该 FBX 为原地 in-place run loop，没有根位移；D 的 `SaintActionAnimator.cs`、`SaintActionPoses.cs`、`SaintActionFeedbackAdapter.cs` 均未改。
> 验证：Unity 2022.3.62f3c1 批处理编译主工程 **0 error**（仅未改动成员 A `AreaPrefabBuilder.cs:231` 原 CS0219 warning）；隔离副本 Play Mode 分别从 `01_Hell` 与 `Boot` 启动各 **4/4 通过、0 条 Error/Exception/Assert**（适配器自动接线/两段 clip 加载；真实 FBX 模型中 hips 与 flag_03 骨随 clip 实际变化并跨 1s 循环；攻击/闪避优先级与恢复；旧战斗/耐力回归），并用渲染截图核对了 FBX 奔跑模型、旗帜与 VRM 的切换。重新打包的 `.unitypackage` 已在隔离副本实际导入并编译成功，包内 37 个脚本 + 1 个 FBX 与工程逐字节一致。
> 改动边界：本轮新增 1 个 C 脚本（`Presentation/SaintRunAnimationAdapter.cs`）、1 个 FBX 与自动 `.meta`/Resources 目录 meta；既有源码只改 `Bootstrap/GameCombatBootstrap.cs`；工程 Assets 由 1086 → 1093 个文件（+7），其余文件逐字节未变。未改 D 脚本、场景、Prefab、成员 B 配置或任何既有美术资源。

## 一、本轮变更摘要（先看这里）

### 1. 玩家战斗精简（`Combat/PlayerCombatController.cs`）

**保留并实测的六项**

| 项目 | 本版行为 |
|---|---|
| 接口式普攻三连 | 鼠标左键 / `TryAttack()`：`Sword1 → Sword2 → BannerSweep` 循环；命中/时长/攻速/倍率/范围/破甲/削韧/被动全部读取成员 B 当前武器档（`WeaponDef`）与 `CharacterManager.Stats`。每段起手/结束通过 `IAttackActionHandler` 通知 D（与 `AttackStarted/AttackEnded/AttackInterrupted` 共用 `actionId`）；**不消耗耐力**，0 耐力也可出招 |
| 输入缓存 | 攻击中按下左键会缓存到本次动作结束；`inputBufferTime=0.3s`，缓存有效期自动覆盖当前动作或闪避的剩余时长；动作结束后自动接下一段 |
| 命中后提前连段 | `allowComboEarlyChain=true`、`comboCancelAfterHit`（长剑约 0.55s）：当前段命中判定后若已有缓存输入，可提前结束收招接下一段，不必等整段 `attackTimeout`；未命中判定的前摇阶段不会提前取消 |
| 破防锁定 | **保留为敌人侧机制**：敌人被削韧打满 `maxPoise` 后取消当前前摇（`AttackInterrupted`，`label="stagger"`）并在 `staggerDuration`（默认约 0.35s，可配）内锁住行动，发布 `Staggered(label="poise")`，锁定期结束后才能再次起手；同时保留 `pas_stun` 的控制打断 |
| 耐力消耗（仅闪避） | 普攻完全不检查/不扣除 `CombatStats.Stamina`（默认三连 `staminaCost` 置 0；字段仅数据/序列化兼容保留，不再读取），也不再发布 `ActionRejected(stamina:attack)`；只有闪避 `dodgeStaminaCost=20` 从 `CombatStats.Stamina` 实扣，不足时 `TryDodge` 返回 false 并发布 `ActionRejected(label="stamina:dodge")`、不给 i-frame；耐力回复仍按 B 的规则 |
| 实际伤害/击杀结果回传 | `DamageService → IDamageCalculator → IDamageable`；`DamageResult.finalDamage/killed/mitigation` 与 `AttackHit/DamageTaken/Died` 的 `value/critical/killingBlow` 以受击方真实扣血/死亡为准；无敌帧挡下的攻击返回 `finalDamage=0`、`killed=false`、`mitigation=Evaded` |

**按最新要求删去的部分**

| 删去项 | 代码/接口现状 |
|---|---|
| 旗帜技能 | 玩家控制器不再有 `TrySkill()`、`skillAttack`、技能默认数据、右键输入与 `SkillStarted` 发布；只保留 `ICombatPresentation.PlaySkill(AttackId)` 旧签名和 `AttackDefinition.CreateDefaultPlayerSkill()` 旧数据工厂以免破坏既有接口（工程内已无调用） |
| 格挡/招架 | 玩家控制器不再有 `enableGuard/guardKey/guardStartedAt/guardRebuildLocked/guardBrokenUntil/parryWindow/blockDamageMultiplier/blockStaminaCost/parryStaminaCost/guardBreakLockout`、F 输入、格挡姿态与破防锁定状态；`EvaluateIncomingHit(info)` 只剩“无敌帧返回 Evaded，否则 Hit” |
| 真实翻滚位移 | `dodgeDistance`、位移曲线与 `CharacterController.Move/transform.position` 位移已全部删去；`TryDodge()` 只负责耐力、动作锁、无敌帧、方向提示与接口通知；C 不再移动角色 |
| 旧枚举/旧接口 | `SkillStarted/GuardStarted/GuardEnded/GuardBroken/DamageBlocked/DamageParried` 等枚举值与 `HitMitigation.Blocked/Parried` 只保留编号与兼容用途，本版玩家战斗不会发布；`IsGuarding` 保留为永远 false 的只读属性，**仅用于让成员 D 现有 `SaintActionAnimator.cs` 的 `combat.IsGuarding` 引用继续编译** |

> **闪避（Q）仍是接口占位**：默认 `dodgeStaminaCost=20`、`dodgeInvulnerableTime=0.35s`、`dodgeDuration=0.4s`、`dodgeCooldown=0.35s`。按下后实扣耐力（第三轮起这是玩家侧唯一消耗耐力的动作）、取消当前普攻、进入动作锁并在 0.35s 内无敌，发布 `DodgeStarted/DodgeEnded` 并通知 `IDodgeActionHandler`；**角色原地不动**，真实位移/根运动/闪避动画由成员 D 后续接入（见第五节）。
>
> **普攻（鼠标左键 / `TryAttack()`）现在是接口式三连**：每段起手/结束通知 `IAttackActionHandler`（`attackHandlerBehaviour`，留空自动查找）并发布同一 `actionId` 的 `AttackStarted/AttackHit/AttackEnded/AttackInterrupted`；C 仍做输入缓存、命中后提前连段、命中判定与真实伤害结算，D 用 `AttackAction` 接正式动画/刀光/音效（见第五节第 2 小节）。

### 2. 接口式奔跑 + 真实奔跑动作对接（第四轮接口 / 第五轮正式资源）

| 项目 | 本版行为 |
|---|---|
| 按键与状态 | 移动中按住 `Shift`（`runKey=LeftShift`）进入；松开 Shift 或停止移动自动结束。`IsRunning` 只读；`TryRun()` / `TryRun(Vector3 direction)`、`StopRun(reason)` 公开供 UI/测试调用；已在奔跑或 `CharacterController` 不可用时 `TryRun` 返回 false，`StopRun` 幂等。 |
| D 接口 | `IRunActionHandler`：`OnRunStarted(RunAction)` / `OnRunEnded(RunAction, CombatActionEndReason)`；在 `runHandlerBehaviour` 指定实现组件，留空自动在 Player 及父级查找；运行时替换后调用 `RebindRunHandler()`。回调异常会被隔离记录，不影响移动。 |
| 数据 | `RunAction { actionId, origin, direction, speed, elapsedTime }`：`origin` 固定为起手位置；`direction` 为水平方向（奔跑中随移动输入更新）；`speed=runSpeed`；`elapsedTime` 起手为 0，结束快照为实际时长；`RunDirection / RunElapsed` 可读实时值。 |
| 事件 | `CombatFeedbackType.RunStarted=26` / `RunEnded=27`（追加在 `BossLeashed=25` 之后，旧编号未变）：`source=玩家`、`actionId` 与 handler 共用、`direction`、`hitPoint=origin`、`value=runSpeed`、`duration` 起手为 0/结束为 `elapsedTime`，`label` 起手 `interface`、结束 `reason.ToString()`。奔跑的 `actionId` 独立递增。 |
| 结束原因 | `Completed`（松开 Shift / 停止移动）、`Interrupted`（背包打开、组件禁用：死亡、结局/过场等）、`Reset`（`Respawn()` 回检查点）。外部直接 `TryRun()` 启动的奔跑不会被 Shift 未按下自动结束，需 `StopRun`。 |
| 真实动作对接（第五轮） | 新增 `SaintRunAnimationAdapter`（实现 `IRunActionHandler`），由 `GameCombatBootstrap.EnsureSaintActionPresentation` 自动挂到 Player。其 `runModelResourcePath` 默认 `Animations/Saint/黑圣女_C01_Run_旗帜随风`（Resources 相对路径）；`IsReady`、`RunClipCount=2`、`IsShowingRealRun`、`RunVisualInstance`、`RunClock` 可读；`useRealRunAnimation=false` 可关闭并回退原程序化动画；`playbackSpeed` 调播放速度。接口事件本身（`RunStarted/RunEnded`、handler 回调）保持第四轮行为，本轮只新增真实视觉驱动。 |
| 动作优先级 | 奔跑且 `PlayerCombatController.IsAttacking==false && IsDodging==false` → 显示 FBX 奔跑（隐藏 VRM、暂停 `SaintActionAnimator`）；奔跑中一旦 `IsAttacking/IsDodging` → 立刻切回 VRM + 程序化动作；普攻/闪避结束且 `IsRunning` 仍为 true → 切回 FBX 奔跑；`StopRun`/移动组件禁用/死亡/背包/结局 → 恢复 VRM + 程序化待机/行走。攻击/闪避期间 `IsRunning` 与 `RunAction` 不会被强行取消。 |
| 位移归属 | **默认 `applyRunSpeedToController=true`：C 仍沿用原 `runSpeed`（默认 8）驱动 CharacterController**，`walkSpeed`（默认 5）/视角/跳跃/重力/回检查点等原移动规则不变；提供的 FBX 是原地 in-place loop，由 C 的位移配合真实奔跑动画，工作正常。注意：`applyRunSpeedToController=false` 仅取消 runSpeed 加速（仍会按 walkSpeed 执行 `cc.Move`），真正要把位移全部交给根运动还需停用/门控 ThirdPersonController 的原生移动，本轮未改。D 现有 `SaintActionAnimator` 读取的 `walkSpeed / runSpeed / CharacterController.velocity` 字段保持不变。 |

### 3. 怪物死亡模型消失（`Combat/EnemyController.cs`，第四轮新增）

| 项目 | 本版行为 |
|---|---|
| 默认行为 | `Die()` 在原有 `PlayDeath / 禁碰撞 / ClearDot / 发布 Died / 掉落 / Defeated` 之后继续执行死亡模型收尾：默认停用自身与全部子物体的 `Renderer`，再 `gameObject.SetActive(false)`，模型从场景消失，不再出现“死了还站着不动”的尸体。`hideModelOnDeath=true`、`deathModelHideDelay=0` 默认立即；`IsDeathModelHidden` 可读。 |
| 可调项 | `hideModelOnDeath=false` 保留旧行为（已死亡但模型可见）；`deathModelHideDelay>0` 通过协程延迟隐藏（`WaitForSeconds`，可给 D 后续死亡表演留时间）；公开 `HideDeathModel()` 可幂等调用。 |
| Boss 与流程 | 四个 Boss 继承同一 `Die()`，模型同样消失；`BossBase.Die()` 在 `base.Die()` 返回后仍继续执行奖励物件、旗标、`SaveCoordinator.SaveNow(true)`、隐藏 Boss 血条、`PlayBossOutro`、`CombatFeedback.BossDefeated` 与 `BossDefeated` 事件（实测守火者旗标/事件均正常）。`BossBase.CheckSessionDefeat` / `SceneStateApplier` 的读档隐藏逻辑不变。 |
| 波次/掉落/引用 | 隐藏顺序在 `Died / Defeated` 与奖励之后；`EncounterDirector.OnEnemyDefeated` 已先移除存活计数，清场/结算不受影响。对象只 `SetActive(false)` 不 `Destroy`，`EncounterDirector.ResetEncounter` 的 `spawnedObjects` 仍可正常清理，事件里的 `target` 引用仍在。 |

### 4. 仇恨切换/衰减、脱战回位重置修复（`EnemyController` 等）

用户实测“引动后不打死就一直跟”的根因与修复：

| 问题（改前） | 本版修复 |
|---|---|
| `EncounterDirector.SpawnWave` 对每个生成的敌人直接 `SetAggroTarget(player)`，一开波全组无论多远都强制仇恨 | 移除生成时的强制仇恨；波次生成后保持中立，由敌人每帧的 `aggroRange` 接近判定、实际受击（`ReceiveDamage`）或显式 `AddThreat/SetAggroTarget/ForceAggro` 建立仇恨。`test 09` 已验证生成瞬间 `IsAggro=false` |
| 脱战只看“敌人→玩家”距离 `disengageRange`；玩家围着敌人/在 16m 内边退边打时敌人永远跟着 | `disengageRange` 现在**同时**限制“被引离出生点 `homePosition` 的距离”；超过就 `BeginReturnHome()` 以 1.25×移速回位，抵达后重置。`test 07` 实测玩家始终在 10m 内拉扯，敌人被拉到离出生点 10m 后仍会脱战 |
| 原始仇恨衰减 0.25/s：初始 10 点要 40s；前摇/出招期间不衰减；伤害仇恨还按 1:1 叠加，体感几乎不生效 | 普通敌人 `threatDecayPerSecond` 默认改为 1/s（初始 10 点约 10s 衰减完）；**前摇/出招期间也持续衰减**；可继续在 Archetype/Inspector 调回 0（Boss 默认 0，原因见下） |
| 嘲讽 `ForceAggro` 的 `forcedUntil` 到期后，只有等衰减删掉表项才重选目标，常常会一直锁着嘲讽对象 | `TickThreatDecay` 每帧检查 `forcedUntil` 到期并重新按真实威胁值（含切换优势阈值）选目标；`test 07` 验证到期回到最高仇恨 A |
| 脱战后 `threats` 未在距离脱战路径清空，残留旧仇恨；Boss 回位只重置血量，不重置阶段/狂热/二阶段物件/血条 | `BeginReturnHome` 清空威胁表与强制仇恨；`ResetLeashState` 清除韧性/硬直/前摇/持续伤害并 `CombatStats.ResetVitals()`；新增 `OnLeashReset` 扩展点。Boss 为此重置 `FightStarted=false`、`currentPhase=0`、隐藏 Boss 血条并发布新增的 `BossLeashed`；Keeper 清零狂热/倍率，Angel 关闭 `secondPhaseObjects`，Bishop/Saint？ 成对处理（见下） |
| 回位后玩家只要还站在出生点附近，下一帧就按 proximity 再次引怪 → “回位→立刻再追”的死循环 | 脱战/回位时 `proximityAggroArmed=false`；玩家必须先离开 `aggroRange + 0.25m` 再进入，才允许再次按靠近自动开战。直接攻击/`AddThreat/SetAggroTarget/ForceAggro` 不受该迟滞限制。`test 07` 已验证“原地站着不重引、离开再回来会重引” |
| Boss 在等圣女？阶段若因威胁衰减脱战会把流程弄乱 | Boss 的 `threatDecayPerSecond=0`（不会因停手几秒被衰减脱战），但距离/离巢越界仍会脱战回位并完整重置。圣女？脱战后仍是主教锁血阶段的绑定 Boss：`BishopBoss` 在 `saintReengageRange`（默认 12m）内会再次 `StartBossFight()`，不会软锁（`test 10` 实测） |

补充：`EnemyController` 现提供 `IsProximityAggroArmed` 只读状态，`ResetLeashState` 重置后回到出生点附近；Boss 重新接战仍需玩家离开 `activationRange` 再回来（或直接造成伤害触发）。`BossLeashed=25` 保持原值（`RunStarted=26 / RunEnded=27` 追加在其后），旧枚举编号未变。

### 5. 新增/调整的 D 接口

- `CombatFeedback.cs` 新增 `RunAction` 结构、`IRunActionHandler` 接口与 `RunStarted=26 / RunEnded=27`（第四轮，接口式奔跑）、`AttackAction` / `IAttackActionHandler`（第三轮），以及第二轮已加入的 `DodgeAction`、`IDodgeActionHandler`、`BossLeashed=25`。
- `ThirdPersonController` 新增可选的 `runHandlerBehaviour`（实现 `IRunActionHandler`）、`runKey=LeftShift`、`applyRunSpeedToController=true`、`TryRun / StopRun / RebindRunHandler` 与只读状态（第四轮）；`PlayerCombatController` 已有可选的 `attackHandlerBehaviour`（`IAttackActionHandler`）与 `dodgeHandlerBehaviour`（`IDodgeActionHandler`），留空都会自动在 Player 及父级上查找；运行时赋值后调用各自 `RebindServices()`（奔跑为 `RebindRunHandler()`）。
- 第五轮新增 `Presentation/SaintRunAnimationAdapter.cs`（GUID `487d3641c25a3fc429a60d7703163ee4`，实现 `IRunActionHandler`）：`GameCombatBootstrap.EnsureSaintActionPresentation` 自动 `AddComponent` 并 `Rebind()`；由它把 `ThirdPersonController.runHandlerBehaviour` 指到自己，在奔跑时切换/采样本轮 FBX 的本体与旗帜两段 clip。`useRealRunAnimation=false` 可整体回退旧程序化动作，`playbackSpeed` 可调；`runModelResourcePath` 缺省 `Animations/Saint/黑圣女_C01_Run_旗帜随风`。
- 旧 `ICombatPresentation.PlayAttack()` / `PlayDodge()` 起手时仍会调用；`AttackStarted/AttackHit/AttackEnded/AttackInterrupted` 与 `IAttackActionHandler` 回调共用同一 `actionId`，`DodgeStarted/DodgeEnded` 与 `IDodgeActionHandler` 共用同一 `actionId`，`RunStarted/RunEnded` 与 `IRunActionHandler` 共用同一 `actionId`。旧三接口签名一个未改。
- `EnemyController` 新增 `hideModelOnDeath=true`、`deathModelHideDelay=0`、`IsDeathModelHidden` 与 `HideDeathModel()`（第四轮，怪物死亡模型消失）。

## 二、包里有什么

交付目录 `D:\黄梓镰 (动作）` 的正式文件：

| 文件 | 用途 |
|---|---|
| `ShengNvAction_UnityPackage.unitypackage` | 成员 C 的增量导入包：`Assets/_Project/Scripts` 下 Core/Save、Flow、Combat、Boss、Presentation、Bootstrap、Player 七个脚本目录，共 **37 个 C# 脚本**及对应 `.meta`、13 个目录 `.meta`，另有本轮正式对接的 **1 个奔跑 FBX**（`Resources/Animations/Saint/黑圣女_C01_Run_旗帜随风.fbx`）；共 **51 个 GUID 条目**（37 脚本 + 1 FBX + 13 目录） |
| `README_导出说明.md` | 本说明 |

脚本分工（新增 `SaintRunAnimationAdapter.cs` 1 个 → 共 37 个）：

| 目录 | 脚本数 | 职责 |
|---|---:|---|
| `Core/Save` | 5 | 会话/物品存档、v3 背包装备恢复、自动存档、可靠写盘 |
| `Flow` | 4 | 主线阶段状态机、目标文本、检查点/重试、终局选择与流程门禁 |
| `Combat` | 14 | 契约与事件总线、伤害/属性、玩家战斗、敌人 AI/仇恨、遭遇编排、Boss 基类、掉落、状态 |
| `Boss` | 4 | 守火者、主教、圣女？、审判天使四套专属 Boss |
| `Presentation` | 6 | 旧三接口灰盒占位、运行时灰盒 HUD、C→D 动作事件桥、第五轮真实奔跑动画适配器（`SaintRunAnimationAdapter.cs`） |
| `Bootstrap` | 3 | 自动引导、表现层发现与重绑定、A 场景占位→C 真实战斗的运行时接线（第五轮自动挂载/重绑真实奔跑适配器） |
| `Player` | 1 | `ThirdPersonController`：基础第三人称移动/视角/跳跃；本轮奔跑改为接口式并新增 `IRunActionHandler` 接入点 |

**本轮（第五轮）的代码/资源变化**：新增脚本 `Presentation/SaintRunAnimationAdapter.cs`（+meta，GUID `487d3641c25a3fc429a60d7703163ee4`）与 FBX `Resources/Animations/Saint/黑圣女_C01_Run_旗帜随风.fbx`（+meta，GUID `ae085d6427c81894386ca9fe356dbafa`），以及 `Resources` / `Animations` / `Saint` 三个目录 `.meta`（GUID `74d46ff907cafc645b3d0757b6050a86` / `965fedc2c4404934a936d85d79b28b44` / `3cc4d67b6c14dae4da59a3ef3fec0b18`）；既有源码只改 `Bootstrap/GameCombatBootstrap.cs`。工程 Assets 1086 → 1093 个文件（+7），其余文件（旧脚本/全部 `.meta`/场景/Prefab/配置/美术）逐字节未变。

**历史轮次改动仍保留**：第四轮的 `Player/ThirdPersonController.cs`、`Combat/CombatFeedback.cs`、`Combat/EnemyController.cs`、第三轮的 `Combat/CombatFeedback.cs` / `AttackDefinition.cs` / `PlayerCombatController.cs` 与第二轮 14 个脚本的改动都在包内（本轮未改）；`Player/ThirdPersonController.cs`（GUID `5aefa4ea4a114964280af485364c76f2`）与 `Player.meta`（GUID `9f661f62031857e4eb7c6d2efbafd757`）仍是第四轮收录的既有工程文件。

### 依赖要求

- 当前 `SVT0023` 工程已满足：成员 B 模块（`Assets/Configs`、`Assets/Items`、`Assets/Resources`）、成员 A 的三关场景/Prefab、成员 D 的 `Assets/_Project/Scripts/Animation/SaintActionAnimator.cs` 与 VRM 包。
- 第五轮起包内附带 `Assets/_Project/Resources/Animations/Saint/黑圣女_C01_Run_旗帜随风.fbx`；`GameCombatBootstrap` 自动将该 FBX 的模型与两段 clip 供 `SaintRunAnimationAdapter` 使用，不需要手工拖引用。
- Unity 2022.3.62f3c1，旧 Input Manager；不新增 UPM 包。
- 包不含 `Library/`、`Temp/`、`Logs/`、`.csproj/.sln`、场景、Prefab、其他美术或音频（第五轮仅附带必需的奔跑 FBX 和自动 `.meta`）。
- 若把包单独导入一个没有 D 的 `SaintActionAnimator` 的旧工程，会因 C 的动作桥直接引用该组件而缺类型；应先合并 D 的动画脚本/VRM 包。当前 `SVT0023` 不需要改。

## 三、导入与运行

1. 备份工程；用 Unity 2022.3.62f3c1 打开 `SVT0023`（或先确认 B/D 已有模块能编译）。
2. 导入 `ShengNvAction_UnityPackage.unitypackage` 并等待编译。已有文件按原 GUID 覆盖；第五轮新增了 `SaintRunAnimationAdapter.cs`、`Resources/Animations/Saint/黑圣女_C01_Run_旗帜随风.fbx` 及对应 `Resources/Animations/Saint` 目录 meta（详见第二节），导入后无需改场景/Prefab。
   > 小提示：Unity 批处理编译后若打开工程看到的是 "Untitled" 空场景，这是 `Library/LastSceneManagerSetup.txt` 的“上次打开场景”记录为空，不是地图或资源丢失；双击 `Assets/_Project/Scenes/01_Hell.unity`（或 `Boot.unity`）即可恢复地图。本机已恢复为启动即打开 `01_Hell`。
3. 打开 `Assets/_Project/Scenes/Boot.unity` 点 Play，点旧主菜单的「开始游戏」；也可以在 `01_Hell` 等关卡直接点 Play。
4. `GameCombatBootstrap` 会自动完成以下接线，**不需要手挂 C 组件或改场景**：
   - 常驻服务：`GameFlowDirector`、`SaveCoordinator`、`SceneStateApplier`、`PresentationSceneBinder`、`GameFlowBootBridge`、灰盒 HUD。
   - 玩家：`CombatStats`（读取 B 的 `CharacterManager.Stats` 并监听换装）、`PlayerCombatController`、`PlayerDamageReceiver`、`PlayerDeathHandler`。
   - 动作：若 Player 下有 VRM，自动补 `SaintActionAnimator` 和 `SaintActionFeedbackAdapter`；已有 D 的 `SaintActionAnimator` 则 `Rebind()` 后复用；再自动补 `SaintRunAnimationAdapter`（真实奔跑，实现 `IRunActionHandler`）并 `Rebind()`。
   - 真实奔跑：`ThirdPersonController` 的 `runHandlerBehaviour` 自动指向 `SaintRunAnimationAdapter`；奔跑时显示 FBX（本体 + 旗帜两段 clip），普攻/闪避期间切回 VRM 程序化动作，停止奔跑/死亡/禁用恢复 VRM。
   - 世界：A 的 35 个地狱敌人占位→12 组遭遇；39 个人间占位→10 组遭遇；Boss 占位→真实 Boss。读档后已清遭遇/已击败 Boss 不再生成。
5. 保存位置不变：`Application.persistentDataPath/sheng_nv_save_v1.json`（本机为 `%USERPROFILE%/AppData/LocalLow/DefaultCompany/SVT0023/`）。原 v1/v2/v3 存档结构兼容，v3 仍保留 B 背包/装备实例与词条。

### 键位

| 按键 | 行为 |
|---|---|
| **W/A/S/D / 鼠标 / 空格** | 沿用原 `ThirdPersonController` 移动/视角/跳跃（基础移动规则不变） |
| **Shift** | 接口式奔跑（第五轮已接真实 FBX）：移动中按住进入，松开 Shift / 停止移动结束；通知 `IRunActionHandler` 并发布同一 `actionId` 的 `RunStarted/RunEnded`；播放《黑圣女_C01_Run_旗帜随风》的本体 + 旗帜两段 clip（1.0s 循环），C 仍按 `runSpeed` 移动，详见第五节第 4 小节 |
| **鼠标左键** | 接口式普攻三连（`Sword1 → Sword2 → BannerSweep`）；支持输入缓存与命中后提前连段，不要求等整段超时；**不消耗耐力**，每段起手/结束通过 `IAttackActionHandler` 通知 D |
| **Q** | 闪避（接口占位 + 无敌帧；玩家侧唯一消耗耐力的动作）：消耗 20 耐力、取消当前普攻、进入 0.4s 动作锁；前 0.35s 无敌、可取消攻击；**C 不移动角色**，位移等 D 接入 `IDodgeActionHandler`；冷却 0.35s |
| **E** | 原 `SceneInteractable` 交互（拾取/对话/最终选择）；不再有旧 Boss「按 E 直接秒杀」入口 |
| **R** | 原 `ThirdPersonController` 回最近检查点 |
| **Esc** | 切换鼠标锁定；光标解锁或背包打开时 C 不接收鼠标战斗输入（防止点 UI 同时出招） |
| ~~鼠标右键~~ / ~~F~~ | **本版已移除**：右键不再释放技能，F 不再格挡/招架；灰盒 HUD 的按键提示已同步为「左键普攻三连　Q闪避（无敌帧）」 |

> D 现有 `SaintActionAnimator` 收到 `DodgeStarted` 仍会按旧程序化姿态播闪避姿势（这是 D 既有脚本的行为），但 C 不会做根位移；如不希望播姿态，可以不发送 `PlayDodge` 或在 D 侧等接入真实闪避时再处理。
> 旧主菜单没有继续按钮，C 的灰盒 HUD 在 Boot 追加了「继续游戏」占位；D 做正式 `IUIPresenter` 后灰盒层自动退出。

### 可关闭的自动接线开关（`GameCombatBootstrap` Inspector/运行后字段）

| 字段 | 默认 | 作用 |
|---|---|---|
| `autoAttachPlayerCombat` | true | 自动给 Player 补 C 战斗组件 |
| `preferMemberBPlayerStats` | true | 从 B 面板同步生命/攻防/暴击等 |
| `autoInstallRuntimeWorld` | true | 把 A 的占位升级为真实遭遇/Boss 并修正流程门 |
| `autoDriveSaintActionAnimator` | true | 自动挂 D 的 `SaintActionAnimator`、C 动作桥与 `SaintRunAnimationAdapter`（真实奔跑）；关闭时退回旧程序化动作 |
| `showGreyboxRuntimeHud` | true | D 正式 UI 未接入时显示灰盒 HUD |

全部关闭时退回旧的「需手工挂载 C 组件/调用旧接口」用法；旧脚本类名和保留字段不变。

## 四、成员 C 任务逐项落地对照

| 分工/设计要求 | 本版实现 |
|---|---|
| 玩家输入 | 旧 Input Manager；左键普攻可缓存到当前动作结束；Q 接口式闪避；Shift 接口式奔跑；背包/过场/鼠标解锁/指针在 UI 上时门禁；`CombatInputGate` 可被 D 的过场使用；`TryAttack/TryDodge/TryRun/StopRun` 公开供 UI/测试调用 |
| 格挡与盾牌招架 | **按 2026-12-27 最新要求已从玩家战斗删去**（原逻辑/字段/输入/姿态/旧事件均不再生效；枚举与 `IsGuarding=false` 兼容保留） |
| 闪避（原翻滚闪避） | **接口 + 无敌帧 + 动作锁 + 冷却 + 耐力**；C 不做位移、不做根运动。`TryDodge()` 发布 `DodgeStarted(hitTime=无敌时长,duration=总时长)/DodgeEnded`，通知 `IDodgeActionHandler`，并调用旧 `ICombatPresentation.PlayDodge()`；真实闪避位移/动画由 D 后续对接 |
| 接口式奔跑 + 真实动作 | 第四轮接口：`Shift + 移动输入` 经 `ThirdPersonController.TryRun` 进入；起手/结束调用 `IRunActionHandler.OnRunStarted/OnRunEnded` 并发布同 `actionId` 的 `RunStarted/RunEnded`。**第五轮正式对接**：`SaintRunAnimationAdapter` 自动绑定为 handler；奔跑时显示 FBX 奔跑模型并采样 `C01_Run` 本体 + `C01_Run_Banner` 旗帜两段 clip（1.0s 循环），普攻/闪避临时切回 VRM 程序化动作，之后恢复真实奔跑；C 继续按 `runSpeed` 移动 |
| 接口式普攻三连与技能释放 | 三连段循环并通过 `IAttackActionHandler`（`AttackAction`）通知 D；`allowComboEarlyChain` 在命中后按 `comboCancelAfterHit` 响应缓存输入；每招 `AttackDefinition` 可用 `hitTimeOverride/durationOverride` 覆盖长度；B 武器攻速缩放时长；**普攻不消耗耐力**（耐力只由 Q 闪避消耗）。**技能不再由玩家释放**（旧接口 `PlaySkill` 保留签名但工程内无调用） |
| 命中判定 | `OverlapSphere`+水平夹角+根对象去重+`maxTargets`；命中时清除本轮集合只在起手清一次，阻止重复事件重复结算；运行时生成的 A 视觉占位补实体 `CapsuleCollider` |
| 伤害与暴击结算 | 统一 `DamageService→IDamageCalculator→IDamageable`；暴击率/暴伤/破甲/防御/最低伤害/击杀回血；**`DamageResult.finalDamage/killed/mitigation` 以受击方实际结算结果为准**（无敌帧返回 Evaded/finalDamage0/killed=false；Boss 阶段锁血等仍按真实结果返回） |
| 敌人 AI 及仇恨 | 威胁表、初始仇恨/伤害仇恨/衰减（普通敌 1/s，Boss 0）、切换优势阈值（1.15 倍）、`ForceAggro` 嘲讽且到期重选最高仇恨、追击宽限；**脱战由玩家距离 + 离出生点距离（disengageRange）双条件触发**；回位重置生命/韧性/减益，回位后需离开警戒圈再进入才重新按靠近引怪；水平+高度容差、视线 Raycast；前摇→命中→收招；初始冷却抖动避免整波同帧出手；有 `NavMeshAgent` 时走寻路，否则灰盒直追 |
| 受击反馈和击杀流程 | `DamageTaken/AttackHit/Staggered/Died` 等事件带真实数值、暴击、击杀标记；`SaintActionFeedbackAdapter` 把 `DamageTaken` 转 `NotifyDamaged()`；死亡只结算一次，禁碰撞、发掉落、清状态；有 `Defeated/Died` 幂等；**第四轮起死亡默认 `HideDeathModel()`：停用 Renderer + `SetActive(false)` 根对象，模型不再留场**（`hideModelOnDeath=false` 可关闭） |
| 破防锁定（保留） | 敌人 `maxPoise` 被打满时取消当前前摇、`staggerTimer=staggerDuration` 锁住 UpdateAI 行动并发布 `AttackInterrupted(label="stagger")`/`Staggered(label="poise")`；锁定期不能起手/移动，结束后恢复；`pas_stun` 同样可硬直锁 |
| 强盗/雇佣兵/重甲骑士配置 | `EnemyArchetype.CreateBuiltin` 三个模板保留；映射 B 的 `mob_hell_wraith/mob_hell_tortured/mob_inquisitor`，数值以 B `CharacterTable` 为准；仍支持新建 Archetype 资产或手工 Prefab |
| 分波刷新 | `EncounterDirector`：A 的 `groupId/order` 自动分组；首波后等待清场再刷下一波；`waitForClear=false` 的并发增援也等全员击败才结算；空/无效波次禁止开战/发奖；Reset 先停旧对象避免旧敌漏计；读取 B ID/掉落。**生成时不再强制全体仇恨** |
| 遇敌触发与战后结算 | 玩家进入中心或任一刷新点范围自动触发（存活、无输入锁、timeScale 有效）；`WaveCleared/EncounterCleared/EncounterSettled` 事件 + UnityEvent；`EncounterSettlement` 记录击破数/波数/用时/额外奖励数；可配 `clearedFlag` 持久化已清（A 自动组已启用）；可选 `clearRewardDropTableId` |
| 章节 Boss 机制 | 四 Boss 真实可战；阶段阈值逐级通知；Boss 死亡幂等、已击败旗标/读档隐藏、不重复掉落；Boss 奖励仍按 B 掉落表保底入包。**新增脱战重置**：越过 disengageRange/离出生点越界 → 满血回位、阶段归 0、隐藏血条并发布 `BossLeashed`；Keeper 清狂热/倍率，Angel 关二阶段物件，Bishop/Saint？ 有防软锁的重新接战 |
| 主线/任务目标判定 | `GameFlowDirector` 阶段/Boss/印旗标/目标文本完整；目标变化 HUD toast；延迟一帧处理旗标副作用；`SubmitEndingChoice` 只接受焚天/止火且仅击败审判天使后；两个结局互斥；结局后锁战斗/移动/选择交互并隐藏选择 UI；`ContinueGame/StartNewGame` 清理锁和残留状态 |
| 剧情触发点与过场衔接 | 旧 `IStoryPresentation` 的 Boss 登场/退场、圣女？现身、主教真相、终局选择/结局全部保留；D 可用 `CombatFeedback` 的 `BossFightStarted/BossPhaseChanged/BossDefeated/BossSpecialGaugeChanged/BossLeashed` 驱动镜头、台词、阶段演出 |
| 检查点存档与失败重试 | v3 JSON（会话+旗标+收集+检查点+结局+B 背包装备）；自动存档内容指纹稳定（修复 B `Clone` 新 GUID 导致每秒重写）；原子写+`.bak` 恢复；新游戏清理 `.tmp/.bak`；`PlayerDeathHandler` 默认 1.05s 重试对齐 D 死亡动作 0.95s，死亡即停移动/清战斗状态，不重复落盘；Continue 恢复检查点位置/B 装备 |
| 与 B 共用伤害/防御接口 | `ICharacterStatsProvider/ICombatStatsDetails/IDamageCalculator/IDamageable` 保留并扩展实际结果；B 面板变化会刷新攻防/暴击/吸血/武器档；B 数据缺失才回退占位并打警告；B 掉落无效 itemId 会被拒绝而非生成幽灵物品 |
| 与 D 对齐动作时长/特效时机 | 第四轮新增 `IRunActionHandler` / `runHandlerBehaviour` / `RunAction` 与 `RunStarted/RunEnded`，第五轮新增 `SaintRunAnimationAdapter` 对接真实 FBX 奔跑（每帧 `SampleAnimation`，不修改 D 脚本）；第三轮新增 `IAttackActionHandler` / `attackHandlerBehaviour` / `AttackAction`（起手+结束同一 `actionId`、起手快照）；`AttackDefinition.hitTimeOverride/durationOverride`；每次动作带 `actionId/hitTime/duration/source/target/hitPoint/direction/actualDamage/critical/killingBlow` 发布；D 可订阅 `CombatFeedback.Published`、实现 `IAttackActionHandler`/`IDodgeActionHandler`/`IRunActionHandler` 或继续用旧接口；现有 `SaintActionAnimator` 已自动接到攻击、闪避、命中、受击、中断/结束（技能/格挡动作不再由 C 触发） |

### 流程门禁修正（只改运行时内存，不改 A 的资产）

A 原配置的三处矛盾由 `RuntimeCombatWorld.PatchFlowGates` 在进入关卡后修正（本版未改）：

| 对象 | 原条件 | 运行时修正 |
|---|---|---|
| `Portal_HellToMortal` | 只看 `boss_guardian` | 必须持有 `seal_hell`（地狱印）才能去人间 |
| `Item_seal_heaven` | 只看 `boss_saint`，可能提前拿印跳阶段 | 必须 `boss_bishop` 已击败（即圣女？先死、主教后死）才出现 |
| `Portal_MortalToCelestial` | 只看 `seal_heaven` | 必须 `gate_heaven_opened`（双印集齐后 `GameFlowDirector` 自动置位） |

### 四个 Boss（运行时把 A 的占位外观原地升级为真实 C 组件）

| 场景对象 | 真实组件 | 已实现机制 |
|---|---|---|
| `Boss_guardian` | `KeeperOfFireBoss` | B 基线 HP600/攻18/防4/韧200；每 5s 叠一层「赎罪计时」狂热（最多5层，每层伤害+8%、冷却-5%）；`BossSpecialGaugeChanged/PhaseChanged` 演出接口；Boss 掉落 `drop_boss_firekeeper`；**脱战重置清狂热/计时/倍率，满血回位后可重新开战** |
| `Boss_bishop` + `Boss_saint` | `BishopBoss` + `SaintQuestionBoss` | HP700→25%锁血175→激活圣女？HP800→圣女？按阶段增伤（每阶段+15%）→圣女？被击败→主教解除庇护并播真相对白→再次击败主教→`boss_bishop`；`saintBoss` 运行时装配，**DoT 不能绕过锁血，锁血时不能上/刷新状态**；读档能恢复「圣女已现身」或「圣女已击败」中间进度；**圣女？脱战回位满血重置后主教仍等待，玩家靠近到 12m 内会自动重新开战**；主教脱战则回位满血、阶段归0并隐藏 Boss 血条 |
| `Boss_angel` | `JudgementAngelBoss` | HP1200/攻24/防6/韧300；低于60%进入二阶段，`secondPhaseObjects` 才激活、伤害+20%；死亡后才开放终局选择；**脱战重置关闭二阶段物件、阶段归0、满血回位** |
| 全部 | `BossBase/EnemyController` | 接近 `activationRange` 触发；Boss 血条/阶段、进场/退场、存档、已击败隐藏、只结算一次；默认生成 `BossSpecial` 攻击定义；Boss 默认 `threatDecayPerSecond=0`（不按停手时间脱战），越界则按 `disengageRange` 脱战重置；重置/再次接战发出 `BossLeashed/BossFightStarted` |

### 当前 B 数据映射（A 场景占位 → B `CharacterTable.id`）

| A 的敌人占位 | B id | B 基线（HP/攻/防/韧） |
|---|---|---|
| `Mob_HellHusk_*`、`Mob_MortalWolf_*` | `mob_hell_wraith` | 45 / 8 / 0 / 20 |
| `Mob_AshCrawler_*` | `mob_hell_flame` | 35 / 10 / 0 / 15 |
| `Mob_MortalBoar_*` | `mob_hell_tortured` | 70 / 12 / 1 / 35 |
| `Mob_FallenSquire_*`、`Mob_NobleFootman_*`、`Mob_NobleCrossbow_*` | `mob_church_guard` | 60 / 11 / 2 / 30 |
| `Mob_CultFanatic_*` | `mob_believer` | 50 / 9 / 1 / 20 |
| 任意 `EnemyTier.Elite`（含 `Elite_HellWarden/FlamePriest/AlphaWolf/FallenKnight/NobleCaptain/CultInquisitor/CultPreacher`） | `mob_inquisitor` | 95 / 14 / 2 / 45，掉落 `drop_mob_elite` |
| `Boss_guardian / boss_bishop / boss_saint / boss_angel` | `boss_firekeeper / boss_bishop / boss_saint_q / boss_angel_judgment` | 600 / 700 / 800 / 1200 HP，配套 Boss 掉落表 |

- 敌人数值、掉落表、暴击率/暴伤/韧性、移动速度仍直接读 B 当前 `ConfigDb.Characters`；本表只是说明当前占位映射。
- 玩家最终面板读 B `CharacterManager.Stats`；武器数值读 `WeaponDef`，装备/强化变化通过 `StatsChanged` 刷新。初始长剑：攻20、普攻命中/整段 .25/1.2s、三连倍率 1/1/1.4、范围2.2；换战斧会变为 .35s、1.6倍、破甲0.10、`pas_bleed`。
- `pas_bleed`：最多3层，每秒每层3点，刷新时长；`pas_stun`：0.6s 硬直。DoT 走统一 `ReceiveDamage`，会受无敌/阶段锁血拦截。
- Boss 固定 6~7 件保底掉落走 B 的 `GameManager.Items.Roll→Inventory.TryAdd(ignoreWeight=true)`；普通怪掉落遵守 B 负重，超重会被拒绝。

## 五、给成员 D 的接口（旧三接口保持兼容）

### 1. 细粒度战斗事件总线（推荐）

`CombatFeedback.Published += Handler;`（`OnEnable` 订阅、`OnDisable` 取消）。每个 `CombatFeedbackEvent` 含：

- `type`：本版玩家/敌人实际会发布 `AttackStarted / AttackHit / AttackEnded / AttackInterrupted / DodgeStarted / DodgeEnded / RunStarted / RunEnded / DamageTaken / DamageEvaded / Staggered / Died / StatusApplied / AggroChanged / BossFightStarted / BossPhaseChanged / BossDefeated / BossLeashed / BossSpecialGaugeChanged / WaveCleared / EncounterSettled / ActionRejected`。第三轮起 `ActionRejected` 只来自闪避（`stamina:dodge`），普攻不再因耐力被拒绝。`SkillStarted / GuardStarted / GuardEnded / GuardBroken / DamageBlocked / DamageParried` 等**枚举值保留但本版玩家不发布**（旧编号未变）。
- `source`（动作发起者/伤害来源）与 `target`（受击者/被指向者；动作结束时可为空）
- `attack/attackId/actionId/comboIndex`；`hitPoint/direction`
- `hitTime`（起手→判定时间）与 `duration`（整段含收招）；**对闪避**：`hitTime` 是无敌时长、`duration` 是闪避总时长（动作锁），`direction` 是期望方向，`value` 是耐力消耗，`secondaryValue` 是冷却，`label` 起手为 `interface`、结束为结束原因；`DodgeStarted/DodgeEnded` 共用同一 `actionId`
- **对奔跑（第四轮）**：`RunStarted/RunEnded` 的 `actionId` 与 `IRunActionHandler` 共用，`direction` 为水平奔跑方向，`value` 是 `runSpeed`，`hitTime=0`，`duration` 起手为 0 / 结束为已奔跑时长，`hitPoint=origin`，`label` 起手 `interface` / 结束为结束原因；`RunStarted/RunEnded` 共用同一 `actionId`
- `value` 是实际扣血/击破数/阶段/层数/耐力等（按 type 解释）；`secondaryValue` 是预期伤害或总阶段数/冷却等
- `mitigation`（当前玩家侧只会是 `Hit` 或 `Evaded`）、`critical`、`killingBlow`、`label`（BossId/遭遇 Id/状态 id/`stamina:dodge` 等）

动作事件 `source=出招者`；受击事件 `target=受击者`、`source=攻击者`。`AttackHit` 是攻击方在世界中命中的事件，`DamageTaken/Evaded` 是被击方的防御结果事件，两者可配合做命中/闪避反馈。派发时已隔离单个订阅者异常，不影响主流程。

### 2. 接口式普攻三连：`IAttackActionHandler`（第三轮新增，推荐 D 的普攻动作接入点）

```csharp
// 新增在 CombatFeedback.cs 中
[Serializable]
public struct AttackAction
{
    public int actionId;             // 与 AttackStarted/AttackEnded/AttackInterrupted 共用
    public AttackId attackId;        // Sword1 / Sword2 / BannerSweep（或 comboAttacks 自定义）
    public AttackDefinition attack;  // 本次招式定义（倍率/范围/角度/被动/动画 trigger 等）
    public int comboIndex;           // 三连段索引 0..2
    public Vector3 origin;           // 起手时角色位置
    public Vector3 direction;        // 起手时朝向（forward）
    public Vector3 hitPoint;         // 起手时提示命中点（原点上方 1.1m）
    public float hitTime;            // 起手→命中判定时间（秒，B 武器攻速/覆写后）
    public float duration;           // 整段时长（秒，含收招）
    public float damageMultiplier;
    public float range;
    public float angle;
}

public interface IAttackActionHandler
{
    void OnAttackStarted(AttackAction action);
    void OnAttackEnded(AttackAction action, CombatActionEndReason reason);
}
```

接入方式：在 Player 上添加实现 `IAttackActionHandler` 的组件（例如正式普攻动画/根运动适配器），赋给 `PlayerCombatController.attackHandlerBehaviour`（或留空自动查找）；运行时替换后调用 `combat.RebindServices()`。C 在每段普攻起手后调用 `OnAttackStarted`，在结束时调用 `OnAttackEnded`：`reason=Completed` 对应 `AttackEnded`（整段时长结束/命中后提前连段/`AnimEvent_AttackEnd`），其它原因（`CancelledByDodge / OwnerDied / Reset / Watchdog`）对应 `AttackInterrupted`；起止的 `actionId` 相同，且与 `CombatFeedback` 事件一致。`AttackAction` 的起手快照会原样传到结束回调，D 可据此启动/收尾动画。命中那一下仍由 C 在 `hitTime` 做 `OverlapSphere` 判定并发布 `AttackHit`（含实际伤害/暴击/击杀结果）；D 也可以继续用 `useAnimationEvents=true` + 带流水号的 `AnimEvent_HitWindowOpen/AttackEnd(actionId)` 由正式动画事件决定时机。

**普攻不消耗耐力**：`TryAttack()`/`IAttackActionHandler` 不会调用 `ConsumeStamina`；耐力为 0 也能正常起手、连段、命中。`AttackDefinition.staminaCost` 仅保留字段以兼容旧数据/序列化，默认三连数据传 0，玩家控制器不读取它。只有 `TryDodge()` 扣 `dodgeStaminaCost`（默认 20）；不足时发布 `ActionRejected(label="stamina:dodge")` 并返回 false。

注意：现有的 `SaintActionFeedbackAdapter` 仍然只订阅 `CombatFeedback` 驱动 `SaintActionAnimator.PlayAttack(...)`（见下节），第三轮没有改 D 的脚本。如果你让同一对象同时实现 `IAttackActionHandler` 并在回调里调用 `PlayAttack`，请只保留其中一条通道，避免重复播放。未实现 handler 时旧事件 / 旧 `ICombatPresentation.PlayAttack()` 通道完全不受影响。

### 3. 接口式闪避：`IDodgeActionHandler`（推荐 D 的位移/动作层接入点）

```csharp
// 新增在 CombatFeedback.cs 中
public struct DodgeAction
{
    public int actionId;
    public Vector3 origin;
    public Vector3 direction;        // 输入/镜头解析出的期望方向，仅作提示
    public float invulnerableTime;  // 无敌帧时长
    public float duration;          // 闪避总时长 / 动作锁
    public float staminaCost;
    public float cooldown;
}

public interface IDodgeActionHandler
{
    void OnDodgeStarted(DodgeAction action);
    void OnDodgeEnded(DodgeAction action, CombatActionEndReason reason);
}
```

接入方式：在 Player 上添加一个实现 `IDodgeActionHandler` 的组件（例如负责根运动/角色位移的脚本），赋给 `PlayerCombatController.dodgeHandlerBehaviour`（或留空自动查找）；运行时替换后调用 `combat.RebindServices()`。`OnDodgeStarted` 里用 `direction/duration/invulnerableTime` 驱动真实闪避位移或根运动；`OnDodgeEnded` 里收尾（reason 通常 `Completed`，另有 `OwnerDied/Reset`）。**C 自身不会移动角色**：在 D 接入之前，Q 只会产生无敌帧/动作锁/事件，画面上的角色仍原地不动。未实现 handler 时仍可订阅 `DodgeStarted/DodgeEnded` 或旧 `ICombatPresentation.PlayDodge()`。

### 4. 接口式奔跑：`IRunActionHandler`（第四轮新增，D 的奔跑动作接入点）

```csharp
// 新增在 CombatFeedback.cs 中
[Serializable]
public struct RunAction
{
    public int actionId;       // 与 RunStarted/RunEnded 共用
    public Vector3 origin;     // 起手位置
    public Vector3 direction;  // 水平奔跑方向（奔跑中随输入更新）
    public float speed;        // ThirdPersonController.runSpeed
    public float elapsedTime;  // 起手 0，结束为实际奔跑时长
}

public interface IRunActionHandler
{
    void OnRunStarted(RunAction action);
    void OnRunEnded(RunAction action, CombatActionEndReason reason);
}
```

接入方式：在 Player 上添加实现 `IRunActionHandler` 的组件（例如正式奔跑动画/根运动适配器），赋给 `ThirdPersonController.runHandlerBehaviour`（或留空自动在 Player 及父级查找）；运行时替换后调用 `movement.RebindRunHandler()`。`Update` 在移动中按住 `Shift`（`runKey`，默认 `LeftShift`）会调用 `TryRun(move)`；松开 Shift/停止移动调用 `StopRun(Completed)`；`OnDisable`（死亡、结局/过场禁用组件）以 `Interrupted` 结束；背包打开也以 `Interrupted` 结束；`Respawn()` 以 `Reset` 结束。起止回调 `actionId` 相同，并与 `CombatFeedback.RunStarted/RunEnded` 一致。`TryRun()`/`StopRun(reason)` 也可由 UI/测试直接调用（外部 `TryRun()` 启动的奔跑不会被 Shift 未按下自动结束，需显式 `StopRun`）。

**第五轮正式实现：`SaintRunAnimationAdapter` 已实现本接口**（`Presentation/SaintRunAnimationAdapter.cs`，由 `GameCombatBootstrap` 自动挂载并注册为 `runHandlerBehaviour`）：

- **资源**：`Resources.Load` 同一路径得到 FBX 模型 prefab 与两段非 `__preview__` 的 `AnimationClip`（本体 `CharaKit_Weights_4e079423_Rig|C01_Run` 与旗帜 `BannerRig|C01_Run_Banner`，均 1.0s / 60fps）。模型实例挂在 VRM 同父级（Player 下），复制 VRM `Visual` 的 localPosition/localRotation/localScale；FBX 自带的预览 Camera、AudioListener、Light、Collider、Animator 在实例上禁用。
- **显示/采样**：`movement.IsRunning && !combat.IsAttacking && !combat.IsDodging` 时：保存 `proceduralAnimator.enabled` → 暂停 `SaintActionAnimator`（其 `OnDisable` 恢复原始站姿）→ 隐藏 `Vrm10Instance.gameObject` → 显示 FBX 奔跑模型；每帧 `runClock += deltaTime * playbackSpeed`，对每段 clip 调用 `clip.SampleAnimation(runVisualRoot, Mathf.Repeat(runClock, clip.length))`，两段同时采样保持身体与旗帜同步，跨 1 秒自动无缝循环。
- **优先级/恢复**：一旦 `PlayerCombatController.IsAttacking` 或 `IsDodging` 为真，隐藏 FBX、重新激活 VRM、恢复 `SaintActionAnimator.enabled` 并 `Rebind()`，让既有普攻三连/闪避程序化动作照常显示（此时 `IsRunning` 不会被取消）；普攻/闪避结束且仍在奔跑，再切回 FBX 奔跑；`StopRun`（松开 Shift/停止移动）、移动组件 `OnDisable`（死亡/结局过场）、`OnDisable` 时立即恢复 VRM。`OnRunStarted` 重置循环时钟，`OnRunEnded` 确保恢复。
- **可调/容错**：`playbackSpeed`（默认 1，最小 0.01）、`useRealRunAnimation`（默认 true，false 则完全不使用 FBX 并保留原 VRM 程序化动作）、`runModelResourcePath`（可改 Resources 路径）、只读 `IsReady / RunClipCount / IsShowingRealRun / RunVisualInstance / RunClock`、`Rebind()`。若没有 VRM/ `SaintActionAnimator` 或找不到 FBX/clip：只打一次 `Debug.LogWarning` 并退回旧程序化奔跑，不抛异常。

**位移归属**：默认 `applyRunSpeedToController=true`，C 仍按原 `runSpeed`（8）驱动 CharacterController；本轮提供的 `C01_Run` 是原地 in-place 循环（没有根位移），实际前进由这部分原有位移完成，PlayMode 已在真实场景验证。注意 `applyRunSpeedToController=false` 仅取消 runSpeed 加速（仍按 `walkSpeed` 执行 `cc.Move`），若以后要完全交给根运动，还需另外停用/门控 ThirdPersonController 的原生移动（本轮未改）。D 现有 `SaintActionAnimator` 继续按 `movement.walkSpeed/runSpeed` 与 CharacterController 速度播步态，无需改 D 脚本。也可直接读取 `movement.IsRunning / CurrentRunActionId / RunDirection / RunElapsed`。

### 5. 现有 D 文件已自动接入

- `SaintActionFeedbackAdapter`：订阅 `CombatFeedback`，`AttackStarted` 调 `animator.PlayAttack(id,combo,false,hitTime,duration)`，`AttackEnded/Interrupted` 调 `NotifyAttackEnded`，`DodgeStarted→animator.PlayDodge(duration)`，`DodgeEnded→animator.NotifyDodgeEnded()`，`DamageTaken→NotifyDamaged`。`SkillStarted` 分支仍在但本版不会触发。无 VRM 自动空转；有正式 `ICombatPresentation` 时旧接口仍独立收到调用，不冲突。
- `SaintRunAnimationAdapter`（第五轮，C 文件）：订阅 `IRunActionHandler` 的 `OnRunStarted/OnRunEnded` 并轮询 `movement.IsRunning` 与 `combat.IsAttacking/IsDodging`；它会在真实奔跑期间临时暂停 `SaintActionAnimator` 并隐藏 VRM，普攻/闪避时恢复，不改 `SaintActionAnimator.cs` 本身。`GameCombatBootstrap.EnsureSaintActionPresentation` 负责自动挂载；若 `autoDriveSaintActionAnimator=false` 则不挂该适配器（保持旧程序化动作）。
- D 的正式 `ICombatPresentation`：`PresentationSceneBinder` 自动发现并覆盖灰盒；多个实现有警告、用首个；场景卸载/对象销毁会自动回退灰盒。动态替换后调用 `PresentationSceneBinder.Refresh()`。
- `IStoryPresentation`：所有 Boss 开场/退场、圣女现身与主教真相、终局选择/结局仍是原入口。`IUIPresenter` 原 4 个方法不加参数以保持兼容；可选 `IEndingChoicePresenter.HideEndingChoiceUI()` 会在提交结局/切场景时被调用。
- `CombatInputGate.Acquire("my_cutscene")` / `Release("my_cutscene")`：D 的对白/过场可锁住普攻、闪避、鼠标输入；C 的终局锁也用同一门。
- 终局按钮：`GameFlowDirector.Instance.SubmitEndingChoice(FlagIds.EndingBurn/FlagIds.EndingStop)`；用 `SelectedEndingFlag` / `StageChanged` / `ObjectiveChanged` 回流 UI。旧场景里的终局交互点仍可用，但会互斥。
- Boot UI：`GameFlowBootBridge.Instance.TryContinueGame()` / `ContinueGame()` / `NewGame()` / `HasSave()`。
- Boss 事件：`BossBase.PhaseChanged`、`KeeperOfFireBoss.ZealChanged`，及上表 `CombatFeedback` 的 Boss 事件；`BossBase.CurrentPhase/PhaseCount/CurrentOutgoingDamageMultiplier` 可读；新增 `BossLeashed` 用于 D 收起 Boss 演出/阶段UI，之后 `BossFightStarted/BossPhaseChanged(0)` 会再次到来。
- 场景接线入口若需手动调用：`RuntimeCombatWorld.InstallForActiveScene(bool installEncounters=true, bool installBosses=true, bool patchFlowGates=true)`；批量装配逻辑幂等。

### 6. 仍属于占位的内容（等 D 的正式资源）

- 第五轮仅新增用户提供的奔跑 FBX 及其两段 clip 用于真实奔跑；没有新增 VFX、音频、镜头、AnimatorController 或 UI 资源；`GreyboxCombatPresentation/GreyboxUIPresenter` 仍是日志/状态，`GreyboxRuntimeOverlay` 是简易 OnGUI 占位。D 接入正式 `IUIPresenter` 后它自动隐藏。
- `SaintActionAnimator` 的程序化姿态仍能收到 C 的攻击、闪避、受击、结束（以及旧的 Skill/Guard 入口在 D 脚本里仍在，但 C 不再发 Skill/Guard）；没有 `AnimationEvent` 发送者，当前默认走时间轴自动命中，`useAnimationEvents=false`。新增的带流水号 `AnimEvent_*` 重载保留。
- **普攻接口已就绪，但正式普攻动画还没接**：第三轮只新增 `IAttackActionHandler` / `AttackAction` / `attackHandlerBehaviour` 与不耗耐力规则；D 的现有 `SaintActionAnimator` 仍按旧事件通道播程序化姿态（`SaintActionFeedbackAdapter` 未改）。D 后续实现 handler 后即可接正式动画、刀光/音效与根运动；C 的输入缓存、提前连段、命中判定与伤害结算逻辑不变。
- **奔跑已接真实模型动作（原地循环）**：`SaintRunAnimationAdapter` 在奔跑时显示 FBX 并采样本体+旗帜两段 clip；行走/待机/普攻/闪避仍使用原 VRM 程序化动作。该 FBX 不含位移根运动，实际前进仍由 C 的 `runSpeed` CharacterController 移动提供；如后续需要完全由根运动驱动的奔跑，再按第五节第 4 小节“位移归属”的说明处理。
- **闪避目前只有接口、无敌帧、耐力消耗与动作锁，没有 C 的位移/根运动**；等 D 在 `IDodgeActionHandler` 里接入根运动或位移后才有真实“闪过去”的走位。D 现有 `SaintActionAnimator.PlayDodge` 的姿势仍会播放（旧脚本行为），但它不改变角色根位置。
- 技能与格挡/招架已按最新要求从玩家战斗删去；旧接口/枚举/一个旧技能数据工厂只保留兼容，不会再调用或发布对应事件。
- 敌人外观仍是 A 的静态占位模型，不播真实死亡动画/受击特效；**第四轮起死亡默认让模型消失**（关闭全部 Renderer 并 `SetActive(false)` 根对象，`hideModelOnDeath=false` 可关闭），`Died` 事件在隐藏前发布，D 可在该回调里用 `target` 位置生成特效；仍没有正式的倒地/消散动画。
- 现有 B 的弓/弩仍按 C 的“同模板近战判定、长距离/窄角色数据”占位，没有箭矢、弹道或蓄力；敌人 `Mob_NobleCrossbow` 也只是使用近战占位 AI。
- 敌人灰盒直追在没有 `NavMeshAgent` 时不做绕路寻路；A 的 Prefab 目前没有代理，由触发点/接触范围保证遭遇可达。
- B 的 `StatusTable` 当前只有流血/眩晕两行；C 只对这两行做完整逻辑，`Slow/Buff` 保留 `IStatusReceiver`/事件占位。本版未改状态逻辑。
- Boss 的脱战重置按“玩家离敌人超过 `disengageRange` 或 Boss 被引离出生点超过 `disengageRange`”触发（运行时 Boss 默认 16m）；Boss 没有自然威胁衰减。若正式关卡需要更大/更小的 Boss 场地，可在运行时改 `disengageRange`/`activationRange`。

## 六、验证结果

- **原始 `SVT0023` 工程**：用 Unity 2022.3.62f3c1 批处理编译第五轮最终脚本，退出码 0；**0 error**，仅有未改动的成员 A `AreaPrefabBuilder.cs:231` 原 CS0219 warning；本轮新代码 0 warning。主工程没有测试脚手架残留。
- **隔离副本 Play Mode 回归**（独立 productName `SVT0023_CValidation` 与存档目录；分别从 `01_Hell` 与 `Boot` 启动各跑一次，两次都 **4/4 通过、0 条 Error/Exception/Assert**）：
  1. **适配器自动接线**：`GameCombatBootstrap` 自动挂上 `SaintRunAnimationAdapter`；`IsReady=true`、`RunClipCount=2`（本体 C01_Run + Banner 两段）；FBX 实例已创建且初始隐藏、与 VRM 同父级，预览 Camera/AudioListener 已禁用；`ThirdPersonController.runHandlerBehaviour` 指向该适配器。
  2. **真实奔跑显示与采样**：`TryRun` 后适配器切换到 FBX 奔跑：FBX 激活、原 VRM 隐藏、`SaintActionAnimator.enabled=false`；约 0.26~0.28s 后 `RunClock≈0.38`，hips 局部旋转变化约 13–14°、`flag_03` 局部旋转变化约 4.5–8.2°（本体 + 旗帜两段 clip 都在真实采样）；`RunClock` 超过 1.35s 仍持续循环；`StopRun` 后 FBX 隐藏、VRM 重新激活、`SaintActionAnimator` 恢复 enabled；再次奔跑复用同一 FBX 实例。渲染截图确认了奔跑模型（含旗帜）与 VRM 切换显示正常。
  3. **普攻/闪避优先级**：奔跑中 `TryAttack` → 切回 VRM 程序化动作，`SaintActionAnimator.CurrentState==Attack`、FBX 隐藏；`AnimEvent_AttackEnd` 后仍 `IsRunning` → 切回 FBX 真实奔跑；奔跑中 `TryDodge` → 切回 VRM 且 `CurrentState==Dodge`；闪避结束仍奔跑 → 再切回 FBX 真实奔跑；`StopRun` 后恢复 VRM / 程序化待机。
  4. **既有战斗/耐力回归**：三连顺序/循环、默认 `staminaCost=0`、三连扣 0 耐力、0 耐力普攻仍可出招；闪避仍实扣 20 耐力。
- **新 `.unitypackage` 实际导入验证**：将上一轮（第四轮）包内容作为出发状态（还原旧脚本、不含测试脚手架的隔离副本），用 Unity 2022.3.62f3c1 批处理导入第五轮新包并编译成功；包内 37 个 `.cs`、1 个 FBX 与 `SVT0023` 当前源码逐字节一致，所有 `.meta` 与工程一致（37 脚本 + 1 FBX + 13 目录 = 51 个 GUID 条目）；相对上一版包仅更新 `GameCombatBootstrap.cs`，新增 `SaintRunAnimationAdapter.cs`、`Resources/Animations/Saint/黑圣女_C01_Run_旗帜随风.fbx` 及三个目录 meta。
- **改动边界**：对照本轮改前基线（1086 个 Assets 文件，现 1093 个）：新增 7 个文件（新脚本及 meta、FBX 及 meta、`Resources` / `Animations` / `Saint` 三个目录 meta），既有文件仅 `Bootstrap/GameCombatBootstrap.cs` 发生字节变化；其余 1085 个既有文件逐字节一致。未改 `Animation/SaintActionAnimator.cs`、`Animation/SaintActionPoses.cs`、`Presentation/SaintActionFeedbackAdapter.cs`、`Characters`、`Interaction`、`UI/BootMenu.cs`、`UI/GameHud.cs`、`Editor/SceneDesign`、`Assets/Configs`、`Assets/Items`、`Assets/Resources` 或任何 `.unity/.prefab`。
- 自动化验证在工程外的隔离副本（productName `SVT0023_CValidation`，独立存档目录）中进行，没有读写主工程 LocalLow 的真实存档；桌面源 FBX 未被修改。

## 七、修改边界与文件统计

- 第五轮前工程 C 脚本 36 个（含第四轮收录的 `Player/ThirdPersonController.cs`），本轮新增 `Presentation/SaintRunAnimationAdapter.cs` → 37 个；新增奔跑 FBX 1 个。包内 37 个 `.cs` + 37 个 `.cs.meta` + 1 个 FBX + 1 个 FBX `.meta` + 13 个目录 `.meta` = 89 个文件条目，51 个 GUID 目录。
- 第五轮新增关键 GUID：`SaintRunAnimationAdapter.cs=487d3641c25a3fc429a60d7703163ee4`、奔跑 FBX=`ae085d6427c81894386ca9fe356dbafa`、`Resources=74d46ff907cafc645b3d0757b6050a86`、`Resources/Animations=965fedc2c4404934a936d85d79b28b44`、`Resources/Animations/Saint=3cc4d67b6c14dae4da59a3ef3fec0b18`。
- 其余关键文件 GUID 全部保留：`CombatFeedback.cs=fe472385ec1b445d940e5826f1a5e43d`、`EnemyController.cs=f496e04cba2b2a5408e1ec8f1e3f7b79`、`SaintActionFeedbackAdapter.cs=b189392468bc49c69e8c0019d37c2e08`、`RuntimeCombatWorld.cs=05b89479b0fc42938290c9293ed88138`、`GreyboxRuntimeOverlay.cs=88a00e80a5d243d5bfce2186b5cf1573`、`ThirdPersonController.cs=5aefa4ea4a114964280af485364c76f2`。
- 新包与当前 `SVT0023` 的 37 个脚本 + 1 个 FBX 逐字节一致，所有 `.meta` 与工程/上一版包一致；可覆盖导入上一版或导入当前工程。桌面源 `C:\Users\17934\Desktop\黑圣女_C01_Run_旗帜随风.fbx` 未被修改（哈希与工程内副本一致）。
