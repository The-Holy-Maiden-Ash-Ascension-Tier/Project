# BlackSaintess 动作包四连同步交付说明

同步日期：2026-12-30　引擎：Unity 2022.3.62f3c1（Built-in RP / 旧 Input Manager）

## 一、最终结果

- `BlackSaintess.unitypackage` 已原样导入 SVT0023 的 `Assets/SaintPlayable/`；导入后与源包的 asset / asset.meta 共 62 个文件逐字节一致，0 差异。
- 正式玩家已改为由动作包真实 FBX 驱动：`Idle / Walk / Run`、四连 `Attack1 → Attack2 → Attack3 → Attack4`、`Dodge / DodgeWalk / DodgeRun`。旧 VRM 外观、旧 C01 奔跑适配器和程序化动作只在动作包不可用时的回退路径保留，默认完全让位。
- 普攻由三连升级为动作包四连，四段时长、命中时刻、输入缓存和位移曲线均按动作包 `Data.json` 对齐。普攻不消耗耐力。
- 闪避键改为 **鼠标右键**（`KeyCode.Mouse1`）；`Shift` 仅保留为奔跑修饰键，`Q` 不再是闪避。攻击中右键可取消并闪避；闪避中按左键可缓存，闪避结束立即从 `Attack1` 接出。方向闪避结束后按相位回走/跑。
- 未手动修改任何场景或 Prefab：`GameCombatBootstrap` 运行时自动挂载并绑定，进入带 Player 的关卡即可生效。
- 主工程最终编译 0 error；仅保留原有的 `AreaPrefabBuilder.cs(231,19) CS0219` 未使用变量 warning。隔离副本实测：动作/时序主验证 81/81 通过，真实场景画面回放 93/93 通过（视觉轮不含那条纯数值总位移断言），用原始基线全新导入交付包后 Play Mode 再验 81/81 通过，均为 0 Failure、测试期间 0 条 Error/Exception/Assert。

## 二、最终操作与规则

| 输入 | 行为 |
|---|---|
| `W/A/S/D`、鼠标、空格 | 原 `ThirdPersonController` 移动/视角/跳跃不变；移动时播动作包 `Walk`，按住 `Shift` 移动播 `Run`，无移动输入播 `Idle` |
| 鼠标左键 | 普攻四连第一段起手；当前段未结束时再次左键会缓存下一段，当前段完整播完的同一帧接下一段 |
| 鼠标右键 | 闪避。停止状态 `Dodge`；走动/有方向但未奔跑 `DodgeWalk`；奔跑 `DodgeRun`。闪避消耗 20 耐力、前 0.35s 无敌、冷却至少覆盖整段动作锁 |
| `Shift` | 仅奔跑，不再闪避；`Q` 不再触发闪避 |
| `E/R/Esc/Tab/Z/X` | 沿用项目原逻辑（交互/检查点/光标/背包/药水）；原有 UI 输入门禁保留 |

### 1. 动作包四连时间轴

每段一次命中判定；命中时刻对齐包内 `SaintAttackTrail` 的最早有效挥击窗口中段。`durationOverride` 使用包内帧区间（60fps）。

| 输入次序 | 动作片段 | 动作包帧区间 | 时长 | 命中时刻 | 默认武器（长剑·普通）倍率 | 本段位移曲线增量 |
|---|---|---|---:|---:|---:|---:|
| 第1段 `Sword1` | `Attack1` | 77f | 1.2833s | 0.3667s | 1.0 | 1.6013m |
| 第2段 `Sword2` | `Attack2` | 60f | 1.0000s | 0.2000s | 1.0 | 0.1787m |
| 第3段 `BannerSweep` | `Attack3` | 125f | 2.0833s | 0.9000s | 1.4 | 0.4799m |
| 第4段 `BannerThrust` | `Attack4` | 52f | 0.8667s | 0.3500s | 1.4 | 0.3401m |
| **四连合计** | | **314f** | **5.2333s** | | | **2.6000m** |

- 默认 `allowComboEarlyChain=false`，不会像旧三连那样在命中后提前截断长收招；只有已缓存下一击才在同帧连段。收招、被闪避取消或中断后，下一次左键从第1段重新开始。
- 位移方向为角色当前朝向，逐帧取包内 `attack` 曲线的差值推动 `CharacterController.Move`；不是动画自带的根运动开关。实际撞到场景障碍时物理碰撞会正常阻挡，位移小于理论值。
- 保留成员 B 的武器数值接入：前三段倍率取 `weapon.combo1/2/3`，第四段沿用 `combo3` 作终结倍率（当前 `WeaponDef/WeaponTable.csv` 只有三档倍率，没有强改 B 的配置表/CSV）。`weapon.attackSpeed / 1.4` 会等比例缩放整段时长、命中时刻和动画播放倍率，四段片段仍全部播放。

### 2. 闪避、取消与衔接

| 闪避类型 | 选定条件 | 片段 | 锁定/无敌计时 | 曲线总位移 |
|---|---|---|---:|---:|
| 原地闪避 | 无移动输入 | `Dodge` | 0.7833s | 5.2000m |
| 行走方向闪避 | 有方向输入且未奔跑 | `DodgeWalk` | 0.9833s | 5.7200m |
| 奔跑方向闪避 | 有方向输入且 `Shift` 奔跑 | `DodgeRun` | 0.7833s | 6.9108m |

- 闪避开始会取消当前普攻（结束原因 `CancelledByDodge`）并重置连段；右键取消立即切真实闪避片段，不等待攻击收招。
- 闪避结束后，若输入缓存中存在左键，则同一帧从新一轮 `Attack1` 起手；没有缓存则回 `Idle/Walk/Run`。方向闪避后继续同样走/跑输入时，分别从包内相位回 `Walk`（53f）或 `Run`（23f），之后继续循环。
- `PlayerCombatController` 通过可选接口 `IDodgeDurationProvider` 取动作片段的真实时长；无敌帧/冷却/动作锁共用同一计时。没有动作适配器时仍回退原 `dodgeDuration=0.4s`。
- 攻击/闪避期间 `ThirdPersonController` 不再水平移动和转向，避免与动作包逐帧位移叠加；竖直重力照常。动作结束后的下一帧恢复正常移动。

## 三、代码与资源接入

### 新增（正式）

| 路径 | 职责 |
|---|---|
| `Assets/SaintPlayable/` | 用户源包完整导入，未改其脚本/资源；独立 `SaintDemo.unity` 与 `SaintPlayableController` 保留，可用于单独查看动作包 |
| `Assets/_Project/Scripts/Presentation/SaintPlayableActionAnimator.cs` | 正式玩家动作表现适配器：加载动作包 Animator，按核心状态切 Idle/Walk/Run、Attack1–4、Dodge/DodgeWalk/DodgeRun；按 `Data.json` 逐帧推位移并回走/跑相位；关闭旧 VRM、旧程序化表现与旧奔跑适配器 |
| `Assets/_Project/Scripts/Presentation/SaintPlayableActionProfile.cs` | 动作片段、时长、命中时刻、位移曲线分段起点、回位相位等约定 |
| `Assets/_Project/Resources/Animations/SaintPlayable/BlackSaintessVisual.prefab` | 由动作包 Prefab 剥离出的纯视觉变体（仅模型/Animator/材质，无演示相机/角色控制器/脚本） |
| `Assets/_Project/Resources/Animations/SaintPlayable/Data.json` | 动作包时间轴/位移曲线副本，供 `Resources.Load` |
| `Assets/_Project/Scripts/Editor/BlackSaintessIntegrationSetup.cs` | 可重复执行的资源准备（`Prepare`）与官方 `AssetDatabase.ExportPackage` 导出（`ExportSyncPackage`） |

### 修改（正式）

| 路径 | 关键修改 |
|---|---|
| `Combat/AttackDefinition.cs` | 默认连段返回4段；时长/命中覆写采用动作包时间轴 |
| `Combat/PlayerCombatController.cs` | 右键默认、鼠标 UI 门禁、四连缓存到段末同帧接段、无缓存收招后回第一段、闪避重置连段、动态取动作时长、提供已播放时间/结束原因供表现适配器对齐、空白武器档四段映射 |
| `Combat/CombatFeedback.cs` | 新增 `IDodgeDurationProvider`；更新四连说明，原事件/枚举编号不变 |
| `Player/ThirdPersonController.cs` | 执行顺序提前到 `-10`；暴露当前 WASD 输入；动作包适配器就绪且普攻/闪避期间暂停水平移动/转向/跳跃输入，保留重力；旧回退路径不锁 |
| `Bootstrap/GameCombatBootstrap.cs` | 默认优先挂载 `SaintPlayableActionAnimator` 并让它接管闪避时长回调；资源缺失时自动回退原 VRM/程序化表现 |
| `Presentation/GreyboxRuntimeOverlay.cs`、`UI/BootMenu.cs`、`Presentation/GreyboxCombatPresentation.cs` | 游戏 HUD/主菜单提示改为「左键普攻四连 / 右键闪避」并更新相关说明 |

未修改：场景 `.unity`、`Player.prefab`、`Packages/manifest.json`、`Assets/Configs/Csv`、成员 B 数据表、原 VRM 资源、源动作包内容。无新增 UPM 包或输入系统依赖。

## 四、`D:\黄梓镰 (动作）` 同步内容

该目录在本次操作前只有旧交付包和 README，没有 `Assets/ProjectSettings/Packages`，**不是可直接打开的 Unity 工程**。因此不能在该目录本身进入 Play Mode；本次按它原来的用途把它作为交付目录同步：

| 文件/目录 | 说明 |
|---|---|
| `ShengNvAction_UnityPackage.unitypackage` | **已更新为整合交付包**（Unity 官方导出）。适用于原始/既有 SVT0023：含动作包全模块、正式接入源码与 Resources 变体，导入即生效；不含测试脚手架、验证记录 |
| `README_导出说明.md` | 更新为本次四连/右键闪避导入、包内容、验证与回退说明 |
| `历史备份_20261230_BlackSaintess导入前/` | 原 6 轮交付包（11,303,984 bytes，SHA-256 `92a3d7da…657ae2`）与原 README 完整备份 |
| `来源_原始动作包_未修改.unitypackage` | 用户提供的源动作包备份（18,580,608 bytes，SHA-256 `e69f8c34…0619ea`），未改 |

整合包：**18,617,665 bytes，SHA-256 `ac31360510942f6f7ff0bfc5b02a4ca51cfd94f98ee69e0ffc57b031ad26fdd0`，47 个 GUID 条目 = 42 文件 + 5 目录**。包的 `pathname/asset/asset.meta` 已经过独立脚本核对：期望路径无缺无多、所有 asset 与 meta 和正式 SVT0023 逐字节一致、GUID 与工程 meta 一致且唯一；并实际导入到“导入前原始基线副本”后完成 Play Mode 验证。

### 导入整合包（已有 SVT0023 的其他副本）

1. 先备份目标工程 `Assets`，关闭该工程的 Unity 编辑器（不要有其他 Unity 实例占用同一工程）。
2. 用 Unity 2022.3.62f3c1 打开目标 SVT0023；`Assets → Import Package → Custom Package…` 选 `ShengNvAction_UnityPackage.unitypackage`，全选 Import；或命令行 `Unity.exe -batchmode -nographics -quit -projectPath "<目标工程>" -importPackage "<ASCII路径的包>"`（如遇命令行中文路径编码问题，先把包复制到 ASCII 临时路径）。
3. 等待资源导入/脚本编译结束，打开 `Assets/_Project/Scenes/01_Hell.unity` 或 `Boot.unity` 直接 Play。无需拖任何引用；`GameCombatBootstrap` 自动完成接线。
4. 在主工程 `D:\unity project\SVT0023` 本身，本包内容已经落盘并编译，无需重复导入；直接打开 `01_Hell.unity` Play 即可体验。

## 五、验证证据与边界

验证目录：`D:\unity project\SVT0023\验证记录\BlackSaintess四连同步_20261230\`

- `验证结果\最终编译.log`：清理验证脚手架后的主工程批处理编译，0 error，唯一 warning 为原有 `AreaPrefabBuilder.cs(231,19) CS0219`。
- `验证结果\PlayMode_four_combo.txt`：隔离副本（独立 productName，真实 `01_Hell` 场景）最终数值/行为验收，**81 PASS / 0 FAIL**。覆盖：自动接线/旧表现让位、四段动作真实片段与5.233s总时长、逐段缓存同帧连段、总位移2.6000m、右键取消攻击、20耐力/无敌帧、闪避中缓存→结束后 Attack1、连续攻击/闪避、走/跑/三类闪避/相位回接、零运行 Error/Exception/Assert。
- `验证结果\PlayMode_visual.txt`：同场景带时钟冻结截图的回放，**93 PASS / 0 FAIL**（视觉轮少一条用于数值隔离的纯位移断言；真实场景中四连位移同样为2.6000m）。
- `截图\`：真实 `01_Hell` 运行画面（Idle、Attack1–4、收招 Idle、Dodge、闪避后 Attack1、Walk、Run、DodgeWalk、DodgeRun、闪避接回 Run）共13张，`_screenshots_overview.jpg` 为缩略总览。
- `验证结果\交付包全新导入_PlayMode.txt` 与 `交付包_全新基线实际导入.log`：从导入前备份还原原始基线，再只导入最终交付整合包，Play Mode **81 PASS / 0 FAIL**；证明 D 目录交付包本身可恢复接入，不依赖主工程验证残留。
- `验证结果\交付包Unity导出.log`、`交付导出\交付包清单.json`、`交付导出\交付包校验结果.txt`：官方导出的包内容/哈希/逐字节核对。
- `测试脚本\`：本次自动化测试驱动留存（未包含在正式 Assets 或交付包中）。

验证边界（如实记录）：Unity 批处理的 Game View 无法保持鼠标锁定（实测 `Cursor.lockState=None`），因此全量自动化的“缓存下一击”部分临时将 `blockInputWhenCursorUnlocked` 设为 false 来模拟实际游玩时的锁定光标；正式默认值仍为 true，测试也单独断言了该默认值和 `dodgeKey==KeyCode.Mouse1`。物理鼠标/键盘事件未由自动化做 OS 级仿真；鼠标左/右键走 Unity 标准 `Input.GetMouseButtonDown(0)` / `GetKeyDown(KeyCode.Mouse1)`，实际游玩时左键起手/缓存与右键闪避均由同一核心入口执行。低帧率或复杂障碍下实际位移可能因碰撞器阻挡而小于曲线理论值，这是正常物理结果。

## 六、回退

- SVT0023：`导入前备份\SVT0023_Assets_Packages_ProjectSettings.zip` 是改动前 `Assets/Packages/ProjectSettings` 的完整快照；关闭 Unity 后把其中 `Assets/` 覆盖回已备份的工程即可（不要覆盖 `验证记录/`）。
- D 目录：`历史备份_20261230_BlackSaintess导入前\ShengNvAction_UnityPackage.unitypackage` 与 `README_导出说明.md` 可恢复旧交付状态。
- 单功能关闭：在运行时新增的 `GameCombatBootstrap` 上设 `preferBlackSaintessActionPack=false` 可回退原 VRM 程序化动作与旧奔跑适配器；正式默认 true。动作包资源缺失也会自动走该回退路径。
