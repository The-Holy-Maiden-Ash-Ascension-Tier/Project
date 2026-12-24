# 圣女：灰烬天阶 — 成员 C（战斗系统与关卡流程）动作包导出说明

导出时间：2026-12-24（成员 B 模块接入版）　引擎版本：Unity 2022.3.62f3c1（LTS / Built-in RP）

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

交付目录目前保留两个文件：

| 文件 | 用途 | 给谁 |
|---|---|---|
| `ShengNvAction_UnityPackage.unitypackage` | 成员 C 的增量导入包：`Assets/_Project/Scripts` 下 Core/Save、Flow、Combat、Boss、Presentation、Bootstrap 六个目录，共 31 个 C# 脚本及对应 `.meta`、目录 `.meta`（40 个 GUID 条目，51,081 字节） | 要导入工程继续做战斗 / 流程的队员 |
| `README_导出说明.md` | 本说明 | 所有人 |

脚本分工：

| 目录 | 脚本数 | 职责 |
|---|---:|---|
| `Core/Save` | 5 | 会话存档、v3 物品存档桥、自动存档、成员 B 背包/装备恢复 |
| `Flow` | 4 | 主线阶段状态机、UI 入口、场景回导状态、流程旗标与成员 B 角色 ID 常量 |
| `Combat` | 13 | 战斗契约、攻击数据、伤害、属性、玩家战斗、敌人 AI、Boss 基类、敌人/遭遇模板、B 掉落适配 |
| `Boss` | 4 | 守火者、主教、圣女？、审判天使四套专属 Boss |
| `Presentation` | 3 | 成员 D 三个表现接口的灰盒占位实现 |
| `Bootstrap` | 2 | 运行时自动引导与表现层场景绑定 |

本轮新增的两个脚本（相较上一版 29 个脚本）：

- `Assets/_Project/Scripts/Core/Save/PlayerItemsPersistence.cs`：成员 C 存档 ↔ 成员 B `GameManager.Inventory/Equipment` 的快照恢复。
- `Assets/_Project/Scripts/Combat/LootDropService.cs`：成员 B `DropTables` 抽取 → `ItemManager.Roll` → `InventoryManager` 的掉落桥。

更早新增且仍在包内的三个脚本：`Flow/CampaignFlags.cs`、`Combat/EnemyArchetype.cs`、`Combat/EncounterDirector.cs`。

> **依赖要求**：本版已接入成员 B 的 `Assets/Configs`、`Assets/Items`、`Assets/Resources` 模块（`ConfigDb`、`GameManager`、`CharacterManager`、`ItemInstance` 等）。它不再是对旧灰盒基类“零依赖”的孤立代码包；导入目标必须已经合并成员 B 模块。当前 `SVT0023` 已满足。包仍不包含场景、Prefab、美术、音频或 `ProjectSettings`，需要已有灰盒基础工程。

## 二、队员怎么导入 Unity 工程

1. 备份工程，使用 **Unity 2022.3.62f3c1** 打开已有灰盒工程，确认成员 B 的 `Assets/Configs`、`Assets/Items`、`Assets/Resources` 已合并并能编译（或先导入 `SVT0023_甘洋宾新增模块合并包.unitypackage`）。
2. 菜单 `Assets → Import Package → Custom Package...`，选择 `ShengNvAction_UnityPackage.unitypackage`，全选导入。
3. 等待 Unity 刷新并重新编译。若此前导入过旧版动作包，直接覆盖即可：旧文件沿用原路径/GUID，本次会新增 `PlayerItemsPersistence.cs`、`LootDropService.cs` 及 `.meta`。
4. **若仍残留早期拼写错误的 `Assets/_Project/Scripts/Core/Save/GameSessionPersisitence.cs`，先删除该文件及 `.meta`**；当前正确文件是 `GameSessionPersistence.cs`。
5. 打开 `Assets/_Project/Scenes/Boot.unity` 点 Play 即可沿用旧灰盒流程。自动引导会创建成员 C 常驻服务，并为旧灰盒 Player 补战斗组件；属性与默认攻击会从成员 B 的面板/已装备武器同步。
6. 要实际使用真实敌人、Boss 或分波遭遇，再按第五节把 `EnemyController`、四个 `Boss` 脚本、`EncounterDirector` 挂到场景对象/Prefab；旧占位交互不自动替换。

> 注意：
> - 不导入 `Library/`、`Temp/`、`Logs/`、`.csproj`、`.sln`；包里没有这些。
> - 不新增 UPM 依赖；输入仍用旧 Input Manager 默认轴。
> - 本包不改 `Configs/`、`Items/`、`Resources/`、`BootMenu`、`GameHud`、`SceneInteractable`、`CheckpointTrigger`、`PortalTrigger`、`ThirdPersonController`、`LevelDef`、`FlagIds`、`GameSession` 等非成员 C 文件。
> - 当前交付目录没有松散 `Assets` 副本；唯一源码交付物是上述 `.unitypackage`。

## 三、操作与流程

基础操作沿用灰盒：`WASD` 移动、鼠标转视角、`Shift` 奔跑、`空格` 跳跃、`E` 交互、`R` 回最近检查点、`Esc` 释放鼠标。

成员 C 战斗键位见文首表格。正式实际战斗中，默认普攻/技能数值会随成员 B 当前穿戴武器动态变化（见下）。

主线目标由 `GameFlowDirector.GetObjectiveText()` / `CurrentObjectiveText` 给出：

地狱（守火者 → 地狱印 → 传送） → 人间（主教 → 圣女？现身并保护主教 → 击败圣女？ → 主教说出真相并被击败 → 天界印 → 集齐双印开门） → 天界（审判天使（神体）） → 终局选择：`焚天` / `止火`。

存档：`Application.persistentDataPath/sheng_nv_save_v1.json`。当前 v3 保留 v1/v2 的场景、检查点、旗标、`collectedIds`、`selectedEnding`，并新增成员 B 的完整背包与装备槽物品实例（含随机词条）。

## 四、本次完善内容

### 1. 成员 B 模块接入（本轮重点）

- **最终角色面板 → 战斗属性**：`CombatStats` 实现 `ICombatStatsProvider` 与 `ICombatStatsDetails`，新增 `critRate / critDmg / lifeSteal / staggerResist`。`GameCombatBootstrap.preferMemberBPlayerStats = true` 时，自动挂载的玩家 `CombatStats.readFromItemGameManager = true` 并订阅成员 B `CharacterManager.StatsChanged`；生命上限、攻击、防御、暴击率、暴击伤害、击杀回血、削韧抗性从 `CharacterManager.Stats`（角色基线 + 武器 + 防具/饰品 + 词条）同步。装备改变上限时保持当前生命百分比，不会用旧值覆盖 B 面板。
- **成员 B 武器 → C 默认连段/技能**：`PlayerCombatController.useMemberBWeaponProfile = true` 且攻击数据由 C 自动生成时，读取 `GameManager.Equipment.Get(EquipSlot.Weapon)` 对应 `WeaponDef`：
  - `baseDamage` 已由 B `CharacterManager.Stats.attack` 计入，C 不重复相加；
  - `combo1 / combo2 / combo3` → 三个占位攻击的 `damageMultiplier`；
  - `attackSpeed` → `autoHitTime / attackTimeout` 的节奏缩放（以普通长剑 1.4 次/秒为基准）；
  - `range` → 命中距离；`stagger` → `poiseDamage`；`armorPen` → `AttackDefinition.armorPen`；
  - `passiveId` → `AttackDefinition.passiveStatusId`（`pas_bleed / pas_stun`）；
  - 穿脱/换武器通过 `StatsChanged` 自动刷新；手填的 `comboAttacks / skillAttack` 不会被覆盖（关闭 `useMemberBWeaponProfile` 即可完全手动）。
- **伤害/暴击/破甲/吸血**：`DefaultDamageCalculator` 优先读取攻击者 `ICombatStatsDetails.CritRate/CritDamage`，并按 `DamageInfo.armorPen` 扣减有效防御；`DamageService` 在受击方**实际死亡**后按 `lifeSteal × MaxHP` 治疗攻击者（被格挡未死不触发）。
- **B 敌人配置 → C 敌人/Boss**：
  - `EnemyArchetype.memberBCharacterId` 填 `CharacterTable.id`（如 `mob_hell_wraith / mob_church_guard / mob_inquisitor`）即可用 B 的 `maxHp/attack/defense/critRate/critDmg/moveSpeed/staggerResist/dropTableId` 覆盖占位值；`EncounterDirector` 的每个 `EnemySpawnEntry.memberBCharacterId` 也可直接在 Inspector 填。无 B id 时保留原来的强盗/雇佣兵/重甲骑士内置占位。
  - 四个 Boss 默认映射：`boss_firekeeper`（守火者）、`boss_bishop`（主教）、`boss_saint_q`（圣女？）、`boss_angel_judgment`（审判天使（神体））。`BossBase.Awake` 后读取对应 `CharacterDef` 基线并 `ResetVitals()`，`useMemberBCharacterData=false` 可回到占位数值。主教锁血阈值随 B 的 700 最大生命缩放为 175（25%）。
- **B 掉落表 → C 击杀奖励**：`LootDropService` 读取 `ConfigDb.DropTables`，按表级 `chance`、`Weighted` 权重抽 1、`Guaranteed` 每行 1 件，再用 `GameManager.Items.Roll` 生成实例并放入 `GameManager.Inventory`。`EnemyController.memberBDropTableId` / `autoGrantMemberBDrops` 控制；由 Boss 配置的掉落默认 `deliverRewardsEvenIfOverweight=true`（B 的演示初始背包本身可能超重，保底 Boss 掉落不会被 60 负重拒收；普通敌人仍遵守 B 负重）。
- **B StatusTable → C 战斗状态**：`EnemyController.ApplyStatus(statusId)` 读 `ConfigDb.Statuses`；`valuePerTick > 0` 实现持续伤害层数/刷新/跳伤（`pas_bleed`），`controlFlag == Stun` 打断前摇并进入硬直（`pas_stun`）。玩家命中带 `passiveId` 的 B 武器时自动施加到存活敌人。
- **B 背包装备 → C v3 存档**：`SaveData.version = 3`，新增 `List<ItemInstance> inventoryItems` 与 `List<SavedEquipmentEntry> equippedItems`（槽位索引 + 实例，只保存非空槽）。`PlayerItemsPersistence.Capture/Restore` 只调用 B `InventoryManager/EquipmentManager/CharacterManager` 公开接口；保留 `defId / instanceId / enhanceLevel / affixes`，不写回 B 配置 SO。
  - `GameSessionPersistence.Capture/Restore` 自动接入该桥；v1/v2 旧存档无物品字段时保持 B 当前状态不报错。
  - `GameFlowDirector.StartNewGame()` 以及旧 `BootMenu` 从 Boot 进入玩法场景时调用 `PlayerItemsPersistence.StartNewGame()`（B `GameManager.NewGame()`，重发演示初始装并重算面板）；`ContinueGame` 则从 v3 存档恢复背包/装备后重算。

### 2. 原有玩家、敌人、Boss 与流程能力

- `PlayerCombatController`：普攻连段、技能、输入缓存、连段重置、扇形多目标命中、翻滚取消/无敌帧/冷却、耐力消耗；`AnimEvent_HitWindowOpen/Close/AttackEnd` 留给成员 D 动画事件。可选格挡/招架默认关闭（`enableGuard=false`，设计大纲 v3.3 当前不做盾牌格挡动作）。
- `CombatStats`：`ResetVitals()`、耐力消耗/恢复、事件；`DamageService` 统一走 `IDamageCalculator`。
- `PlayerDamageReceiver / PlayerDeathHandler`：处理闪避/招架/格挡后扣血，死亡延迟后由 `GameFlowDirector.FailAndRetry` 从最近检查点重载。
- `EnemyController`：索敌/仇恨、受伤拉仇恨、脱战、带前摇攻击、攻击朝向/距离判定、韧性槽/受击硬直、招架硬直、击败事件。
- 四个 Boss 脚本均为同名专属类（已解决早期模板/重复定义）：守火者“赎罪计时”、主教→圣女？连续阶段、圣女？全角问号显示名与阶段增伤、审判天使可选二阶段。
- `GameFlowDirector`：地狱→人间→天界→结局状态机、任务文本、Boss/神印/结局旗标监听、延迟到新场景一帧后激活自动存档、检查点/失败重试；出生点/LevelDef 有 Inspector 字段与默认回退。
- `GreyboxPresentation` 三件套仍是 D 接口的日志/横幅占位，可用正式实现替换。

## 五、想改内容 / 对接点

### 1. 成员 B 数据入口（不改 B 文件）

- 角色/装备最终面板：成员 B 的 `Assets/Configs/Csv/CharacterTable.csv`、`WeaponTable.csv`、`EquipmentTable.csv`、`AffixTable.csv` → `Config/重新导入全部` → `Resources/Configs/*.asset` → `CharacterManager.Stats`。C 自动读取，无需复制数值。
- C 是否采用 B 面板：`GameCombatBootstrap.preferMemberBPlayerStats`；玩家 `CombatStats.readFromItemGameManager`；B 面板变化事件 `CharacterManager.StatsChanged`。
- C 是否采用 B 武器：`PlayerCombatController.useMemberBWeaponProfile`；默认攻击数据由 `AttackDefinition.CreateDefaultPlayerCombo/CreateDefaultPlayerSkill` 生成，B 字段映射见第四节。若手填 `comboAttacks/skillAttack`，C 不再覆盖这些资产。
- B 武器数值调整：改 `WeaponTable.csv` 的 `baseDamage/attackSpeed/range/combo1..3/critRateBonus/armorPen/stagger/passiveId` 后重新导入配置；无需改 C。`enhanceLevel` 目前 B 恒 0，以后开放强化时 C 会因 `StatsChanged` 自动刷新武器档，但强化倍率仍应由 B 的 `StatCalculator/WeaponDef` 提供。
- C 灰盒兜底（没有 B GameManager 或配置加载失败）：`GameCombatBootstrap.playerMaxHP/playerAttack/playerDefense/playerMaxStamina`、`AttackDefinition` 默认值、`EnemyArchetype` 内置值、`BossBase` 字段。

### 2. 普通敌人 / Boss / 掉落 / 状态

- 敌人：`EnemyArchetype.memberBCharacterId`、`preferMemberBCharacterData`、`dropTableIdOverride`；`EncounterDirector.waves[].spawns[].memberBCharacterId`。B `CharacterTable` 可取值如 `mob_hell_wraith / mob_hell_tortured / mob_hell_flame / mob_church_guard / mob_inquisitor / mob_believer`。
- Boss：`BossBase.memberBCharacterId`（默认已填四行）、`useMemberBCharacterData`、`deliverRewardsEvenIfOverweight`；`EnemyController.memberBDropTableId / autoGrantMemberBDrops / acceptStatusEffects`。
- 词条/面板数值入口仍是 B `StatCalculator`；C 只消费 `TotalStats` 的 `maxHp/attack/defense/critRate/critDmg/lifeSteal` 与 `BaseDef.staggerResist`。
- 掉落/状态扩展集中在 `Combat/LootDropService.cs` 与 `EnemyController.ApplyStatus/TickStatusEffects`；当前 `StatusTable.csv` 仅 `pas_bleed / pas_stun`，新增 Buff/其他控制类型时在此扩展即可。
- 调整招架/翻滚/连段节奏：`PlayerCombatController` 的 `enableGuard / guardKey / guardFrontAngle / parryWindow / blockDamageMultiplier / dodgeKey / dodgeStaminaCost / dodgeInvulnerableTime / dodgeCooldown / autoHitTime / inputBufferTime / comboResetTime`。注意 B 武器攻速会按基准 1.4 对其缩放。

### 3. 存档、流程与表现

- 存档字段：`Core/Save/SaveData.cs`（v3：`inventoryItems / equippedItems[].slotIndex,item`）；物品桥：`Core/Save/PlayerItemsPersistence.cs`；会话快照/恢复：`Core/Save/GameSessionPersistence.cs`；自动存档：`SaveCoordinator.autoSaveInterval / SaveNow(true)`。
- 关卡与目标：`Flow/GameFlowDirector.cs` 的 `hellLevelDef/mortalLevelDef/celestialLevelDef`、`hellSceneName/mortalSceneName/celestialSceneName`、三个 `*FallbackSpawn`、`progressPollInterval`、`reactToFlagChanges`；目标文本/结局读 `CurrentObjectiveText / SelectedEndingFlag / StageChanged / ObjectiveChanged`。
- 新流程旗标/占位 ID：`Flow/CampaignFlags.cs`；成员 B 的 Boss/主角 ID 映射：同文件 `MemberBCharacterIds`。
- 表现：改占位台词看 `Presentation/GreyboxStoryPresentation.cs`；正式实现 `ICombatPresentation / IStoryPresentation / IUIPresenter`，由 `PresentationSceneBinder` 自动发现 `MonoBehaviour` 实现写入 `CombatServices`。UI 启动/继续按钮可绑 `GameFlowBootBridge.NewGame / ContinueGame / TryContinueGame / HasSave`。
- D 的动画事件仍为 `PlayerCombatController.AnimEvent_HitWindowOpen/Close/AttackEnd`；Boss 击败可用 `BossDefeated`，普通敌人 `EnemyController.Defeated`。

## 六、验证情况

- 实际 `SVT0023` 的 Unity 2022.3.62f3c1 已重新编译：生成新的 `Assembly-CSharp.dll`（149,504 字节）与 `Assembly-CSharp-Editor.dll`（234,496 字节）；成员 C 新代码 0 错误、0 新警告，仅保留未改动的原灰盒 `AreaPrefabBuilder.cs` 两条 CS0219 警告。
- 在隔离工程克隆做了真实 Play Mode 集成冒烟，**40/40 全部通过，日志无运行时异常**；关键覆盖：
  - B `ConfigDb`/`GameManager`/`CharacterManager.Stats` 启动成功；初始长剑让 C 攻击从基线 10 变为 20。
  - C 自动挂载玩家后，B 面板与武器同步到 `CombatStats`、默认连段倍率 1.4、技能倍率 1.61、暴击率 0.05、暴伤 1.5。
  - 换 B 斧头 + 传奇胸甲后：C 攻击/生命/防御随 B 重算；斧头连段倍率 1.6、破甲 0.10、范围 2.4、`pas_bleed`、预计命中延迟 0.35s 均自动刷新。
  - v3 存档 JSON 往返：32 件背包物品、2 件已穿装备、随机词条数量保留；`NewGame(false)` 清空后恢复数量/攻防/生命/武器档全部一致；`PlayerItemsPersistence.StartNewGame()` 恢复初始长剑。
  - B `mob_hell_wraith` 把占位敌人覆盖为 HP45/攻击8/韧性20/移速3.2/`drop_mob_normal`；B 流血两跳使 HP 45→39；眩晕硬直 0.6s。
  - B 守火者行使 Boss HP600/攻击18/防御4/韧性200/掉落 `drop_boss_firekeeper`；主教 HP700，锁血阈值 175 正确；保底掉落 7 件实际生成并进入背包。
  - 暴击、破甲、击杀回血、B 随机词条、装备重算等数值路径均通过。
- 交付包已核对：GNU tar/gzip、40 个 GUID 条目（31 文件 + 9 目录）、151 个归档成员；包内每个 `asset`/`asset.meta`/`pathname` 与实际 `SVT0023` 的成员 C 文件逐字节一致。
- 原 `SVT0023` 非成员 C 文件未修改。本次 C 修改前的源码、旧包与本说明备份在工作区 `_svt_c_b_backup`。

## 七、当前边界（务必要看）

- **真实模型、动画、VFX、音频仍未接正式资源**：`GreyboxCombatPresentation / GreyboxStoryPresentation / GreyboxUIPresenter` 只是日志/横幅/状态占位，不是正式动作、Boss 血条或过场；成员 D 替换接口实现即可。
- **格挡/招架默认关闭**：按设计大纲 v3.3 当前不做盾牌格挡动作，`PlayerCombatController.enableGuard=false`，判定已实现，接动作后可开。
- **当前旧灰盒场景中的 Boss 仍是 `SceneInteractable` 占位**：没有自动改成真实 Boss 实体；四个新 Boss 脚本需挂到场景对象/Prefab 并设置 `CombatStats`/`attack` 才会走 C 的真实战斗。旧 E 交互模拟流程仍可继续跑通主线。
- **分波遭遇 / 普通敌人需手工布置**：当前场景没有自动添加 `EncounterDirector/EnemyController`；Inspector 放置并配 Prefab、`fallbackArchetype` 或 B `memberBCharacterId` 后生效。B 的 `EnemyArchetype` 内置三职业只是占位，B 表当前列出的 11 个角色（1 主角+6 普通+4 Boss）才是表驱动基线。
- **B 武器目前按同一个近战占位控制器处理**：长剑、战斧、战锤、长弓、十字弩共享连段控制器/扇形判定，没有箭矢弹道、弓弩蓄力或换弹；但攻击力、攻速、连段倍率、范围、破甲、削韧、双被动 `pas_bleed/pas_stun` 已接入。正式武器动作/投射物接 D 或后续扩展。
- **B 目前开放的系统有限**：只消费 `StatusTable` 的持续伤害/眩晕两个占位行；没有通用 Buff 管理器、强化/镶嵌/套装效果（B 字段预留、enhanceLevel 恒0）。`lifeSteal` 按 B 注释“击杀回血”处理，不是每次命中吸血。
- **B 初始演示背包刻意超重**：普通敌人掉落可能因超过 60 负重被 B Inventory 拒绝并写日志；Boss 默认保底无视负重进包（`deliverRewardsEvenIfOverweight`），普通敌人可设 `autoGrantMemberBDrops=false` 或等 B 删除演示塞满的武器。
- **旧 `BootMenu` 未改**：其开始游戏仍调基础 `GameSession.ResetForNewGame`；自动引导检测到“Boot→玩法场景”时会补 `PlayerItemsPersistence.StartNewGame()` 与删旧档。`GameFlowBootBridge` 已提供 `NewGame/ContinueGame/TryContinueGame/HasSave` 给 D 接新 UI，但旧菜单本身没有继续按钮。
- 包不含独立场景/Build/可执行文件，需要已有灰盒基础工程 + 成员 B 模块；未修改 B 的脚本/配置/资源。
