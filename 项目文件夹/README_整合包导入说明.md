# 圣女：灰烬天阶 — 小组整合包导入说明

整合导出时间：2026-12-25 09:46　引擎版本：Unity 2022.3.62f3c1（LTS / Built-in RP）

本文件夹是**小组三部分工作的整合交付**：一个资源包 + 这一份导入说明。

| 文件 | 用途 |
|---|---|
| `ShengNv_GroupIntegrated_UnityPackage.unitypackage` | 小组整合全量资源包（5,064,626 字节 / 约 4.83 MB，512 个条目 = 444 文件 + 68 目录）：`Assets/_Project`（场景 + 战斗/流程/存档脚本）+ `Assets/Items`、`Assets/Configs`、`Assets/Resources`（角色/物品/背包 UI/配置表/21 张物品图标），一次导入即可跑通 |
| `README_整合包导入说明.md` | 本说明 |

各部分的单独包与各自详细说明仍在仓库对应文件夹里：
`李仕远（场景搭建）/`、`甘洋宾（角色物品和UI）/`、`黄梓镰（动作）/`。

---

## 一、包里有什么（三部分）

| 负责人 | 负责内容 | 包内位置 |
|---|---|---|
| 李仕远（场景搭建） | 4 个场景与全部场景资源：地狱关（S 形曲折主街、战斗空间、Boss 房 36×40、敌人位置占位、血月暗红写实化、火把/硫磺火口/动态岩浆/装饰物件）、人间关（中世纪城镇写实化：半木构民居、石板路、钟塔远景、街灯/树/炊烟；**破败灰冷氛围 + 已提亮保证看清场景**；孤儿院→大教堂 14m 前院大道；巴洛克暖砂岩三穹顶钟楼大教堂 + 哥特束柱肋拱室内；12-25 修复前厅→侧室门洞被壁柱挡住 + 阴影预算优化，投影渲染器 4,884→1,362）、天界关（灰盒）；Prefab/材质/贴图/网格/Shader/数据资产/编辑器构建管线 | `Assets/_Project/` 全量（370 个文件：场景 4、Prefab 132、数据资产/网格 39（数据 35 + 网格 4）、材质 106、Shader 7、贴图 14、脚本 68 = 原 37 + 黄梓镰 31、音频占位） |
| 甘洋宾（角色物品和 UI） | 角色/武器/装备/背包系统与配置表：`ShengNv.Items`（GameManager 根管理器、Config/Item/Inventory/Equipment/Character/UIManager、Domain 数据模型、InventoryPanel 背包面板）、配置表 CSV 与 ScriptableObject（装备 85 行 / 武器 25 行 / 角色 11 行 / 词条 7 行 / 掉落 113 行等 11 张表）、物品图标（5 武器 + 16 防具 = 21 张）；接入 `ThirdPersonController`（背包打开时冻结移动/视角）与 `BootMenu`（开始游戏重置背包） | `Assets/Items/`（14 个 .cs）、`Assets/Configs/`（28 文件：11 张 CSV + manifest + 16 个脚本含 ConfigImporter）、`Assets/Resources/`（32 文件：11 个 SO + 21 张图标，`ItemIcons/icon_arm_{head,chest,legs,boots}_{cloth,leather,mail,plate}.png` + 5 张武器图）；`ThirdPersonController.cs`、`BootMenu.cs` 两处接入已合并 |
| 黄梓镰（动作 / 战斗系统与关卡流程） | 玩家战斗核心（普攻连段/旗帜技能/翻滚/格挡招架）、敌人 AI 与分波遭遇、四位 Boss 专属脚本（守火者/主教/圣女？/审判天使）、主线流程状态机、存档（v3：含背包/装备物品实例，兼容 v1/v2）、灰盒表现占位与自动引导；**成员 B 模块接入**：角色面板→战斗属性、B 武器→默认连段/技能、B 敌人配置→敌人/Boss、B 掉落表→击杀奖励（`LootDropService`）、B 状态表→战斗状态、B 背包装备→v3 存档（`PlayerItemsPersistence`）；31 个脚本 | `Assets/_Project/Scripts/` 下 `Bootstrap/`（2）、`Boss/`（4）、`Combat/`（13，含 `LootDropService.cs`）、`Core/Save/`（5，含 `PlayerItemsPersistence.cs`）、`Flow/`（4）、`Presentation/`（3） |

---

## 二、环境与导入步骤

1. 使用 **Unity 2022.3.62f3c1** 新建 3D（**Built-in RP**）空工程，或打开已有工程。
2. **色彩空间设为 Linear**：`Edit → Project Settings → Player → Other Settings → Color Space = Linear`（着色器/后处理按 Linear 调校）。
3. 菜单 `Assets → Import Package → Custom Package...`，选择 `ShengNv_GroupIntegrated_UnityPackage.unitypackage`，**全选导入**。
   - 若之前导入过旧版单包，按相同路径与 GUID 覆盖即可，不会产生重复资源。
   - 若工程里残留早期拼写错误的 `Assets/_Project/Scripts/Core/Save/GameSessionPersisitence.cs`，先删除它及 `.meta`（正确文件名是 `GameSessionPersistence.cs`）。
4. 把 4 个场景加入 Build Settings（`File → Build Settings`），**顺序必须是**：
   1. `Assets/_Project/Scenes/Boot.unity`
   2. `Assets/_Project/Scenes/01_Hell.unity`
   3. `Assets/_Project/Scenes/02_Mortal.unity`
   4. `Assets/_Project/Scenes/03_Celestial.unity`
5. 打开 `Boot.unity` 点 Play → 点「开始游戏」；也可以用菜单 `SceneDesign → 打开关卡场景` 切换四关。
6. 配置表改数值：改 `Assets/Configs/Csv/*.csv` 后在 Unity 菜单执行 `Config → 重新导入全部 (CSV → SO)`（SO 在 `Assets/Resources/Configs/`）。

> 不依赖任何额外 Package（不需要 Post Processing / URP / HDRP）；不包含 `ProjectSettings/`、`Packages/`、配置表源 xlsx 与设计文档。
> 整合包已包含成员 B 与场景侧的两处接入改动（`ThirdPersonController.cs`、`BootMenu.cs`），单独导入 `甘洋宾（角色物品和UI）/` 或 `黄梓镰（动作）/` 的包时需确认工程里已有这两处。

---

## 三、操作按键

| 按键 | 作用 |
|---|---|
| `WASD` / 鼠标 | 移动 / 视角 |
| `Shift` / `空格` | 奔跑 / 跳跃 |
| `E` | 交互（拾取 / 对话 / 对旧 Boss 占位按 3 次击败） |
| `R` | 回到检查点 |
| `Esc` | 释放鼠标（背包打开时为关闭背包） |
| `Tab` | 打开 / 关闭背包（角色物品 UI） |
| 鼠标左键 | 普攻连段（战斗组件生效时） |
| 鼠标右键 | 旗帜技能（战斗组件生效时） |
| `Q` | 翻滚闪避（战斗组件生效时） |
| `F` | 格挡 / 招架（默认关闭，`enableGuard = false`） |

- 战斗/流程脚本通过 `[RuntimeInitializeOnLoadMethod]` 自动引导：进入 Play 后自动创建流程、存档与表现服务，并在进入有 Player 的关卡时自动给 Player 补 `CombatStats / PlayerCombatController / PlayerDamageReceiver / PlayerDeathHandler`。
- 存档自动写入 `Application.persistentDataPath/sheng_nv_save_v1.json`（**v3 结构**，保留 v1/v2 字段并新增 `inventoryItems` / `equippedItems`，兼容旧 v1/v2 存档）。

---

## 四、当前边界与已知问题（请务必看）

1. **Boss 与敌人脚本尚未挂到场景**：黄梓镰的 `KeeperOfFireBoss / BishopBoss / SaintQuestionBoss / JudgementAngelBoss`、`EnemyController`、`EncounterDirector` 只在脚本层，旧场景里的 `Boss_*` 与敌人占位仍是 `SceneInteractable` / `EnemyPlaceholder` 的 E 交互占位，不会自动进入真实战斗；自动引导只会给 Player 补战斗组件（属性/默认普攻随 B 面板与已穿戴武器同步），要真实战斗仍需手工挂载并绑 `CombatStats` 与 `AttackDefinition`。
2. **背包打开时战斗输入未拦截**：`PlayerCombatController` 直接读鼠标左键/右键/Q，打开背包后点击背包按钮可能同时触发普攻/技能/翻滚；`SceneInteractable` 的 `E` 键同理。目前 `ThirdPersonController` 已做背包冻结，战斗与交互输入尚未加 `GameManager.IsInventoryOpen` 拦截。
3. **甘洋宾的演示数据**：`GameManager.SeedStarterKit()` 会在新游戏时穿上「长剑·普通」并塞入 5 件普通防具（布裤 / 皮护腿 / 锁甲护腿 / 板甲护腿 / 皮靴，合计 14.9 / 60，不再超重）；按约定每导入一类新图标就换成该类物品演示，正式版删掉 `kit` 那段即可。
4. **场景拾取尚未接入背包**：按 `E` 拾取目前只写 `GameSession.Collected` 并弹 Toast，未进 `InventoryManager`；`LootDropService` 已提供掉落表 → 背包的掉落桥，但入口挂在敌人/Boss 脚本上，它们尚未挂到场景（见第 1 条），旧 E 占位交互也不会触发掉落。
5. **旧 `BootMenu` 未加“继续游戏”按钮**：`GameFlowBootBridge` 已提供 `NewGame / ContinueGame / TryContinueGame / HasSave`，但菜单只有“开始游戏 / 退出”。
6. **正式模型、动作、VFX、音频尚未接入**：玩家/NPC/Boss 仍是胶囊/方块占位，战斗/剧情表现为日志与横幅占位。
7. 整合包内 `Assets/_Project` 已包含黄梓镰的 31 个脚本（所以包体比单独的 `ShengNvGreybox_UnityPackage` 大）；如只需要场景部分，请用 `李仕远（场景搭建）/` 里的场景包（该包为 12-25 09:20 导出，只含 `_Project` 当前状态，不含 `Items/Configs/Resources`）。
8. **饰品暂无图标**：`ItemView` 的图标映射覆盖 5 武器 + 16 防具（110 件装备中的 105 件），剩下 5 件饰品回退到「底座 + 占位汉字（饰）」，待补图后覆盖同名规则即可。

---

## 五、想改内容 / 对接入口

- **场景**：`Assets/_Project/Scripts/Editor/SceneDesign/`（`HellLevelBuilder.cs` 地狱、`MortalLevelBuilder.cs` 人间灯光/摆放、`MortalHouseBuilder.cs` 民居、`MortalCathedralBuilder.cs` 大教堂、`MortalSceneryBuilder.cs` 场景件、`DataAssetBuilder.cs` 氛围、`MaterialLibrary.cs` 材质）；重建：菜单 `SceneDesign → Build All` 或命令行 `-executeMethod ShengNv.EditorTools.SceneDesignBuilder.BuildAll`。
- **导出**：`SceneDesign → Export Unity Package (Assets 全量)`（仅 `_Project`）或 `SceneDesign → Export Integrated Unity Package (小组整合全量)`（`_Project` + `Items` + `Configs` + `Resources`）。
- **角色/物品/配置表**：`Assets/Items/Scripts/`（`Core/GameManager.cs` 入口、`Managers/`、`Domain/`、`UI/InventoryPanel.cs`）；数值改 `Assets/Configs/Csv/*.csv` 后 `Config → 重新导入全部`；图标在 `Assets/Resources/ItemIcons/`（映射见 `Domain/ItemView.cs` 的 `WeaponIconName / EquipIconName / IconName`）。
- **战斗/流程/存档**：`Assets/_Project/Scripts/Combat/`（`PlayerCombatController`、`AttackDefinition`、`EnemyController`、`EncounterDirector`、`BossBase`、`LootDropService`）、`Boss/`、`Flow/GameFlowDirector.cs`、`Core/Save/SaveService.cs`、`Core/Save/PlayerItemsPersistence.cs`、`Bootstrap/GameCombatBootstrap.cs`。
- 各部分详细参数与参数表见各自 README：`李仕远（场景搭建）/README_导出说明.md`、`甘洋宾（角色物品和UI）/README.md`、`黄梓镰（动作）/README_导出说明.md`；场景设计文档见 `DesignDocs/圣女_场景设计.md`。

---

## 六、整合记录

- 2026-12-25 09:46：第四次整合导出（仅刷新场景部分）。纳入人间关掉帧优化「阴影预算」（`Greybox.cs` 新增 `DisableSmallShadows/DisableAllShadows`；民居、教堂 5 个 Prefab、`MortalSkyline`/路灯/杂物等保存前关闭小件投影；`02_Mortal` 投影渲染器 4,884→1,362，-72%；`01_Hell`/`03_Celestial` 不变）。`ExportAll`（Player Succeeded 86,521,332 字节；场景包 4,384,263 字节 / 425 条目）与 `ExportIntegrated` 均通过（无 error / 异常；本次无编译警告）；整合包 512 条目 / 5,064,626 字节，4 个场景 md5 与磁盘一致（Boot cba01de3 / 01_Hell 82fbf233 / 02_Mortal 3216ed36 / 03_Celestial 18ef3c48）；同步重出 `李仕远（场景搭建）/` 场景包与 README，本地 `Build/Export` 两个 zip 也重压（Windows 32,237,067 / DesignDocs 546,660，不上传）。
- 2026-12-25 09:21：第三次整合导出（仅刷新场景部分）。纳入 09:15 `02_Mortal` 新大教堂前厅→侧室门洞修复（`MortalCathedralBuilder.cs`：西墙室内壁柱跳过正中一根、新增 `Narthex_Wall_W_SideTop` 封住门楣上方缺口、侧室 `Ceiling` 收至 x -12.6 不再穿墙挑出）；`ExportAll`（`BuildAll` + Player 打包 Succeeded 86,521,328 字节 + 场景包 4,381,341 字节 / 425 条目）与 `ExportIntegrated` 均通过（仅原有 1 条 CS0219 警告，无 error / 异常）；整合包 512 条目 / 5,061,632 字节，4 个场景 md5 与磁盘一致；同步重出 `李仕远（场景搭建）/` 场景包与其 README。
- 2026-12-25 08:56：第二次整合导出。场景部分 = 12-24 人间关提亮版（08:55 重新 `BuildAll`，4 个场景 md5 与磁盘一致）；角色/物品/配置表 = 甘洋宾 12-25 01:05 版（cdfac70：21 张图标、背包 UI 调整、演示数据改为 5 件防具）；战斗/流程/存档 = 黄梓镰 12-24 16:50 版（10fb7f3：31 个脚本，v3 物品存档 + 掉落桥 + 成员 B 模块接入）。导入前 `BuildAll` 通过（无 error / 无警告）。整合包 512 条目 / 5,061,992 字节；同时修正了仓库里黄梓镰新包被上传到嵌套子目录 `黄梓镰（动作）/黄梓镰（动作）/` 的问题。
- 2026-12-24 16:40：首次整合导出。场景部分 = 人间关提亮版（16:02）；角色/物品/配置表 = 甘洋宾 16:08 版；战斗/流程/存档 = 黄梓镰 15:55 版。整合前已合并两处接入改动（`ThirdPersonController.cs`、`BootMenu.cs`），并通过 `BuildAll` 编译检查（无 error）。
