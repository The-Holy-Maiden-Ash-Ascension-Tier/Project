# 圣女：灰烬天阶 — 角色、物品与背包 UI（甘洋宾）

> **范围说明**：本包**只包含我负责的角色 / 物品 / 背包 UI 部分**（`Assets/Items`、`Assets/Configs`、`Assets/Resources`），**不含 `Assets/_Project`**（场景、地形、Prefab、材质、战斗 / 流程脚本等）。导入时只会写入我这三个目录，**不会覆盖别人更新的地形或场景文件**。

本文件夹只有 `圣女灰烬天阶_物品与UI_甘洋宾.unitypackage`（约 0.91MB，2026-12-30 更新）和本说明。包内 **89 个文件 / 14 个文件夹 = 103 个条目**，保留全部 `.meta` 与 GUID：

| 目录 | 内容 |
|---|---|
| `Assets/Items/`（18 文件 / 6 目录） | 角色 / 物品系统代码：`Core/`（`GameManager`、`IGameManager`）、`Managers/`（Config / Item / Inventory / Equipment / Wallet / Enhance / Character / PotionBelt / UI 九个子管理器）、`Domain/`（`ItemInstance`、`ItemView`、`Inventory`、`EquipmentSlots`、`StatCalculator`）、`UI/InventoryPanel.cs`、`UI/ShopPanel.cs`（交易窗口 + 装备详情小窗） |
| `Assets/Configs/`（30 文件 / 4 目录） | `Csv/`（12 张 UTF-8 CSV + `manifest.json`）、`Editor/ConfigImporter.cs`、`Scripts/`（`ConfigData`、`ConfigDb`、`ConfigCsv`、`ConfigTableSO` + 12 个 `XxxTableSO`） |
| `Assets/Resources/`（41 文件 / 4 目录） | `Configs/`（12 个 SO 资产）、`ItemIcons/`（**28 张**物品图标：5 武器 + 4 部位 × 4 甲类 = 16 防具 + 2 药水 + **5 件饰品单件图标**）、`UI/`（`icon_coin.png` 金币图标） |

> `Assets/Resources/` 根目录下的 `CoalHorizon.shader`、`Footing.shader`、`VigilLight.shader` 是其他成员的资源，**不在本包内**（本包只含 `Resources/Configs`、`Resources/ItemIcons`、`Resources/UI`）。

## 本次同步（2026-12-30 下午，相对 main 上一版）

包内结构、条目数（89 文件 / 14 目录 = 103 条目）与 GUID 均不变，只更新了以下文件的内容（`ShopPanel.cs` 为 18:20 追加）：

| 文件 | 改动 |
|---|---|
| `Assets/Configs/Csv/DropTable.csv`、`Assets/Resources/Configs/DropTable.asset` | 掉落表 113 → **96 行**：`drop_mob_normal` / `drop_mob_elite` 表级概率改为 1（必掉）；删除全部非剑武器行（斧 / 锤 / 弓 / 弩 共 20 行）；4 张 Boss 表各 6 件 `Guaranteed` 传说套装（头 / 胸 / 腿 / 靴 + 传说饰品 + `wpn_sword_legendary`）。 |
| `Assets/Items/Scripts/Domain/ItemView.cs` | 新增 `QualityColor(Quality)`：普通白 / 精良绿 / 稀有蓝 / 史诗紫 / 传说橙（掉落球体与光源染色用）。 |
| `Assets/Items/Scripts/Managers/CharacterManager.cs` | 新增 `FixedAttackOverride = 999f`：测试期主角攻击力固定 999（`-1f` 关闭恢复公式）。 |
| `Assets/Items/Scripts/Core/GameManager.cs` | 新增静态开关 `ExternalPaused`；`InputBlocked` 改读它，不再直接引用场景侧 `PauseMenuPanel`。 |
| `Assets/Items/Scripts/UI/InventoryPanel.cs` | 暂停时（`GameManager.ExternalPaused`）`Tab` 不开关背包；去掉对 `PauseMenuPanel` 的直接引用。 |
| `Assets/Items/Scripts/UI/ShopPanel.cs` | 新增 `IsStockItem`：商人可购买列表只上架剑类武器（5 把长剑），斧 / 锤 / 弓 / 弩 20 把下架；防具 80 / 饰品 5 / 药水 2 不变，商品共 92 项。 |

## 数值平衡调整（2026-12-30 傍晚，按平衡建议稿落地）

> 本包只带**配置表 + 物品/UI 代码**；伤害公式、闪避、耐力、敌人属性读取、击杀金币在场景侧 `_Project` 实现，不在本包，这里一并列出便于对齐。

| 模块 | 调整后数值 | 落点 |
|---|---|---|
| 主角测试开关 | `FixedAttackOverride = -1f`（关闭固定 999，恢复按配置 + 装备计算） | `CharacterManager.cs` |
| 防御公式 | **百分比减伤**：`减伤率 = 防御 / (防御 + 60)`，上限 60%；破甲按比例削减有效防御；最终伤害 = `max(1, 攻击 × 倍率 × (1 − 减伤率))`。普通锁甲全套减 7%、传说锁甲 18%、传说板甲 24% | `_Project/Combat/DefaultDamageCalculator.cs` |
| 普通怪（地狱） | 地狱亡魂 45 血 / 16 攻 / 0 防；火焰造物 50 / 16 / 0；受刑者 70 / 20 / 1 | `CharacterTable.csv` |
| 普通怪（人间） | 教会士兵 90 / 24 / 3；信徒 85 / 22 / 2 | `CharacterTable.csv` |
| 精英 | 审判官 **220 血 / 22 攻 / 10 防**（原 95 / 14 / 2） | `CharacterTable.csv` |
| Boss | 守火者 900 / 30 / 4；主教 1100 / 36 / 3；圣女？ 1500 / 42 / 5；审判天使（神体）2000 / 55 / 6 | `CharacterTable.csv` |
| 小怪金币 | 按章节：地狱 **12** / 人间 **15** / 天界 **18**（原 50）；Boss 仍 0 | `EnemyArchetype.GoldForCharacter` → `EnemyController.killGoldReward` |
| 商店差价 | 买入 = 基准售价 × 2.5；卖出 = 基准售价 × 0.4（见交易窗口规则） | `ItemView.BuyPrice / SellToMerchantPrice`、`ShopPanel`、`InventoryPanel` |
| Boss 掉落 | 每只仍掉一套 6 件传说（锁甲 / 布甲 / 皮甲 / 板甲分套）；**守火者、主教另加 2 件史诗过渡**：`wpn_sword_epic` + `itm_acc_epic` → 掉落表 96 → **100 行** | `DropTable.csv/.asset` |
| 生命药水 | 回复 **40% 最大生命**（原固定 60）；基准价 20（买 50 / 卖 8） | `PotionTable.csv/.asset`、`PotionBeltManager` |
| 力量药水 | **+15% / 20 秒**（原 +20% / 30 秒）；基准价 36（买 90 / 卖 14） | `PotionTable.csv/.asset` |
| 药水冷却 | 两种药水**共享 20 秒冷却**，冷却中拒绝且不扣药水 | `PotionBeltManager.SharedCooldown` |
| 闪避 | 耗耐力 **25**、无敌 **0.3s**、闪避结束后再 **0.2s** 内置冷却（总 0.6s 才能下一次）；时长 0.4s 不变 | `_Project/Combat/PlayerCombatController.cs` |
| 耐力恢复 | **14/s、延迟 1.0s**（原 20 / 0.8） | `_Project/Combat/CombatStats.cs` |
| 强化 | 上限 **3 / 5 / 7 / 9 / 12**；费用 = 基准售价 × **0.35** × 目标等级；每级 +6% 不变 | `QualityTable.csv`、`EnhanceManager.cs` |
| 词条上限 | 暴击率 ≤ **50%**、暴击伤害 ≤ **2.5 倍**、击杀回血 ≤ **5%** | `StatCalculator.cs`、`CombatStats.cs` |
| 天界普通怪 | 角色表目前没有天界普通怪行（天界只有最终 Boss），130~160 血 / 34~42 攻待新增天界小怪行时套用 | 备注 |

## 环境与导入方式

1. 引擎：**Unity 2022.3.62f3c1**，**Built-in RP**，色彩空间 **Linear**（若工程已按场景包设置好则无需再改）。
2. 打开已有工程（已导入场景 / 战斗脚本的工程），菜单 `Assets → Import Package → Custom Package...`，选 `圣女灰烬天阶_物品与UI_甘洋宾.unitypackage`，弹窗里**全选导入**。
   - 只会写入 `Assets/Items`、`Assets/Configs`、`Assets/Resources`，**不会触碰 `Assets/_Project` 下的任何文件**；按相同路径与 GUID 覆盖更新，不会产生重复资源。
3. 若工程里还没有场景，需另外导入场景包（`李仕远（场景搭建）/` 或 `项目文件夹/` 的小组整合包）；Build Settings 场景顺序：`Boot.unity` → `01_Hell.unity` → `02_Mortal.unity` → `03_Celestial.unity`。
4. 打开 `Boot.unity` 点 Play → 点「开始游戏」→ 按 `Tab` 打开背包。
5. 无需额外 Package（不依赖 URP / HDRP / Post Processing）；Input Manager 用默认轴即可。

### 与场景脚本的接入点（本包不含 `_Project`，需场景工程侧已有这两处）

- `Assets/_Project/Scripts/Player/ThirdPersonController.cs`：`Update` 开头 `if (ShengNv.Items.GameManager.IsInventoryOpen) return;`，Esc 判断加 `&& ShengNv.Items.GameManager.SuppressEscapeFrame != Time.frameCount`。
- `Assets/_Project/Scripts/UI/PauseMenuPanel.cs`（场景侧暂停菜单）：打开时 `ShengNv.Items.GameManager.ExternalPaused = true`，继续 / 退出 / 销毁时置回 `false`。
- `Assets/_Project/Scripts/UI/BootMenu.cs`：点「开始游戏」后 `GameSession.ResetForNewGame();` 下面加 `if (ShengNv.Items.GameManager.Instance != null) ShengNv.Items.GameManager.Instance.NewGame();`。
- 现有小组整合包 / `项目文件夹/` 已带这两处；`李仕远（场景搭建）/` 的单独场景包是原版，未带。

## 操作

| 按键 | 作用 |
|---|---|
| `WASD` / 鼠标 | 移动 / 视角 |
| `Shift` / `空格` | 奔跑 / 跳跃 |
| `E` | 交互（拾取 / 对话 / 对 Boss 占位按 3 次击败） |
| `R` | 回到检查点 |
| `Esc` | 关闭背包 / 关闭交易窗口与详情小窗（游戏内 Esc 暂停菜单在场景侧 `_Project`，不在本包） |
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
  - **重量 / 卖价**：默认不排序，点第 1 次降序 ▼，再点升序 ▲，再点回到按种类排序（同值保持背包原顺序）；「卖价」列显示卖给商人能拿到的金币（基准售价 × 0.4）。
- 右：详情（基础数值、词条、与当前装备的差值「+红 = 变强 / 绿 = 变弱」）+ 操作按钮：
  - 武器（背包中）：**装 备 / 强 化 / 丢 弃**；已装备：**卸 下 / 强 化**；强化后名称显示「长剑·普通 +1」，伤害行显示 `（+6%）`。
  - 防具（背包中）：**装 备 / 丢 弃**；已装备：**卸 下**。
  - 饰品（背包中）：**装 备 / 口袋左 / 口袋右 / 丢 弃**（装 备 → 饰品槽；口袋左 / 口袋右 → 放入对应口袋并激活加成）；在饰品槽或口袋中：**卸 下**。
  - 药水：**饮 用 / 丢 弃**；显示效果（恢复生命 +60 / 攻击 +20%（30 秒））、类型「药水 · 消耗品」、重量与说明；若对应口袋被饰品占用，详情里会提示「口袋左/右放着 XXX，取出后才能饮用」。
- 负重上限 **60**（背包 + 已穿戴 + 口袋合计）；超重时无法装备 / 卸下 / 放入口袋。
- 点击「装备 / 口袋左 / 口袋右」= 从背包取 1 件放入对应位置（原位置装备 / 饰品回背包合并）；「丢弃」每次丢 1 件。

## 交易窗口与装备详情小窗（`Assets/Items/Scripts/UI/ShopPanel.cs`）

- 由 `UIManager` 创建（`GameManager.Instance.UI.Shop`），商人的前置对话念完后由场景侧调 `Shop.Open(merchantName)` 打开；与背包互斥（打开前先收起背包）；`GameManager.InputBlocked` 会读 `IsOpen`，交易期间不响应移动 / 战斗输入；`Esc` 先关详情小窗，再按一次才结束交易。
- 草纸 / 黄铜风格，与背包同一套画法，三列布局：
  - **左「我的所有物」**：玩家背包（可滚动），点一下把 1 件放进「将要卖出」；底部「已穿戴 · 点一下卸下（放回背包）」。
  - **右「可售卖物品」**：商人的药水 + 全部防具 / 饰品 + **仅剑类武器**（不限量）；目前只有长剑有建模 / 动作，斧 / 锤 / 弓 / 弩 已从可购买列表下架（`ShopPanel.IsStockItem` 统一判断，以后模型补齐改这一处即可）；**药水直接放进交易栏**，**装备点一下弹详情小窗**。
  - **中「本次交易」**：将要卖出 / 将要买入两个小列表（点交易栏里的物品可以拿回 1 件）+ 结算金额：正 = 按下交易后玩家净得金币，负 = 还要付这么多（余额不够在金额上方提示「你没有足够的金币」）；「取 消」关闭窗口，「交 易」执行。
- **交易规则**：商人没有金币上限、什么都收。**买入价 = 基准售价 × 2.5（`ItemView.BuyPrice`，向上取整）**，**收购价 = 基准售价 × 0.4（`ItemView.SellToMerchantPrice`，向下取整，至少 1 金）**——买卖差价 6 倍以上，买进来再卖回去必亏，堵住原价倒卖；左列行尾显示「卖价（卖给商人所得）」，右列与详情小窗显示「买入价」。一次交易合并结算，卖出进账 / 买入扣款都走 `WalletManager`；买入经 `InventoryManager.TryAdd` 入包，负重不足 / 已超重会拒绝并提示（卖出的重量要大于买入的才能成交）。例：长剑·普通 买 75 / 卖 12，长剑·传说 买 488 / 卖 78，生命药水 买 50 / 卖 8，力量药水 买 90 / 卖 14。
- **装备详情小窗**（点右列装备弹出）：
  - 显示买入价、基础数值（`ItemView.BaseLines`）、词条（预览实例的随机词条，`AffixText`）、与当前已穿戴装备的差值（▲红 = 变强 / ▼绿 = 变弱，带正负号；无可比项显示「数值无变化」）；底部「放进买入栏」「关 闭」；
  - **预览实例按 `defId` 缓存**：弹窗里看到的词条就是随后买入第一件的词条（`TryExecute` 时直接消耗缓存实例）；
  - 弹窗打开时底层两列列表 / 交易栏 / 交易取消 / 已穿戴格全部不响应点击，`Esc` 先关小窗。
- 目前详情小窗只覆盖右列「可售卖物品」里的装备；左列「我的所有物」和中间交易栏里的物品点击不弹窗。金币入账来源：这里卖出净额，以及场景侧击杀小怪按章节自动入账的金币（地狱 12 / 人间 15 / 天界 18，`EnemyArchetype.GoldForCharacter`，在 `_Project` 不在本包）。

## 金币与武器强化

- **金币**：新游戏初始 **300** 金（`GameManager.StartGold`），上限 999,999,999；页头金币图标后显示余额。
- **武器强化**（`EnhanceManager`，只在武器详情里显示强化按钮）：每级 **+6% 武器基础伤害**（`baseDamage × (1 + 0.06 × enhanceLevel)`，再参与百分比词条与药水加成）；**100% 成功**、只消耗金币；费用 = 武器基准售价 × **0.35** × 目标等级（`CostRateOfSell = 0.35`，普通长剑 +1/+2/+3 = 10/21/32 金，传说长剑 +12 总费用约 5,320 金）；上限查 `QualityTable.enhanceMax`（普通 3 / 精良 5 / 稀有 7 / 史诗 9 / 传说 12）。强化等级存在 `ItemInstance.enhanceLevel`；防具 / 饰品 / 药水不可强化。
- 属性计算公式（`StatCalculator`）：`攻击 =（角色基础 + 装备/武器基础（含强化）+ 固定词条）×（1 + 百分比词条 + 药水临时百分比）`；生命 / 防御同理（固定先加、百分比一次性乘），最后封顶 / 下限：**暴击率 ≤ 50%、暴击伤害 ≤ 2.5 倍、击杀回血 ≤ 5%**（`StatCalculator.MaxCritRate / MaxCritDamage / MaxLifeSteal`，`CombatStats` 读取时同口径封顶）。

## 药水与口袋快捷位

- 物品大类新增「药水」（`pot_` 前缀，`PotionTable.csv`）：目前 2 种：
  - `pot_health` 生命药水：`effect=Heal`，`healAmount=40`（**按最大生命百分比：回 40% 最大生命**），重 0.5，基准价 20（买入 50 / 卖出 8）；
  - `pot_strength` 力量药水：`effect=Strength`，`attackPercent=0.15`、`duration=20`（**20 秒内攻击 +15%**），重 0.5，基准价 36（买入 90 / 卖出 14）。
- 药水不进装备槽 / 口袋饰品位、不抽随机词条、不可强化，只可饮用 / 丢弃；同一药水在背包按堆叠显示 ×N。
- **口袋左 = Z 键 = 生命药水；口袋右 = X 键 = 力量药水**（`PotionBeltManager` 固定映射）：
  - 按 Z / X 或点详情「饮 用」：从背包扣 1 瓶并生效；满血喝生命药水、已倒下、背包没有、**冷却中**时拒绝且**不扣药水**。
  - **共享冷却 20 秒**（`PotionBeltManager.SharedCooldown`）：任意一瓶生效后，20 秒内两种药水都不能再喝（按 Z/X 或点「饮 用」都会提示「药水冷却中：还需 N 秒」）；冷却随新游戏 / 读档清零，不存档。
  - 生命药水：调用玩家 `CombatStats.Heal(MaxHP × healAmount / 100)` 立即回血（例：100 上限回 40）。
  - 力量药水：记录到期时间并把加成写入 `CharacterManager.PotionAttackPercent`（0.15 = +15%），到期自动清零并重算面板；再次饮用刷新持续时间。临时增益不存档，新游戏 / 读档清空。
  - 口袋放入饰品后该口袋不能再饮用药水：对应按键与详情「饮 用」都会被拒绝并 Toast 提示「口袋左放着铜制护符·精良，取出后才能饮用生命药水」，不扣药水。

## 物品图标（`Assets/Resources/ItemIcons/`、`Assets/Resources/UI/`）

- `ItemIcons/`：**28 张** 160×160 透明底 PNG（去白底、内容区 140 居中；饰品为 2048² 原图去白底 + 抠挂环/指环孔后裁切缩小）：
  - 武器（5）：`icon_wpn_sword`（剑）、`icon_wpn_axe`（战斧）、`icon_wpn_hammer`（战锤）、`icon_wpn_bow`（弓箭）、`icon_wpn_crossbow`（十字弩）；
  - 防具（16，部位 × 甲类）：`icon_arm_{head,chest,legs,boots}_{cloth,leather,mail,plate}`（头 / 胸 / 腿 / 脚 × 布 / 皮 / 锁 / 板，每个组合一张）；
  - 药水（2）：`icon_pot_health`（红瓶生命药水，保留光晕半透明）、`icon_pot_strength`（金瓶力量药水，保留光晕与星点为半透明）；
  - 饰品（5，单件各一张）：`icon_acc_bone_ring`（骨质指环·普通）、`icon_acc_copper_amulet`（铜制护符·精良）、`icon_acc_hunter_badge`（猎人徽章·稀有）、`icon_acc_crimson_gem`（绯红宝石·史诗）、`icon_acc_dragon_pendant`（龙血吊坠·传说）。
- `Resources/UI/icon_coin.png`：128×128 金币图标（页头金币余额用）。
- 映射在 `Domain/ItemView.cs`：`WeaponIconName`（按 `weaponType`）→ `PotionIconName`（按 `effect`：Heal → icon_pot_health、Strength → icon_pot_strength）→ `EquipIconName`（按 `slot` × `armorType`；`SlotType.Accessory` 走 `AccessoryIconName(defId)`：itm_acc_common → icon_acc_bone_ring、itm_acc_fine → icon_acc_copper_amulet、itm_acc_rare → icon_acc_hunter_badge、itm_acc_epic → icon_acc_crimson_gem、itm_acc_legendary → icon_acc_dragon_pendant）→ `IconName(defId)`；25 件武器、80 件防具、5 件饰品与 2 种药水**全部有图**。
- `InventoryPanel.DrawIcon` / `ShopPanel` 同理：有图的物品直接把图标画在纸面上（**不画底座方框**，只叠一层淡投影）；全部物品都有图，面板里不再出现「底座 + 占位汉字（饰）」。
- 图标来源为 `图片资源/` 下的原图，去底后裁切缩小生成；改图后覆盖同名 PNG 即可，`.meta` 保持不变。

## 配置表（改数值只动这里）

- 源工作簿（工程外，本地维护）：`配置表/装备武器配置表.xlsx`（公式联动：品质表、护甲类型表、部位系数表、武器类型表为系数源）；包内已含导出后的 CSV 与 SO，改数值直接改 CSV 也可。
- 导出产物：`Assets/Configs/Csv/`（**12 张** UTF-8 CSV + `manifest.json` 版本 / 校验信息）。
- 运行时资产：`Assets/Resources/Configs/*.asset`（**12 个** ScriptableObject）。
- 改完 CSV 后在 Unity 菜单执行 `Config → 重新导入全部 (CSV → SO)`；`Config → 仅校验 CSV（不写资产）` 只做校验。SO 缺失 / 丢脚本 / 为空 / `PotionTable.asset` 缺 `attackPercent` 字段时编辑器会自动重导。
- 表：装备表 85 行（4 防具部位 × 4 甲类 × 5 品质 = 80 + 饰品 5）、武器表 25 行、角色表 11 行、词条表 7 行、掉落表 100 行 6 张（2 张小怪加权表：表级概率均为 1、必掉；4 张 Boss 表：每张 6 件 `Guaranteed` 全传说，守火者 / 主教两张另带 2 件史诗过渡 `wpn_sword_epic` + `itm_acc_epic`）、**药水表 2 行**（`pot_health`、`pot_strength`，手动新增，xlsx 工作簿尚未收录）、**特殊物品表 10 行**（地狱 4 + 人间 6，全部 `已确认`、无「待定」：人间 `lore_prayer_tablet` 火刑场·入口围栏下、`lore_canon_scroll` 居民区·旧档案库卷宗架、`item_saint_ash` 新大教堂·前厅侧室圣物柜、`item_old_banner` 居民区·旗匠铺门口（老旗匠身旁，拾取置旗标 `old_flag_taken`，再与老旗匠对话触发后续推进）、`item_broken_statue` 居民区·小广场（可调查不可拾取）、`key_celestial_seal` 击败主教取得；`enterCodex` 均填「是」，图鉴/档案界面尚未实现）。
- `PotionTable.csv` 列：`id,name,effect,healAmount,weight,sellPrice,description,attackPercent,duration`；`id` 必须以 `pot_` 开头；`effect=Heal` 时 `healAmount>0`；`effect=Strength` 时 `attackPercent`（0.2 = +20%）与 `duration`（秒）为必填正数。

## 代码结构（`Assets/Items/Scripts/`，namespace `ShengNv.Items`）

Manager of Managers：

- `Core/GameManager.cs`：单例根管理器（`RuntimeInitializeOnLoadMethod(BeforeSceneLoad)` 自动创建 + DontDestroyOnLoad），按序 Init `Config → Items → Inventory → Equipment → Wallet → Enhance → Character → PotionBelt → UI`，逆序 Shutdown；`StartGold = 300`；`NewGame()` 清空背包 / 装备（含口袋）→ 重置金币 → 清空药水临时增益 → 发演示初始装 → 重算面板；对外 `IsInventoryOpen` / `SuppressEscapeFrame` / `NewGame()`；另有静态开关 `ExternalPaused`：场景侧暂停菜单（Esc）打开时置 true、关闭 / 销毁时置 false，`InputBlocked` 与背包 `Tab` 判断都读它（Items 包因此不直接引用 `_Project` 的暂停脚本）。
- `Managers/`：
  - `ConfigManager`（读 SO）、`ItemManager`（随机词条 Roll，跳过药水）、`UIManager`（创建并绑定背包面板 `InventoryPanel` 与交易面板 `ShopPanel`，`IsInventoryOpen` / `IsShopOpen`）；
  - `InventoryManager`（背包、负重、堆叠；`internal Inventory` 不再对外暴露，外部只读 `Stacks` / `StackCount` / `TotalWeight` / `TotalWeightWithEquipment` / `ItemCount` / `IsOverweight`；**`TryAdd(item, ignoreWeight=false)` 返回 `InventoryAddResult { Added, InvalidItem, AlreadyOverweight, WouldExceedWeight }`**，失败文案统一走 `DescribeAddFailure` / `IsWeightFailure`；`SetMaxWeight` 可调上限；装备挪位走 `IInventoryMover.ReturnToBag`，不占新增名额）；
  - `EquipmentManager`（**8 槽**：武器 / 头 / 胸 / 腿 / 靴 / 饰品 + 口袋左 / 口袋右；`EquipFromStack` 穿戴、`EquipPocketFromStack` 饰品入袋、`Unequip` 卸下，均回背包合并；负重校验按 背包 + 已穿戴 + 口袋 合计）；
  - `WalletManager`（金币：`Gold` / `Changed` / `Reset` / `Add` / `TrySpend` / `CanAfford` / `ClampGold`，`MaxGold = 999999999`）；
  - `EnhanceManager`（武器强化：`BonusPerLevel = 0.06`、`CostRateOfSell = 0.35`、`CanEnhance` / `MaxLevel` / `DamageMultiplier` / `NextCost` / `TryEnhance`）；
  - `CharacterManager`（属性整体重算、装备差值预览；`PotionAttackPercent` 由药水管理器写入；`FixedAttackOverride = -1f`（**已关闭**：数值平衡起恢复按配置 + 装备正常计算；改成 `999f` 可再次开启测试固定攻击））；
  - `PotionBeltManager`（口袋左/右药水映射与 Z/X 输入、饮用扣 1 瓶、生命药水按最大生命百分比回血、力量药水到期计时、**20 秒共享冷却** `SharedCooldown` / `CooldownRemaining`、`ResetBuffs`；`Tick` 由 `GameManager.Update` 驱动）。
- `Domain/`：
  - `ItemInstance`（`EquipSlot { Weapon=0, Head, Chest, Legs, Boots, Accessory=5, PocketLeft=6, PocketRight=7 }`、词条 `AffixRoll`、`enhanceLevel`）；
  - `ItemView`（名称 / 品质 / 部位 / 重量 / 基准售价 `SellPrice` / 商店买入价 `BuyPrice`（×2.5） / 商人收购价 `SellToMerchantPrice`（×0.4） / 图标名 / 药水视图 / 基础数值行，`SlotLabel` 含「口袋左 / 口袋右」）；
  - `Inventory`（`internal`：列表 + 堆叠 + 负重，只由 `InventoryManager` 持有；对外搬运接口 `IInventoryMover.ReturnToBag`）；`EquipmentSlots`（8 槽读写、`IsPocket`、`PutInPocket`（只收 `SlotType.Accessory` 饰品，原饰品回背包）、`Equip`、`Unequip`、`SetDirect`；`Equip / PutInPocket / BindPocket / Unequip` 的参数类型为 `IInventoryMover`）；
  - `StatCalculator`（最终值 = 基础 + 固定值 → 百分比一次性乘算 → 封顶：暴击率 ≤ 50%、暴击伤害 ≤ 2.5 倍、击杀回血 ≤ 5%；遍历 8 槽，口袋饰品与常驻装备一视同仁）。
- `UI/InventoryPanel.cs`：只负责画和点，业务状态全在子管理器。
- `UI/ShopPanel.cs`：交易窗口与装备详情小窗，同样只负责画和点（背包走 `InventoryManager`、金币走 `WalletManager`、物品实例走 `ItemManager`）。

## 当前边界 / 演示数据

- `GameManager.SeedStarterKit()` 为演示开局直接塞入：已穿「长剑·普通」+ 背包里 **5 件饰品各 1 件**（`itm_acc_common` 骨质指环·普通 / `itm_acc_fine` 铜制护符·精良 / `itm_acc_rare` 猎人徽章·稀有 / `itm_acc_epic` 绯红宝石·史诗 / `itm_acc_legendary` 龙血吊坠·传说，重量均 0）+ **生命药水 ×3、力量药水 ×3**（0.5 × 6 = 3.0，同名药水叠成一格），合计负重 **3.0 / 60**。约定：演示 `kit` 随内容更新替换（清掉上一类再放新的），方便进游戏直接看效果；正式版删掉 `kit` 那段即可。
- 场景按 `E` 拾取目前只写队友的 `GameSession.Collected` 并弹 Toast，**尚未接入 `InventoryManager`**。**掉落已接入战斗结算（在场景侧 `_Project`，不在本包）**：`LootDropService` 按本包 `DropTable` 抽物品，普通 / 精英小怪必掉 1~2 件（50% 概率 2 件、同次不重复），Boss 必掉 6 件传说（头 / 胸 / 腿 / 靴 + 传说饰品 + 传说长剑）；`LootPickup` 把掉落物留在地面，按其中最高品质染色球体与点光（颜色取本包 `ItemView.QualityColor`：普通白 / 精良绿 / 稀有蓝 / 史诗紫 / 传说橙，品质越高光源越亮越远），3.2m 内按 `E` 才入包；击杀小怪直接 `Wallet.Add(50)` 自动入账（`EnemyController.killGoldReward`，Boss 为 0），金币不掉地。
- **存档**：本包**不含** `_Project` 的战斗 / Boss / 流程 / 存档脚本（在 `黄梓镰（动作）/` 与小组整合包里）。金币余额与口袋饰品依赖 `_Project` 侧存档桥：`SaveData.hasGold/gold`（旧存档无该字段时保留初始金币）、`PlayerItemsPersistence` 按 `EquipSlot` 索引存装备（口袋左 = 6、口袋右 = 7）；本地工程的 `_Project` 存档桥已同步扩展（金币读写、`SaveService` 原子写 + `.bak` 回退），不在本包内，需与黄梓镰对齐合入。
- 本包**不含**任何场景资源（在 `李仕远（场景搭建）/` 与 `项目文件夹/` 里）。
- 尚未做：Boss / 宝箱不掉金币（小怪击杀按章节 12 / 15 / 18 金已由场景侧接入）、防具 / 饰品强化（目前仅武器可强化）、药水以外的使用场景、快捷栏 / 镶嵌 / 套装、图鉴 / 档案界面（`SpecialItemTable.enterCodex` 尚无消费方）、交易详情小窗未覆盖左列与交易栏（仅右列装备）、负重上限固定 60（不随属性变化、不进存档，`SetMaxWeight` 接口已留）、背包打开时对玩家战斗输入的完整拦截。
