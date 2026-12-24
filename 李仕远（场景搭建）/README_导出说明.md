# 圣女：灰烬天阶 — 场景灰盒导出包说明

导出时间：2026-12-24（地狱关曲折主街与上下坡 + 写实化 + 暗红电影感）　引擎版本：Unity 2022.3.62f3c1（LTS / Built-in RP）

## 一、包里有什么

| 文件 | 用途 | 给谁 |
|---|---|---|
| `ShengNvGreybox_UnityPackage.unitypackage` | `Assets/_Project` 全量资源：4 个场景、104 个 Prefab、35 个数据资产、67 个材质、5 个 Shader、9 张程序化贴图、2 个尖峰网格、14 个运行时脚本 + 18 个编辑器脚本（共 258 个资源文件） | 要打开工程继续做的队员 |
| `ShengNvGreybox_Windows_x64.zip` | 可直接运行的 Windows 64 位灰盒程序（解压后运行 `ShengNvGreybox.exe`） | 只想试玩/看流程的人 |
| `DesignDocs.zip` | 设计文档：场景设计（含 12.5 地狱关写实化记录）、资源架构规范、资源架构图 | 所有人 |

## 二、队员怎么导入 Unity 工程

1. 用 **Unity 2022.3.62f3c1** 新建一个 3D（**Built-in RP**）空工程（或打开已有工程）。
2. **把色彩空间设为 Linear**：`Edit → Project Settings → Player → Other Settings → Color Space = Linear`
   （地狱关的天空盒/熔岩/剪影/三向投影着色器与电影感后处理是按 Linear 调的；Gamma 下会明显偏亮或偏暗。）
3. 菜单 `Assets → Import Package → Custom Package...`，选择 `ShengNvGreybox_UnityPackage.unitypackage`，全选导入。
4. 把 4 个场景加入 Build Settings（`File → Build Settings`），**顺序必须是**：
   1. `Assets/_Project/Scenes/Boot.unity`
   2. `Assets/_Project/Scenes/01_Hell.unity`
   3. `Assets/_Project/Scenes/02_Mortal.unity`
   4. `Assets/_Project/Scenes/03_Celestial.unity`
5. 打开 `Boot.unity` 点 Play 即可；也可以直接用菜单 `SceneDesign → 打开关卡场景` 切换四关。

> 注意：
> - 不用导入 `Library/`、`Temp/`、`Build/`，包里也没有。
> - 不依赖任何额外的 Package（不需要 Post Processing / URP / HDRP）；着色器与后处理都在 `Assets/_Project/Art/Shaders` 与 `Scripts/Rendering` 里。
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
- 各段两侧连续石墙（带压顶石）封闭，台地/坡道为实心几何 + 斜坡碰撞；29 栋 `House_Hell_A~D` 沿各段墙外布置（广场上的民居落在 y=3.0 台面），广场中心新增残破圣女像。
- 检查点 8 个（火刑场起点 / 居住区入口 / 东侧广场 / 升降横街 / 西侧转角 / 圣门前 / 旧教堂前厅 / Boss场地入口）；亡魂 NPC 与锁链移至东侧高台广场；火盆 18 个（12 个带点光）与 8 盏路段主灯随台面高度抬升。远景中景岩柱外移至 x ±60..80 避让街区。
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
- `Prop_HellBrazier`（石座火盆 + 粒子火焰，场景 14 个）、`Prop_Rubble_A/B`（墙脚落石堆）、`Rocks_Hell_A/B/C`。
- 火刑场墙体细节：墙顶压顶石、墙脚勒脚、内侧扶壁（墩柱 + 收分压顶 + 加厚底座）。

**4. 天幕、光照与后处理**
- 天空盒 `Art/Shaders/HellSkybox.shader`（深红渐变 + 云层 + 收紧的落日余晖），材质 `Art/Materials/Sky/hell_sky.mat`，由 `Atmo_Hell.asset` 的 `skybox` 字段引用；运行时 `LevelContext` 按 `AtmosphereDef` 切换 Skybox 清屏。
- 光照：暗红雾 + 低环境光，主要靠火刑柱主光（带阴影）+ 贴脸补光 + 街道/火盆点光，暗部保留砖石纹理。
- 后处理 `Scripts/Rendering/CinematicPost.cs` + `Art/Shaders/HellPostFx.shader`（HDR 泛光、ACES、调色、暗角），仅挂在 `01_Hell` 主相机，材质 `Art/Materials/VFX/hell_postfx.mat`。
- 调整入口：材质/天空盒参数在 `MaterialLibrary.cs`；灯光与后处理参数在 `HellLevelBuilder.cs`；地狱关氛围在 `DataAssetBuilder.cs` 的 `BuildAtmospheres()`；场景件与贴图在 `HellSceneryBuilder.cs`、`ProceduralTextureBuilder.cs`。

## 五、想改内容 / 重新生成

- 改文字、旗标、交互半径：`Assets/_Project/Data/Interactables/*.asset`
- 改关卡标题、出生点、氛围：`Assets/_Project/Data/Levels/*.asset`、`Data/Atmosphere/*.asset`
- 改区域几何：`Assets/_Project/Scripts/Editor/SceneDesign/AreaPrefabBuilder.cs`
- 改地狱场景件 / 贴图：`.../HellSceneryBuilder.cs`、`.../ProceduralTextureBuilder.cs`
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
- 架构规则、目录命名、锚点表见 `DesignDocs/资源架构规范.md`；场景尺寸与路线见 `DesignDocs/圣女_场景设计.md`（12.5 节为地狱关写实化参数）。

## 六、当前边界

- 正式角色模型、动作、战斗、敌人 AI、音频均未接入；玩家与 NPC/Boss 仍是胶囊/方块占位，拾取物是发光小方块。
- 只有地狱关做了写实化与空间放大；人间、天界仍为灰盒体量。
- 进度只存内存，尚未做存档。
