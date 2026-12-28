# 黑圣女 · 角色模型 v1.0

由 **邓云飞** 制作的游戏角色模型，带骨骼绑定、MToon 材质、摆动物理与基础眨眼形态键。

- 版本：v1.0
- 发布日期：2026-12-25
- 作者：邓云飞

## 包内容

| 文件 | 说明 |
| --- | --- |
| `黑圣女_带眨眼.vrm` | 主要成品。VRM 1.0，包含绑定、MToon 材质、SpringBone 物理和 `EA_blink` 眨眼形态键；贴图已内嵌，无需另配贴图。 |
| `黑圣女_可编辑.blend` | 可编辑的 Blender 源文件；贴图已打包（Pack Resources），可直接继续修改。 |
| `Unity导入准备/Saint_Blink.fbx` | Unity 用 FBX，保留 `EA_blink` 等形态键；贴图已嵌入；不含动画。 |
| `Unity导入准备/Unity自动眨眼.cs` | Unity 运行时自动眨眼脚本；依赖 UniVRM 的 VRM 1.0 导入工具。 |
| `LICENSE.md` | 模型与美术资源的授权。 |
| `LICENSE-CODE.txt` | 脚本的 MIT 授权。 |

> 本包**不包含** UniVRM 插件本体。请到 [UniVRM 官方 Releases](https://github.com/vrm-c/UniVRM/releases) 下载与项目 Unity 版本兼容的版本。

## 使用方式

### 直接查看或导入模型

- 用支持 VRM 1.0 的查看器打开 `黑圣女_带眨眼.vrm`。
- 或在 Unity 中安装 UniVRM 后导入该 VRM。

### Unity 接入（参考版本：Unity 2022.3）

1. 安装与项目兼容的 UniVRM（VRM 1.0 导入工具）。
2. 导入 `黑圣女_带眨眼.vrm`；也可使用 `Unity导入准备/Saint_Blink.fbx`。
3. 需要自动眨眼时，把 `Unity导入准备/Unity自动眨眼.cs` 复制到项目 `Assets/` 目录，并把组件挂在场景中角色实例的根物体上。
4. 确认角色网格的 `SkinnedMeshRenderer` 中存在形态键（BlendShape）`EA_blink`。运行后角色约每 2–5 秒自动眨眼一次；找不到形态键时 Console 会提示。
5. 剧情需要闭眼时，把组件的“手动闭眼强度”设为 0–1，结束后设回 0。
6. 不要让 Animator、VRM 表情组件或其他脚本同时写入同一个眨眼形态键；如果多个系统都要控制眼睛，请统一仲裁。

## 已知限制

- 本版 VRM 尚未在具体游戏场景中验证。
- 除 `EA_blink` 外，部分表情形态键可能仍是未完成初稿，不代表最终游戏表情。
- 尚未完成嘴部口型与游戏情绪表情。
- 垂臂站立时，手与裙甲之间可能存在穿插，需要后续动作处理。
- 自动眨眼是 Unity 运行时逻辑，不嵌入 VRM。

## 授权

- 模型与美术资源（VRM、BLEND、FBX 及其贴图）：**CC BY-NC 4.0**（署名—非商业性使用 4.0 国际）。允许非商业使用、修改与再分发，必须署名“邓云飞”；详见 `LICENSE.md`。
- 脚本 `Unity导入准备/Unity自动眨眼.cs`：**MIT License**；详见 `LICENSE-CODE.txt`。
- 当前 VRM 内嵌 Meta 已设置为：允许再分发、允许修改、需署名、非商业使用。
- 如需商业授权，请先联系作者。
