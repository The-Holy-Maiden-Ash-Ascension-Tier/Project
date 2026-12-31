# 圣女：灰烬天阶 · 2.1 版本

Unity 2022.3.62f3c1（Built-in RP / Linear / 旧 Input Manager），工程包包含 `Assets`、`ProjectSettings`、`Packages`（版本号 2.1），不含 `Library`、`Temp`、`Logs`。

## 下载方式

GitHub 单文件上限 100 MB，故本目录拆为分卷；完整单文件见 Release `v2.1` 附件。

| 内容 | 本目录分卷 | Release 附件 | 大小 |
|---|---|---|---|
| 整合工程（可直接用 Unity 2022.3 打开） | `ShengNv_2.1_Project.zip.part01` ~ `part04` | `ShengNv_2.1_Project.zip` | 290.9 MB |
| 可导入资源包（全量 `Assets`） | `ShengNv_2.1_UnityPackage.unitypackage.part01` ~ `part04` | `ShengNv_2.1_UnityPackage.unitypackage` | 277.8 MB |
| Windows x64 可执行版（解压即玩） | — | `ShengNv_2.1_Windows_x64.zip` | 303.7 MB |

Windows 合并命令（在 `项目文件夹/2.1` 目录执行）：

```bat
copy /b ShengNv_2.1_Project.zip.part* ShengNv_2.1_Project.zip
copy /b ShengNv_2.1_UnityPackage.unitypackage.part* ShengNv_2.1_UnityPackage.unitypackage
```

macOS / Linux：

```bash
cat ShengNv_2.1_Project.zip.part* > ShengNv_2.1_Project.zip
cat ShengNv_2.1_UnityPackage.unitypackage.part* > ShengNv_2.1_UnityPackage.unitypackage
```

- 工程包解压后得到 `Final_project/` 目录，用 Unity 2022.3 打开等待编译与资源导入即可；入口场景 `Assets/_Project/Scenes/Boot.unity`（Build Settings 已含 Boot → 01_Hell → 02_Mortal → 03_Celestial）。
- 可执行版解压后运行 `ShengNv.exe`（Windows x64，无需安装 Unity）。
- 资源包在任意 Unity 工程 `Assets → Import Package → Custom Package` 导入，含全部脚本、场景、Prefab、材质、数据与 `Resources`（模型/BGM/图标）、`StreamingAssets`（开场/结局视频）。

## 2.1 主要更新（相对 2.0）

- **开场动画**：点击「开始游戏」后、第一关出现前全屏播放 `StreamingAssets/opening.mp4`（带原声，可空格/回车/F/ESC/左键跳过），播完才进入地狱关卡过场；主菜单残留按钮已隐藏。
- **Boss 战斗扩充（不影响原有判定节奏的预警增强）**：
  - 主教 / 圣女？ / 审判天使 各新增 3 种招式：瞬移突袭（瞬影圣罚、影袭瞬斩、瞬狱裁决）、远程落点（天罚光枪雨、血十字烙印、天罚光枪雨）、阶段大招（圣域八芒裁决、血月血潮、光翼冲锋）。
  - 地面预警圈重做：精确贴合伤害半径、暗色衬底 + 亮环刻度 + 倒计时收缩环，对比度更高且不遮挡视野；命中关键帧红色刀光轮廓同步对齐真实范围。
- **怪物动作整体优化**：所有通用怪物加入平滑转向/侧倾、步态起伏、蓄势颤抖、出手过冲回弹、破韧踉跄、倒地回弹，小怪按攻击序号轮换三种出手；人间「奶娃」改为悬浮纸偶式动作；修复地狱遭遇战怪物同时显示替身与灰盒两套建模的问题。
- **玩家战斗手感与特效**：
  - 右键闪避：无方向输入时向角色朝向后方位移（后撤），按方向键时按输入方向位移，两者互斥；输入抵消同样回退后撤。
  - 普攻特效升级：新月刀光弧、尖端爆闪 + 冲击环、第四段金白双环与交叉弧。
  - 奔跑破风特效（Shift 奔跑时身侧/身后气流线）与跳跃特效（起跳气浪 + 空中气流 + 落地气浪/尘气团）。
  - 「次元斩」大招：2.5 秒演出（蓄势 0.5s → 引爆 1.15s → 收招）、全程无敌、固定 500 暴击大字伤害、24m 大范围多段裂隙斩；镜头绕角色一周并在结束前 0.15 秒归位；HUD 显示施放进度条；释放时播放《Bury the Light》高潮 10 秒并暂停场景 BGM，结束后恢复（带淡入）。
- **场景与音频**：
  - 地狱 Boss 战开启时 BGM 直接跳到 2 分 56 秒播放。
  - 第一关硫磺火口表现优化（原有粒子调校 + 地面蓝光晕/硫磺裂纹/火焰光柱/核心辉光 + 周期喷涌）。
  - 大招 BGM 首尾淡入淡出柔化，场景 BGM 恢复时 0.35s 淡入。

## 已知事项

- `03_Celestial` 主相机原有 1 个脚本缺失（GUID 26d76004…，Aureole/Glory.shader），仍未补齐。
- 依赖 UniVRM 0.131.3（`Packages/manifest.json` 中的 GitHub git 依赖），首次打开需联网拉包或复用本地 PackageCache。
- 2.1 版本中的 `Assets/_Project/Scripts/Editor/ReleaseBuildTools.cs` 为本次发布用的批处理打包脚本（仅命令行调用，不影响运行）。
