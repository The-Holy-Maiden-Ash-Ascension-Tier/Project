# 圣女：灰烬天阶 — 成员 C（战斗系统与关卡流程）动作包导出说明

导出时间：2026-12-24　引擎版本：Unity 2022.3.62f3c1（LTS / Built-in RP）

## 战斗核心按键说明（先看）

> 成员 C 的战斗键位仅在真实战斗组件已挂载并进入 Play 后生效；当前旧灰盒场景里的 Boss 仍可用 `E` 走原占位交互（见第七节）。工程尚未接正式动作，`F` 格挡 / 招架默认关闭。

| 按键 | 战斗动作 | 说明 |
|---|---|---|
| **鼠标左键** | 普攻连段 | 连续按下可缓存下一段；默认占位为剑斩 → 剑斩 → 旗枪横扫，消耗耐力并判定扇形范围目标 |
| **鼠标右键** | 旗帜技能 | 释放默认 `BannerSkill` 占位技能，消耗耐力，旗帜切换到身前姿态 |
| **Q** | 翻滚闪避 | 消耗耐力，短暂无敌并可取消当前攻击；有翻滚冷却，避免连按 |
| **F** | 格挡 / 招架 | 预留接口，`PlayerCombatController.enableGuard` 默认 `false`；启用后短窗口受击为招架，之后为减伤格挡并消耗耐力 |
| **W A S D** | 移动 | 沿用基础 `ThirdPersonController` |
| **鼠标移动** | 转动视角 | 沿用基础第三人称相机；`Esc` 可释放 / 重新锁定鼠标 |
| **Shift** | 奔跑 | 沿用基础移动 |
| **空格** | 跳跃 | 沿用基础移动，不属于战斗动作 |
| **E** | 交互 | 基础灰盒交互：拾取、对话、对旧 Boss 占位模拟攻击 |
| **R** | 回最近检查点 | 基础快速重试；死亡后由成员 C 的 `PlayerDeathHandler` 走失败重试流程 |
| **Esc** | 释放鼠标 | 切换鼠标锁定与可见状态 |

## 一、包里有什么

| 文件 | 用途 | 给谁 |
|---|---|---|
| `ShengNvAction_UnityPackage.unitypackage` | 成员 C 的增量导入包：`Assets/_Project/Scripts` 下 Core/Save、Flow、Combat、Boss、Presentation、Bootstrap 六个目录，共 29 个 C# 脚本及对应 `.meta`、目录 `.meta`（38 个 GUID 条目，41,859 字节） | 要导入工程继续做战斗 / 流程的队员 |
| `Assets/_Project/Scripts/` | 与导入包内容一致的松散源码副本，方便 Diff、阅读和重新打包 | 要合并代码或审阅的队员 |
| `README_导出说明.md` | 本说明 | 所有人 |

脚本分工：

| 目录 | 脚本数 | 职责 |
|---|---:|---|
| `Core/Save` | 4 | `SaveData` / `SaveService` / `GameSessionPersistence` 兼容适配 / `SaveCoordinator` 自动存档 |
| `Flow` | 4 | `GameFlowDirector` 主线状态机、`GameFlowBootBridge` UI 入口、`SceneStateApplier` 回导状态、`CampaignFlags` 流程旗标与占位 ID |
| `Combat` | 12 | 战斗契约、攻击数据、伤害结算、属性、玩家战斗/受击/死亡、敌人 AI、Boss 基类、敌人模板、分波遭遇 |
| `Boss` | 4 | 守火者、主教、圣女？、审判天使四套专属 Boss 脚本 |
| `Presentation` | 3 | 成员 D 三个表现接口的灰盒占位实现 |
| `Bootstrap` | 2 | 自动引导与表现层场景绑定 |

本次新增的三个脚本：

- `Assets/_Project/Scripts/Flow/CampaignFlags.cs`：圣女？登场、主教真相、双印开门等流程旗标与占位 ID。
- `Assets/_Project/Scripts/Combat/EnemyArchetype.cs`：强盗 / 雇佣兵 / 重甲骑士的敌人配置模板。
- `Assets/_Project/Scripts/Combat/EncounterDirector.cs`：分波遭遇、刷新点、清场等待及事件对接。

> 这是**成员 C 的增量代码包**，不是独立完整工程，也不是可执行程序。包里没有场景、Prefab、美术、音频、输入配置或 `ProjectSettings`，需要先有可运行的灰盒基础工程（`Boot / 01_Hell / 02_Mortal / 03_Celestial` 四关与其余成员脚本）。

## 二、队员怎么导入 Unity 工程

1. 先备份工程，使用 **Unity 2022.3.62f3c1** 打开已有灰盒工程（同版本的 Built-in RP 工程；基础工程已导入 `ShengNvGreybox_UnityPackage.unitypackage` 或拥有同等的 `_Project` 基础内容）。
2. 菜单 `Assets → Import Package → Custom Package...`，选择 `ShengNvAction_UnityPackage.unitypackage`，全选导入。
3. 等待 Unity 自动刷新并重新编译。若此前导入过旧版动作包，直接覆盖即可：旧文件沿用原路径与原 GUID，本次会新增 `CampaignFlags.cs`、`EnemyArchetype.cs`、`EncounterDirector.cs` 及对应 `.meta`。
4. **若工程里仍残留早期拼写错误的 `Assets/_Project/Scripts/Core/Save/GameSessionPersisitence.cs`，先删除该文件及其 `.meta`**；当前正确文件名是 `GameSessionPersistence.cs`。两者同时存在会造成重复定义或旧版 `partial` 冲突。
5. 打开 `Assets/_Project/Scenes/Boot.unity`，直接点 Play 即可沿用原灰盒流程。旧的 `BootMenu` 仍可用“开始游戏”；进入 Play 后成员 C 的自动引导会创建常驻服务，进入有 Player 的关卡时自动为 Player 补战斗组件。
6. 需要实际使用敌人 / Boss 战斗时，再按第五节把 `EnemyController`、四个 `Boss` 脚本和 `EncounterDirector` 挂到场景对象或 Prefab 上（当前旧灰盒场景仍是原交互占位，详见第七节）。

> 注意：
> - 不用导入 `Library/`、`Temp/`、`Logs/`、`.csproj`、`.sln`；包里没有这些。
> - 不新增任何 UPM 依赖；输入使用 Unity 自带旧 Input Manager（`Mouse X/Y`、`Horizontal`、`Vertical` 等默认轴）。
> - 本包不改 `BootMenu`、`GameHud`、`SceneInteractable`、`CheckpointTrigger`、`PortalTrigger`、`ThirdPersonController`、`LevelDef`、`FlagIds`、`GameSession` 等非成员 C 文件。
> - 若已有 `ShengNvGreybox_UnityPackage` 的场景与资源，不需要重新导入基础包；本包只覆盖成员 C 的代码与占位表现。

## 三、操作与流程

基础操作（沿用灰盒）：`WASD` 移动，鼠标转视角，`Shift` 奔跑，`空格` 跳跃，`E` 交互（拾取 / 对话 / 对旧 Boss 占位按 3 次模拟击败），`R` 回最近检查点，`Esc` 释放鼠标。

成员 C 新增 / 可用的战斗键位（仅当真实战斗组件已挂载并进入 Play）：

- 鼠标左键：普攻连段（默认占位：剑斩 → 剑斩 → 旗枪横扫，自动生成默认 `AttackDefinition`）。
- 鼠标右键：旗帜技能（默认 `BannerSkill`，消耗耐力并切换旗帜至身前姿态）。
- `Q`：翻滚闪避（消耗耐力，有无敌帧，可取消当前攻击；`dodgeCooldown` 防止连按）。
- `F`：格挡 / 招架（**默认关闭**，`enableGuard = false`；打开后短时间内受击为招架，之后为减伤格挡）。

主线目标由 `GameFlowDirector.GetObjectiveText()` / `CurrentObjectiveText` 给出，按设计大纲固定为：

地狱（击败守火者 → 取得地狱印 → 传送） → 人间（主教 → 圣女？现身并保护主教 → 击败圣女？ → 主教说出真相并被击败 → 天界印 → 集齐双印开门） → 天界（击败审判天使（神体）） → 终局选择：`焚天` / `止火`。

存档：自动写入 `Application.persistentDataPath/sheng_nv_save_v1.json`。存档版本 v2 保留 v1 的 `sceneName / checkpointPosition / checkpointYaw / flags / collectedIds` 字段，新增 `selectedEnding`；旧 v1 存档可读。

## 四、本次完善内容

### 1. 玩家战斗核心

- `PlayerCombatController`：普攻连段、技能、输入缓存、连段重置计时、命中扇形角度 / 最大目标数、翻滚取消与无敌帧、冷却、耐力消耗；`AnimEvent_HitWindowOpen/Close/AttackEnd` 保留给成员 D 的动画事件。
- 格挡 / 招架：`EvaluateIncomingHit` 在扣血前判定正面角度、招架窗口、格挡减伤与耐力不足破防；`enableGuard` 默认关闭，等正式动画接入后打开即可。
- `AttackDefinition`：新增 `maxTargets / blockable / parryable / displayName` 与 `CreateRuntimeDefault`、`CreateDefaultPlayerCombo()`、`CreateDefaultPlayerSkill()` 占位工厂。
- `CombatStats`：增加 `ResetVitals()`、耐力消耗与自动恢复。
- `DamageService` / `DefaultDamageCalculator`：统一走 `IDamageCalculator`，传递暴击、技能、格挡 / 招架标签与 Boss 倍率，伤害入口可被成员 B 的正式结算替换。
- `PlayerDamageReceiver` / `PlayerDeathHandler`：受击先结算闪避 / 招架 / 格挡，再扣除属性；死亡延迟后通过流程从最近检查点重试。

### 2. 敌人 AI 与分波遭遇

- `EnemyController`：索敌与仇恨、受伤拉仇恨、脱战距离、追击、带 `attackWindup` 前摇的攻击、影响伤害的朝向 / 距离判定、韧性槽、受击硬直、招架硬直、击杀/击败事件。
- `EnemyArchetype`：新增三种文档要求的中世纪普通敌人占位模板：`Bandit`（强盗）、`Mercenary`（雇佣兵）、`HeavyKnight`（重甲骑士）；可新建同名 ScriptableObject 资产填写数值并引用 `AttackDefinition`。
- `EncounterDirector`：支持玩家靠近自动触发或手动 `StartEncounter()`，按 `EnemyWave[]` 分波生成；每波可配置延迟、敌人条目、Prefab、Archetype、数量、刷新点、散布半径、是否清场后再下一波，以及 `onEncounterStarted / onWaveStarted / onEncounterCleared` Inspector 事件。
- 没有 Prefab 时，遭遇会生成 Capsule 灰盒敌人占位，便于先跑通数值与流程；正式素材由成员 A/D 代入 Prefab。

### 3. 四位 Boss 的专属脚本

`Boss/` 原先只是模板（`SaintQuestionBoss.cs` 类名甚至还是 `NewBehaviourScript`），现已全部换成同名专属类；`BossBase` 不再重复声明这四个类：

- `KeeperOfFireBoss`（守火者）：地狱 Boss。占位“赎罪计时”，`FightElapsed` 每过一个 `zealInterval` 增加 `ZealStacks`，提高伤害并缩短攻击冷却；可按设计大纲替换或关闭 `useZealTimer`，锁链/火环等可选机制留作后续扩展。
- `BishopBoss`（主教）：人间第一阶段。血量到达 `saintAppearHpRatio` 时伤害被截到阈值并锁血，设置 `mortal_saint_appeared`，触发圣女？登场；圣女？被击败后解除锁血、标记 `mortal_bishop_truth` 并播放主教的真相占位对白，然后主教才可被击杀。
- `SaintQuestionBoss`（圣女？）：人间第二阶段。显示名严格使用全角问号 `圣女？`，按阶段提高伤害。
- `JudgementAngelBoss`（审判天使（神体））：最终 Boss。`useSecondPhase` 可开关二阶段占位，血量到阶段阈值后可激活 `secondPhaseObjects` 并提高伤害。
- `BossBase`：靠近激活 / `StartBossFight()` 手动开战、Boss 血条事件、阶段阈值、奖励物、死亡时写 Boss 旗标、强制存档、退场演出与 `BossDefeated` 事件。

### 4. 主线流程与存档

- `GameFlowDirector`：固定三关阶段与双结局状态机；`StartNewGame()`、`ContinueGame()`、`LoadLevel()`、`EvaluateProgress()`、`RefreshObjective()`、`FailAndRetry()`；`StageChanged / ObjectiveChanged` 事件、`RetryCount`、`CurrentObjectiveText`、`SelectedEndingFlag` 可给 UI 读取。
- `GameFlowDirector` 支持 Inspector 填 `hellLevelDef / mortalLevelDef / celestialLevelDef`；未填时自动回退到当前工程场景名与出生点占位（可在 `hellSceneName/mortalSceneName/celestialSceneName` 与三个 fallback spawn 修改）。
- 进入新场景后等待一帧再启动 `SaveCoordinator`，避免把旧场景名称写进新存档。
- `GameSessionPersistence`：适配当前工程的基础 `GameSession`（非 `partial`、没有 `ResetAll / Collect / HasCollected`），只操作其公开字段与原有方法，负责快照、恢复、检查点、收集物和失败重载。
- `SaveData` 版本升到 v2，新增 `selectedEnding`；`SaveService` 读取损坏存档时按无存档处理；`SaveCoordinator.SaveNow(bool force = false)` 支持强制落盘，自动存档使用 `Time.unscaledDeltaTime`。
- `GameFlowDirector` 会综合两枚神印设置 `gate_heaven_opened`，检测 Boss 旗标 / 最终结局旗标并通知占位演出；任务文本可被 UI 直接读取。

### 5. 可替换的占位表现与自动引导

- `GreyboxStoryPresentation`：Boss 出场 / 退场、圣女？现身、主教真相、双结局、最终选择提示的中文占位文案；正式文案直接改静态字典，或由成员 D 实现 `IStoryPresentation` 替换。
- `GreyboxUIPresenter`：维护 Boss 条显隐、BossId、显示名、HP、阶段、结局选择显示状态并写日志（不负责真正绘制面板）。
- `GreyboxCombatPresentation`：攻击、技能、翻滚、受击、死亡、旗帜姿态、VFX 的日志占位，并把动画 / 特效时机通过接口留给成员 D。
- `GameCombatBootstrap`：`[RuntimeInitializeOnLoadMethod]` 自动创建常驻 `GameCombatBootstrap`、`GameFlowDirector`、`SaveCoordinator`、`SceneStateApplier`、表现服务与 `GameFlowBootBridge`；旧灰盒 Player 首次进入关卡时自动补 `CombatStats`、`PlayerCombatController`、`PlayerDamageReceiver`、`PlayerDeathHandler`。`autoAttachPlayerCombat` 可关闭改为手动挂载。

## 五、想改内容 / 对接点

### 1. 玩家、武器与数值（对接成员 B）

- 改默认招式 / 连段数值 / 时间 / 名称：`Assets/_Project/Scripts/Combat/AttackDefinition.cs` 的 `CreateRuntimeDefault`、`CreateDefaultPlayerCombo`、`CreateDefaultPlayerSkill`；或新建 `AttackDefinition` 资产赋给 `PlayerCombatController.comboAttacks / skillAttack`。
- 改输入 / 翻滚 / 招架：`PlayerCombatController` Inspector 字段 `dodgeKey`、`guardKey`、`dodgeStaminaCost`、`dodgeInvulnerableTime`、`dodgeCooldown`、`enableGuard`、`guardFrontAngle`、`parryWindow`、`blockDamageMultiplier`、`blockStaminaCost`、`parryStaminaCost`、`autoHitTime`、`inputBufferTime`、`comboResetTime`。
- 正式属性实现：实现 `ICharacterStatsProvider`，替换 Player 上的 `CombatStats`，并在 `PlayerCombatController.statsBehaviour / PlayerDamageReceiver.statsBehaviour / PlayerDeathHandler.statsBehaviour` 指向它；伤害公式实现 `IDamageCalculator`，赋给 `CombatServices.Calculator`。
- 自动挂玩家时的灰盒数值：`GameCombatBootstrap.playerMaxHP / playerAttack / playerDefense / playerMaxStamina`；或关闭 `autoAttachPlayerCombat` 手工配置 Prefab。

### 2. 普通敌人、波次与战斗编排（对接成员 A）

- 编辑敌人占位数据：新建 `Assets → Create → ShengNv → Combat → Enemy Archetype` 资产，填 `maxHP / attackDamage / defense / moveSpeed / aggroRange / disengageRange / attackRange / attackCooldown / attackWindup / attackAngle / maxPoise / staggerDuration` 并指定 `attack`（`AttackDefinition`）。
- 不改资产时可直接用 `EnemyArchetype.CreateBuiltin(EnemyArchetypeKind.Bandit / Mercenary / HeavyKnight)` 的内置占位值。
- 布置遭遇：在场景对象新增 `EncounterDirector`，填 `encounterId`、`triggerRadius`、`spawnPoints`、`waves[]`；每个 `EnemySpawnEntry` 可填正式 `enemyPrefab`、`archetype`、`fallbackArchetype`、`count`、`spawnPoint`、`scatterRadius`。UI/门/奖励接到 `onEncounterStarted / onWaveStarted / onEncounterCleared`。
- 敌人视觉与特效：为敌人实现 `ICombatPresentation` 并在 Inspector 赋给 `EnemyController.presentationBehaviour`（其 `Awake` 会读取）；`CombatServices.PlayerPresentation` 只用于玩家表现，不要用它覆盖敌人表现。

### 3. Boss 与人间连续战（对接成员 A / D）

- 把 `KeeperOfFireBoss`、`BishopBoss`、`SaintQuestionBoss`、`JudgementAngelBoss` 分别挂到对应 Boss 实体，配置 `CombatStats`、`attack`（`AttackDefinition`）、`displayName`、`bossId`、`bossFlag`、`phaseHpRatios`、`rewardObjectsOnDeath`。
- 主教：`BishopBoss.saintBoss` 指向场景中的 `SaintQuestionBoss`，或填 `saintPrefab + saintSpawnPoint`；`saintAppearHpRatio` 改锁血阈值。未配置时仅打印警告并解除锁血（开发回退，正式请配置）。
- 守火者：`useZealTimer / zealInterval / attackBonusPerStack / cooldownReductionPerStack / maxZealStacks`。
- 圣女？：`attackBonusPerPhase` 或改 `phaseHpRatios`。
- 审判天使：`useSecondPhase`、`secondPhaseDamageBonus`、`secondPhaseObjects`。
- Boss 旗标沿用 `ShengNv.Core.FlagIds`：`boss_guardian / boss_bishop / boss_saint / boss_angel` 与 `seal_hell / seal_heaven / ending_burn / ending_stop`；新的过程旗标在 `Flow/CampaignFlags.cs`。

### 4. 剧情、UI 与演出（对接成员 D）

- 改占位台词/提示：`Assets/_Project/Scripts/Presentation/GreyboxStoryPresentation.cs` 中 `BossNames`、`DialoguePlaceholders`、`BossOutroPlaceholders` 与 `ShowEndingChoice / ShowEnding` 的字符串。
- 正式演出：实现 `ICombatPresentation`、`IStoryPresentation`、`IUIPresenter`（定义在 `Combat/CombatContracts.cs`），由 `PresentationSceneBinder` 自动发现场景内 `MonoBehaviour` 实现并写入 `CombatServices`；非 `MonoBehaviour` 可手动赋给 `CombatServices`。
- 接回对话/UI 或动画事件：`PlayerCombatController.AnimEvent_HitWindowOpen()`、`AnimEvent_HitWindowClose()`、`AnimEvent_AttackEnd()`；Boss 的 `BossDefeated` 事件；UI 可绑定 `GameFlowBootBridge.NewGame()`、`ContinueGame()`、`TryContinueGame()`、`HasSave()`。
- 结局旗标：`ending_burn`（焚天）或 `ending_stop`（止火），由现有最终选择交互或成员 D UI 设置；`GameFlowDirector` 检测后进入 `Ended` 舞台并通知 `ShowEnding`。

### 5. 流程、存档与常量（对接成员 A / B）

- 关卡标题、出生点、场景：`GameFlowDirector.hellLevelDef / mortalLevelDef / celestialLevelDef`，或其 fallback 字段 `hellSceneName / mortalSceneName / celestialSceneName`、`hellFallbackSpawn / mortalFallbackSpawn / celestialFallbackSpawn`。
- 存档字段：`Core/Save/SaveData.cs`；读写逻辑：`SaveService.cs`；会话快照/恢复：`GameSessionPersistence.cs`；自动存档间隔/强制存档：`SaveCoordinator.autoSaveInterval / SaveNow(true)`。
- 新增流程旗标 / 占位 ID：`Flow/CampaignFlags.cs` 的 `CampaignFlags`、`CampaignIds`。

## 六、验证情况

- 用工程实际安装的 **Unity 2022.3.62f3c1** 批处理编译成功，生成 `Library/ScriptAssemblies/Assembly-CSharp.dll` 与 `Assembly-CSharp-Editor.dll`。
- 成员 C 代码零编译错误、零警告；整工程仍只有未修改的灰盒 `AreaPrefabBuilder.cs` 中两条原有 `CS0219`（未使用局部变量）警告。
- 在真实 Play Mode 中做过 44 项冒烟检查（临时测试脚本验证后已移除）：自动引导服务创建、Player 自动挂战斗组件、存档适配的捕获/恢复/收集/检查点、默认连段与技能、敌人生成/受击/死亡事件、格挡/招架判定、主教锁血与圣女阶段、Boss 默认名/旗标、双印开门旗标、结局状态机（焚天分支）等均通过；测试日志无运行时异常。
- 交付目录的松散源码与 Unity 工程成员 C 文件逐文件 SHA-256 一致；包内 38 个 GUID 条目的路径、GUID、`.meta` 与 `asset` 内容已核对。

## 七、当前边界（务必要看）

- **真实模型、动画、VFX、音频尚未接入**：`GreyboxCombatPresentation / GreyboxStoryPresentation / GreyboxUIPresenter` 是日志与 `Hud.ShowBanner` 占位，不是正式动作、Boss 血条 UI 或过场动画；成员 D 的正式实现通过接口替换即可。
- **格挡/招架默认关闭**：设计大纲 v3.3 写明当前不做盾牌/格挡动作，`PlayerCombatController.enableGuard` 默认 `false`；接口和判定已实现，接入可用动作后再打开。
- **当前旧灰盒场景里的 Boss 仍是 `SceneInteractable` 占位**：本次没有修改任何场景、Prefab 或非成员 C 脚本，所以原 `Boss_guardian / Boss_bishop / Boss_saint / Boss_angel` 的 E 交互模拟流程保持不变；四个新 Boss 类需要场景中另挂对应脚本（并绑 `CombatStats` 与 `AttackDefinition`）后才会实际运行真实战斗机制。
- **分波遭遇 / 真实普通敌人需手工布置**：当前场景没有自动添加 `EncounterDirector` 或 `EnemyController`；可用 Inspector 放置并配 Prefab / Archetype，也可继续使用旧灰盒交互跑通主线。
- **旧 `BootMenu` 未改**：现有“开始游戏”仍直接调用基础 `GameSession.ResetForNewGame` 并加载关卡，自动引导会接管后续场景状态。`GameFlowBootBridge` 已提供 `NewGame / ContinueGame / TryContinueGame / HasSave` 给成员 D 接“继续游戏”等新 UI，但当前旧菜单没有新按钮。
- **没有改其他成员文件**：`SVT0023` 与 `D:\黄梓镰（动作）` 仅同步成员 C 的 29 个脚本及 `.meta`；基础 `GameSession.cs` 仍是非 `partial` 的旧实现，完全由 `GameSessionPersistence` 适配，请勿把后者改回 `partial class GameSession`。
- 本包没有正式 Build、可执行文件或场景资源；它依赖现有基础灰盒工程的其余成员内容才能运行。
