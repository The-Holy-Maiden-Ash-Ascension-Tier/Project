# SVT0023 隐藏普攻索敌版同步交付说明

同步日期：2026-12-30　引擎：Unity 2022.3.62f3c1（Built-in RP / 旧 Input Manager）

本版取代同日的“普攻锁敌 + 镜头锁定”版本：**镜头锁定、镜头锁定代码及所有可见锁定标识全部移除**，只保留完全隐藏的普攻自动索敌/转向辅助，并强化了连段、移动目标、目标接替、闪避接缓存之间的连贯性。

## 一、最终结果

- **没有镜头锁定**：镜头始终是原版的自由第三人称镜头，鼠标观察、镜头位置/旋转、WASD 相对镜头移动都保持原有逻辑；索敌只改角色朝向，从未接管或改写镜头。`ThirdPersonController.cs` 已恢复为**上一轮镜头锁定改动之前**逐字节一致的版本，所有 `lockCamera* / IsCameraLocked / SetCameraLockTarget / ClearCameraLock / UpdateLockedCamera` 均不存在。
- **没有可见标识**：不绘制四角括号、不显示「◆ 锁定」、不改底部操作提示、不改 Boot 提示。`GreyboxRuntimeOverlay.cs` / `BootMenu.cs` 已恢复为**上一轮镜头锁定改动之前**逐字节一致的版本；`DrawTargetLock`、`lockStyle` 及上一版新增的 HUD 文案均已删除。`PlayerAttackTargetingController` 不引用任何 `Camera`、`OnGUI` 或 `GUI` API，是纯内部逻辑。
- **隐藏普攻索敌保留并重做**：点击有效左键普攻（或 `TryAttack`）时，自动在 9m 内选最近的合格怪物并**在动作方向写入前转向它**；没有 UI 标记、没有相机变化、没有对外可见状态。
- **连贯性增强**：已交战目标优先；正在挥击/闪避时再点击只入缓存、保留/选定目标而不瞬间拧断当前动作方向；起手那一帧才对齐；挥击期间按 720°/s 平滑追踪移动目标；目标死亡/脱战后优先接替仍交战者、不打断四连与输入缓存；目标真正脱战或挥空一期后才遗忘偏好。
- **零场景改动**：`GameCombatBootstrap` 运行时自动挂载 `PlayerAttackTargetingController` 并接线，无需改场景、Prefab、挂引用，也不改敌人 AI、Boss、成员 B 数据表/CSV、原动作包或 Packages。
- 主工程最终编译 **0 error**，唯一 warning 为原有 `AreaPrefabBuilder.cs(231,19) CS0219`。隔离副本 Play Mode：数值/行为 **88 PASS / 0 FAIL**，画面 **24 PASS / 0 FAIL**。把最终包覆盖导入“上一版镜头锁定工程”后再次 Play Mode **88 PASS / 0 FAIL**，0 Error/Exception/Assert。

## 二、实际规则（全隐藏）

### 1. 什么时候选敌、选谁

- 触发：`PlayerCombatController.Update()` 在原左键输入/光标/UI 门禁通过后，先调用隐藏的 `NotifyAttackTargetingIntent()`，再按原逻辑 `BufferAction(Attack)`；`TryAttack()` 起手前调用同一回调。`OnBasicAttackIntent()` 在 `BeginAction()` 之前运行，所以第一刀的动作方向、反馈方向都使用转向后的 `transform.forward`。
- 候选：激活、存活、`Team == Enemy` 的 `EnemyController`（含 `BossBase` 派生），且水平距离 ≤ `autoTargetRange=9m`、高度差 ≤ `autoTargetVerticalTolerance=3m`、`!IsReturningHome`；`requireLineOfSight=true` 时从玩家胸口到怪物胸口的物理射线不被第三方碰撞体遮挡（忽略触发器、玩家自身与目标自身）。
- 选择优先级（本次完善）：
  1. 在这些合格候选里，**优先选已经与玩家交战的目标**（`IsAggro && !IsReturningHome && CurrentTarget == 玩家`），避免在多怪混战中追着未入战的近处旁观者打；
  2. 没有合格的交战候选时，选水平距离最近者；同距优先更正前方、再按实例 ID 稳定决胜；仍没有则不选、不转、不动镜头，按原逻辑挥空。
- 已有目标且仍与玩家交战的，后续点击/连段保持它，不每段重新找目标，不会被旁边更近的怪抢走。

### 2. 转向与连段连贯性

| 情况 | 行为 |
|---|---|
| 空闲时点击普攻 / `TryAttack()` 起手 | 选中/保留目标后**立即**水平转向它，再 `BeginAction`；保证第一刀方向正确，不会先挥空再慢慢转。 |
| 正在普攻时再次有效左键 | 只保留/确定下一击目标并写入原输入缓存；**不瞬间 Snap、不改当前段已经形成的朝向**，当前挥击轨迹不被打断。当前段结束后同一帧无缝接 `Attack2→Attack3→Attack4`，起手帧再对齐目标（通常已对齐）。 |
| 挥击期间目标移动 | 每帧 `Quaternion.RotateTowards` 以 `attackTurnSpeed=720°/s` 平滑跟随目标；目标被角色/旗翼挡住也不影响逻辑，镜头不参与。四连各段的实际命中仍只用角色真实 `forward` 与原范围/角度结算。 |
| 正在闪避时点击左键 | 为下一次普攻内部记下目标并写入原缓存，但**不抢闪避朝向**；闪避结束那帧若缓存起手，先在 `TryAttack` 对齐目标再起手。闪避动作、体力/无敌帧/位移全不变。 |
| 当前目标在挥击中途死亡或被隐藏/销毁 | 立即从仍与玩家交战的其他怪物中按最近原则接替；继续当前挥击的平滑跟随，不丢缓存、不打断四连，下一段照常衔接。没有其他交战者才清空内部目标（不强停已在播放的收招）。 |
| 当前目标活着但失去仇恨/脱战回位 | 有别的交战者就接替，没有就遗忘内部目标；不影响当前正在收招的动作状态机与自由镜头。 |
| 点了未入战的目标 | 标记 `IsAwaitingCombat`，仅当本次普攻/闪避仍进行且目标仍在范围内时暂留；命中入战自动转正式。挥空/闪避取消/动作结束仍未入战则遗忘，不会长期吸附，内部标记始终不可见。 |
| 玩家死亡 / `ResetCombatState` / 回检查点 | `PlayerCombatController` 调用 `ReleaseTarget()` 清空隐藏目标；不涉及镜头或 UI。 |

### 3. 参数（默认值即生效，均在玩家运行时组件上）

| 组件 | 字段 | 默认 | 说明 |
|---|---|---:|---|
| `PlayerAttackTargetingController` | `enableAutoTarget` | `true` | 隐藏索敌总开关；关掉后不选敌/转向，已有内部目标下一帧清空 |
| | `autoTargetRange` | `9m` | 自动寻找新目标最大水平距离（接替已交战者不受该距离限制） |
| | `autoTargetVerticalTolerance` | `3m` | 自动选敌最大高度差 |
| | `requireLineOfSight` / `lineOfSightMask` | `true` / `~0` | 自动选敌视线遮挡门禁 |
| | `attackTurnSpeed` | `720°/s` | 挥击期间跟随移动目标的角速度；空闲起手仍瞬间对齐 |
| `GameCombatBootstrap` | `autoAttachAttackTargeting` | `true` | 运行时自动挂载并接线新的隐藏索敌组件 |

没有任何镜头锁定参数；`ThirdPersonController` 不再有相关字段。

## 三、代码与资源变更

### 新增

| 路径 | 职责 |
|---|---|
| `Assets/_Project/Scripts/Combat/PlayerAttackTargetingController.cs` | 唯一正式隐藏索敌组件，GUID `5d967f0a7e012564098d43d79e6f26ae`。只依赖 `PlayerCombatController / CombatStats / transform`；负责候选选择、交战优先、内部目标保持、跨目标接替、起手对齐、挥击平滑跟随；不引用 Camera/GUI。`[DefaultExecutionOrder(-5)]` 使其在 `PlayerCombatController.Update` 的命中检查前更新追踪朝向，点击回调则即时对齐。 |

### 修改（仅 3 个正式脚本）

| 路径 | 关键修改 |
|---|---|
| `Combat/PlayerCombatController.cs` | `attackTargetingBehaviour` 自动查找与接线；有效左键分支在 `BufferAction` 前、`TryAttack` 在 `BeginAction` 前调用同一隐藏 `NotifyAttackTargetingIntent()`；`HandleOwnerDied()/ResetCombatState()` 调 `ReleaseTarget()`。其余四连/闪避/缓存/体力/命中/伤害代码原样。 |
| `Bootstrap/GameCombatBootstrap.cs` | 新增 `autoAttachAttackTargeting=true`；`EnsurePlayerCombatForActiveScene()` 运行时 `AddComponent<PlayerAttackTargetingController>()` 并绑定，重复调用幂等。 |
| `Editor/BlackSaintessIntegrationSetup.cs` | 正式导出清单加入新索敌脚本；并保留旧 `PlayerTargetLockController.cs` 路径用于覆盖导入兼容（见下）。 |

### 回退 / 删除上一版新增

- `Player/ThirdPersonController.cs`、`Presentation/GreyboxRuntimeOverlay.cs`、`UI/BootMenu.cs`：**逐字节恢复为上一轮镜头锁定改动之前的版本**，不含任何镜头锁定/HUD 锁定标识/提示。
- 原 `Combat/PlayerTargetLockController.cs` 的 MonoBehaviour 镜头锁定实现已完全删除；为兼容“项目里已经导入上一版镜头锁定包”的覆盖升级，旧路径现在只有一个 `[Obsolete]` 的 **非 MonoBehaviour 静态占位类**，运行时不会挂载、不读写任何东西，仅用于在导入新包时覆盖掉旧脚本，避免残留旧 API 引用。新逻辑在新文件中。
- 未修改：所有场景 `.unity`、`Player.prefab`、敌人 Prefab、`EnemyController.cs`/Boss、`AttackDefinition.cs`、原 `Assets/SaintPlayable/` 动作包、配置表/CSV、Packages/ProjectSettings。没有新增任何镜头、输入或 UI 依赖。

## 四、`D:\黄梓镰 (动作）` 同步内容

| 文件/目录 | 说明 |
|---|---|
| `ShengNvAction_UnityPackage.unitypackage` | **已更新为隐藏索敌版整合包**（Unity 官方 `AssetDatabase.ExportPackage` 导出）。 |
| `README_导出说明.md` | 本说明。 |
| `历史备份_20261230_移除镜头锁定前/` | 本次同步前的上一版“镜头锁定 + 可见标识”交付包（18,624,047 bytes，SHA-256 `8ea2f275d154b0b9fbdcae9c512bb78570965cf91958676851825fd209bc7ad8`）与原说明（19,648 bytes）。 |
| `历史备份_20261230_普攻锁敌镜头锁定前/` | 更早一轮（未加任何索敌的四连 + 右键闪避）交付包与原说明，上一轮已有，本次保留未动。 |

最终整合包：**18,623,205 bytes，SHA-256 `8f244d7421c53f0ba63e8aa5c74517d02aff86ccd7d4570afa640b1906b0b3d4`**。

包内清单核对：**49 个 GUID 条目 = 44 文件 + 5 目录**。比上一版多出的正式文件是 `PlayerAttackTargetingController.cs`；旧 `PlayerTargetLockController.cs` 被替换为兼容占位；所有期望路径无缺无多，所有 asset 与 asset.meta 与正式工程逐字节一致，GUID 与工程 meta 一致且唯一。详见 `交付导出\交付包清单.json`、`交付导出\交付包校验结果.txt`。

### 导入

1. 关闭占用目标工程的 Unity；备份目标工程 `Assets`。
2. Unity 2022.3.62f3c1 打开工程，`Assets → Import Package → Custom Package…` 选新包并全选 Import；或命令行 `Unity.exe -batchmode -nographics -quit -projectPath "<工程>" -importPackage "<ASCII路径的新包>"`。**上一版镜头锁定工程可直接覆盖导入**，旧路径兼容占位会覆盖旧控制器，无需手删文件（本次已用此路径实测通过）。
3. 等待编译结束，直接 Play `Assets/_Project/Scenes/01_Hell.unity`（或 Boot 进入）。无需拖任何引用；`GameCombatBootstrap` 自动挂载隐藏组件。
4. 主工程 `D:\unity project\SVT0023` 已落盘并最终编译，无需再次导入。

## 五、验证证据与边界

验证目录：`D:\unity project\SVT0023\验证记录\普攻索敌_隐藏版_20261230\`

- `验证结果\最终编译.log`：主工程最终批处理编译 exit 0，0 error；唯一 warning 是原有 `AreaPrefabBuilder.cs(231,19) CS0219`。
- `验证结果\PlayMode_数值验收.txt`：开发隔离副本（独立 productName，真实 `01_Hell` / 自动引导 / 黑色圣女动作包 / `EnemyController`），**88 PASS / 0 FAIL**；`验证结果\PlayMode_画面验收.txt` 为同一隔离副本带渲染验收，**24 PASS / 0 FAIL**。
- `验证结果\上一版工程覆盖导入_PlayMode.txt` + `上一版工程覆盖导入最终包.log`：隔离的上一版镜头锁定工程（含旧 HUD/ThirdPerson 镜头锁定代码）**只覆盖导入最终新包**后，关键文件与主工程逐字节一致，Play Mode **88 PASS / 0 FAIL**。
- `验证结果\交付包Unity导出.log`、`交付导出\交付包清单.json`、`交付导出\交付包校验结果.txt`。
- `截图\01..05` 与 `_screenshots_overview.jpg`：真实 `01_Hell` 出生点的隐藏索敌回放；蓝色胶囊是隔离验收脚本运行时创建的临时靶怪，不在正式工程/交付包。
- `测试脚本\`：本轮临时 Play Mode 驱动，未放进正式 Assets/交付包。

数值/行为轮逐项复核（88 条 PASS）覆盖：

1. 自动引导仅挂载新的 `PlayerAttackTargetingController`；旧 `PlayerTargetLockController` 不是 MonoBehaviour、玩家上无该旧组件；`ThirdPersonController` 无任何 CameraLock 字段/属性/方法；`GreyboxRuntimeOverlay` 无 `DrawTargetLock/lockStyle`；Overlay/Boot/ThirdPerson 源码无锁敌/镜头锁定文字，新索敌源码不含 Camera/GUI API。
2. 侧方 2m 近怪 vs 前方 5m 远怪：点普攻选最近者并在起手瞬间转向（侧方 90°，dot=1.00000）；首刀真实命中扣血/入战；起手、命中、收招每一步镜头旋转与初始自由镜头完全一致（`cameraFree=True`，前向不变）。
3. **完整四连**：真实动作包 `Attack1→Attack2→Attack3→Attack4`，三个缓存节点均无缝同帧接段，actionId 连续；四段命中 4 个不同 actionId 的真实 `AttackHit`，目标持续掉血；全程镜头前向/旋转完全不变（不是截图观感，是每步 Quaternion 角度断言）。
4. 四连过程中第1/2/3段分别把目标横移 45°/-35°/+35° 并模拟“有效左键点击 → Notify + Buffer”：点击瞬间朝向保持不变（立即面向仍≈cos 原夹角，不 Snap）、随后平滑追到 dot>0.99、下一段无缝继续；最终四连全部命中同一目标。
5. 多目标优先：近处未入战 1.8m、右侧已交战 3.2m，点普攻选择并转向已交战的 3.2m 怪。
6. 目标在命中前被击杀：当前挥击不中断并平滑转向已交战的 B（不选未入战的 C）、原 Attack1 的命中事件真实结算到 B、缓存输入无缝接 Attack2 并同样命中 B；全程镜头不动。
7. 原目标活着但 `ClearAggro()`：自动接替仍交战的另一只并平滑面向；另一只也 `ClearAggro()` 后内部目标清空，不中断挥击，全程不影响镜头。
8. 范围外 10.2m 不选；墙后 4.5m 受视线门禁拒绝，移除遮挡后可立即面对；8m 未入战目标点后暂留、挥空一期结束后自动遗忘；所有场景镜头都自由。
9. 闪避→缓存：无目标右键闪避后，在闪避中模拟有效左键只记目标/缓存、不抢闪避朝向；闪避结束立刻接出 `Attack1`，此时才对齐并真实命中入战，全程无镜头转动。
10. 所有轮 Error/Exception/Assert=0。

### 边界

- 批处理 Game View 没有可锁定的真实鼠标光标（沿用前轮已记录边界）。数值轮在**先断言正式默认 `blockInputWhenCursorUnlocked==true`、`dodgeKey==Mouse1`**之后，仅在该隔离测试进程内把 `blockInputWhenCursorUnlocked` 临时设为 false，让模拟有效点击产生的输入缓存不被批处理光标状态清掉；同时用反射按 Update 中完全相同的顺序调用私有 `NotifyAttackTargetingIntent()` + `BufferAction(Attack)` 模拟“攻击中有效左键”。未做 OS 级物理鼠标注入；正式左键分支、`TryAttack`、右键/`TryDodge` 的代码路径均为同一套真实逻辑。
- 数值轮在真实 `01_Hell` 内把玩家移到无场景几何的远端坐标，用真实 `EnemyController + CombatStats + CapsuleCollider` 测试怪；所有伤害、入战、清仇、死亡均由真实组件路径结算，无直接写目标状态。画面轮留在真实出生点，蓝柱靶怪是隔离测试临时运行时创建、Unlit 材质以便识别。
- 截图为 `Camera.Render` 的真实场景相机输出，不含 OnGUI；“没有锁定 UI 标识”由 Overlay/Boot 文件的逐字节回退 + 类型反射无 `DrawTargetLock/lockStyle` + 源码文本检查验证，并非靠相机截图像素判断。
- 镜头原本就不处理墙体碰撞（本次恢复原逻辑），因此自由镜头仍可能像旧版一样被场景遮挡；这不是本次新增行为。自动转向只负责角色朝向，不增加攻击距离/不保证超出刀长的攻击命中。

## 六、回退

- D 交付目录：把 `历史备份_20261230_移除镜头锁定前\ShengNvAction_UnityPackage.unitypackage` 与同目录 README 覆盖回 D 根目录，即回到上一版“镜头锁定 + 可见标识”（若想回到更早无索敌版，用 `历史备份_20261230_普攻锁敌镜头锁定前\`）。
- 主工程源码：`验证记录\普攻索敌_隐藏版_20261230\改动前备份_镜头锁定版\` 有本次改动前 7 个正式脚本的逐字节副本（文件名用 `__` 分隔路径）；覆盖回原路径并重新打开 Unity 即回到上一版。若要回到“完全没有普攻索敌”的正式版本，可用 `验证记录\普攻锁敌与镜头锁定_20261230\改动前备份\` 的 6 个脚本覆盖并删除 `PlayerAttackTargetingController.cs` 与旧 `PlayerTargetLockController.cs`（或让其恢复旧内容）。
- 单功能关闭：在 `GameCombatBootstrap` 上取消 `autoAttachAttackTargeting` 可不再挂载；或对已挂载的 `PlayerAttackTargetingController` 设 `enableAutoTarget=false`，下一帧遗忘内部目标，原四连/闪避/自由镜头照旧。
