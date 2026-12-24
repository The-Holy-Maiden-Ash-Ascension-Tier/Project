using UnityEngine;

// 每张 CSV 对应一个 ScriptableObject 容器，资产放在 Assets/Resources/Configs/。
// 资产由菜单 Config/重新导入全部 (CSV → SO) 生成，不要手改 items（下次导入会覆盖）。
// 注意：每个 SO 子类必须单独一个同名文件（Unity 的序列化要求），见同目录 XxxTableSO.cs。
public abstract class ConfigTableSO : ScriptableObject
{
    public string version;      // 来自 manifest.json 的 configVersion
    public string exportedAt;   // 来自 manifest.json 的 exportedAt
}
