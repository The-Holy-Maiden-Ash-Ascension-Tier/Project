# 圣女：灰烬天阶 — 场景灰盒导出包说明

导出时间：2026-12-28（**12-28 更新：地狱关换用队友 xingfu 的 `Hell_V7_Optimized` 场景包——全部灯光重调、火焰闪烁 `FireFlicker` 25→69 盏、`Skyline_Hell` 远景压低、`Prop_LavaFall` 精简；黄梓镰 12-28 第五轮 37 脚本 + 真实奔跑 FBX（Shift 奔跑播真实奔跑动画）；`Scripts/Animation/SaintActionAnimator.cs` 为 D 动画脚本的最小兼容占位，见 §八**；此前 12-25 内容：地狱关：曲折主街 + 战斗空间放大 + Boss 房 36×40 + 敌人位置占位 + 血月暗红写实化；**人间关：中世纪城镇写实化 + 15:5x 破败灰冷氛围（阴云压顶/惨淡日光/去饱和做旧/破窗木板/枯树瓦砾枯草飘尘，暖窗与街灯成为微光）+ 三穹顶钟楼新大教堂 + 哥特室内 + 12-25 前厅→侧室门洞修复 + 阴影预算掉帧优化 + 黑圣女角色建模导入与玩家换模 + 天界关登神阶梯（27 级 / 高 5.4m） + 人间关场景空间放大 + 天界关写实化（湛蓝天顶/白金云海天幕、白纹大理石与浮雕金饰、古典柱列/天使石雕/日轮王座/圣门牌坊）+ 天界关边界空气墙（四面不可见碰撞体，防止走出地图边缘掉落）+ 天界关 Boss 战区域（审判庭）放大（地台 48×48、圆台直径 39、登神阶梯加宽到 16m，面积约翻倍）+ 人间关战斗区域占位一期（10 组 39 只：猛兽/堕落骑士/贵族军队/邪教团，灰盒占位无 AI、孤儿院保持安全屋）+ 人间关部分房屋与场景遭到破坏（主街 8 栋民居改为受损/倒塌变体、广场东楼受损、火刑场东西围墙各塌一段，见 §五-21）+ 人间关战斗区远离 NPC（10 组 39 只敌人重排，全部距 4 个 NPC ≥21m；主街 40–94 市集区与孤儿院 178–198 不摆怪，见 §五-22）**）　引擎版本：Unity 2022.3.62f3c1（LTS / Built-in RP）

## 一、包里有什么

| 文件 | 用途 | 给谁 |
|---|---|---|
| `ShengNvGreybox_UnityPackage.unitypackage` | `Assets/_Project` 全量资源（12-28 15:09 导出，58,193,729 字节 / 513 条目 = 451 文件 + 62 目录）：4 个场景（地狱关为 `Hell_V7_Optimized`）、153 个 Prefab（含 15 个敌人占位 Prefab：地狱 4 + 人间 11；9 个民居受损/倒塌变体）、35 个数据资产、121 个材质、8 个 Shader、16 张程序化贴图、15 个模型文件（黑圣女 VRM/FBX×2（含奔跑 `黑圣女_C01_Run_旗帜随风.fbx`）/blend/5 张贴图 + 4 个程序化网格）、54 个运行时脚本 + 22 个编辑器脚本（共 428 个资源文件） | 要打开工程继续做的队员 |
| `ShengNvGreybox_Windows_x64.zip` | 可直接运行的 Windows 64 位灰盒程序（解压后运行 `ShengNvGreybox.exe`） | 只想试玩/看流程的人 |
| `DesignDocs.zip` | 设计文档：场景设计（含 12.5–12.14 地狱关写实化/曲折主街/战斗空间/敌人占位/视觉调参/火把/硫磺火/动态岩浆/提亮/装饰物件、**13 人间关写实化**）、资源架构规范、资源架构图 | 所有人 |

## 二、队员怎么导入 Unity 工程

1. 用 **Unity 2022.3.62f3c1** 新建一个 3D（**Built-in RP**）空工程（或打开已有工程）。
2. **把色彩空间设为 Linear**：`Edit → Project Settings → Player → Other Settings → Color Space = Linear`
   （地狱关的天空盒/熔岩/剪影/三向投影着色器与电影感后处理是按 Linear 调的；Gamma 下会明显偏亮或偏暗。）
3. **安装 UniVRM 0.131.3**（黑圣女 VRM 模型与 `Unity自动眨眼.cs` 依赖）：在 `Packages/manifest.json` 的 `dependencies` 里加入下面两行，等 Unity 解析完成（需要能访问 GitHub；会自动带上 `com.unity.mathematics` 等依赖）：
   ```json
   "com.vrmc.gltf": "https://github.com/vrm-c/UniVRM.git?path=/Packages/UniGLTF#v0.131.3",
   "com.vrmc.vrm": "https://github.com/vrm-c/UniVRM.git?path=/Packages/VRM10#v0.131.3"
   ```
   **不装 UniVRM 直接导入会编译报错**（`Unity自动眨眼.cs` 引用 `UniVRM10`），且 `Player.prefab` 里的黑圣女嵌套模型无法导入。
4. 菜单 `Assets → Import Package → Custom Package...`，选择 `ShengNvGreybox_UnityPackage.unitypackage`，全选导入。
5. 把 4 个场景加入 Build Settings（`File → Build Settings`），**顺序必须是**：
   1. `Assets/_Project/Scenes/Boot.unity`
   2. `Assets/_Project/Scenes/01_Hell.unity`
   3. `Assets/_Project/Scenes/02_Mortal.unity`
   4. `Assets/_Project/Scenes/03_Celestial.unity`
6. 打开 `Boot.unity` 点 Play 即可；也可以直接用菜单 `SceneDesign → 打开关卡场景` 切换四关。

> 注意：
> - 不用导入 `Library/`、`Temp/`、`Build/`，包里也没有。
> - 除 **UniVRM 0.131.3**（第 3 步，黑圣女 VRM 与眨眼脚本需要）外不依赖其他 Package（不需要 Post Processing / URP / HDRP）；自带着色器与后处理都在 `Assets/_Project/Art/Shaders` 与 `Scripts/Rendering` 里。
- `Art/Models/Saint/黑圣女_可编辑.blend` 只是源文件归档：没装 Blender 时 Unity 仅把它当普通文件，不报错、不参与运行。
> - 首次导入后如 Project 窗口未显示，右键 `Assets/_Project` → Reimport。
> - 包内不含 `ProjectSettings`，Input Manager 用默认轴（Horizontal/Vertical/Jump/Mouse X/Y）即可。
> - 首次在编辑器里打开 `01_Hell`，如果场景偏黑/偏亮，先确认上面第 2 步的 Color Space 是 Linear。

## 三、不想装 Unity 怎么玩

解压 `ShengNvGreybox_Windows_x64.zip` → 双击 `ShengNvGreybox.exe` → 点“开始游戏”。

操作：`WASD` 移动，鼠标转视角，`Shift` 奔跑，`空格` 跳跃，`E` 交互（拾取 / 对话 / 对 Boss 占位按 3 次击败），`R` 回到检查点，`Esc` 释放鼠标。

流程：主菜单 → 地狱（火刑场→居住区→旧教堂，击败守火者）→ 传送门 → 人间（废墟→居住区→火刑场→孤儿院→新大教堂，主教→圣女？→天界印）→ 双印门 → 天界（审判回廊→审判庭，击败审判天使）→ 焚天 / 止火 结局文本。

## 四、地狱关写实化与空间放大（本次重点更新，仅 01_Hell）

人间、天界两关仍是纯色灰盒占位；地狱关单独升级为「参考图的暗红电影感」：

**1. 曲折主街与上下坡（本次更新）**
- 主街不再是直线，改为 S 形折转路线 + 多段坡道（由 `Scripts/Editor/SceneDesign/HellRouteBuilder.cs` 生成 `Street_Hell`）：
  入口小院(y0) → 东向石坡上行(0→3.0，9.5°) → 东侧高台广场(y3.0) → 东侧下行坡(3.0→0.8) → 东转角平台(y0.8)
  → 西向横街上坡(0.8→2.8) → 横街中段平台(y2.8) → 西向横街下坡(2.8→0.8) → 西侧转角平台(y0.8)
  → 西侧上行坡(0.8→2.6) → 西北转角平台(y2.6) → 终点长坡下行(2.6→0) → 圣门前小院(y0) → 旧教堂前院/旧教堂。
- 各段两侧连续石墙（带压顶石）封闭，台地/坡道为实心几何 + 斜坡碰撞；`House_Hell_A~D` 沿各段墙外布置（广场上的民居落在 y=3.0 台面），残破圣女像放在广场东北角。
- 检查点 8 个（火刑场起点 / 居住区入口 / 东侧广场 / 升降横街 / 西侧转角 / 圣门前 / 旧教堂前厅 / Boss场地入口）；亡魂 NPC 与锁链移至东侧高台广场；火盆 18 个（12 个带点光）与 8 盏路段主灯随台面高度抬升。远景中景岩柱外移至 x ±68..88 避让街区。

**1b. 战斗空间放大 + 敌人位置占位（本次新增）**
- 战斗空间：东侧高台广场 **34×44**（可用战斗区约 26×34，原约 18×26，拆除内隔墙、民居贴南/东墙）；西向横街中段平台 **24×18**（原 16×10，两端坡道各延长到 16m、坡度 7.1°，战斗区段民居后退）；旧教堂中殿 Boss 场地 **36×40**（原 24.6×28，墙高 14→16，侧厅西移到 x -23..-18、柱列贴墙 x ±16.2、长椅全部移除、哥特加冠随宽度高度重排）。
- **Boss 房只留 Boss**：旧教堂中殿内不摆任何小怪/精英（原 `hell_nave` 组已清空），场地中央约 30m 宽全空，只放 `Boss_guardian`；玩家从横街清到前院后，进门即是干净的 Boss 战空间。
- 敌人占位（先用灰盒物体标位置，**无 AI / 战斗逻辑**，不挡路、不加实时点光）：
  - 小怪 33 个：`Mob_HellHusk` 焦骸（瘦削炭化人形）18 个、`Mob_AshCrawler` 灰烬爬行体（四足、背脊余烬）15 个，沿全程铺开（入口小院 2 / 东广场 5 / 东坡与东转角 2 / 横街上坡 2 / 横街平台 5 / 横街下坡 2 / 西转角 2 / 西侧坡 3 / 西北转角 2 / 终点长坡 3 / 圣门前 3 / 前院 2；**出生点火刑场不放怪**）。
  - 精英 2 个：`Elite_HellWarden` 地狱狱卒（重甲长戟，3.4m）在 **东侧高台广场**；`Elite_FlamePriest` 焚火祭司（长袍火冠 + 长杖，3.5m）在 **横街中段平台**。
  - 每个占位 Prefab 根上是 `EnemyPlaceholder`（`tier` Mob/Elite、`title`、`groupId`、`order`），场景里在 `Gameplay/Enemies/` 下，对象名如 `Mob_HellHusk_Plaza01`、`Elite_FlamePriest_CrossMid`；脚下有细环标出占位半径、头顶有菱形标记。正式做战斗时读这个组件替换成真实敌人即可。
  - 改位置：`Scripts/Editor/SceneDesign/HellLevelBuilder.cs` 的「敌人位置占位」段；改外观/配色：`ElementPrefabBuilder.BuildEnemyPrefabs()` 与 `MaterialLibrary` 的 `MobHusk/MobAsh/EliteWarden/ElitePriest/Enemy*`。
- 尺寸保持：火刑场 46×46m（墙高 7.5m，北走廊净宽 10m、长 12m）；旧教堂前院 26m 宽；旧教堂位置未变；人间/天界关卡未受影响。

**2. 程序化写实贴图 + 三向投影受光**
- `Scripts/Editor/SceneDesign/ProceduralTextureBuilder.cs` 生成 9 张可平铺 PNG 到 `Art/Textures/Generated/`：玄武岩地面、条石墙、教堂石、岩石、炭化木、石板瓦、灰烬、巨门石、粒子柔边。
- `Art/Shaders/LitTriplanar.shader`（`ShengNv/LitTriplanar`）：Built-in Surface Shader，世界空间三向投影，物体不用 UV 就能按真实米制密度铺贴图，带大尺度色差与受光/阴影。
- 地狱相关材质（地面、条石墙、屋顶、木、教堂石、岩石、巨门、灰烬）全部切换成贴图材质，参数在 `MaterialLibrary.cs`。

**3. 场景件（`Prefabs/Modules/Hell/`）**
- `Skyline_Hell`：远景哥特座堂剪影 + 尖峰山脊（`Art/Models/Generated/Spire_A/B.asset` 程序化圆锥尖峰网格）。
- `Gate_Hell`：火刑场左侧巨型石门，凿石 + 浮雕框 + 铁栅栏 + 炭床 + 粒子火焰 + 背光。
- `OldChurch_GothicCrown`：旧教堂哥特式加冠——双坡屋顶、阶梯山花与玫瑰窗、钟塔尖顶、屋脊小尖塔、两侧扶壁尖塔。
- `LavaCracks_Hell`：加色透明的熔岩地裂（6 条主裂缝 + 10 条分支 + 6 处角落熔池，Quad + 边缘噪声淡出）。
- `Prop_HellBrazier`（石座火盆 + 粒子火焰，场景 14 个）、`Prop_HellTorch`（墙面火把：铁托架 + 炭化木柄 + 粒子火焰，场景 28 个 / 28 盏点光，补偏暗路段与火刑场北走廊）、**`Prop_SulfurVent`（动态硫磺火口：碎岩围边 + 发光核 + 青蓝火焰/内焰/上升火星/淡硫烟 4 组粒子，场景 15 个 / 15 盏闪烁蓝光）**、**`Prop_LavaFall`（墙上下淌熔岩：发光墙缝 + 双层流动 Quad（`ShengNv/WallLava` + 亮核）+ 熔岩鼓包/熔丘 + 粒子，场景 10 个 / 10 盏慢闪暖光）**、`Prop_Rubble_A/B`（墙脚落石堆）、`Rocks_Hell_A/B/C`。
- 装饰物件（12.14，7 个 Prefab / 场景 24 个实例，全部无碰撞）：`Prop_CrateStack`（破木箱堆）、`Prop_BarrelGroup`（木桶堆）、`Prop_BrokenCart`（破板车）、`Prop_BonePile`（骸骨堆）、`Prop_ChainPost`（链柱）、`Prop_BannerPole`（残破红旗杆）、`Prop_WeaponRack`（兵器架）；成簇贴墙摆在火刑场 6、入口小院 2、东广场 4、东转角 1、横街中段 3、西转角 1、西北转角 2、终点平段 2、圣门前 2、旧教堂前院 1（破板车 (-10.5,0,137.4,yaw40) 贴西墙），避开火盆/火把/岩浆/硫磺火口/敌人占位；位置在 `HellLevelBuilder.cs` 的 `propList` / `propNames`。
- 火刑场墙体细节：墙顶压顶石、墙脚勒脚、内侧扶壁（墩柱 + 收分压顶 + 加厚底座）。

**4. 天幕、光照与后处理**
- 天空盒 `Art/Shaders/HellSkybox.shader`（深红渐变 + 高对比云层 + 收紧的落日余晖 + **血月月盘/月晕**），材质 `Art/Materials/Sky/hell_sky.mat`，由 `Atmo_Hell.asset` 的 `skybox` 字段引用；运行时 `LevelContext` 按 `AtmosphereDef` 切换 Skybox 清屏。
- 最新配色（12.9 视觉调参 + **12.13 整体提亮**）：天幕地平线红 (0.90,0.115,0.032)、辉光 (1.00,0.215,0.048)、血月 (1.00,0.16,0.05)；环境光 **(0.44,0.215,0.17)**，指数红雾 **(0.26,0.085,0.052)/密度 0.011**；后处理 exposure **0.95**、contrast **1.08**、saturation **1.05**、vignette **0.42**、bloom **0.72/阈值 0.98**；方向光 **0.72** (1.0,0.42,0.26)，各段主灯 1.7–2.9、火盆 1.28/13m、火把 1.55/11m。
- 光照：暗红雾 + 低环境光，主要靠火刑柱主光（带阴影）+ 贴脸补光 + 街道/火盆点光，暗部保留砖石纹理。
- 后处理 `Scripts/Rendering/CinematicPost.cs` + `Art/Shaders/HellPostFx.shader`（HDR 泛光、ACES、调色、暗角），仅挂在 `01_Hell` 主相机，材质 `Art/Materials/VFX/hell_postfx.mat`。
- 贴图更硬朗：石墙/地面/教堂石贴图拉大块间明暗差、压暗灰缝、加强倒角高光（`ProceduralTextureBuilder.cs`）。
- 墙面火把（12.10）：`Prop_HellTorch` + 点光 `L_Torch_0..27`（暖橙 (1.0,0.52,0.22)、强度 1.55、范围 11m、无阴影），共 28 支，挂在没有主灯直射的暗墙上——火刑场北墙/东墙 + 北走廊 6、东向石坡 3、东侧广场围墙 5（西墙两段 + 北墙两段）、横街上坡 4、横街中段暗角 2、横街下坡 2、西北转角 3、终点长坡 3；位置在 `HellLevelBuilder.cs` 的 `torchList`（Vector4 = x, y, z, yaw）。
- 动态硫磺火口（12.11）：`Prop_SulfurVent` × 15（火刑场 4、东广场 3、东转角 1、横街中段 2、西转角 1、西北转角 1、终点平段 1、Boss 房中殿 2）+ 点光 `L_Sulfur_0..14`（青蓝 (0.42,0.66,1.0)、基础强度 1.5、范围 8.5m）；每盏灯挂 `Scripts/Rendering/FireFlicker.cs` 用 Perlin 噪声做强度闪烁（0.72–1.22 倍）与 0.22m 位置抖动；粒子为世界空间持续上升的蓝焰 / 内焰 / 火星 / 硫烟，材质 `fx_sulfur_flame / core / embers / smoke` 与 `sulfur_emissive`。位置在 `HellLevelBuilder.cs` 的 `sulfurList` / `sulfurScale`。
- 动态岩浆（12.12）：地面熔岩簇 `LavaCluster_0..9` 共 10 处（复用 `LavaCracks_Small`，`ShengNv/Lava` 流速 0.11）+ 墙上下淌熔岩 `Prop_LavaFall` 共 10 处（火刑场北/东墙、东广场北墙、东转角北墙、横街中段北墙、西转角西墙、西北转角西墙、圣门前西墙、Boss 房东/西墙；新着色器 `ShengNv/WallLava`）。**立体感**：墙面为「外层岩流 + 内层更亮更快的亮核（`hell_wall_lava_core`）+ 5 个凸出墙面的熔岩鼓包（`lava_glow`）+ 挂壁岩块 + 顶部滴落熔滴 / 上升火星 / 热汽粒子」，墙脚为「贴地熔池 + 立体熔岩丘 + 飞溅块」；地面熔岩加了发光熔核/熔丘、焦黑岩块与上升火星（`LavaCracks_Hell` 每熔池 1 熔丘 + 1 鼓包 + 1 岩块，`LavaCracks_Small` 4 熔核 + 3 岩块）。**落差与速度**：墙淌落差整体加大（2.8–11.3m，Boss 房东西墙 9.7m / 11.3m、火刑场 7.1–7.2m），流速 `_FlowSpeed` 0.55→0.95（内层 1.25）。每处配 `L_LavaFall_0..9` 暖橙点光 (1,0.42,0.14)/1.35/8m + `FireFlicker` 慢闪。分布刻意不均匀：成片集中在东广场 / 横街中段 / Boss 房，石坡、上行坡、旧教堂前院与传送门区留白。参数在 `MaterialLibrary.HellWallLava / HellWallLavaCore / LavaGlow`、`HellSceneryBuilder.BuildLavaFall / BuildLava`、`HellLevelBuilder.cs` 的 `lavaClusterList` / `lavaFallList`。
- 调整入口：材质/天空盒参数在 `MaterialLibrary.cs`；灯光与后处理参数在 `HellLevelBuilder.cs`；地狱关氛围在 `DataAssetBuilder.cs` 的 `BuildAtmospheres()`；场景件与贴图在 `HellSceneryBuilder.cs`、`ProceduralTextureBuilder.cs`。

## 五、人间关写实化（本次更新，仅 02_Mortal）

参考图「Medieval-Town-Names.webp」（蓝灰暮色 + 地平线金色云缝 + 陡坡半木构民居 + 层叠尖顶与教堂钟塔 + 暖黄窗光/街灯/炊烟/暗色针叶林）。**路线、检查点、交互物/NPC/Boss/传送门坐标、旧教堂废墟/火刑场/孤儿院/新大教堂几何体量全部不变**；地狱关与天界关不受影响。首版按参考图做暮色夜景，14:5x 按用户"光线太暗、应该阳光明媚"把天空/氛围/灯光/后处理改为晴朗白天（见第 5 点）。

**1. 程序化贴图（9 → 14 张，`ProceduralTextureBuilder.cs`）**
- 新增 `tex_cobble`（鹅卵石石板路 + 石缝青苔）、`tex_plaster`（斑驳灰泥 + 雨痕 + 剥落补丁 + 裂纹）、`tex_timber`（暖棕老橡木 + 木节 + 干裂 + 板缝）、`tex_stone_mortal`（暖灰方石 + 灰缝 + 雨渍 + 青苔 + 倒角）、`tex_foliage`（团簇枝叶）。

**2. 材质（`MaterialLibrary.cs`，83 → 97 个）**
- 人间相关材质全部从纯色换成 `ShengNv/LitTriplanar` 贴图材质：石板路（`_Wetness` 0.35 潮湿反光）、灰泥墙、城镇石墙、废墟墙、蓝灰石板瓦、木料、草地、孤儿院墙、大教堂石材、废墟石；`WindowMortalLit` 发光加强到 2.4。
- 新增 `MortalTimber`（深色梁木）、`MortalStoneTrim`（石作线脚）、`MortalDoorWood`、`MortalFoliage` / `MortalFoliageFar`（近/远景树冠）、`MortalBark`、`MortalIron`、`MortalRoofFar`、`WindowMortalDim`（暗一档窗光）、`MortalLampGlass`（灯笼玻璃自发光）、`MortalSkybox`、`MortalPostFx`、`FxChimneySmoke`、`FxMortalMist`。

**3. 半木构民居重建（`MortalHouseBuilder.cs`，6 个 Prefab，名称与占地不变）**
- `House_Mortal_A/B/C/D`（10×8）、`PlazaBuilding_Mortal_W/E`（14×7）：石砌底层（勒脚 + 转角石 + 木门/门阶/过梁 + 铁栅格窗）+ 向街悬挑 0.22m 的灰泥上层 + 半木构立面（立柱/底梁/腰梁/顶梁 + 4 根斜撑）+ 两排暖黄格窗（约 82% 亮灯，带木窗框/中梃/石窗台）+ 陡坡石板瓦屋顶（檐口朝街 / 山墙朝街各两款，带封檐板、山墙木构、阁楼小窗）+ 石烟囱与粒子炊烟。新增阁楼三棱柱网格 `MortalGable.asset`。

**4. 人间场景件（`MortalSceneryBuilder.cs` → `Prefabs/Modules/Mortal/`）**
- `MortalSkyline`：**教堂钟塔** (25,0,170)（塔身 + 钟室 + 暖光大高窗 + 四棱锥尖顶 + 十字架，约 47m）+ 侧翼钟楼 (-27,0,184) + 远北 5 座塔楼 + 37 栋远景山墙民居（带亮窗与烟囱）+ 48 株针叶林 + 远景地面（全在可行走区之外、无碰撞）。
- `Prop_MortalStreetLamp`：石基座 + 锻铁灯杆 + 卷臂 + 四角灯笼；场景 19 盏 + 点光 `L_Lamp_0..18`（暖黄 (1.0,0.64,0.34)、1.5–1.9、12–15m）。
- `Prop_MortalTree_A`（阔叶）/ `Prop_MortalTree_B`（针叶）：场景 11 棵（小广场 2、孤儿院 2、火刑场 3、旧教堂废墟 2、大教堂前院大道 2）。
- `Prop_FirewoodStack`（柴堆）/ `Prop_HandCart`（木板车）/ `Prop_MortalBarrels`（木桶箱笼堆）：场景 19 个，成簇贴街边墙脚，避开房门/街灯/交互点。
- `FX_MortalMist`（`Prefabs/VFX/`）：街巷薄雾 5 处（小广场 / 主街中段 / 火刑场 / 孤儿院 / 大教堂前院大道）。
- 旧道具升级（名称不变）：`Prop_Well`（井架 + 坡顶 + 吊桶）、`Prop_Stall_Red/Cloth`（四柱木棚 + 柜台 + 斜棚 + 货物）、`Prop_NoticeBoard`（双柱 + 小坡顶）、`Prop_LaundryLine`（木柱）。

**5. 天幕、灯光与后处理（`MortalLevelBuilder.cs` / `DataAssetBuilder.cs`；14:5x 已改为晴朗白天）**
- 天空盒 `Art/Shaders/MortalSkybox.shader`（`ShengNv/MortalSkybox`）：**日间蓝天白云**——天顶 (0.16,0.36,0.72) → 中层 (0.40,0.62,0.88) → 地平线 (0.74,0.84,0.92)，太阳在北偏东上空 46°（`_SunDir` 0.35,0.72,0.60；`_SunColor` 1,0.96,0.86；`_SunSize` 8），白云冷灰阴影 `_CloudDark` (0.50,0.56,0.66)、覆盖 0.40、对比 2.0，曝光 1.06，无星光（初版暮色蓝灰夜景参数已替换）；材质 `Art/Materials/Sky/mortal_sky.mat`，由 `Atmo_Mortal.skybox` 引用。
- `Atmo_Mortal`：环境光 **(0.48,0.54,0.64)**、雾 **(0.60,0.72,0.86)/0.0032**（淡蓝薄雾）、相机背景 (0.52,0.68,0.88)。
- 方向光：高角度暖白日光 `Euler(46,210,0)` (1.0,0.95,0.82) 强度 **1.25** 带软阴影 + 冷蓝天光补光 `Euler(30,45,0)` (0.55,0.68,0.90) 强度 **0.22** 无阴影（初版暮色暖橙夕照 0.95/冷补 0.28 已替换）。
- 点光：室外生活灯减弱（面包店 1.0 / 旗匠铺 0.9 / 广场 0.9 / 主街 0.6 / 孤儿院 0.8）；室内保持明亮（档案库 1.4、侧室 1.3、前厅 1.0、中殿 1.15/1.25、祭坛 1.35，暖白）；废墟/火刑场为柔和天光 (0.72,0.80,0.94)/0.7、0.8；19 盏街灯点光降至 0.36 倍（0.54–0.68）作白天点缀（灯笼玻璃仍自发光）。
- 后处理 `CinematicPost` + `Art/Materials/VFX/mortal_postfx.mat`：threshold **1.0** / intensity **0.55** / spread 0.9 / exposure **1.0** / saturation 1.08 / contrast 1.06 / tint (1.02,1.0,0.96) / vignette **0.26**。
- 薄雾 `FxMortalMist`：颜色 (0.76,0.84,0.94,0.07)。

**6. 调整入口**
- 贴图：`ProceduralTextureBuilder.cs`；材质/天空盒：`MaterialLibrary.cs`；民居：`MortalHouseBuilder.cs`；场景件：`MortalSceneryBuilder.cs`；灯光/后处理/摆位：`MortalLevelBuilder.cs`；人间氛围：`DataAssetBuilder.cs` 的 `BuildAtmospheres()`；天幕：`Art/Shaders/MortalSkybox.shader`。

**7. 布局修复（15:1x）**
- **旧档案库归位**：`Street_Mortal` 里 `Archive_Room` 实例从局部 (0,0,0) 改到 (0,0,40)，档案库世界范围变为 x -18.3..-9.3、z 109.3..119.7，东墙门洞正对西侧支巷（z 113..116）；`NPC_clerk`、`封圣仪式残卷`、`被篡改的供词`、`旧档案库门口` 检查点现在都在室内/巷口（原先档案库落在 z 29..40，NPC 与文献悬在场景外）。
- **新大教堂整体北移 16m**：`Cathedral_Front/SideRoom` 锚点 202→218、`Cathedral_Nave` 210→226、`Cathedral_Tower` 205→221、`Cathedral_SealDoor` 250→266；主教/圣女？Boss、天界印、传送门、两件侧室文献、5 盏室内灯与“新大教堂前厅”检查点同步 +16m；远北 5 塔/远北民居/北林带同步北移。
- **孤儿院→新大教堂前院大道**：`Link_OrphanageToCathedral` 重建为 14m 宽 × 18.4m 长石板前院（x ±7，z 198..216.4），两侧 3.4m 矮石墙 + 压顶 + 勒脚 + 每侧 5 根壁柱；孤儿院北墙重封（补西侧缺口、东段收到 x 7..10.3），院门开口 x 1..7（6m）+ 石门柱；大教堂正门开口 6m→9m、台阶 16m→18m；前院大道新增 2 盏街灯、2 棵树、2 个道具、1 处薄雾。

**8. 新大教堂建筑改造（15:3x，参考「巴洛克三穹顶钟楼外观 + 哥特束柱肋拱室内」）**
- 新增 `Scripts/Editor/SceneDesign/MortalCathedralBuilder.cs`（`AreaPrefabBuilder.BuildCathedralModules` 委托调用）重建 5 个新大教堂 Prefab：名称、锚点、可行走体量与碰撞、Boss/道具/传送门/检查点坐标均不变。新材质 8 个：`CathedralWarmStone`（暖砂岩）、`CathedralWarmTrim`（浅色石作线脚）、`CathedralInteriorStone`、`CathedralVaultPlaster`（暖赭拱顶）、`CathedralDome`（深灰蓝穹顶）、`CathedralGold`（金饰/十字架/烛台）、`CathedralWood`（橡木）、`StainedCathedral`（蓝白高侧彩窗）。
- **外观**：`Cathedral_Front` 立面加巨柱式壁柱（x ±8.4/±11.3，柱础/柱头/凹槽）、横贯主檐部与双层檐口、13.6m 宽三角山花 + 金徽 + 十字架（顶高约 18m）；拱形大门 4 根圆柱 + 门楣檐部 + 弧形山花 + 金徽 + 9 块半圆拱券石 + 两扇内开橡木门；立面 2 扇尖拱彩窗；前厅室内加地坪石带/壁柱/天花横梁/侧室门套/两扇小彩窗。`Cathedral_Tower` 改为**三座穹顶钟楼**：中央塔（塔身 6×8.6m + 钟室 4.8×5m 四面拱形钟窗含金钟 + 鼓座 + 穹顶 5.4×4.8m + 采光亭 + 十字架，顶高约 40.4m）与东西两座侧塔（±9.6，顶高约 34.2m），从前厅屋顶 y=12.4 起、纯装饰无碰撞。
- **室内**：`Column_Cathedral` 改束柱（柱础 + 主柱身 + 4 附柱 + 柱头 + 柱顶石，高约 11m）；`Cathedral_Nave` 加 6 道横向尖拱、每侧 6 跨拱廊尖拱、6 开间肋架拱顶（24 条对角肋 + 拱顶石 + 侧廊横肋 + 脊肋）、每侧 5 扇高侧尖拱彩窗 + 5 扇侧廊窗、壁柱与石带、白色挂旗；圣坛区加台阶、祭坛顶板/金色前饰板/金十字/6 支烛台、玫瑰窗金框 + 尖拱山花、两翼金色祭坛屏；`Pew_Cathedral` 改橡木长椅；`SideRoom` 与 `SealDoor` 同步暖材质与金饰。
- **室内灯光**：`L_Narthex/L_Nave_1/L_Nave_2/L_Altar` 改暖烛光，新增 `L_AltarCandles`、`L_NaveCandle_W/E`、门廊 `L_Facade_L/R`。

**9. 破败氛围：灰冷阴霾 + 希望渺茫的微光（15:5x）**
- 天空盒 `MortalSkybox` 改阴云压顶：天顶 (0.17,0.21,0.28)、中层 (0.36,0.41,0.48)、地平线 (0.58,0.62,0.65)；太阳压低 `_SunDir` (0.30,0.42,0.86)、云缝微弱暖光 `_GlowColor` (0.92,0.85,0.72)；云 `_CloudDark` (0.25,0.28,0.34)、覆盖 0.50、对比 1.7、曝光 0.96。
- `Atmo_Mortal`：环境光 (0.40,0.44,0.50)、灰白雾 (0.56,0.60,0.64)/0.0060、相机背景 (0.50,0.54,0.58)。
- 方向光：惨淡低角度日光 0.82 (1.0,0.93,0.80) `Euler(25,199,0)` 带阴影 + 冷灰补光 0.30 (0.50,0.56,0.66)；室内/街灯/门廊暖光保持不变。
- 后处理：threshold 0.98 / intensity 0.60 / exposure 0.98 / **saturation 0.82** / contrast 1.08 / tint (0.97,0.99,1.04) 偏冷 / vignette 0.38。
- 材质整体去饱和做旧（石板路/灰泥/石墙/屋顶/木/草/树冠/线脚等）。
- 民居破败化：上层窗约 16%、底层约 22% 改钉木板破窗；亮窗比例 56% / 42% / 45%（原 82% / 70% / 80%）；加墙皮剥落补丁、墙根水渍、约 2/3 房屋攀墙藤蔓。
- 新增破败场景件：`Prop_DeadTree_A/B`（枯树/断桩倒木，6 棵）、`Prop_MortalRubble_A/B`（瓦砾堆/塌落屋面板，12 处）、`Prop_WeedPatch`（枯草丛，17 处）、`FX_MortalDust`（飘尘，5 处，新材质 `FxMortalDust`）；`FxMortalMist` 改灰。

**10. 提亮：保留破败灰冷，但能看清场景（16:0x）**
- 天空盒 `MortalSkybox` 整体抬亮：天顶 (0.27,0.32,0.40)、中层 (0.46,0.51,0.58)、地平线 (0.68,0.72,0.75)、云暗 (0.36,0.40,0.46)、辉光 (1.0,0.93,0.79)；`_SunDir` (0.32,0.52,0.80)、`_SunSize` 5、`_CloudCover` 0.46、`_Exposure` 1.10。
- `Atmo_Mortal`：环境光 (0.54,0.57,0.62)、雾 (0.64,0.68,0.72)/**0.0038**、相机背景 (0.58,0.62,0.66)。
- 方向光：主光 `Euler(32,199,0)` (1.0,0.94,0.84)/**1.15** 带阴影 + 冷灰补光 (0.56,0.62,0.72)/**0.55**。
- 后处理：threshold 1.0 / intensity 0.55 / **exposure 1.08** / saturation 0.86 / contrast 1.03 / tint (0.99,1.0,1.02) / **vignette 0.24**。
- 材质基色回提一档（仍去饱和做旧）：GroundMortal / WallMortalPlaster / WallMortalStone / WallRuin / RoofMortal / WoodLight / Grass / MortalTimber / MortalDoorWood / MortalFoliage / OrphanageWall。

**11. 新大教堂前厅→侧室门洞修复（12-25）**
- 问题：`02_Mortal` 新大教堂前厅（`Cathedral_Front`）西墙通往侧室（`Cathedral_SideRoom`，圣物柜/库房）的门洞（设计 z 205..207，石门套高 4m）被柱子挡住。
- 修复（`MortalCathedralBuilder.cs`）：① 西墙室内壁柱跳过正中 i=1 一根（`InPilaster_W_1` 连同柱帽/柱础，原正落在门洞中心 z=206），西墙留 2 根、东墙仍 3 根，3 道 `CeilBeam` 不变；② 新增 `Narthex_Wall_W_SideTop`（x=-12.3，z 205..207，y 4..12，厚 0.6），把门洞收到 4m 门套高度并封住上方通天缺口；③ `Cathedral_SideRoom` 的 `Ceiling` 东缘收至 x -12.6（宽 3.7），不再穿过前厅西墙挑出横梁。

**12. 人间关掉帧优化：阴影预算（12-25）**
- 问题：`02_Mortal` 展开 4,884 个 MeshRenderer（`01_Hell` 2,165 个），其中 4,714 个非 static、几乎全部投影；Ultra 画质（4 级联、阴影距离 150、像素灯 4）下阴影 pass 每帧重画数千装饰盒，导致掉帧。
- 改动：`Greybox.cs` 新增 `MortalShadowMinSize = 2.0f`、`DisableSmallShadows(root, minSize)`（最大外形尺寸 < 2m 的 MeshRenderer 改为不投影）、`DisableAllShadows(root)`；`MortalHouseBuilder`（民居/广场楼）、`MortalCathedralBuilder`（Front/SideRoom/Nave/Tower/SealDoor 5 个 Prefab）保存前调用 `DisableSmallShadows`；`MortalSceneryBuilder` 的 `MortalSkyline`（543）与 `Prop_MortalStreetLamp`（19×19）全部不投影，树/柴堆/板车/木桶/枯树/瓦砾/枯草仅大件保留投影。
- 结果：`02_Mortal` 投影渲染器 **4,884 → 1,362（-72%）**；`01_Hell`（2,165）与 `03_Celestial`（165）投影不变；灯光、画质档位、后处理未改。

**13. 黑圣女角色建模导入与玩家换模（12-25）**
- 模型（邓云飞 v1.0，CC BY-NC 4.0）：`Assets/_Project/Art/Models/Saint/` —— `黑圣女_带眨眼.vrm`（主成品 14.3MB：6 个 SkinnedMeshRenderer / 57,687 顶点 / 5 张 2048² 贴图（12-25 压缩：原 4096² JPEG 重采样为 2048²、q90 4:4:4，内嵌图 11.15MB→3.15MB）/ `VRM10/MToon10` / Vrm10Instance + Humanoid Avatar / `EA_blink` 形态键）；`Saint_Blink.fbx`（16.2MB，无动画，5 张 2048² 贴图提取到 `Textures/`）；`黑圣女_可编辑.blend`（15.2MB，仅源文件归档）；`README_黑圣女.md`、`LICENSE.md`。
- 依赖 UniVRM 0.131.3（`com.vrmc.gltf` + `com.vrmc.vrm`，见 §二 第 3 步）；眨眼脚本 `Assets/_Project/Scripts/Characters/Unity自动眨眼.cs`（MIT，挂在 VRM 根节点，默认 `EA_blink`、2–5s、闭眼 0.09s、睁眼 0.15s、连眨 0.12）。
- 玩家换模（`ElementPrefabBuilder.BuildSystemPrefabs` → `BuildSaintVisual`）：`Player.prefab` 去掉灰盒胶囊 `Visual` 与球 `Head`，改为嵌套黑圣女 VRM Prefab（名 `Visual`，位置 y=+0.085 让脚底落地，旋转/缩放为单位值，面朝 +Z）；`CharacterController` 与 `ThirdPersonController` 不变；模型没有动画片段，目前静止站姿移动。
- 体积（12-25 10:32 压缩 VRM 贴图后）：VRM 内嵌 5 张贴图由 4096² 降为 2048²（JPEG q90 4:4:4），VRM 22,336,656 → 14,253,820 字节；Windows Player 构建 348,477,674 → 159,733,994 字节（`sharedassets1.assets` 259,946,648 → 71,202,968 字节），Windows zip 113,953,642 → 63,039,744 字节；场景包 52,224,767 字节（原 60,303,895）、整合包 52,913,542 字节（原 60,992,275）。仍占大头的是与 Player 运行无关的 `Saint_Blink.fbx`（16.2MB）+ `黑圣女_可编辑.blend`（15.2MB）+ 提取贴图（11.2MB），如需继续瘦身可把它们移出交付或导出排除。

**14. 同步甘洋宾演示数据更新（12-25 09:44，物品与UI 包 0c18663）**
- `GameManager.SeedStarterKit()` 演示背包从 5 件防具改为 5 种武器各 1 把（长剑 / 战斧 / 战锤 / 长弓 / 十字弩，均普通；连已穿长剑共 19.5 / 60）；`icon_wpn_bow.png` 更新为新弓图标（19,629 字节）；同步 `甘洋宾（角色物品和UI）/README.md`。

**15. 天界关 Boss 前新增「登神阶梯」并延长 3 倍（12-25 11:00）**
- 位置：`03_Celestial` 审判回廊（z 30..63）之后、Boss `Boss_angel`（z 90）之前，新模块 `Celestial_AscensionStairs`（`Assets/_Project/Prefabs/Modules/Celestial/`）。
- 阶梯：12m 宽大理石台阶 **27 级**（每级高 0.2m / 深 0.6m，总深 16.2m、总高 5.4m，z 63.2→79.4）；踏面金色中轴神道 + 立面金包边；两侧实心地台（x ±6..±16，高 5.4m，带金色压顶/正面金饰带）与梯脚一对 `StairPillar`（±7.6, 0, 62.4）。单级步高 0.2m < `CharacterController.stepOffset` 0.35m，可正常步行上下。
- 审判庭整体抬高 **5.4m**（`AreaPrefabBuilder.CelestialHallRaise`）：`Celestial_Hall` 圆台（直径 26m，中心 z 93，z 80..106）、4 根 `HallColumn`、`Throne_Empty`、2 座 `Scale_Celestial` 全部坐在 5.4m 地台顶面（z 79.4..111，x ±16）；`Celestial_Gate` 实例随抬到 (0,5.4,110)；Boss/两个最终选择/2 件拾取物/`L_Hall_1/2`/`L_Gate` 均随 `hallY=5.4` 自动抬升；`L_Ascension` 移到 (0,10,72)（冷白 1.3 / 范围 30）照亮梯道。
- 回廊让位：`CorridorColumn` 5 对→4 对（z 34/42/50/58）、天使像 3 对→2 对（z 38/52）；检查点「审判庭入口」移到梯脚前 trigger z=61.5 / respawn (0,0.1,60)。
- 导出（12-25 11:00）：场景包 `ShengNvGreybox_UnityPackage.unitypackage` **52,238,830 字节**（463 资源文件 + 133 Prefab）；整合包 `ShengNv_GroupIntegrated_UnityPackage.unitypackage` **52,927,843 字节**（550 资源文件）；Windows Player 159,795,098 字节，Windows zip **62,886,702 字节**；`DesignDocs.zip` **552,775 字节**。两版包内 `03_Celestial.unity` md5 与工程一致（`e3dac4b7…`）。

**16. 人间关场景空间整体放大（12-25 11:1x）**
- 主街 `Street_Mortal` 8→**12m 宽**（民居/店铺 x ±8→±10、边界墙 ±6.3），小广场 14×14→**24×14**（广场楼 ±15.5）；旧教堂废墟院子 20×30→**24×30**、北出口 12m；废墟→居住区走廊 8→12m。
- 人间火刑场 `BurningGround_Mortal` 30×30→**38×38**（z 140..178，x ±19，门洞 8→12m）；南墙直接接主街 z=140，主街→火刑场 4m 走廊 `Link_ResidentialToBurning` 不再装配；孤儿院院子 20×20→**24×20**（东扩到 x=14，南侧由火刑场 6m 高北墙 12m 门洞围合），院门仍在北墙 x 1..7；孤儿院→新大教堂前院大道 14→**20m 宽**（x ±10，对齐 18m 教堂台阶）；`Prop_LaundryLine` 加宽到 12m。
- 19 盏街灯、11 棵树、19 个道具、6 枯树/12 瓦砾/17 枯草与 `NPC_baker`、`NPC_flagmaker`、`Item_old_flag`、`Item_bishop_seal_order`、`L_Bakery/L_Flagmaker` 外移到新边界；检查点与其余交互物坐标不变。
- 导出（12-25 11:14）：`ShengNvGreybox_UnityPackage.unitypackage` **52,238,560 字节**（463 资源 / 133 Prefab）；`ShengNv_GroupIntegrated_UnityPackage.unitypackage` **52,927,420 字节**（550 资源）；Windows Player 159,780,442 字节，Windows zip **62,885,825 字节**；`DesignDocs.zip` 重压；两包内 `02_Mortal.unity` md5 与工程一致（`d2ec5bff…`）。

**17. 天界关 `03_Celestial` 写实化（12-25 11:2x）**
- 贴图 / 着色器 / 材质：新增 `tex_marble.png`（象牙白底 + 灰蓝/暖金矿脉 + 细晶，14→**16** 张贴图）与 `tex_gold_ornate.png`（锤揲金箔浮雕格 + 金砂高光）；新增 `Art/Shaders/CelestialSkybox.shader`（`ShengNv/CelestialSkybox`，Shader 7→**8**）：湛蓝天顶 → 亮天蓝中层 → 金白地平线 + 白金积云 + 圣光太阳/云隙圣光 + 地平线以下翻涌**白金云海**；`MaterialLibrary` 天界大理石/象牙/蓝灰/金/暗金/天使材质改为 `Textured(LitTriplanar)`（材质 106→**110**，新增 `CelestialMarbleLight / CelestialGoldDark / CelestialSkybox / CelestialPostFx`），`CelestialGlow` 提亮暖白。总资源 382→**389**。
- 元素 Prefab：`StairPillar / CorridorColumn / HallColumn` 重建为古典大理石柱（方础 + 金线圆盘线脚 + 柱身 + 8 附柱 + 金箍 + 钟形柱头 + 方冠板，阶梯柱顶 7.4m 加金球顶饰）；`AngelStatue` 重建为阶梯石座上的合掌带翼天使石雕（羽片双翼 + 发光光轮）；`Scale_Celestial` 加双层石座/悬链盘/左盘白羽右盘金砝码；`Throne_Empty` 加三层金边台阶、高背金壁柱、日轮浮雕与金球顶饰。
- 场景模块：`Celestial_Ground` 加 5m 宽象牙神道 + 金边/6 道横向金带 + 两侧 x ±19.1 金压顶矮石栏；`Celestial_Stairs` 台阶金包边/中轴金带 + 金旗杆；`Celestial_Corridor` 柱顶加连续额枋/金饰带/象牙檐口 + 4 道横梁与 4 盏圣光吊灯；`Celestial_Hall` 加圆台金环、中心日轮徽章（金盘/象牙盘/8 金辐）与 4 根柱顶圣光球；`Celestial_AscensionStairs` 侧地台加象牙镶板金框与 4 盏圣光路灯（台阶/碰撞不变）；`Celestial_Gate` 重做为大理石 + 金饰牌坊（12.6m 主门柱 + 金柱础/镶板/柱头 + 门楣 + 日轮圣徽 + 金十星顶饰约 18.3m + 发光门芯金格栅）；`CelestialLevelBuilder` 主光改暖金白 1.20（软阴影）+ 冷蓝天光补光 0.36，7 盏点光暖白加强，`FX_LightMotes` 5 处，主相机挂 `CinematicPost(CelestialPostFx)`；`Atmo_Celestial` 改亮天光环境/薄雾并挂 `CelestialSkybox`，`Level_03_Celestial` 标题副标题更新。
- 导出（12-25 11:38）：`ShengNvGreybox_UnityPackage.unitypackage` **52,942,750 字节**（470 条目 = 412 文件 + 58 目录）；`ShengNv_GroupIntegrated_UnityPackage.unitypackage` **53,632,344 字节**（557 条目 = 486 文件 + 71 目录）；Windows Player 160,936,922 字节，Windows zip **63,453,561 字节**（156 文件 + 16 目录）；`DesignDocs.zip` 重压；两包内 `03_Celestial.unity` md5 与工程一致（`5b10dd21…`）。

**18. 天界关 `03_Celestial` 边界空气墙（12-25 14:45）**
- 问题：天界关地面 40×120（x -20..20、z -5..115）四周没有碰撞围栏，走出地面边缘会掉出地图。
- 改动（`CelestialLevelBuilder.cs`）：`Environment` 下新增 `Celestial_AirWalls` 空组，含 4 面**不可见 BoxCollider**（无 Renderer、非 Trigger、静态、y -1..11 高 12m），贴两侧矮石栏中心线 x ±19.1 布置并在 z -3 / z 113 封口：`AirWall_N` (0,5,113) 尺寸 (38.8,12,0.6)、`AirWall_S` (0,5,-3) (38.8,12,0.6)、`AirWall_W` (-19.1,5,55) (0.6,12,116.6)、`AirWall_E` (19.1,5,55) (0.6,12,116.6)。角色被拦在 x ±18.5、z -2.4..112.4 以内，只影响 Player 的 `CharacterController`，不影响画面/灯光/战斗判定，其余关卡与流程不变。
- 导出（12-25 14:46）：`ShengNvGreybox_UnityPackage.unitypackage` **52,945,188 字节**（470 条目）；`ShengNv_GroupIntegrated_UnityPackage.unitypackage` **53,633,992 字节**（557 条目）；Windows Player 160,938,234 字节，Windows zip **63,454,167 字节**；`DesignDocs.zip` **559,839 字节**（含 §13.21）。

**19. 天界关 Boss 战区域（审判庭）放大（12-25 15:1x）**
- 地台 `Terrace_Main` 32×31.6 → **48×48.1**（x ±24、z 79.4..127.5）；审判圆台直径 26 → **39**（半径 19.5，中心 z=100，z 80.5..119.5；外沿金环 39.7、日轮徽章 13.8/象牙盘 12.3/金辐 11.4）；4 根 `HallColumn` 外扩到半环中心 z=98.5、半径 20.5；王座后移到 z=117.5、两座天平 (±11.5, 101.5)、圣门后移到 (0,5.4,126)。
- 登神阶梯 12 → **16m 宽**（x ±8，27 级/高度/范围 z 63.2..79.4 不变），两侧地台 x ±8..±24（宽 16），阶梯脚立柱 (±9.6,0,62.4)，侧地台路灯 x ±11.6；地面 `Floor` 40×120 → **56×138**（x ±28、z -5..133），两侧矮石栏与边界空气墙外移到 **x ±27.1、z -3..131**（每侧 17 根栏柱；空气墙 N/S (54.8,12,0.6)、W/E (0.6,12,134.6)，仍 y -1..11），四周仍封闭不会掉出地图。
- 玩法物件：`Boss_angel` (0,5.4,96)、`Choice_burn/stop` (∓4.8,5.4,109.5)、`Item_broken_scale_needle` (9.6,6.3,102.3)、`Item_angel_roster` (-3,6.4,110.5)；`Item_blank_prayer`、3 个检查点与 respawn、回廊/入口阶梯、流程逻辑不变。灯光：`L_Hall_1/2/3` 三盏（z 88/104/119，1.45/范围 38），`L_Gate` (0,13.4,124)；`FX_LightMotes` 审判庭两处移到 z 100 / 124。
- 导出（12-25 15:1x）：`ShengNvGreybox_UnityPackage.unitypackage` **52,946,680 字节**（470 条目）；`ShengNv_GroupIntegrated_UnityPackage.unitypackage` **53,636,300 字节**（557 条目）；Windows Player 160,942,186 字节，Windows zip **63,455,246 字节**（156 文件 + 16 目录）；`DesignDocs.zip` **562,045 字节**（含 §13.22）。

**20. 人间关战斗区域占位（一期，12-25 15:3x）**
- 新增 11 个敌人占位 Prefab（`Assets/_Project/Prefabs/Enemies/`，`EnemyPlaceholder` tier/title，纯装饰无碰撞无 AI）：`Mob_MortalWolf` 饿狼、`Mob_MortalBoar` 獠牙野猪、`Elite_AlphaWolf` 头狼、`Mob_FallenSquire` 堕落侍从、`Elite_FallenKnight` 堕落骑士、`Mob_NobleFootman` 贵族步兵、`Mob_NobleCrossbow` 贵族弩手（无远程 AI，仅持弩模型）、`Elite_NobleCaptain` 贵族队长、`Mob_CultFanatic` 邪教徒、`Elite_CultInquisitor` 邪教审判官、`Elite_CultPreacher` 邪教祭司；新增 11 个 Characters 材质（Prefab 133→**144**、材质 110→**121**、`_Project` 389→**411** 文件）。
- `02_Mortal` 摆放 **10 组 39 只**（`Gameplay/Enemies`，`groupId`/`order`）：`mortal_ruins_den` 旧教堂废墟（z 21.5–25.5，狼2+野猪1）、`mortal_link_boars` 连接走廊（z 34.5–35.8，野猪1+狼1）、`mortal_street_wolves` 主街前段（z 48.5–55.5，狼4）、`mortal_plaza_pack` 小广场北半（z 86–90，头狼1+狼4）、`mortal_street_knights` 主街后段（z 102–110，堕落骑士1+侍从2）、`mortal_street_knights_rear` 主街北哨（z 127–129，堕落骑士1+侍从1）、`mortal_pyre_vanguard` 火刑场南半（z 153–166，步兵4+弩手2）、`mortal_pyre_captain` 火刑场北阵（z 166.5–168.5，贵族队长1+步兵2）、`mortal_forecourt_cult` 前院大道（z 203–213，邪教徒4+审判官1）、`mortal_nave_ritual` 中殿圣坛前（z 245–250，邪教徒4+审判官1+祭司1）。
- **孤儿院（z 178–198）保持安全屋不摆怪**；入口阶梯/回廊/档案库内/双印门与 Boss 房不摆怪；全部避开 NPC、可拾取物、街灯/树/道具、火刑柱、中殿长椅（z 230–242.5）与束柱（x ±5.5）、检查点 respawn；流程/存档/交互逻辑未改。
- **注**：以上 10 组的落位/部分组名已在 §五-22 重排（全部远离 NPC ≥21m），当前生效位置以 §五-22 为准。
- 导出（12-25 15:3x）：`ShengNvGreybox_UnityPackage.unitypackage` **53,004,279 字节**（492 条目 = 434 文件 + 58 目录）；`ShengNv_GroupIntegrated_UnityPackage.unitypackage` **53,696,813 字节**（579 条目 = 508 文件 + 71 目录）；Windows Player 161,268,898 字节，Windows zip **63,492,895 字节**（156 文件 + 16 目录）；`DesignDocs.zip` **564,978 字节**（含 §13.23）。

**21. 人间关部分房屋与场景遭到破坏（12-25 15:5x）**
- 主街两侧 14 栋民居中 **8 栋** + 小广场东楼 **1 座** 改用受损/倒塌变体（新增 `Scripts/Editor/SceneDesign/MortalRuinBuilder.cs`，与 `MortalHouseBuilder.cs` 同 partial 类）：`House_Mortal_A_Ruin1`（西 48 重度）、`House_Mortal_C_Ruin1`（东 48 轻度）、`House_Mortal_D_Ruin1`（东 60 轻度）、`House_Mortal_A_Ruin2`（西 72 重度）、`House_Mortal_B_Ruin1`（西 96 轻度）、`House_Mortal_D_Ruin2`（东 96 重度）、`House_Mortal_D_Ruin3`（东 121 轻度）、`House_Mortal_A_Collapse`（西 133 倒塌）、`PlazaBuilding_Mortal_E_Ruin`（广场东楼轻度）。**保持完整**：西 60 面包房、西 108 / 西 121（档案库两侧）、东 72 旗匠铺、东 108、东 133、广场西楼。
- 破坏三档：**轻度** = 临街屋坡檐口缺角（露深色望板 + 断椽 + 残瓦）、受损窗间上排窗被砸碎（残框 + 碎玻璃）、墙面斜裂缝、墙脚碎瓦落石与断梁；**重度** = 受损端屋坡塌去大半、受损窗间上层整间炸开成黑洞（断楼板梁、吊椽、锯齿残墙皮、露出木骨）、成堆瓦砾断梁与落地墙皮；**倒塌** = 只剩带碰撞的底层残墙（临街线最低 1.55m、塌口由大块砌体堵住最高 1.90m，跳不过去）+ 原位置独立矗立石烟囱（约 6m、无烟）+ 焦黑地面 + 3 块塌落屋面板 / 4 根断椽 / 10 块室内瓦砾 / 向街面溢出的碎石。受损变体无炊烟粒子；占地、朝向、底层碰撞与原地基一致；9 个变体与完整房屋由同一生成器产出（仅 `level` / `dmgSide` 参数不同）。
- 落位（`AreaPrefabBuilder.BuildStreet` 用 `mortalWestByIndex / mortalEastByIndex` 按街段索引选变体）：民居/广场楼同名替换，位置、门牌名（`Shop_Bakery / Shop_Flagmaker`）不变。
- **场景级破坏**：人间火刑场 `BurningGround_Mortal` 东西围墙各塌一段（`AreaPrefabBuilder.BuildCollapsedYardWall`）：东墙 z 152.8..158.2、西墙 z 162.1..166.9 由 6m 整高塌成 4 段高低错落的矮墙（东 2.05–2.82m、西 2.25–3.02m，顶上加断口压石，墙脚内侧散落塌落砌体与压顶石）；矮墙段仍全部带碰撞（最矮 2.05m，跳不过去），围墙仍封闭；地狱火刑场不受影响。`MortalLevelBuilder` 追加 5 处 `Prop_MortalRubble`（12→17 处：`(-5.40,44.6)`、`(5.42,46.6)`、`(5.42,62.8)`、`(5.40,90.8)`、`(-5.25,128.6)`），避开 NPC / 街灯 / 道具 / 敌人占位。
- 资源统计：Prefab 144→**153**（+9 民居变体）、材质 121（不变）、编辑器脚本 21→**22**（`MortalRuinBuilder.cs`）、`_Project` 411→**421** 文件；场景 md5：Boot `c3e98c79`、01_Hell `7e96dfc3`、02_Mortal `b2679678`、03_Celestial `f5b1eb36`。
- 导出（12-25 15:5x）：`ShengNvGreybox_UnityPackage.unitypackage` **53,212,224 字节**（502 条目 = 444 文件 + 58 目录）；`ShengNv_GroupIntegrated_UnityPackage.unitypackage` **53,906,410 字节**（589 条目 = 518 文件 + 71 目录）；Windows Player 161,299,466 字节，Windows zip **63,517,565 字节**（156 文件 + 16 目录）；`DesignDocs.zip` **568,540 字节**（含 §13.24）。

**22. 人间关战斗区远离 NPC 区（12-25 16:1x）**
- 只重排 `02_Mortal` 的 10 组 39 只敌人占位位置（数量/种类/组内容不变，未增删 Prefab/材质/脚本，未改 NPC 坐标与流程）：**39 只距 4 个 NPC（面包师 -5.2,60 / 旗匠 5.1,72 / 书记官 -14.5,115 / 修士 0,186）全部 ≥21m**（调整前最小 7.96m）。主街 40..94（面包房 / 旗匠铺 / 小广场 77..91）整段留空作 NPC 市集缓冲区，旧档案库支路与孤儿院 178..198 仍不摆怪。
- 重排对照（世界坐标 x,z；旧→新）：`mortal_ruins_den` 不变（废墟 21.5–25.5，3 只）；原 `mortal_street_wolves` 主街 48.5–55.5（距面包师 8m）→ 改名 `mortal_ruins_wolves` 移到废墟北段 27.2–29.1（4 只，距面包师 31m+）；`mortal_link_boars` 走廊 34.5–35.8 → 32.6–33.2（2 只）；原 `mortal_plaza_pack` 小广场 86–90（距旗匠 14.7m）→ 改名 `mortal_alpha_wolf_pack` 移到主街北口废屋街段 94.6–97.8（头狼 1 + 狼 4，距书记官 21.4m+ / 旗匠 22.9m+）；`mortal_street_knights` 102–107.5 街心 → 100–104.6 东偏（骑士 + 2 侍从，距书记官 21.5m+）；`mortal_street_knights_rear` 127–129 → 131.6–132.6（骑士 + 侍从，距书记官 21.1m+）；`mortal_pyre_vanguard` 弩手 (±7.5,166) → (±9.0,161.8)，步兵微收至 152.6–158.0（6 只，距修士 25.8m+）；`mortal_pyre_captain` 166.5–168.5 → 163.0–164.4（队长 z=164.4，距修士 21.6m+）；`mortal_forecourt_cult` 203–213 → 208.0–213.4（5 只，距修士 22.4m+，距孤儿院北墙 9.7m）；`mortal_nave_ritual` 不变（245–250，6 只）。
- 敌人两两最近间距 ≥2.48m；距街灯 / 树 / 道具 / 瓦砾均 >2.2m；距火刑柱最近 5.4m；离检查点物体均 >2.8m（审判官 z=213.4 距前厅检查点 trigger 216.2 约 2.8m）。
- 资源统计不变（Prefab 153 / 材质 121 / 编辑器脚本 22 / `_Project` 421），仅 `MortalLevelBuilder.cs` 敌人占位块改动；场景 md5：Boot `4e9e90b4`、01_Hell `0903078a`、02_Mortal `92c55835`、03_Celestial `9f9d7bfd`。
- 导出（12-25 16:2x）：`ShengNvGreybox_UnityPackage.unitypackage` **53,212,413 字节**（502 条目 = 444 文件 + 58 目录）；`ShengNv_GroupIntegrated_UnityPackage.unitypackage` **53,906,547 字节**（589 条目 = 518 文件 + 71 目录）；Windows Player 161,299,506 字节，Windows zip **63,518,784 字节**（156 文件 + 16 目录）；`DesignDocs.zip` **570,344 字节**（含 §13.25）。

## 六、想改内容 / 重新生成

- 改文字、旗标、交互半径：`Assets/_Project/Data/Interactables/*.asset`
- 改关卡标题、出生点、氛围：`Assets/_Project/Data/Levels/*.asset`、`Data/Atmosphere/*.asset`
- 改区域几何：`Assets/_Project/Scripts/Editor/SceneDesign/AreaPrefabBuilder.cs`
- 改地狱场景件 / 贴图：`.../HellSceneryBuilder.cs`、`.../ProceduralTextureBuilder.cs`
- 改人间民居 / 场景件 / 贴图：`.../MortalHouseBuilder.cs`、`.../MortalSceneryBuilder.cs`、`.../ProceduralTextureBuilder.cs`
- 改人间敌人占位（位置 / 组名，10 组 39 只，距 NPC ≥21m）：`.../MortalLevelBuilder.cs` 敌人占位块
- 改人间房屋破坏变体（轻/重/倒塌、落位表）：`.../MortalRuinBuilder.cs`（`RuinSpecs`）、`.../AreaPrefabBuilder.cs`（`BuildStreet` 的 `mortalWestByIndex / mortalEastByIndex`、`BuildCollapsedYardWall`）
- 改地狱曲折主街（路线/坡道/墙/民居摆放）：`.../HellRouteBuilder.cs`；检查点/灯光/交互摆放：`.../HellLevelBuilder.cs`
- 改摆放 / 灯光 / 检查点：`.../HellLevelBuilder.cs`、`MortalLevelBuilder.cs`、`CelestialLevelBuilder.cs`
- 快速切换场景：菜单 `SceneDesign → 打开关卡场景 → Boot / 01_Hell / 02_Mortal / 03_Celestial`
- 一键重建（会重写贴图 / Materials / Data / Prefabs / 场景）：
  菜单 `SceneDesign → Build All (Materials + Data + Prefabs + Scenes)`
  菜单 `SceneDesign → Build Windows Player (Greybox)`
  菜单 `SceneDesign → Export Unity Package (Assets 全量)`
- 命令行一键导出全部（重建 + 打包 + UnityPackage）：
  ```
  Unity.exe -batchmode -nographics -projectPath <工程路径> ^
    -executeMethod ShengNv.EditorTools.ExportTool.ExportAll -quit -logFile Logs/export_all.log
  ```
- 架构规则、目录命名、锚点表见 `DesignDocs/资源架构规范.md`；场景尺寸与路线见 `DesignDocs/圣女_场景设计.md`（12.5–12.14 地狱关写实化，13 人间关写实化）。

## 七、当前边界

- 玩家控制体已换成黑圣女 VRM 模型并带自动眨眼（§五-13）；**奔跑已接真实动作**（12-28 第五轮：`黑圣女_C01_Run_旗帜随风.fbx` 本体 + 旗帜两段 1s 循环 clip，Shift 奔跑时显示 FBX，普攻/闪避期间切回 VRM，位移仍由 CharacterController 的 `runSpeed` 驱动，见 §八）；站立/行走/普攻/闪避的程序化姿态依赖邓云飞的 `SaintActionAnimator`，该脚本未上传，包内是**最小兼容占位**（只提供调用面、不播姿态）；NPC/Boss 仍是占位，拾取物是发光小方块；路上的小怪/精英目前只是 `Prefabs/Enemies/` 的占位物体（`EnemyPlaceholder`），不会移动或攻击（黄梓镰第五轮脚本会在运行时把地狱 35 只 / 人间 39 只占位升级为真实遭遇与 Boss，见 §八）；12-25 15:3x 起人间关摆了 10 组 39 只占位敌人，12-25 16:1x 起全部敌人距 NPC ≥21m，主街 40–94 市集区与孤儿院 178–198 不摆怪（§五-22）。
- 地狱关与人间关已做写实化（地狱：血月暗红熔岩；人间：蓝灰暮色中世纪城镇）；天界关已写实化（湛蓝天顶/白金云海天幕、白纹大理石与浮雕金饰、古典柱列/天使石雕/日轮王座/圣门牌坊、暖金日光与泛光，含 27 级登神阶梯与抬高 5.4m 的审判庭，见 §五-15/17，Boss 区已放大见 §五-19）；天界关可行走区四周已加不可见边界空气墙（§五-18），不会掉出地图。
- 人间关主街部分房屋已做损坏变体：主街 14 栋民居中 8 栋 + 广场东楼 1 座为受损/倒塌 Prefab（轻/重/倒塌三档，§五-21；其余 6 栋民居与广场西楼保持完整），人间火刑场东西围墙各有一处顶部塌陷缺口；这些变体与围墙塌段由生成器按 `MortalRuinBuilder.cs` / `AreaPrefabBuilder.cs` 重建，重跑 Build All 会覆盖，不要手工改。
- 人间关新建筑/场景件由生成器重建，不要手工改 `House_Mortal_*` 或 `Prefabs/Modules/Mortal/*`（重跑 Build All 会覆盖）。
- 进度只存内存，尚未做存档。

---

## 八、2026-12-28 整合更新（地狱关 V7 + 第五轮战斗/动画 + 物品交易补丁）

- **地狱关换用队友 xingfu 的 `Hell_V7_Optimized`**（`origin/main` 的 `Assets/Scenes/Hell_V7_Optimized.unitypackage`）：`01_Hell.unity`（780,306 字节，md5 `edb985d6`）——全部灯光重调（颜色/强度/范围/主光方向）、火焰闪烁 `FireFlicker` 25→69 盏、`Skyline_Hell.prefab` 远景压低（Y 缩放约 0.4×）、`Prop_LavaFall.prefab` 关闭多余组件；场景 106 个 GameObject / 186 个 Prefab 实例 / 检查点与交互物结构不变。**注意**：V7 场景在 `Lighting` 根节点挂了一个脚本（GUID `a05b09d2…3419`，字段 `volumeShader / flameShader / architecture / shafts / flame / beamStrength`）并引用两个 shader（`…3417 / …3418`），三者未随包提供、也不在仓库与本机工程里，导入后该组件显示 Missing Script（不报错、不影响运行，只是该光照脚本不生效）。**`01_Hell.unity` / `Skyline_Hell.prefab` / `Prop_LavaFall.prefab` 是队友包内容而非生成器产物，重跑 `Build All` 会用旧版覆盖，先备份**。
- **战斗/流程/存档（黄梓镰 12-28 第五轮，37 脚本 + 1 奔跑 FBX）**：接口式普攻三连（不耗耐力）、接口式闪避 Q（耐力 20 / 0.35s 无敌帧 / 原地不动）、接口式奔跑 Shift + `SaintRunAnimationAdapter` 真实奔跑动画（`Resources/Animations/Saint/黑圣女_C01_Run_旗帜随风.fbx`，本体+旗帜两段 1s 循环）、敌人仇恨衰减 1/s 与离巢脱战回位重置、Boss 脱战重置、怪物死亡隐藏模型、`RuntimeCombatWorld` 运行时把敌人/Boss 占位升级为真实遭遇（地狱 35 只→12 组、人间 39 只→10 组、4 个 Boss）、流程门禁修正；技能/格挡招架/翻滚位移已移除。
- **动画依赖占位**：第五轮脚本引用 `ShengNv.Animation.SaintActionAnimator`（邓云飞），该脚本未上传到仓库；包内 `Assets/_Project/Scripts/Animation/SaintActionAnimator.cs` 是最小兼容占位（`vrm` 字段 + `Rebind / PlayAttack / PlayDodge / Notify*` 空实现），拿到 D 的正式脚本后同路径覆盖即可（组件运行时 AddComponent，不涉及场景/Prefab 引用）。
- **甘洋宾物品/交易补丁**（12-25 17:10 物品包 + 23:13 交易补丁）：只进**整合包**（`项目文件夹/`），本场景包不含 `Assets/Items / Configs / Resources`；内容为 23 张物品图标 + 金币图标、12 张配置表、金币与武器强化、药水与口袋 Z/X、面包店老板娘交易窗口、`GameManager.InputBlocked` 界面接管（移动/战斗/敌人 AI/NPC 交互/药水统一暂停）。补丁对 `ThirdPersonController / PlayerCombatController / EnemyController` 的 `InputBlocked` 三处改动已合并进第五轮新版脚本。
- 校验：未跑 `BuildAll`（会覆盖 V7 场景）；批处理编译 0 error（仅原有 `AreaPrefabBuilder.cs(231,19)` CS0219 warning）；`BuildWindowsPlayer` 重打 Player `Succeeded` 195,808,983 字节；场景包 58,193,729 字节 / 513 条目 = 451 文件 + 62 目录；4 场景 md5：Boot `4e9e90b4` / 01_Hell `edb985d6` / 02_Mortal `92c55835` / 03_Celestial `9f9d7bfd`；Windows zip 83,463,166 字节、DesignDocs.zip 570,344 字节（均不上传）。
