# 黑圣女 · Unity 可操作角色

下载 [BlackSaintess.unitypackage](./BlackSaintess.unitypackage)，在 GitHub 文件页点 Download raw file。若下载整个仓库，请先解压 ZIP。

## 导入与试跑

1. 使用 Unity 2022.3.62f3c1 或兼容的 2022.3 版本，内置渲染管线。项目使用 UnityEngine.Input，Player Settings 中的 Active Input Handling 选 Input Manager (Old) 或 Both。保留 Mouse X 和 Mouse Y 输入轴。
2. 在 Unity 中选 Assets → Import Package → Custom Package，选择下载的文件并全选导入。如果工程已有同源 SaintPlayable 资源，先保留自己的改动，避免同 GUID 覆盖。
3. 保存正在编辑的场景。可先打开 Assets/SaintPlayable/SaintDemo.unity，按 Play 检查。演示场景是独立文件，无需加入 Build Settings。

## 放入小组场景

把 Assets/SaintPlayable/BlackSaintess.prefab 拖到场景的地面上，保持根节点缩放为 1，脚底对齐地面。保留一台启用且标有 MainCamera 的摄像机。停用原玩家输入和其他跟随镜头脚本，避免多个控制器同时响应。

角色默认接管主摄像机。也可以手动指定 Follow Camera。如需完全使用自己的镜头，关闭 Use Main Camera 并清空 Follow Camera，此时 WASD 以世界坐标为准。关闭 Show Controls 可隐藏演示提示。

| 操作 | 效果 |
| --- | --- |
| WASD / 左 Shift + WASD | 走 / 跑 |
| 鼠标右键 | 闪避，可中断普攻 |
| 鼠标左键 | 第一段投剑接直刺，攻击中再点接横扫，再点接转身横扫和上挑，最后自动拔剑收招。停止连点也会收招 |
| 移动鼠标 / C / Tab | 转动视角 / 重置视角 / 切换鼠标锁定 |

## 内容和边界

SaintAll.fbx 包含角色、旗枪、剑及 10 个动画片段。Idle、Walk、Run，Dodge、DodgeWalk、DodgeRun，以及 Attack1–4。Attack4 是收招。位移由控制器与 Data.json 驱动。普攻刀光和闪避拖尾在运行时自动挂载。请保留 Materials、Textures、Resources 和控制器文件。

此包面向平地演示，未提供地形贴地、伤害判定、敌人或生命值系统。特效用于视觉提示。自带材质按内置渲染管线制作，URP/HDRP 需要适配着色器。无需导入原工程的 Library、ProjectSettings、编辑器测试工具或 VRM 插件。
