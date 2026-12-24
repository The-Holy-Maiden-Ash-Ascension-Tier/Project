# 圣女：灰烬天阶 — 小组整合包导入说明

整合导出时间：2026-12-24 16:40（16:55 更新物品 UI 与图标）　引擎版本：Unity 2022.3.62f3c1（LTS / Built-in RP）

本文件夹是**小组三部分工作的整合交付**：一个资源包 + 这一份导入说明。

| 文件 | 用途 |
|---|---|
| `ShengNv_GroupIntegrated_UnityPackage.unitypackage` | 小组整合全量资源包（约 4.43 MB，497 个条目）：`Assets/_Project`（场景）+ `Assets/Items`、`Assets/Configs`、`Assets/Resources`（角色/物品/背包 UI）+ `Assets/_Project/Scripts` 下的战斗/流程/存档脚本，一次导入即可跑通 |
| `README_整合包导入说明.md` | 本说明 |

各部分的单独包与各自详细说明仍在仓库对应文件夹里：
`李仕远（场景搭建）/`、`甘洋宾（角色物品和UI）/`、`黄梓镰（动作）/`。

---

## 一、包里有什么（三部分）

| 负责人 | 负责内容 | 包内位置 |
|---|---|---|
| 李仕远（场景搭建） | 4 个场景与全部场景资源：地狱关（S 形曲折主街、战斗空间、Boss 房 36×40、敌人位置占位、血月暗红写实化、火把/硫磺火口/动态岩浆/装饰物件）、人间关（中世纪城镇写实化：半木构民居、石板路、钟塔远景、街灯/树/炊烟；**破败灰冷氛围 + 已提亮保证看清场景**；孤儿院→大教堂 14m 前院大道；巴洛克暖砂岩三穹顶钟楼大教堂 + 哥特束柱肋拱室内）、天界关（灰盒）；Prefab/材质/贴图/网格/Shader/数据资产/编辑器构建管线 | `Assets/_Project/` 全量（场景 4、Prefab 132、数据 35、材质 106、Shader 7、贴图 14、网格 4、运行时脚本、编辑器脚本、音频占位） |
| 甘洋宾（角色物品和 UI） | 角色/武器/装备/背包系统与配置表：`ShengNv.Items`（GameManager 根管理器、Config/Item/Inventory/Equipment/Character/UIManager、Domain 数据模型、InventoryPanel 背包面板）、配置表 CSV 与 ScriptableObject（装备 85 行 / 武器 25 行 / 角色 11 行 / 词条 7 行 / 掉落 113 行等 11 张表）、物品图标；接入 `ThirdPersonController`（背包打开时冻结移动/视角）与 `BootMenu`（开始游戏重置背包） | `Assets/Items/`、`Assets/Configs/`、`Assets/Resources/`（含 11 张 CSV + 11 个 SO + 8 个图标（5 武器 + 兜帽 / 皮甲 / 皮靴））；`Assets/_Project/Scripts/Player/ThirdPersonController.cs`、`Scripts/UI/BootMenu.cs` 两处接入已合并 |
| 黄梓镰（动作 / 战斗系统与关卡流程） | 玩家战斗核心（普攻连段/旗帜技能/翻滚/格挡招架）、敌人 AI 与分波遭遇、四位 Boss 专属脚本（守火者/主教/圣女？/审判天使）、主线流程状态机、存档（v2 自动存档）、灰盒表现占位与自动引导；29 个脚本 | `Assets/_Project/Scripts/Bootstrap/`、`Boss/`、`Combat/`、`Core/Save/`、`Flow/`、`Presentation/` |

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
- 存档自动写入 `Application.persistentDataPath/sheng_nv_save_v1.json`（v2 结构，兼容旧 v1）。

---

## 四、当前边界与已知问题（请务必看）

1. **Boss 与敌人脚本尚未挂到场景**：黄梓镰的 `KeeperOfFireBoss / BishopBoss / SaintQuestionBoss / JudgementAngelBoss`、`EnemyController`、`EncounterDirector` 只在脚本层，旧场景里的 `Boss_*` 与敌人占位仍是 `SceneInteractable` / `EnemyPlaceholder` 的 E 交互占位，不会自动进入真实战斗；需要手工挂载并绑 `CombatStats` 与 `AttackDefinition`。
2. **背包打开时战斗输入未拦截**：`PlayerCombatController` 直接读鼠标左键/右键/Q，打开背包后点击背包按钮可能同时触发普攻/技能/翻滚；`SceneInteractable` 的 `E` 键同理。目前 `ThirdPersonController` 已做背包冻结，战斗与交互输入尚未加 `GameManager.IsInventoryOpen` 拦截。
3. **甘洋宾的演示数据**：`GameManager.SeedStarterKit()` 会在新游戏时塞入全部 25 把武器（合计约 92 / 60 负重，负重条满格变橙）；正式版需删掉 `foreach (var defId in ConfigDb.Weapons.Keys)` 那段。
4. **场景拾取尚未接入背包**：按 `E` 拾取目前只写 `GameSession.Collected` 并弹 Toast，未进 `InventoryManager`；掉落表未接入战斗结算。
5. **旧 `BootMenu` 未加“继续游戏”按钮**：`GameFlowBootBridge` 已提供 `NewGame / ContinueGame / TryContinueGame / HasSave`，但菜单只有“开始游戏 / 退出”。
6. **正式模型、动作、VFX、音频尚未接入**：玩家/NPC/Boss 仍是胶囊/方块占位，战斗/剧情表现为日志与横幅占位。
7. 整合包内 `Assets/_Project` 已包含黄梓镰的 29 个脚本（所以包体比单独的 `ShengNvGreybox_UnityPackage` 大）；如只需要场景部分，请用 `李仕远（场景搭建）/` 里的场景包。

---

## 五、想改内容 / 对接入口

- **场景**：`Assets/_Project/Scripts/Editor/SceneDesign/`（`HellLevelBuilder.cs` 地狱、`MortalLevelBuilder.cs` 人间灯光/摆放、`MortalHouseBuilder.cs` 民居、`MortalCathedralBuilder.cs` 大教堂、`MortalSceneryBuilder.cs` 场景件、`DataAssetBuilder.cs` 氛围、`MaterialLibrary.cs` 材质）；重建：菜单 `SceneDesign → Build All` 或命令行 `-executeMethod ShengNv.EditorTools.SceneDesignBuilder.BuildAll`。
- **导出**：`SceneDesign → Export Unity Package (Assets 全量)`（仅 `_Project`）或 `SceneDesign → Export Integrated Unity Package (小组整合全量)`（`_Project` + `Items` + `Configs` + `Resources`）。
- **角色/物品/配置表**：`Assets/Items/Scripts/`（`Core/GameManager.cs` 入口、`Managers/`、`Domain/`、`UI/InventoryPanel.cs`）；数值改 `Assets/Configs/Csv/*.csv` 后 `Config → 重新导入全部`。
- **战斗/流程/存档**：`Assets/_Project/Scripts/Combat/`（`PlayerCombatController`、`AttackDefinition`、`EnemyController`、`EncounterDirector`、`BossBase`）、`Boss/`、`Flow/GameFlowDirector.cs`、`Core/Save/SaveService.cs`、`Bootstrap/GameCombatBootstrap.cs`。
- 各部分详细参数与参数表见各自 README：`李仕远（场景搭建）/README_导出说明.md`、`甘洋宾（角色物品和UI）/README.md`、`黄梓镰（动作）/README_导出说明.md`；场景设计文档见 `DesignDocs/圣女_场景设计.md`。

---

## 六、整合记录

- 2026-12-24 16:40：首次整合导出。场景部分 = 人间关提亮版（16:02）；角色/物品/配置表 = 甘洋宾 16:08 版；战斗/流程/存档 = 黄梓镰 15:55 版。整合前已合并两处接入改动（`ThirdPersonController.cs`、`BootMenu.cs`），并通过 `BuildAll` 编译检查（无 error）。
- 2026-12-24 16:55：更新角色/物品部分 = 甘洋宾最新版（背包列表加宽 + 图标随行宽放大、武器图标去掉底座方框、新剑图标、新增布兜帽 / 皮甲 / 皮靴 3 张防具图标，共 8 张图标）；场景与战斗脚本未变。包与 `甘洋宾（角色物品和UI）/圣女灰烬天阶_完整工程_甘洋宾.unitypackage` 内容一致。
