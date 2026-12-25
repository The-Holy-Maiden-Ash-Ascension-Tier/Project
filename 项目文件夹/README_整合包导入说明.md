# 圣女：灰烬天阶 — 小组整合包导入说明

整合导出时间：2026-12-25 16:30　引擎版本：Unity 2022.3.62f3c1（LTS / Built-in RP）

本文件夹是**小组三部分工作的整合交付**：一个资源包 + 这一份导入说明。

| 文件 | 用途 |
|---|---|
| `ShengNv_GroupIntegrated_UnityPackage.unitypackage` | 小组整合全量资源包（53,906,547 字节 / 约 51.4 MB，589 个条目 = 518 文件 + 71 目录）：`Assets/_Project`（场景 + 黑圣女角色模型 VRM/FBX/blend + 自动眨眼脚本 + 战斗/流程/存档脚本）+ `Assets/Items`、`Assets/Configs`、`Assets/Resources`（角色/物品/背包 UI/配置表/21 张物品图标），一次导入即可跑通；**需要 UniVRM 0.131.3**（见 §二 第 3 步） |
| `ShengNv_Patch_20261225_ShopAndCombat.unitypackage` | **增量补丁**（63,845 字节 / 64 条目 = 16 文件 + 16 目录，2026-12-25 23:12 导出）：交易系统（面包店老板娘 = 药水商人）+ 战斗输入联动 + 口袋药水绑定；**必须在主包之后导入**，详见 §七 |
| `README_整合包导入说明.md` | 本说明 |

各部分的单独包与各自详细说明仍在仓库对应文件夹里：
`李仕远（场景搭建）/`、`甘洋宾（角色物品和UI）/`、`黄梓镰（动作）/`。

---

## 一、包里有什么（三部分）

| 负责人 | 负责内容 | 包内位置 |
|---|---|---|
| 李仕远（场景搭建） | 4 个场景与全部场景资源：地狱关（S 形曲折主街、战斗空间、Boss 房 36×40、敌人位置占位、血月暗红写实化、火把/硫磺火口/动态岩浆/装饰物件）、人间关（中世纪城镇写实化：半木构民居、石板路、钟塔远景、街灯/树/炊烟；**破败灰冷氛围 + 已提亮保证看清场景**；巴洛克暖砂岩三穹顶钟楼大教堂 + 哥特束柱肋拱室内；12-25 修复前厅→侧室门洞被壁柱挡住 + 阴影预算优化，投影渲染器 4,884→1,362；12-25 导入黑圣女角色建模并把玩家控制体换成 VRM 模型 + 自动眨眼，VRM 内嵌贴图压到 2048²；12-25 场景空间整体放大：主街 8→12m、小广场 24×14、火刑场 30→38m、孤儿院 24×20、前院大道 14→20m）、天界关（12-25 11:2x 写实化：湛蓝天顶→白金云海天幕 + 圣光太阳、三向投影大理石/锤揲金箔贴图、古典大理石柱列 + 额枋吊灯、合掌带翼天使石雕、悬链天平与日轮金饰空王座、象牙神道与金边台阶、圣门牌坊、暖金日光 + 冷蓝天光补光、泛光后处理；含 Boss 前 27 级 / 高 5.4m「登神阶梯」与整体抬高 5.4m 的审判庭；12-25 14:45 加边界空气墙：4 面不可见 BoxCollider 沿地面外沿/矮石栏围合 x ±27.1、z -3..131、高 12m 防止掉出地图；12-25 15:0x Boss 战区域（审判庭）放大：地台 48×48.1、圆台直径 39、登神阶梯宽 16m、地面 56×138，Boss/王座/天平/选择/拾取物/圣门/灯光同步放大；12-25 15:3x 人间关战斗区域占位一期：11 个敌人占位 Prefab（饿狼/獠牙野猪/头狼/堕落侍从/堕落骑士/贵族步兵/贵族弩手/贵族队长/邪教徒/邪教审判官/邪教祭司）+ 10 组 39 只摆位；12-25 15:5x 人间关部分房屋与场景破坏：主街 8 栋民居改受损/倒塌变体（轻/重/倒塌三档）+ 广场东楼受损 + 火刑场东西围墙各塌一段 + 瓦砾 12→17 处；12-25 16:1x 人间关战斗区远离 NPC：10 组 39 只重排后全部距 4 个 NPC ≥21m，主街 40..94 市集区与孤儿院 178..198 不摆怪）；Prefab/材质/贴图/网格/Shader/数据资产/编辑器构建管线 | `Assets/_Project/` 全量（421 个资源文件：场景 4、Prefab 153（含 15 个敌人占位 + 9 个民居受损/倒塌变体）、模型 14（黑圣女 VRM 14.3MB（内嵌贴图已压缩至 2048²）+ FBX 16.2MB + blend 15.2MB + 5 张提取贴图 + README/LICENSE + 4 个程序化网格）、数据 35、材质 121、Shader 8、贴图 16、脚本 70 = 运行时 48（原 16 + 黄梓镰 31 + 眨眼脚本 1）+ 编辑器 22、音频占位） |
| 甘洋宾（角色物品和 UI） | 角色/武器/装备/背包系统与配置表：`ShengNv.Items`（GameManager 根管理器、Config/Item/Inventory/Equipment/Character/UIManager、Domain 数据模型、InventoryPanel 背包面板）、配置表 CSV 与 ScriptableObject（装备 85 行 / 武器 25 行 / 角色 11 行 / 词条 7 行 / 掉落 113 行等 11 张表）、物品图标（5 武器 + 16 防具 = 21 张）；接入 `ThirdPersonController`（背包打开时冻结移动/视角）与 `BootMenu`（开始游戏重置背包） | `Assets/Items/`（14 个 .cs）、`Assets/Configs/`（28 文件：11 张 CSV + manifest + 16 个脚本含 ConfigImporter）、`Assets/Resources/`（32 文件：11 个 SO + 21 张图标，`ItemIcons/icon_arm_{head,chest,legs,boots}_{cloth,leather,mail,plate}.png` + 5 张武器图）；`ThirdPersonController.cs`、`BootMenu.cs` 两处接入已合并 |
| 黄梓镰（动作 / 战斗系统与关卡流程） | 玩家战斗核心（普攻连段/旗帜技能/翻滚/格挡招架）、敌人 AI 与分波遭遇、四位 Boss 专属脚本（守火者/主教/圣女？/审判天使）、主线流程状态机、存档（v3：含背包/装备物品实例，兼容 v1/v2）、灰盒表现占位与自动引导；**成员 B 模块接入**：角色面板→战斗属性、B 武器→默认连段/技能、B 敌人配置→敌人/Boss、B 掉落表→击杀奖励（`LootDropService`）、B 状态表→战斗状态、B 背包装备→v3 存档（`PlayerItemsPersistence`）；31 个脚本 | `Assets/_Project/Scripts/` 下 `Bootstrap/`（2）、`Boss/`（4）、`Combat/`（13，含 `LootDropService.cs`）、`Core/Save/`（5，含 `PlayerItemsPersistence.cs`）、`Flow/`（4）、`Presentation/`（3） |

---

## 二、环境与导入步骤

1. 使用 **Unity 2022.3.62f3c1** 新建 3D（**Built-in RP**）空工程，或打开已有工程。
2. **色彩空间设为 Linear**：`Edit → Project Settings → Player → Other Settings → Color Space = Linear`（着色器/后处理按 Linear 调校）。
3. **安装 UniVRM 0.131.3**（黑圣女 VRM 模型与 `Unity自动眨眼.cs` 依赖）：在 `Packages/manifest.json` 的 `dependencies` 里加入
   ```json
   "com.vrmc.gltf": "https://github.com/vrm-c/UniVRM.git?path=/Packages/UniGLTF#v0.131.3",
   "com.vrmc.vrm": "https://github.com/vrm-c/UniVRM.git?path=/Packages/VRM10#v0.131.3"
   ```
   等 Package Manager 解析完成（需能访问 GitHub；会自动带上 `com.unity.mathematics 1.2.6` 等依赖）。
4. 菜单 `Assets → Import Package → Custom Package...`，选择 `ShengNv_GroupIntegrated_UnityPackage.unitypackage`，**全选导入**。
   - 若之前导入过旧版单包，按相同路径与 GUID 覆盖即可，不会产生重复资源。
   - 若工程里残留早期拼写错误的 `Assets/_Project/Scripts/Core/Save/GameSessionPersisitence.cs`，先删除它及 `.meta`（正确文件名是 `GameSessionPersistence.cs`）。
5. 把 4 个场景加入 Build Settings（`File → Build Settings`），**顺序必须是**：
   1. `Assets/_Project/Scenes/Boot.unity`
   2. `Assets/_Project/Scenes/01_Hell.unity`
   3. `Assets/_Project/Scenes/02_Mortal.unity`
   4. `Assets/_Project/Scenes/03_Celestial.unity`
6. 打开 `Boot.unity` 点 Play → 点「开始游戏」；也可以用菜单 `SceneDesign → 打开关卡场景` 切换四关。
7. 配置表改数值：改 `Assets/Configs/Csv/*.csv` 后在 Unity 菜单执行 `Config → 重新导入全部 (CSV → SO)`（SO 在 `Assets/Resources/Configs/`）。

> 除 **UniVRM 0.131.3**（第 3 步，黑圣女 VRM 与 `Unity自动眨眼.cs` 需要）外不依赖其他 Package（不需要 Post Processing / URP / HDRP）；不包含 `ProjectSettings/`、`Packages/`、配置表源 xlsx 与设计文档。**未装 UniVRM 直接导入会因眨眼脚本引用 `UniVRM10` 而编译报错**，`Player.prefab` 的黑圣女模型也会丢失；`.blend` 仅作源文件归档（未装 Blender 时不参与运行）。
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
3. **甘洋宾的演示数据**：`GameManager.SeedStarterKit()` 会在新游戏时穿上「长剑·普通」，并在背包里放入 5 种武器各 1 把（长剑 / 战斧 / 战锤 / 长弓 / 十字弩，均普通；背包合计 17，连已穿共 19.5 / 60；12-25 09:44 更新，用于验证 5 种武器图标与新弓箭图标）；按约定每导入一类新图标就把 `kit` 换成该类物品演示，正式版删掉 `kit` 那段即可。
4. **场景拾取尚未接入背包**：按 `E` 拾取目前只写 `GameSession.Collected` 并弹 Toast，未进 `InventoryManager`；`LootDropService` 已提供掉落表 → 背包的掉落桥，但入口挂在敌人/Boss 脚本上，它们尚未挂到场景（见第 1 条），旧 E 占位交互也不会触发掉落。
5. **旧 `BootMenu` 未加“继续游戏”按钮**：`GameFlowBootBridge` 已提供 `NewGame / ContinueGame / TryContinueGame / HasSave`，但菜单只有“开始游戏 / 退出”。
6. **角色建模与动作**：黑圣女模型（邓云飞 v1.0，VRM + FBX + blend + 贴图）已导入 `Assets/_Project/Art/Models/Saint/`，`Player.prefab` 已把灰盒胶囊/球换成嵌套 VRM（+ 自动眨眼 `Characters/Unity自动眨眼.cs`）；但**模型没有动作/动画片段**（无 AnimatorController，站立滑行），NPC/Boss 仍是占位，战斗/剧情表现为日志与横幅占位，暂无音频。`.blend` 仅源文件归档（未装 Blender，不参与运行）；模型授权 CC BY-NC 4.0，需署名邓云飞。
7. 整合包内 `Assets/_Project` 已包含黄梓镰的 31 个脚本与黑圣女模型（所以包体比单独的 `ShengNvGreybox_UnityPackage` 大）；如只需要场景部分，请用 `李仕远（场景搭建）/` 里的场景包（该包为 12-25 16:2x 导出，53,212,413 字节 / 502 条目 = 444 文件 + 58 目录，含黑圣女模型与玩家换模、天界关空气墙与放大后的 Boss 区、人间关战斗区占位（10 组 39 只，距 NPC ≥21m）与房屋/围墙破坏变体，只含 `_Project` 当前状态，不含 `Items/Configs/Resources`，同样需要 UniVRM 0.131.3）。
8. **饰品暂无图标**：`ItemView` 的图标映射覆盖 5 武器 + 16 防具（110 件装备中的 105 件），剩下 5 件饰品回退到「底座 + 占位汉字（饰）」，待补图后覆盖同名规则即可。
9. **包体与构建体积**：黑圣女 VRM 的 5 张内嵌贴图已从 4096² 压缩到 2048²（JPEG q90 4:4:4，内嵌图 11.15MB→3.15MB，VRM 22.3MB→14.3MB），Windows 构建 348.5MB→160.9MB（`sharedassets1.assets` 259.9MB→71.2MB）、Windows zip 113.9MB→63.5MB（原 32.2MB）；整合包 60.99MB→53.91MB（约 51.4MB）。剩余大头：与 Player 运行无关的 `Saint_Blink.fbx` 16.2MB + `.blend` 15.2MB + 提取贴图 11.2MB，如需继续瘦身可移出交付或导出排除。

---

## 五、想改内容 / 对接入口

- **场景**：`Assets/_Project/Scripts/Editor/SceneDesign/`（`HellLevelBuilder.cs` 地狱、`MortalLevelBuilder.cs` 人间灯光/摆放/敌人占位、`MortalHouseBuilder.cs` 民居、`MortalRuinBuilder.cs` 民居受损/倒塌变体、`MortalCathedralBuilder.cs` 大教堂、`MortalSceneryBuilder.cs` 场景件、`DataAssetBuilder.cs` 氛围、`MaterialLibrary.cs` 材质）；重建：菜单 `SceneDesign → Build All` 或命令行 `-executeMethod ShengNv.EditorTools.SceneDesignBuilder.BuildAll`。
- **导出**：`SceneDesign → Export Unity Package (Assets 全量)`（仅 `_Project`）或 `SceneDesign → Export Integrated Unity Package (小组整合全量)`（`_Project` + `Items` + `Configs` + `Resources`）。
- **角色/物品/配置表**：`Assets/Items/Scripts/`（`Core/GameManager.cs` 入口、`Managers/`、`Domain/`、`UI/InventoryPanel.cs`）；数值改 `Assets/Configs/Csv/*.csv` 后 `Config → 重新导入全部`；图标在 `Assets/Resources/ItemIcons/`（映射见 `Domain/ItemView.cs` 的 `WeaponIconName / EquipIconName / IconName`）。
- **战斗/流程/存档**：`Assets/_Project/Scripts/Combat/`（`PlayerCombatController`、`AttackDefinition`、`EnemyController`、`EncounterDirector`、`BossBase`、`LootDropService`）、`Boss/`、`Flow/GameFlowDirector.cs`、`Core/Save/SaveService.cs`、`Core/Save/PlayerItemsPersistence.cs`、`Bootstrap/GameCombatBootstrap.cs`。
- 各部分详细参数与参数表见各自 README：`李仕远（场景搭建）/README_导出说明.md`、`甘洋宾（角色物品和UI）/README.md`、`黄梓镰（动作）/README_导出说明.md`；场景设计文档见 `DesignDocs/圣女_场景设计.md`。

---

## 六、整合记录

- 2026-12-25 16:30：第十次整合导出（人间关战斗区占位一期 + 房屋/围墙破坏 + 战斗区远离 NPC）。**场景（李仕远）**：① 15:3x 战斗区占位一期——`ElementPrefabBuilder.cs` 新增 11 个敌人占位 Prefab（`Mob_MortalWolf / Mob_MortalBoar / Elite_AlphaWolf / Mob_FallenSquire / Elite_FallenKnight / Mob_NobleFootman / Mob_NobleCrossbow / Elite_NobleCaptain / Mob_CultFanatic / Elite_CultInquisitor / Elite_CultPreacher`，`EnemyPlaceholder` tier/title，纯装饰 0 碰撞无 AI）+ 11 个 `Characters` 材质（Prefab 133→144、材质 110→121、`_Project` 389→411），`MortalLevelBuilder` 在 `Gameplay/Enemies` 摆 10 组 39 只（猛兽 14 / 堕落骑士 5 / 贵族军队 9 / 邪教团 11），孤儿院保持安全屋；② 15:5x 房屋与场景破坏——新增 `MortalRuinBuilder.cs`（`MortalHouseBuilder` 的 partial，`RuinSpecs` 9 个变体，轻/重/倒塌三档），`AreaPrefabBuilder.BuildStreet` 把主街 14 栋中的 8 栋换为受损/倒塌变体（`House_Mortal_A_Ruin1 / C_Ruin1 / D_Ruin1 / A_Ruin2 / B_Ruin1 / D_Ruin2 / D_Ruin3 / A_Collapse`）+ 广场东楼 `PlazaBuilding_Mortal_E_Ruin`（Prefab 144→153、编辑器脚本 21→22、`_Project` 411→421），面包房/旗匠铺/档案库两侧等 6 栋民居与广场西楼保持完整；`BuildCollapsedYardWall` 使人楼火刑场东墙 z 152.8..158.2、西墙 z 162.1..166.9 各塌成 4 段矮墙（2.05–3.02m，仍带碰撞不可穿越），瓦砾 12→17 处；③ 16:1x 战斗区远离 NPC——`MortalLevelBuilder` 只重排 10 组 39 只位置（不增删 Prefab/材质），全部距 4 个 NPC（-5.2,60 / 5.1,72 / -14.5,115 / 0,186）≥21m（调整前最小 7.96m）：原 `mortal_street_wolves`（主街 48.5–55.5）→ `mortal_ruins_wolves` 废墟北段 27.2–29.1、原 `mortal_plaza_pack`（小广场 86–90）→ `mortal_alpha_wolf_pack` 主街北口 94.6–97.8、`mortal_link_boars` 32.6–33.2、`mortal_street_knights` 东偏 100–104.6、`mortal_street_knights_rear` 131.6–132.6、`mortal_pyre_vanguard` 弩手 (±9,161.8) 步兵 152.6–158、`mortal_pyre_captain` 163–164.4、`mortal_forecourt_cult` 208–213.4、`mortal_nave_ritual` 不变；主街 40..94（面包房/旗匠铺/小广场）与孤儿院 178..198 不摆怪。详见场景设计 §13.23–§13.25。**角色/物品/UI（甘洋宾）**：包内仍为 12-25 09:44 版（`Assets/Items` 14 脚本、`Assets/Configs` 28 文件、`Assets/Resources` 32 文件 / 21 图标）；远端 `origin/gyb b7551a0` 仅同步 main 的项目文件夹，无新资源。**战斗/流程/存档（黄梓镰）**：无新提交（`origin/huang 10fb7f3`，31 脚本）。**建模（邓云飞）**：无新提交（`origin/邓云飞 e45240e`，仅 README）。校验：`BuildAll` 无 error（仅原有 `AreaPrefabBuilder.cs(231,19)` CS0219 warning）；`ExportAll`（Player `Succeeded` 161,299,506 字节）→ 场景包 53,212,413 字节 / 502 条目 = 444 文件 + 58 目录；`ExportIntegrated` → 整合包 53,906,547 字节 / 589 条目 = 518 文件 + 71 目录；4 场景 md5 与磁盘一致（Boot `4e9e90b4` / 01_Hell `0903078a` / 02_Mortal `92c55835` / 03_Celestial `9f9d7bfd`）；Windows Player 161,299,506 字节，Windows zip 63,518,784 字节、DesignDocs.zip 570,344 字节（均不上传）；同步 `李仕远（场景搭建）/README_导出说明.md` 与本说明。
- 2026-12-25 15:08：第九次整合导出（天界关边界空气墙 + Boss 战区域放大）。**场景（李仕远）**：① `CelestialLevelBuilder.cs` 新增 `BuildAirWalls` 在 `Environment/Celestial_AirWalls` 下生成 4 面不可见 `BoxCollider`（无 Renderer、非 Trigger、静态、y -1..11 高 12m）防掉出地图；② `AreaPrefabBuilder.cs` 新增 `Celestial*` 公共常量并把审判庭 Boss 区整体放大：地台 `Terrace_Main` 32×31.6→48×48.1（x ±24、z 79.4..127.5）、审判圆台直径 26→39（中心 z=100、半径 19.5）、4 根 `HallColumn` 半环中心 z=98.5/半径 20.5、王座 z=117.5、天平 (±11.5, 101.5)、登神阶梯 12→16m 宽（27 级不变）、侧地台 x ±8..±24、地面 56×138（x ±28、z -5..133）、矮石栏与空气墙 x ±27.1 / z -3..131（每侧 17 栏柱；空气墙 N/S (54.8,12,0.6)、W/E (0.6,12,134.6)）、圣门 (0,5.4,126)；`CelestialLevelBuilder` 同步 `Boss_angel` (0,5.4,96)、`Choice_burn/stop` (∓4.8,5.4,109.5)、`Item_broken_scale_needle` (9.6,6.3,102.3)、`Item_angel_roster` (-3,6.4,110.5)、`L_Hall_1/2/3` (z 88/104/119，1.45/38)、`L_Gate` (0,13.4,124)、`FX_LightMotes` (z 100/124)；回廊/入口阶梯/3 检查点与流程逻辑不变。**角色/物品/UI（甘洋宾）**、**战斗/流程/存档（黄梓镰）**、**建模（邓云飞）**：远端无新提交（`origin/gyb aee2ec1`、`origin/huang 10fb7f3`、`origin/邓云飞 e45240e`），包内保持 10:23 版内容（21 图标、`_Project` 脚本 69、Items 14 脚本）。校验：`BuildAll` 无 error（仅原有 `AreaPrefabBuilder` 1 条 CS0219 warning），资源统计 133 Prefab / 110 材质 / 8 Shader / 16 贴图 / `_Project` 389 文件；`ExportAll`（Player `Succeeded` 160,942,186 字节）→ 场景包 52,946,680 字节 / 470 条目 = 412 文件 + 58 目录；`ExportIntegrated` → 整合包 53,636,300 字节 / 557 条目 = 486 文件 + 71 目录；4 场景 md5 与磁盘一致（Boot `34a96327` / 01_Hell `d2d60a82` / 02_Mortal `3bd63a40` / 03_Celestial `44b17393`）；Windows Player 160,942,186 字节，Windows zip 63,455,246 字节、DesignDocs.zip 562,045 字节（均不上传）；同步 `李仕远（场景搭建）/README_导出说明.md` 与本说明。
- 2026-12-25 11:37：第八次整合导出（天界关写实化）。**场景（李仕远）**：`03_Celestial` 由灰盒改为写实风——新增 `Art/Shaders/CelestialSkybox.shader` 与 `Art/Materials/Sky/celestial_sky.mat`（湛蓝天顶→亮天蓝→金白地平线、白金受光积云、圣光太阳与暖金光柱、地平线以下白金云海）；`ProceduralTextureBuilder` 新增 `BuildMarble/BuildGoldOrnate` → `tex_marble.png`（象牙白底 + 灰蓝/暖金矿脉）、`tex_gold_ornate.png`（锤揲金箔浮雕格 + 金砂高光，512² 无缝）；`MaterialLibrary` 天界大理石/象牙/蓝灰/金/暗金/天使改 `Textured(LitTriplanar)`，新增 `CelestialMarbleLight/CelestialGoldDark/CelestialSkybox/CelestialPostFx`，`CelestialGlow` 提亮；`Atmo_Celestial` 改明亮天光/薄雾/天幕材质；`StairPillar/CorridorColumn/HallColumn` 重建为古典大理石柱（方础/金线圆盘线脚/8 附柱/金箍/钟形柱头/方冠板），`AngelStatue` 改合掌带翼天使石雕，`Scale_Celestial` 加双层座/悬链秤盘/白羽与金砝码，`Throne_Empty` 加三层金边台阶/日轮浮雕/金球顶饰；`Celestial_Ground/Stairs/Corridor/Hall/AscensionStairs/Gate` 加象牙神道金带、额枋檐口与 4 盏圣光吊灯、金环日轮徽章、侧地台路灯与 18m 圣门牌坊；主光改暖金白日光 1.20（带阴影）+ 冷蓝天光补光 0.36、7 盏暖白点光、`FX_LightMotes` 1→5、主相机 `CinematicPost(CelestialPostFx)`；可行走范围、27 级登神阶梯（高 5.4m）、Boss/选择/拾取物/检查点/传送门位置与流程不变。**角色/物品/UI（甘洋宾）**、**战斗/流程/存档（黄梓镰）**、**建模（邓云飞）**：远端无新提交（`origin/gyb aee2ec1`、`origin/huang 10fb7f3`、`origin/邓云飞 e45240e`），包内保持 10:23 版内容（21 图标、`_Project` 脚本 69、Items 14 脚本）。校验：`BuildAll` 无 error（仅原有 `AreaPrefabBuilder` 1 条 CS0219 warning），资源统计 133 Prefab / 110 材质 / 8 Shader / 16 贴图 / `_Project` 389 文件；`ExportAll`（Player `Succeeded` 160,936,922 字节）→ 场景包 52,942,750 字节 / 470 条目 = 412 文件 + 58 目录；`ExportIntegrated` → 整合包 53,632,344 字节 / 557 条目 = 486 文件 + 71 目录；4 场景 md5 与磁盘一致（Boot `cf9e87ec` / 01_Hell `ef4de376` / 02_Mortal `057faf71` / 03_Celestial `5b10dd21`）；Windows Player 160,936,922 字节，Windows zip 63,453,561 字节、DesignDocs.zip 558,607 字节（均不上传）；同步 `李仕远（场景搭建）/README_导出说明.md` 与本说明。
- 2026-12-25 11:14：第七次整合导出（天界关登神阶梯 + 人间关场景空间放大）。**场景/玩家（李仕远）**：① 天界关 `03_Celestial` Boss 前新增 `Celestial_AscensionStairs` 并延长 3 倍——12m 宽大理石台阶 27 级（每级 0.2 高/0.6 深，总深 16.2m、总高 5.4m，z 63.2..79.4），审判庭整体抬高 5.4m（圆台/立柱/王座/天平/Boss/选择/拾取物/灯光同步），回廊缩至 z 30..63，检查点「审判庭入口」移到梯脚前 z 61.5、圣门随抬到 (0,5.4,110)，新增照明 `L_Ascension` (0,10,72)；② 人间关室外空间整体放大——旧教堂废墟院子 20×30→24×30（北出口 12m）、废墟→居住区走廊 8→12m、主街 8→12m（房屋 ±10）、小广场 14×14→24×14（广场楼 ±15.5）、人间火刑场 30×30→38×38（z 140..178、门洞 12m，不再装配 `Link_ResidentialToBurning`）、孤儿院院子 20×20→24×20（x -10..14）、孤儿院→新大教堂前院大道 14→20m、`Prop_LaundryLine` 加宽到 12m；19 街灯/11 树/19 道具/枯树瓦砾枯草与 `NPC_baker`、`NPC_flagmaker`、`Item_old_flag`、`Item_bishop_seal_order`、`L_Bakery/L_Flagmaker` 外移，检查点与其余交互物不变。**角色/物品/UI（甘洋宾）**、**战斗/流程/存档（黄梓镰）**、**建模（邓云飞）**：远端无新提交（`origin/gyb aee2ec1` 已与 main 同步、`huang 10fb7f3`、`邓云飞 e45240e` 仍仅 README），包内保持 10:23 版内容（21 图标、`_Project` 脚本 69、Items 14 脚本）。校验：`BuildAll` 无 error（仅原有 AreaPrefabBuilder 1 条 CS0219 warning）；`ExportAll`（Player `Succeeded` 159,780,442 字节）→ 场景包 52,238,560 字节 / 463 条目 = 405 文件 + 58 目录；`ExportIntegrated` → 整合包 52,927,420 字节 / 550 条目 = 479 文件 + 71 目录（Prefab 133、`_Project` 382 文件）；两包内 `02_Mortal.unity` md5 与磁盘一致（`d2ec5bff…`），4 场景 md5：Boot `d57551a7` / 01_Hell `d708e4a1` / 02_Mortal `d2ec5bff` / 03_Celestial `81e6818b`；Windows Player 159,780,442 字节，Windows zip 62,885,825 字节、DesignDocs.zip 555,329 字节（均不上传）；同步 `李仕远（场景搭建）/README_导出说明.md` 与本说明。
- 2026-12-25 10:33：第六次整合导出（压缩 VRM 贴图降包体）。将 `黑圣女_带眨眼.vrm` 内嵌 5 张 4096² JPEG 重采样为 2048² q90 4:4:4 并重打包（仅重写图像 bufferView，几何/骨骼/权重/JSON 其余不变；VRM 22,336,656→14,253,820 字节，-36.2%）；Unity 重导入核对 265 子资产、6 SMR、5 贴图 2048² RGB24、EA_blink、Avatar valid、包围盒不变。`ExportAll`（仅原有 CS0219 warning；Player `Succeeded` 159,733,994 字节，较上次 -54.2%）→ 场景包 52,224,767 字节 / 462 条目；`ExportIntegrated` → 整合包 52,913,542 字节 / 549 条目；4 场景 md5 与磁盘一致（Boot 164ae999 / 01_Hell a573fcbd / 02_Mortal 7ab213c3 / 03_Celestial 05487ed6）；Windows zip 重压 63,039,744 字节、DesignDocs.zip 550,603 字节（不上传）；同步 `README_导出说明.md` 与本说明。
- 2026-12-25 10:23：第五次整合导出（全部四部分最新进度汇总）。
  - **场景/玩家（李仕远）**：纳入黑圣女角色建模导入（`Art/Models/Saint/`：VRM 22.3MB、FBX 16.2MB、blend 15.2MB、5 张贴图；UniVRM 0.131.3 依赖）与玩家换模（`Player.prefab` 去掉灰盒胶囊/球，嵌套 VRM 作 `Visual`，y=+0.085 脚底落地，挂 `Unity自动眨眼.cs`）；含此前 09:46 的阴影预算优化与 09:21 的门洞修复。
  - **角色/物品/UI（甘洋宾）**：更新到 `0c18663`（演示 `SeedStarterKit` 改为 5 种武器各 1 把 + `icon_wpn_bow.png` 新弓图标，包 644,893 字节）。
  - **战斗/流程/存档（黄梓镰）**：无新提交，仍为 `10fb7f3`（31 脚本）。
  - **建模（邓云飞）**：仓库分支只有 README（`e45240e`），模型成品经用户本地提供后已并入 `_Project/Art/Models/Saint`。
  - 导出校验：`ExportAll`（`BuildAll` 无 error/警告；Player `Succeeded` 348,477,674 字节）与 `ExportIntegrated` 通过；场景包 462 条目 / 60,303,895 字节、整合包 549 条目 / 60,992,275 字节；4 个场景 md5 与磁盘一致（Boot `0553d4bc`、01_Hell `e905cef7`、02_Mortal `8fb6aaf0`、03_Celestial `6e5b69eb`）；21 张图标、`_Project` 脚本 69、Items 脚本 14；`Player.prefab` 含 VRM 嵌套实例与眨眼组件；Windows zip 重压 113,953,642 字节、DesignDocs.zip 重压（不上传）。
- 2026-12-25 09:46：第四次整合导出（仅刷新场景部分）。纳入人间关掉帧优化「阴影预算」（`Greybox.cs` 新增 `DisableSmallShadows/DisableAllShadows`；民居、教堂 5 个 Prefab、`MortalSkyline`/路灯/杂物等保存前关闭小件投影；`02_Mortal` 投影渲染器 4,884→1,362，-72%；`01_Hell`/`03_Celestial` 不变）。`ExportAll`（Player Succeeded 86,521,332 字节；场景包 4,384,263 字节 / 425 条目）与 `ExportIntegrated` 均通过（无 error / 异常；本次无编译警告）；整合包 512 条目 / 5,064,626 字节，4 个场景 md5 与磁盘一致（Boot cba01de3 / 01_Hell 82fbf233 / 02_Mortal 3216ed36 / 03_Celestial 18ef3c48）；同步重出 `李仕远（场景搭建）/` 场景包与 README，本地 `Build/Export` 两个 zip 也重压（Windows 32,237,067 / DesignDocs 546,660，不上传）。
- 2026-12-25 09:21：第三次整合导出（仅刷新场景部分）。纳入 09:15 `02_Mortal` 新大教堂前厅→侧室门洞修复（`MortalCathedralBuilder.cs`：西墙室内壁柱跳过正中一根、新增 `Narthex_Wall_W_SideTop` 封住门楣上方缺口、侧室 `Ceiling` 收至 x -12.6 不再穿墙挑出）；`ExportAll`（`BuildAll` + Player 打包 Succeeded 86,521,328 字节 + 场景包 4,381,341 字节 / 425 条目）与 `ExportIntegrated` 均通过（仅原有 1 条 CS0219 警告，无 error / 异常）；整合包 512 条目 / 5,061,632 字节，4 个场景 md5 与磁盘一致；同步重出 `李仕远（场景搭建）/` 场景包与其 README。
- 2026-12-25 08:56：第二次整合导出。场景部分 = 12-24 人间关提亮版（08:55 重新 `BuildAll`，4 个场景 md5 与磁盘一致）；角色/物品/配置表 = 甘洋宾 12-25 01:05 版（cdfac70：21 张图标、背包 UI 调整、演示数据改为 5 件防具）；战斗/流程/存档 = 黄梓镰 12-24 16:50 版（10fb7f3：31 个脚本，v3 物品存档 + 掉落桥 + 成员 B 模块接入）。导入前 `BuildAll` 通过（无 error / 无警告）。整合包 512 条目 / 5,061,992 字节；同时修正了仓库里黄梓镰新包被上传到嵌套子目录 `黄梓镰（动作）/黄梓镰（动作）/` 的问题。
- 2026-12-24 16:40：首次整合导出。场景部分 = 人间关提亮版（16:02）；角色/物品/配置表 = 甘洋宾 16:08 版；战斗/流程/存档 = 黄梓镰 15:55 版。整合前已合并两处接入改动（`ThirdPersonController.cs`、`BootMenu.cs`），并通过 `BuildAll` 编译检查（无 error）。

---

## 七、增量补丁 20261225（交易系统 + 战斗联动）

`ShengNv_Patch_20261225_ShopAndCombat.unitypackage`，2026-12-25 23:12 导出，64 条目 = 16 文件 + 16 目录，63,845 字节。**先导主包，再导本补丁**（两包都全选导入；按相同路径与 GUID 覆盖，不会产生重复资源）。

### 1. 内容（16 个文件）

| 模块 | 文件 | 说明 |
|---|---|---|
| 交易系统 | `Assets/Items/Scripts/UI/ShopPanel.cs`（新增） | 交易窗口：左「我的所有物」/ 右「可售卖物品」/ 中间两个交易小列表 + 结算金额 |
| | `Assets/Items/Scripts/Managers/UIManager.cs` | 创建并持有 `ShopPanel`，暴露 `IsShopOpen` |
| | `Assets/_Project/Scripts/Interaction/SceneInteractable.cs` | 商人台词念完后按 E 打开交易窗口；面板打开时不吃 E |
| | `Assets/_Project/Scripts/Data/InteractableDef.cs` | 新增 `opensShop` 字段 |
| | `Assets/_Project/Data/Interactables/Item_npc_baker.asset` | 面包店老板娘 `opensShop: 1` + 第 4 句引导台词 |
| | `Assets/_Project/Scripts/Editor/SceneDesign/InteractableCatalog.cs` | 目录表新增 `opensShop`（重建场景时不丢字段） |
| 战斗输入联动 | `Assets/_Project/Scripts/Combat/PlayerCombatController.cs` | 界面接管时普攻/技能/翻滚/格挡全部失效，并取消在手的攻击 |
| | `Assets/_Project/Scripts/Combat/EnemyController.cs` | 界面接管时敌人停手、作废已起手的前摇（仇恨/冷却保留） |
| | `Assets/_Project/Scripts/Player/ThirdPersonController.cs` | 移动/视角改为读 `GameManager.InputBlocked`（背包 + 交易窗口都锁） |
| | `Assets/Items/Scripts/Core/GameManager.cs` | 新增静态 `InputBlocked`（背包 / 交易窗口统一收口） |
| 口袋药水绑定 | `Assets/Items/Scripts/Domain/EquipmentSlots.cs`、`ItemInstance.cs`、`StatCalculator.cs`、`Managers/EquipmentManager.cs`、`Managers/PotionBeltManager.cs`、`UI/InventoryPanel.cs` | 口袋左/右绑定药水种类、按 Z/X 消耗背包数量、卸下即解绑；口袋可放饰品激活加成 |

### 2. 玩法要点

- 走到**面包店老板娘**面前按 `E`：4 句台词念完后，提示变为 `[E] 交易：面包店老板娘`，再按 `E` 打开交易窗口（`Esc` 关闭）。
- 左侧点物品 → 放进「将要卖出」；右侧点药水 → 放进「将要买入」；点交易栏里的物品可以拿回 1 件。
- 结算金额：**正数 = 交易后你净得金币，负数 = 从你金币里扣**；余额不足时金额正上方显示「你没有足够的金币」，交易被拦下。
- 商人**没有金币上限**、什么都收（按物品表售价折算）；买入受背包负重限制。
- 交易窗口/背包打开时：角色不能移动、不能攻击、不能按 Z/X 喝药、敌人停手待机。

### 3. 编译与验证

- Unity 2022.3.62f3c1 重新编译 `Assembly-CSharp.dll` 通过，Console 无 `error CS`（2026-12-25 23:08）。
- 补丁不含场景 / 美术 / 配置表改动：`02_Mortal` 场景里的 `NPC_baker` 实例无需重建，导入后直接生效（`opensShop` 字段未勾选时也会按 `id == "npc_baker"` 兜底）。

