# 圣女：灰烬天阶 · 2.0 版本整合工程

Unity 2022.3.62f3c1（Built-in RP / Linear / 旧 Input Manager），包含 `Assets`、`ProjectSettings`、`Packages`，不含 `Library`、`Temp`、`Logs`。

## 下载方式

- **单文件完整 zip**：见本仓库 Release `v2.0` 附件 `ShengNv_2.0_Project.zip`（300.9 MB）。
- **本目录分卷**（因 GitHub 单个 Git 文件上限 100 MB，故拆为 4 卷）：`ShengNv_2.0_Project.zip.part01` ~ `part04`。

Windows 合并命令（在本目录执行）：

```bat
copy /b ShengNv_2.0_Project.zip.part* ShengNv_2.0_Project.zip
```

macOS / Linux：

```bash
cat ShengNv_2.0_Project.zip.part* > ShengNv_2.0_Project.zip
```

解压后得到 `Final_project/` 目录，直接用 Unity 2022.3 打开等待编译与资源导入即可。

## 2.0 主要更新

- 三章流程整合：01_Hell / 02_Mortal / 03_Celestial + Boot，关卡切换黑屏过场与目的地文字。
- 结局：击败审判天使并完成最终选择后播放 `ending.mp4`，自动返回主菜单。
- Boss 战斗扩充：守火者 / 主教 / 圣女？ / 审判天使，含地面预警圈、阶段连段与攻击关键帧红色特效。
- 玩家战斗：普攻连段火花与拖尾升级、E 键「次元斩」大招（固定 500 伤害 / 全程无敌 / 24 m 范围 / 空间割裂与破碎特效 / HUD 图标）。
- 场景、角色、物品与 UI 的 12-30 最新整合，配套 BGM（天堂 / 人间 / 地狱）。

## 已知事项

- `03_Celestial` 主相机原有 1 个脚本缺失（GUID 26d76004…，Aureole/Glory.shader），本包仍待补齐。
- 依赖 UniVRM 0.131.3（`Packages/manifest.json` 中的 GitHub git 依赖），首次打开需联网拉包或复用本地 PackageCache。
