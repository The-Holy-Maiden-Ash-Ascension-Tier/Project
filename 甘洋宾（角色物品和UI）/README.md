# 圣女：灰烬天阶 — 角色、物品与背包 UI（甘洋宾）

完整 Unity 资源包（`.unitypackage` 格式），整合三部分最新内容：

- 场景/关卡（`Assets/_Project`）：李仕远搭建的 4 个场景与全部资源（地狱关写实化、人间关写实化 + 提亮版、巴洛克大教堂、天界关灰盒），以及黄梓镰的战斗 / Boss / 流程 / 存档脚本（29 个）；
- 角色、武器与装备系统（`Assets/Configs`、`Assets/Items`、`Assets/Resources`，本人负责）。

> **整合包**：本文件夹只有 `圣女灰烬天阶_完整工程_甘洋宾.unitypackage`（约 4.4MB）和本说明。包内是 `Assets/` 全量（`Assets/_Project` + `Assets/Items` + `Assets/Configs` + `Assets/Resources`，共 429 个文件 / 68 个文件夹 = 497 个条目，含 8 张物品图标：5 把武器 + 布兜帽 / 皮甲 / 皮靴），保留全部 `.meta` 与 GUID，场景 / Prefab 引用不断。`.unitypackage` 只承载 `Assets/`，不含 `ProjectSettings/`、`Packages/`、配置表 xlsx 与设计文档，所以按下面步骤在已有或新建工程里导入即可。
>
> 与 `项目文件夹/ShengNv_GroupIntegrated_UnityPackage.unitypackage`（16:40 小组整合包）的关系：场景与战斗脚本完全一致，本包额外更新了背包 UI（加宽列表行、图标随行宽放大、表头排序）与物品图标（新剑图标 + 3 张防具图标）。

## 环境与打开方式

1. 用 **Unity 2022.3.62f3c1** 新建一个 3D（**Built-in RP**）空工程（或打开已有工程，如已导入过 `_Project` 的工程）。
2. **把色彩空间设为 Linear**：`Edit → Project Settings → Player → Other Settings → Color Space = Linear`（否则地狱关着色器/后处理观感不对）。
3. 菜单 `Assets → Import Package → Custom Package...`，选 `圣女灰烬天阶_完整工程_甘洋宾.unitypackage`，弹窗里**全选导入**。
4. 把 4 个场景加入 Build Settings（`File → Build Settings`），顺序必须是：`Assets/_Project/Scenes/Boot.unity` → `01_Hell.unity` → `02_Mortal.unity` → `03_Celestial.unity`。
5. 打开 `Boot.unity` 点 Play → 点「开始游戏」进入地狱关。
- 无需额外 Package（不依赖 URP / HDRP / Post Processing）；Input Manager 用默认轴即可。
- 如果工程里之前单独导入过旧版 `_Project` 灰盒包，直接再导入本包会按相同路径与 GUID 覆盖更新，不会产生重复资源。

## 操作

| 按键 | 作用 |
|---|---|
| `WASD` / 鼠标 | 移动 / 视角 |
| `Shift` / `空格` | 奔跑 / 跳跃 |
| `E` | 交互（拾取 / 对话 / 对 Boss 占位按 3 次击败） |
| `R` | 回到检查点 |
| `Esc` | 释放鼠标（背包打开时为关闭背包） |
| `Tab` | 打开 / 关闭背包 |

## 背包界面（`Assets/Items/Scripts/UI/InventoryPanel.cs`）

- 全屏 IMGUI（虚拟画布 1600×900 自适应缩放），草纸旧账册风格：纸底纹理、粗皮框、黄铜包角，全部贴图运行时程序化生成，不依赖美术资源。
- 三列布局：左（已装备 + 角色总属性）316 宽 / 中（列表）826 宽 / 右（详情）386 宽；列表行宽 768，行高 56，图标 44px（`iconSize = round(行宽 × 0.057)`，随行宽走）。
- 左：已装备 6 槽（头部 / 胸部 / 手部 / 腿部 / 脚部 / 饰品）+ 左下角「角色总属性」（生命上限、攻击、防御、暴击率、暴击伤害、击杀回血）。
- 中：页签 `全部 / 武器 / 防具 / 饰品` + 物品列表（可堆叠 ×N，堆叠上限 99）。表头可点击排序：
  - **物品**：默认按种类排序（武器 → 防具 → 饰品），激活时显示「物品 ▼」；每次点击切换置顶种类（武器 → 防具 → 饰品 循环）；
  - **数量**：不参与排序；
  - **重量 / 售价**：默认不排序，点第 1 次降序 ▼，再点升序 ▲，再点回到按种类排序（同值保持背包原顺序）。
- 右：详情（基础数值、词条、与当前装备的差值「+红 = 变强 / 绿 = 变弱」）+「装备 / 丢弃 / 卸下」。
- 负重上限 **60**（背包 + 已穿戴合计），超过 80% 负重条变橙；超重时无法装备/卸下。
- 点击「装备」= 从背包取 1 件戴上，原装备回背包合并；「丢弃」每次丢 1 件。

## 物品图标（`Assets/Resources/ItemIcons/`）

- 8 张 160×160 透明底 PNG（去白底、内容区 140 居中），品质不做区分（同系列共用一张）：
  - 武器：`icon_wpn_sword`（剑）、`icon_wpn_axe`（战斧）、`icon_wpn_hammer`（战锤）、`icon_wpn_bow`（弓箭）、`icon_wpn_crossbow`（十字弩）；
  - 防具：`icon_arm_head_cloth`（布兜帽）、`icon_arm_chest_leather`（皮甲）、`icon_arm_boots_leather`（皮靴）。
- 映射在 `Domain/ItemView.cs`：`WeaponIconName`（按 `weaponType`）→ `EquipIconName`（Head+Cloth / Chest+Leather / Boots+Leather）→ `IconName(defId)`。
- `InventoryPanel.DrawIcon`：有图的物品直接把图标画在纸面上（**不画底座方框**，只叠一层淡投影）；其余防具、饰品与缺图时回退到原来的「底座 + 占位汉字（盔/铠/腿/靴/饰）」。
- 图标来源为 `图片资源/` 下的原图，去底后裁切缩小生成；改图后覆盖同名 PNG 即可，`.meta` 保持不变。

## 配置表（改数值只动这里）

- 源工作簿（工程外，本地维护）：`配置表/装备武器配置表.xlsx`（公式联动：品质表、护甲类型表、部位系数表、武器类型表为系数源）；包内已含导出后的 CSV 与 SO，改数值直接改 CSV 也可。
- 导出产物：`Assets/Configs/Csv/`（11 张 UTF-8 CSV + `manifest.json` 版本/校验信息）。
- 运行时资产：`Assets/Resources/Configs/*.asset`（11 个 ScriptableObject）。
- 改完 CSV 后在 Unity 菜单执行 `Config → 重新导入全部 (CSV → SO)`；`Config → 仅校验 CSV（不写资产）` 只做校验。SO 缺失 / 丢脚本 / 为空时编辑器会自动重导。
- 表：装备表 85 行（4 防具部位 × 4 甲类 × 5 品质 = 80 + 饰品 5）、武器表 25 行、角色表 11 行、词条表 7 行、掉落表 113 行 6 张（普通/精英加权，4 个 Boss 必掉全套传说）。

## 代码结构（`Assets/Items/Scripts/`，namespace `ShengNv.Items`）

Manager of Managers：

- `Core/GameManager.cs`：单例根管理器（`RuntimeInitializeOnLoadMethod(BeforeSceneLoad)` 自动创建 + DontDestroyOnLoad），按序 Init `Config → Items → Inventory → Equipment → Character → UI`，逆序 Shutdown；对外 `IsInventoryOpen` / `SuppressEscapeFrame` / `NewGame()`。
- `Managers/`：`ConfigManager`（读 SO）、`ItemManager`（随机词条 Roll）、`InventoryManager`（背包、负重、堆叠）、`EquipmentManager`（6 槽穿戴/卸下）、`CharacterManager`（属性重算、装备差值预览）、`UIManager`（创建并绑定背包面板）。
- `Domain/`：`ItemInstance`、`ItemView`（显示文案）、`Inventory`、`EquipmentSlots`、`StatCalculator`（最终值 = 基础 + 固定值 → 百分比一次性乘算 → 封顶）。
- `UI/InventoryPanel.cs`：只负责画和点，业务状态全在子管理器。

与队友灰盒的两处接入（`Assets/_Project`）：

- `Scripts/Player/ThirdPersonController.cs`：`Update` 开头 `if (ShengNv.Items.GameManager.IsInventoryOpen) return;`，Esc 判断加 `SuppressEscapeFrame != Time.frameCount`。
- `Scripts/UI/BootMenu.cs`：点「开始游戏」后调用 `GameManager.Instance.NewGame()` 重置背包/装备/面板。

## 当前边界 / 演示数据

- `GameManager.SeedStarterKit()` 为演示开局直接塞入：已穿「长剑·普通」+ 6 件示例防具/饰品 + **全部 25 把武器各 1 把**（合计约 92 / 60，负重条会满格变橙，属故意无视负重注入；正式版删掉 `foreach (var defId in ConfigDb.Weapons.Keys)` 那段即可）。超重状态下「装备 / 卸下」会提示负重不足，丢到 60 以下即恢复。
- 场景按 `E` 拾取目前只写队友的 `GameSession.Collected` 并弹 Toast，**尚未接入 `InventoryManager`**；掉落表尚未接入战斗结算。
- 包内已含黄梓镰的 29 个战斗 / 流程 / 存档脚本，但 Boss 与敌人脚本尚未挂到场景（场景里仍是 `SceneInteractable` / `EnemyPlaceholder` 的 E 交互占位）；背包打开时 `PlayerCombatController` 与 `SceneInteractable` 的输入尚未拦截，点击背包按钮可能同时触发普攻 / 技能 / 翻滚。角色 / 物品系统自身不写存档（存档由黄梓镰的 `SaveService` 负责）。
- 如果只需要场景部分，用 `李仕远（场景搭建）/` 的单独包；只需要动作 / 战斗脚本，用 `黄梓镰（动作）/` 的单独包。
