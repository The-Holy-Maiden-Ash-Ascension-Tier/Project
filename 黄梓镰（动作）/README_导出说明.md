# SVT0023 普攻防穿模修复同步交付说明

同步日期：2026-12-30　引擎：Unity 2022.3.62f3c1（Built-in RP / 旧 Input Manager）

基线：同日“隐藏普攻索敌版”（无镜头锁定、无任何可见锁定标识）。本次只修复**普攻时角色冲进怪物身体造成穿模**的问题，不改索敌、连段、镜头、UI、伤害或敌人 AI。

## 一、最终结果

- **穿模根因**：原动作包 `Attack1` 的命中判定在约 0.366s~0.412s 就已发生，但包内 `attack` 位移曲线主要在这之后继续把角色向前推（四连请求位移合计 2.6m，首段 1.6m）。此前只靠 `CharacterController.Move` 与怪物胶囊做最后碰撞：真实 `02_Mortal` 的 `Boss_bishop` 胶囊半径 0.55m、玩家胶囊半径 0.35m+skin 0.08m，实测角色被卡在中心只隔 **0.98m** 的接触面，小怪也只会停在两胶囊半径和处。对带肩甲/披风/旗帜轮廓的角色与怪物，这个间距明显重叠，所以打起来会穿进对方模型。
- **修复方式**：在 `SaintPlayableActionAnimator` 的普攻根位移上增加贴身间距保护，按隐藏普攻索敌的当前目标计算本帧允许前进量，并在已经过近时用 `CharacterController` 向后退让：
  - 普攻前冲最多把角色带到 **`attackMinTargetDistance=1.4m`** 的水平脚底中心距；
  - 已经比 1.4m 更近时，在起手/挥击期间以最多 **`attackBackstepSpeed=9m/s`** 平滑后让到安全间距，不等下一次点击；
  - 到达安全线后保留正常动画、手感和四连，不冻结整段位移：2m 起手仍保留约 0.596m 的合理前冲，只扣住会穿入多余部分；
  - 4 段命中判定、范围、角度、伤害完全继续走原有逻辑，四连四段仍全部真实命中。
- **完全不动上一轮已确认的内容**：隐藏普攻索敌、已交战优先、起手对齐、挥击平滑跟随、死亡/脱战接替、闪避后接出；自由镜头；无锁定/无可见标识。`PlayerAttackTargetingController.cs`、`PlayerCombatController.cs`、`ThirdPersonController.cs`、`GreyboxRuntimeOverlay.cs`、`BootMenu.cs`、bootstrap 均未改。
- 主工程 Unity 批处理最终编译 exit 0、**0 error**、无新增 warning（原项目仅有的 `AreaPrefabBuilder.cs(231,19) CS0219` 仍未触碰）。
- 最终代码 Play Mode：防穿模专项 **30 PASS / 0 FAIL**；上一轮隐藏索敌全量回归 **88 PASS / 0 FAIL**、画面回归 **24 PASS / 0 FAIL**。仅覆盖导入最终包到上一版工程的隔离副本再验：防穿模专项 **30 PASS / 0 FAIL**。所有测试 0 Error/Exception/Assert。

## 二、具体逻辑（只改普攻根位移）

修改文件只有 `Assets/_Project/Scripts/Presentation/SaintPlayableActionAnimator.cs`。

### 1. 普攻前冲截断

- 普攻每帧仍按原 `Data.json` 的位移曲线、原时限计算 `requestedDelta`（所以动作时间轴、下段衔接时点、动画播放速度完全不变）。
- 当 `preventAttackOverlap=true` 且当前有活着的隐藏普攻目标时，先求本帧沿 `transform.forward` 能前进的最大量，使移动后到目标的水平中心距不低于安全间距：
  - 默认安全线为 `attackMinTargetDistance = 1.4m`，外加仅 5mm 的数值滞回带（`AttackSpacingBoundaryTolerance`），避免 `CharacterController` 在边界附近每帧前进 1mm 又后退 1mm 的微抖；
  - 若朝目标垂直分量前进，则解 `|target - (player + s*forward)| >= 安全间距` 的允许步长；不再朝目标靠近时不限制；已经在线内则本帧前冲为 0。
- 被扣下的只是“实际水平位移”，不会倒退动作曲线、不会重播或拖慢动作；诊断 `AttackMotionPreventedBySpacing` 累计扣下的前冲量，`RequestedRootMotionDistance - AppliedRootMotionDistance ≈ 扣下量`。
- 安全间距还有招式范围上限：`min(attackMinTargetDistance, CurrentAttack.range - attackReachSafetyMargin)`。当前全部武器 range 最小 2.2m、默认四连 2.15m~2.7m，所以实际都取 1.4m；以后若有人自定义 ultra-short range，也不会因为防穿模把目标挡在攻击范围之外。

### 2. 已过近时平滑后让

- 若起手时/挥击中途角色到目标中心距 `< 1.4m`（例如玩家已走到碰撞接触面约 0.9m，或目标在挥击途中逼近），相邻逻辑会用 `CharacterController.Move(away * step)` 沿远离目标的方向逐步让位：
  - 每帧最大后让 `attackBackstepSpeed * Time.deltaTime`（默认 9m/s），不会瞬移；通常 0.04s 左右就回到安全距离，剩余挥击只在安全线前停步；
  - 仍走 `CharacterController`，角色身后若有墙/障碍会被正常阻挡，不会借后让穿墙；
  - 后让期间隐藏目标、朝向、当前段与缓存输入全部保留，后让完成后仍能命中。实测从 1.0m 起手，0.044s 内进入安全容差，随后稳定在 1.4004m，远早于 0.366s 的命中判定，首刀真实扣血 20。

### 3. 不影响范围

- 该保护只在 `preventAttackOverlap=true` 且 `PlayerAttackTargetingController.CurrentTarget` 存在并存活时生效；未选到目标的普攻仍完全按原曲线移动。只覆盖普攻，闪避 `Dodge/DodgeWalk/DodgeRun` 的位移动画与无敌逻辑完全未改。
- 不修改敌人 AI、敌人 CapsuleCollider、场景、Prefab、成员 B 配置；不修改命中判定/伤害。此修复不是全局角色物理重做，而是针对“普攻前冲钻进当前索敌目标”的间距治理。

### 4. 可调参数（`SaintPlayableActionAnimator` Inspector，均有默认值）

| 字段 | 默认 | 作用 |
|---|---:|---|
| `preventAttackOverlap` | `true` | 普攻防穿模总开关；关闭就恢复原曲线原碰撞行为（不推荐） |
| `attackMinTargetDistance` | `1.4m` | 与当前普攻目标的水平脚底中心最小间距；比玩家+普通怪胶囊半径和大 0.6m，用来避免身体/披风穿入 |
| `attackBackstepSpeed` | `9m/s` | 已过近时通过 `CharacterController` 后让的最大速度；0 = 只阻止继续前冲，不主动后让 |
| `attackReachSafetyMargin` | `0.35m` | 安全间距相对当前招式 range 保留的余量；保证不会为了防穿模把目标推出自己的攻击范围 |
| `attackTargeting` | 自动获取 | 读取当前隐藏普攻目标；留空时 `BindReferences` 自动 `GetComponent` |

## 三、D 目录同步

| 文件/目录 | 说明 |
|---|---|
| `ShengNvAction_UnityPackage.unitypackage` | **已更新为防穿模修复版整合包**（Unity 官方 `AssetDatabase.ExportPackage` 导出）。 |
| `README_导出说明.md` | 本说明。 |
| `历史备份_20261230_穿模修复前/` | 本次修改前上一版“隐藏普攻索敌版”交付包（18,623,205 bytes，SHA-256 `8f244d7421c53f0ba63e8aa5c74517d02aff86ccd7d4570afa640b1906b0b3d4`）与原说明 17,312 bytes。 |

最终新包（防穿模版）：**18,625,159 bytes，SHA-256 `6e4a388371611fed50568d4747da49bcde816a5e76c22c446d25b30eb21853cd`**。

包内清单核对：**49 个 GUID 条目 = 44 文件 + 5 目录**（与上一版相同路径集合，无新增/删除正式文件）；所有 asset/asset.meta 与正式工程逐字节一致，GUID 与工程 meta 一致且唯一。详见 `交付导出\交付包清单.json`、`交付导出\交付包校验结果.txt`。

### 导入

1. 关闭占用目标工程的 Unity，先备份 `Assets`。
2. Unity 2022.3.62f3c1 打开工程，`Assets → Import Package → Custom Package…` 选新包并全选 Import；或 `Unity.exe -batchmode -nographics -quit -projectPath "<工程>" -importPackage "<ASCII路径的新包>"`。旧版隐藏索敌工程可直接覆盖导入（本次已实测），只需要更新 `SaintPlayableActionAnimator.cs` 等包内文件，无需手动接线。
3. Play `Assets/_Project/Scenes/01_Hell.unity` 或从 Boot 进入；`GameCombatBootstrap` 仍自动挂载，新参数默认生效。
4. 主工程 `D:\unity project\SVT0023` 已落盘并最终编译，不用重复导入。

## 四、验证证据

验证目录：`D:\unity project\SVT0023\验证记录\普攻穿模修复_20261230\`

- `验证结果\最终编译.log`：最终正式主工程批处理编译 exit 0，0 error，无新 warning。
- `验证结果\PlayMode_防穿模专项验收.txt`：最终代码、开发隔离副本（独立 productName，真实 `01_Hell`/真实自动引导/动作包/EnemyController），**30 PASS / 0 FAIL**：
  - 2.0m 起手完整四连，后台真实循环缓存点击：经过全部 `Attack1→Attack2→Attack3→Attack4`，四个不同 actionId 的 `AttackHit`，8000 HP 目标真实掉到 7904，**逐帧采样的最小中心距=1.4043m，收招终点=1.4043m**；`requested=2.6000m, applied=0.5957m, prevented=2.0047m, backstep=0.0000m`。不再像旧版那样滑到 0.98m/0.9m 而与目标模型重叠，也没有冻结全部前冲。
  - 1.0m 过近起手：0.044s 时已进入安全容差，随后稳定 1.4004m；`backstep=0.4004m`，前冲完全被截住、无叠加前移，仍然真实命中并扣血 20（5000→4980），终态距离 1.4004m。
  - 挥击中途把目标移到玩家身前 1.05m：不依赖下一次点击，0.16s 内通过持续后让恢复 1.4004m；同一段普攻保持、仍正对目标（facing dot≈1）、收招仍安全。
- `验证结果\回归_隐藏索敌数值验收.txt` + `回归_隐藏索敌画面验收.txt`：最终代码上重跑上一轮原 88 条/24 条测试，全部 PASS / 0 FAIL。证明四连时序、移动目标平滑跟随、攻击中点击不瞬转、交战优先、目标死亡/脱战接替、闪避缓存、无镜头/无 UI、零错误全部保持。
- `验证结果\02_Mortal_穿模基准探针.txt` 与 `02_Mortal_穿模修复后探针.txt`：同一真实 `02_Mortal` Boss 场景的只读实测对照：
  - 修复前：`Boss_bishop`（胶囊半径0.55m、玩家0.35m）2.0m起手，命中后根位移继续推进，最终中心距 **0.980m**，`requested=1.6, applied=1.02`；
  - 修复后：相同 2.0m 起手仍命中（血700→681.5），`requested=1.6, applied=0.595m`，最终稳定中心距 **1.405m**；全程没有更近的采样，目标存活且仍交战。
- `交付导出\交付包清单.json` / `交付包校验结果.txt` / `验证结果\交付包Unity导出.log`：最终包大小、哈希、49 条目逐字节校验全过。
- `验证结果\上一版工程覆盖导入最终包.log` + `上一版工程覆盖导入_防穿模验收.txt`：隔离的“上一版隐藏索敌工程”覆盖导入最终包后，动作适配器与主工程逐字节一致，防穿模验收 **30 PASS / 0 FAIL**。
- `截图\`：最终代码在真实出生点同场景的 5 张相机输出；`_before_after_clipping.jpg` 是同一测试机位的直接对照（修复前角色站入蓝柱内部/阴影重叠 vs 修复后两者轮廓清晰分开）。

### 边界

- 穿模是视觉/模型问题，没有通用的“像素级不穿插”物理定义；本修复采用脚底水平中心距这一可量化、与玩法一致的安全间距。默认 1.4m 经普通胶囊/真实 Boss 胶囊与截图检查；若某种怪物模型异常宽大，可在 Inspector 适当调大 `attackMinTargetDistance`（范围安全上限会自动保护）。
- 实测靶怪是隔离测试在运行时创建的真实 `EnemyController+CombatStats+CapsuleCollider` 蓝柱；真实 Boss 探针为 `02_Mortal` 现有 Boss 的只读实测，非整场 Boss 战通关测试。角色与怪物动画播放/武器挥击期间的手部/旗帜/武器轮廓仍可能短时靠近，但身体中心不再进入对方核心模型；需要“武器完全不接触”的纯视觉要求不属于此碰撞间距范围。
- 后让仍由 `CharacterController` 执行：若角色背后紧贴墙体/障碍，物理上无法退够 1.4m 时以现实可达距离为准，不会穿墙；自动前冲截断仍然有效。
- 截图由 `Camera.Render` 输出，不含 OnGUI；上一轮已经证明无锁定标识。本轮未改任何 UI/镜头脚本。

## 五、回退

- D：用 `历史备份_20261230_穿模修复前\ShengNvAction_UnityPackage.unitypackage` 与同目录 README 覆盖回 D 根目录，即可回到上一版隐藏索敌（无防穿模间距）的状态。
- 主工程源码：`验证记录\普攻穿模修复_20261230\改动前备份\Assets___Project__Scripts__Presentation__SaintPlayableActionAnimator.cs` 是本次改动前逐字节副本；覆盖回 `Assets\_Project\Scripts\Presentation\SaintPlayableActionAnimator.cs` 重开 Unity 即回退。其它被备份脚本本轮未改。
- 单功能关闭：对 `SaintPlayableActionAnimator` 设 `preventAttackOverlap=false`（或 `attackBackstepSpeed=0` 仅停步不后让）；原隐藏索敌/自由镜头/四连逻辑不变。
