# 圣女：灰烬天阶 — 角色、物品与背包 UI（甘洋宾）

> **范围说明**：本包**只包含我负责的角色 / 物品 / 背包 UI 部分**（`Assets/Items`、`Assets/Configs`、`Assets/Resources`），**不含 `Assets/_Project`**（场景、地形、Prefab、材质、战斗 / 流程脚本等）。导入时只会写入我这三个目录，**不会覆盖别人更新的地形或场景文件**。

本文件夹只有 `圣女灰烬天阶_物品与UI_甘洋宾.unitypackage`（约 0.61MB）和本说明。包内 74 个文件 / 13 个文件夹 = 87 个条目，保留全部 `.meta` 与 GUID：

| 目录 | 内容 |
|---|---|
| `Assets/Items/`（14 文件） | 角色 / 物品系统代码：`Core/`（`GameManager`、`IGameManager`）、`Managers/`（Config / Item / Inventory / Equipment / Character / UI 六个子管理器）、`Domain/`（`ItemInstance`、`ItemView`、`Inventory`、`EquipmentSlots`、`StatCalculator`）、`UI/InventoryPanel.cs` |
| `Assets/Configs/`（28 文件） | `Csv/`（11 张 UTF-8 CSV + `manifest.json`）、`Editor/ConfigImporter.cs`、`Scripts/`（`ConfigData`、`ConfigDb`、`ConfigCsv`、`ConfigTableSO` + 11 个 `XxxTableSO`） |
| `Assets/Resources/`（32 文件） | `Configs/`（11 个 SO 资产）、`ItemIcons/`（21 张物品图标：5 武器 + 4 部位 × 4 甲类 = 16 防具） |

## 环境与导入方式

1. 引擎：**Unity 2022.3.62f3c1**，**Built-in RP**，色彩空间 **Linear**（若工程已按场景包设置好则无需再改）。
2. 打开已有工程（已导入场景 / 战斗脚本的工程），菜单 `Assets → Import Package → Custom Package...`，选 `圣女灰烬天阶_物品与UI_甘洋宾.unitypackage`，弹窗里**全选导入**。
   - 只会写入 `Assets/Items`、`Assets/Configs`、`Assets/Resources`，**不会触碰 `Assets/_Project` 下的任何文件**；按相同路径与 GUID 覆盖更新，不会产生重复资源。
3. 若工程里还没有场景，需另外导入场景包（`李仕远（场景搭建）/` 或 `项目文件夹/` 的小组整合包）；Build Settings 场景顺序：`Boot.unity` → `01_Hell.unity` → `02_Mortal.unity` → `03_Celestial.unity`。
4. 打开 `Boot.unity` 点 Play → 点「开始游戏」→ 按 `Tab` 打开背包。
5. 无需额外 Package（不依赖 URP / HDRP / Post Processing）；Input Manager 用默认轴即可。

### 与场景脚本的接入点（本包不含 `_Project`，需场景工程侧已有这两处）

- `Assets/_Project/Scripts/Player/ThirdPersonController.cs`：`Update` 开头 `if (ShengNv.Items.GameManager.IsInventoryOpen) return;`，Esc 判断加 `&& ShengNv.Items.GameManager.SuppressEscapeFrame != Time.frameCount`。
- `Assets/_Project/Scripts/UI/BootMenu.cs`：点「开始游戏」后 `GameSession.ResetForNewGame();` 下面加 `if (ShengNv.Items.GameManager.Instance != null) ShengNv.Items.GameManager.Instance.NewGame();`。
- 16:40 之后的小组整合包 / `项目文件夹/` 已带这两处；`李仕远（场景搭建）/` 的单独场景包是原版，未带。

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

- 21 张 160×160 透明底 PNG（去白底、内容区 140 居中），品质不做区分（同系列共用一张）：
  - 武器（5）：`icon_wpn_sword`（剑）、`icon_wpn_axe`（战斧）、`icon_wpn_hammer`（战锤）、`icon_wpn_bow`（弓箭）、`icon_wpn_crossbow`（十字弩）；
  - 防具（16，部位 × 甲类）：`icon_arm_{head,chest,legs,boots}_{cloth,leather,mail,plate}`（头 / 胸 / 腿 / 脚 × 布 / 皮 / 锁 / 板，每个组合一张）。
- 映射在 `Domain/ItemView.cs`：`WeaponIconName`（按 `weaponType`）→ `EquipIconName`（按 `slot` × `armorType`）→ `IconName(defId)`；21 张图对应 110 件装备里的 105 件。
- `InventoryPanel.DrawIcon`：有图的物品直接把图标画在纸面上（**不画底座方框**，只叠一层淡投影）；目前只剩 5 件饰品无图，回退到原来的「底座 + 占位汉字（饰）」。
- 图标来源为 `图片资源/` 下的原图，去底后裁切缩小生成；改图后覆盖同名 PNG 即可，`.meta` 保持不变。

## 配置表（改数值只动这里）

- 源工作簿（工程外，本地维护）：`配置表/装备武器配置表.xlsx`（公式联动：品质表、护甲类型表、部位系数表、武器类型表为系数源）；包内已含导出后的 CSV 与 SO，改数值直接改 CSV 也可。
- 导出产物：`Assets/Configs/Csv/`（11 张 UTF-8 CSV + `manifest.json` 版本 / 校验信息）。
- 运行时资产：`Assets/Resources/Configs/*.asset`（11 个 ScriptableObject）。
- 改完 CSV 后在 Unity 菜单执行 `Config → 重新导入全部 (CSV → SO)`；`Config → 仅校验 CSV（不写资产）` 只做校验。SO 缺失 / 丢脚本 / 为空时编辑器会自动重导。
- 表：装备表 85 行（4 防具部位 × 4 甲类 × 5 品质 = 80 + 饰品 5）、武器表 25 行、角色表 11 行、词条表 7 行、掉落表 113 行 6 张（普通 / 精英加权，4 个 Boss 必掉全套传说）。

## 代码结构（`Assets/Items/Scripts/`，namespace `ShengNv.Items`）

Manager of Managers：

- `Core/GameManager.cs`：单例根管理器（`RuntimeInitializeOnLoadMethod(BeforeSceneLoad)` 自动创建 + DontDestroyOnLoad），按序 Init `Config → Items → Inventory → Equipment → Character → UI`，逆序 Shutdown；对外 `IsInventoryOpen` / `SuppressEscapeFrame` / `NewGame()`。
- `Managers/`：`ConfigManager`（读 SO）、`ItemManager`（随机词条 Roll）、`InventoryManager`（背包、负重、堆叠）、`EquipmentManager`（6 槽穿戴 / 卸下）、`CharacterManager`（属性重算、装备差值预览）、`UIManager`（创建并绑定背包面板）。
- `Domain/`：`ItemInstance`、`ItemView`（显示文案与图标映射）、`Inventory`、`EquipmentSlots`、`StatCalculator`（最终值 = 基础 + 固定值 → 百分比一次性乘算 → 封顶）。
- `UI/InventoryPanel.cs`：只负责画和点，业务状态全在子管理器。

## 当前边界 / 演示数据

- `GameManager.SeedStarterKit()` 为演示开局直接塞入：已穿「长剑·普通」+ 5 件示例防具（布裤 / 皮护腿 / 锁甲护腿 / 板甲护腿 / 皮靴，均普通，合计 14.9 / 60）。约定：每导入一类新图标就把 `kit` 换成该类物品（清掉上一类），方便进游戏直接看效果；正式版删掉 `kit` 那段即可。当前背包里没有武器（武器已穿在身上），超重演示数据已移除。
- 场景按 `E` 拾取目前只写队友的 `GameSession.Collected` 并弹 Toast，**尚未接入 `InventoryManager`**；掉落表尚未接入战斗结算。
- 本包**不含**战斗 / Boss / 流程 / 存档脚本（在 `黄梓镰（动作）/` 与小组整合包里），也不含任何场景资源（在 `李仕远（场景搭建）/` 与 `项目文件夹/` 里）；角色 / 物品系统自身不写存档。
