# 圣女：灰烬天阶 — 角色、物品与背包 UI（甘洋宾）

> **范围说明**：本包**只包含我负责的角色 / 物品 / 背包 UI 部分**（`Assets/Items`、`Assets/Configs`、`Assets/Resources`），**不含 `Assets/_Project`**（场景、地形、Prefab、材质、战斗 / 流程脚本等）。导入时只会写入我这三个目录，**不会覆盖别人更新的地形或场景文件**。

本文件夹只有 `圣女灰烬天阶_物品与UI_甘洋宾.unitypackage`（约 0.71MB）和本说明。包内 83 个文件 / 14 个文件夹 = 97 个条目，保留全部 `.meta` 与 GUID：

| 目录 | 内容 |
|---|---|
| `Assets/Items/`（17 文件 / 5 目录） | 角色 / 物品系统代码：`Core/`（`GameManager`、`IGameManager`）、`Managers/`（Config / Item / Inventory / Equipment / Wallet / Enhance / Character / PotionBelt / UI 九个子管理器）、`Domain/`（`ItemInstance`、`ItemView`、`Inventory`、`EquipmentSlots`、`StatCalculator`）、`UI/InventoryPanel.cs` |
| `Assets/Configs/`（30 文件 / 3 目录） | `Csv/`（12 张 UTF-8 CSV + `manifest.json`）、`Editor/ConfigImporter.cs`、`Scripts/`（`ConfigData`、`ConfigDb`、`ConfigCsv`、`ConfigTableSO` + 12 个 `XxxTableSO`） |
| `Assets/Resources/`（36 文件 / 3 目录） | `Configs/`（12 个 SO 资产）、`ItemIcons/`（23 张物品图标：5 武器 + 4 部位 × 4 甲类 = 16 防具 + 2 药水）、`UI/`（`icon_coin.png` 金币图标） |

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
- 现有小组整合包 / `项目文件夹/` 已带这两处；`李仕远（场景搭建）/` 的单独场景包是原版，未带。

## 操作

| 按键 | 作用 |
|---|---|
| `WASD` / 鼠标 | 移动 / 视角 |
| `Shift` / `空格` | 奔跑 / 跳跃 |
| `E` | 交互（拾取 / 对话 / 对 Boss 占位按 3 次击败） |
| `R` | 回到检查点 |
| `Esc` | 释放鼠标（背包打开时为关闭背包） |
| `Tab` | 打开 / 关闭背包 |
| `Z` | 饮用药水：**口袋左**对应的生命药水（口袋左空着 / 未放饰品时生效） |
| `X` | 饮用药水：**口袋右**对应的力量药水（口袋右空着 / 未放饰品时生效） |

> 药水与口袋只在背包界面上展示，界面**不显示 Z / X 按键提示**；键位固定为 左 = Z、右 = X。

## 背包界面（`Assets/Items/Scripts/UI/InventoryPanel.cs`）

- 全屏 IMGUI（虚拟画布 1600×900 自适应缩放），草纸旧账册风格：纸底纹理、粗皮框、黄铜包角，全部贴图运行时程序化生成，不依赖美术资源。
- 三列布局：左（已装备 + 角色总属性）316 宽 / 中（列表）826 宽 / 右（详情）386 宽；列表行宽 768，行高 56，图标 44px（`iconSize = round(行宽 × 0.057)`，随行宽走）。
- 页头：左上为 **金币图标 + 金币数量**（不再显示「背包」标题）；右上为负重条（`当前/60`，超过 80% 变橙）；下方一行操作提示（… · 饰品可放入口袋左 / 口袋右激活加成）。
- 左：**已装备 8 行**：武器 / 头部 / 胸甲 / 护腿 / 战靴 / 饰品 / **口袋左** / **口袋右**；下方「角色总属性」（生命上限、攻击、防御、暴击率、暴击伤害、击杀回血；力量药水生效时副标题追加「+ 药水(剩 Ns)」）。
  - 两个口袋**不再单独成栏**（原「药水栏」已并入已装备面板）。
  - 口袋空着时显示该口袋对应的药水：图标 + 名称 + 背包剩余 `×N`（口袋左 = 生命药水，口袋右 = 力量药水）；点击空口袋会切到「药水」页并选中背包里对应药水。
  - 口袋可以**放入饰品**：基础属性与随机词条计入角色总属性（与饰品槽一致）；点击已放饰品的口袋可查看详情，详情头部标注「口袋左 / 口袋右 · 加成生效」，底部「卸 下」把饰品放回背包。
- 中：页签 `全部 / 武器 / 防具 / 饰品 / 药水` + 物品列表（可堆叠 ×N，堆叠上限 99）。表头可点击排序：
  - **物品**：默认按种类排序（武器 → 防具 → 饰品 → 药水），激活时显示「物品 ▼」；每次点击切换置顶种类；
  - **数量**：不参与排序；
  - **重量 / 售价**：默认不排序，点第 1 次降序 ▼，再点升序 ▲，再点回到按种类排序（同值保持背包原顺序）。
- 右：详情（基础数值、词条、与当前装备的差值「+红 = 变强 / 绿 = 变弱」）+ 操作按钮：
  - 武器（背包中）：**装 备 / 强 化 / 丢 弃**；已装备：**卸 下 / 强 化**；强化后名称显示「长剑·普通 +1」，伤害行显示 `（+6%）`。
  - 防具（背包中）：**装 备 / 丢 弃**；已装备：**卸 下**。
  - 饰品（背包中）：**装 备 / 口袋左 / 口袋右 / 丢 弃**（装 备 → 饰品槽；口袋左 / 口袋右 → 放入对应口袋并激活加成）；在饰品槽或口袋中：**卸 下**。
  - 药水：**饮 用 / 丢 弃**；显示效果（恢复生命 +60 / 攻击 +20%（30 秒））、类型「药水 · 消耗品」、重量与说明；若对应口袋被饰品占用，详情里会提示「口袋左/右放着 XXX，取出后才能饮用」。
- 负重上限 **60**（背包 + 已穿戴 + 口袋合计）；超重时无法装备 / 卸下 / 放入口袋。
- 点击「装备 / 口袋左 / 口袋右」= 从背包取 1 件放入对应位置（原位置装备 / 饰品回背包合并）；「丢弃」每次丢 1 件。

## 金币与武器强化

- **金币**：新游戏初始 **300** 金（`GameManager.StartGold`），上限 999,999,999；页头金币图标后显示余额。
- **武器强化**（`EnhanceManager`，只在武器详情里显示强化按钮）：每级 **+6% 武器基础伤害**（`baseDamage × (1 + 0.06 × enhanceLevel)`，再参与百分比词条与药水加成）；**100% 成功**、只消耗金币；费用 = 武器售价 × 0.5 × 目标等级；上限查 `QualityTable.enhanceMax`（普通 3 / 精良 6 / 稀有 9 / 史诗 12 / 传说 15）。强化等级存在 `ItemInstance.enhanceLevel`；防具 / 饰品 / 药水不可强化。
- 属性计算公式（`StatCalculator`）：`攻击 =（角色基础 + 装备/武器基础（含强化）+ 固定词条）×（1 + 百分比词条 + 药水临时百分比）`；生命 / 防御同理（固定先加、百分比一次性乘），最后封顶 / 下限。

## 药水与口袋快捷位

- 物品大类新增「药水」（`pot_` 前缀，`PotionTable.csv`）：目前 2 种：
  - `pot_health` 生命药水：`effect=Heal`，`healAmount=60`，重 0.5，售价 25；
  - `pot_strength` 力量药水：`effect=Strength`，`attackPercent=0.2`、`duration=30`（30 秒内攻击 +20%），重 0.5，售价 30。
- 药水不进装备槽 / 口袋饰品位、不抽随机词条、不可强化，只可饮用 / 丢弃；同一药水在背包按堆叠显示 ×N。
- **口袋左 = Z 键 = 生命药水；口袋右 = X 键 = 力量药水**（`PotionBeltManager` 固定映射）：
  - 按 Z / X 或点详情「饮 用」：从背包扣 1 瓶并生效；满血喝生命药水、已倒下、背包没有时拒绝且**不扣药水**。
  - 生命药水：调用玩家 `CombatStats.Heal(+healAmount)` 立即回血。
  - 力量药水：记录到期时间并把加成写入 `CharacterManager.PotionAttackPercent`（0.02 = 2%），到期自动清零并重算面板；再次饮用刷新持续时间。临时增益不存档，新游戏 / 读档清空。
  - 口袋放入饰品后该口袋不能再饮用药水：对应按键与详情「饮 用」都会被拒绝并 Toast 提示「口袋左放着铜制护符·精良，取出后才能饮用生命药水」，不扣药水。

## 物品图标（`Assets/Resources/ItemIcons/`、`Assets/Resources/UI/`）

- `ItemIcons/`：**23 张** 160×160 透明底 PNG（去白底、内容区 140 居中），品质不做区分（同系列共用一张）：
  - 武器（5）：`icon_wpn_sword`（剑）、`icon_wpn_axe`（战斧）、`icon_wpn_hammer`（战锤）、`icon_wpn_bow`（弓箭）、`icon_wpn_crossbow`（十字弩）；
  - 防具（16，部位 × 甲类）：`icon_arm_{head,chest,legs,boots}_{cloth,leather,mail,plate}`（头 / 胸 / 腿 / 脚 × 布 / 皮 / 锁 / 板，每个组合一张）；
  - 药水（2）：`icon_pot_health`（红瓶生命药水，保留光晕半透明）、`icon_pot_strength`（金瓶力量药水，保留光晕与星点为半透明）。
- `Resources/UI/icon_coin.png`：128×128 金币图标（页头金币余额用）。
- 映射在 `Domain/ItemView.cs`：`WeaponIconName`（按 `weaponType`）→ `PotionIconName`（按 `effect`：Heal → icon_pot_health、Strength → icon_pot_strength）→ `EquipIconName`（按 `slot` × `armorType`）→ `IconName(defId)`；25 件武器、80 件防具与 2 种药水都有图，仅 5 件饰品回退占位。
- `InventoryPanel.DrawIcon`：有图的物品直接把图标画在纸面上（**不画底座方框**，只叠一层淡投影）；目前只剩 5 件饰品无图，回退到原来的「底座 + 占位汉字（饰）」。
- 图标来源为 `图片资源/` 下的原图，去底后裁切缩小生成；改图后覆盖同名 PNG 即可，`.meta` 保持不变。

## 配置表（改数值只动这里）

- 源工作簿（工程外，本地维护）：`配置表/装备武器配置表.xlsx`（公式联动：品质表、护甲类型表、部位系数表、武器类型表为系数源）；包内已含导出后的 CSV 与 SO，改数值直接改 CSV 也可。
- 导出产物：`Assets/Configs/Csv/`（**12 张** UTF-8 CSV + `manifest.json` 版本 / 校验信息）。
- 运行时资产：`Assets/Resources/Configs/*.asset`（**12 个** ScriptableObject）。
- 改完 CSV 后在 Unity 菜单执行 `Config → 重新导入全部 (CSV → SO)`；`Config → 仅校验 CSV（不写资产）` 只做校验。SO 缺失 / 丢脚本 / 为空 / `PotionTable.asset` 缺 `attackPercent` 字段时编辑器会自动重导。
- 表：装备表 85 行（4 防具部位 × 4 甲类 × 5 品质 = 80 + 饰品 5）、武器表 25 行、角色表 11 行、词条表 7 行、掉落表 113 行 6 张（普通 / 精英加权，4 个 Boss 必掉全套传说）、**药水表 2 行**（`pot_health`、`pot_strength`，手动新增，xlsx 工作簿尚未收录）。
- `PotionTable.csv` 列：`id,name,effect,healAmount,weight,sellPrice,description,attackPercent,duration`；`id` 必须以 `pot_` 开头；`effect=Heal` 时 `healAmount>0`；`effect=Strength` 时 `attackPercent`（0.2 = +20%）与 `duration`（秒）为必填正数。

## 代码结构（`Assets/Items/Scripts/`，namespace `ShengNv.Items`）

Manager of Managers：

- `Core/GameManager.cs`：单例根管理器（`RuntimeInitializeOnLoadMethod(BeforeSceneLoad)` 自动创建 + DontDestroyOnLoad），按序 Init `Config → Items → Inventory → Equipment → Wallet → Enhance → Character → PotionBelt → UI`，逆序 Shutdown；`StartGold = 300`；`NewGame()` 清空背包 / 装备（含口袋）→ 重置金币 → 清空药水临时增益 → 发演示初始装 → 重算面板；对外 `IsInventoryOpen` / `SuppressEscapeFrame` / `NewGame()`。
- `Managers/`：
  - `ConfigManager`（读 SO）、`ItemManager`（随机词条 Roll，跳过药水）、`InventoryManager`（背包、负重、堆叠）、`UIManager`（创建并绑定背包面板）；
  - `EquipmentManager`（**8 槽**：武器 / 头 / 胸 / 腿 / 靴 / 饰品 + 口袋左 / 口袋右；`EquipFromStack` 穿戴、`EquipPocketFromStack` 饰品入袋、`Unequip` 卸下，均回背包合并；负重校验按 背包 + 已穿戴 + 口袋 合计）；
  - `WalletManager`（金币：`Gold` / `Changed` / `Reset` / `Add` / `TrySpend` / `CanAfford` / `ClampGold`，`MaxGold = 999999999`）；
  - `EnhanceManager`（武器强化：`BonusPerLevel = 0.06`、`CostRateOfSell = 0.5`、`CanEnhance` / `MaxLevel` / `DamageMultiplier` / `NextCost` / `TryEnhance`）；
  - `CharacterManager`（属性整体重算、装备差值预览；`PotionAttackPercent` 由药水管理器写入）；
  - `PotionBeltManager`（口袋左/右药水映射与 Z/X 输入、饮用扣 1 瓶、力量药水到期计时、`ResetBuffs`；`Tick` 由 `GameManager.Update` 驱动）。
- `Domain/`：
  - `ItemInstance`（`EquipSlot { Weapon=0, Head, Chest, Legs, Boots, Accessory=5, PocketLeft=6, PocketRight=7 }`、词条 `AffixRoll`、`enhanceLevel`）；
  - `ItemView`（名称 / 品质 / 部位 / 重量 / 售价 / 图标名 / 药水视图 / 基础数值行，`SlotLabel` 含「口袋左 / 口袋右」）；
  - `Inventory`（列表 + 堆叠 + 负重）；`EquipmentSlots`（8 槽读写、`IsPocket`、`PutInPocket`（只收 `SlotType.Accessory` 饰品，原饰品回背包）、`Equip`、`Unequip`、`SetDirect`）；
  - `StatCalculator`（最终值 = 基础 + 固定值 → 百分比一次性乘算 → 封顶；遍历 8 槽，口袋饰品与常驻装备一视同仁）。
- `UI/InventoryPanel.cs`：只负责画和点，业务状态全在子管理器。

## 当前边界 / 演示数据

- `GameManager.SeedStarterKit()` 为演示开局直接塞入：已穿「长剑·普通」+ 背包里 生命药水 ×3、力量药水 ×3、铜制护符·精良（`itm_acc_fine`）、猎人徽章·稀有（`itm_acc_rare`）（合计负重 5.5 / 60）。约定：演示 `kit` 随内容更新替换（清掉上一类再放新的），方便进游戏直接看效果；正式版删掉 `kit` 那段即可。
- 场景按 `E` 拾取目前只写队友的 `GameSession.Collected` 并弹 Toast，**尚未接入 `InventoryManager`**；掉落表尚未接入战斗结算。
- **存档**：本包**不含** `_Project` 的战斗 / Boss / 流程 / 存档脚本（在 `黄梓镰（动作）/` 与小组整合包里）。金币余额与口袋饰品依赖 `_Project` 侧存档桥：`SaveData.hasGold/gold`（旧存档无该字段时保留初始金币）、`PlayerItemsPersistence` 按 `EquipSlot` 索引存装备（口袋左 = 6、口袋右 = 7）；本地工程的 `_Project` 存档桥已同步扩展（金币读写、`SaveService` 原子写 + `.bak` 回退），不在本包内，需与黄梓镰对齐合入。
- 本包**不含**任何场景资源（在 `李仕远（场景搭建）/` 与 `项目文件夹/` 里）。
- 尚未做：金币入账来源（击杀 / Boss / 出售）与出售按钮、防具 / 饰品强化、药水以外的使用场景、快捷栏 / 镶嵌 / 套装、5 件饰品单件图标（暂用「饰」字占位）、背包打开时对玩家战斗输入的完整拦截。
