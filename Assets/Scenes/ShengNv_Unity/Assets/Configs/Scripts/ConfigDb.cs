using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 运行时配置入口：只读 Assets/Resources/Configs/*.asset（由 Editor/ConfigImporter.cs 生成）。
// 进入 Play 前自动 Load；业务代码直接 ConfigDb.Equipments["id"] / ConfigDb.Weapons["id"] 查询。
// 注意：这里的字典与列表是只读配置，运行时不要修改（随机结果写到 ItemInstance 副本里）。

public static class ConfigDb
{
    public static bool IsLoaded { get; private set; }
    public static string Version { get; private set; }
    public static string ExportedAt { get; private set; }

    public static Dictionary<string, EquipmentDef> Equipments { get; private set; }
    public static Dictionary<string, WeaponDef> Weapons { get; private set; }
    public static Dictionary<string, CharacterDef> Characters { get; private set; }
    public static Dictionary<Quality, QualityDef> Qualities { get; private set; }
    public static Dictionary<ArmorType, ArmorTypeDef> ArmorTypes { get; private set; }
    public static Dictionary<SlotType, SlotBaseDef> SlotBases { get; private set; }
    public static Dictionary<WeaponType, WeaponTypeDef> WeaponTypes { get; private set; }
    public static Dictionary<string, AffixDef> Affixes { get; private set; }
    public static Dictionary<string, StatusDef> Statuses { get; private set; }
    public static Dictionary<string, SpecialItemDef> SpecialItems { get; private set; }

    /// <summary>tableId → 该掉落表所有行（保持 CSV 中的顺序：先 Weighted 池 / 先 Guaranteed 整组）。</summary>
    public static Dictionary<string, List<DropDef>> DropTables { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Load()
    {
        if (IsLoaded) return;

        var eq = Resources.Load<EquipmentTableSO>("Configs/EquipmentTable");
        var wp = Resources.Load<WeaponTableSO>("Configs/WeaponTable");
        var ch = Resources.Load<CharacterTableSO>("Configs/CharacterTable");
        var qu = Resources.Load<QualityTableSO>("Configs/QualityTable");
        var at = Resources.Load<ArmorTypeTableSO>("Configs/ArmorTypeTable");
        var sb = Resources.Load<SlotBaseTableSO>("Configs/SlotBaseTable");
        var wt = Resources.Load<WeaponTypeTableSO>("Configs/WeaponTypeTable");
        var af = Resources.Load<AffixTableSO>("Configs/AffixTable");
        var dr = Resources.Load<DropTableSO>("Configs/DropTable");
        var st = Resources.Load<StatusTableSO>("Configs/StatusTable");
        var sp = Resources.Load<SpecialItemTableSO>("Configs/SpecialItemTable");

        if (eq == null || wp == null || ch == null || qu == null || at == null || sb == null
            || wt == null || af == null || dr == null || st == null || sp == null)
        {
            Debug.LogError("[Config] 缺少 SO 资产：请先执行菜单 Config/重新导入全部 (CSV → SO)");
            return;
        }

        Version = eq.version;
        ExportedAt = eq.exportedAt;

        Equipments = eq.items.ToDictionary(x => x.id);
        Weapons = wp.items.ToDictionary(x => x.id);
        Characters = ch.items.ToDictionary(x => x.id);
        Qualities = qu.items.ToDictionary(x => x.quality);
        ArmorTypes = at.items.ToDictionary(x => x.armorType);
        SlotBases = sb.items.ToDictionary(x => x.slot);
        WeaponTypes = wt.items.ToDictionary(x => x.weaponType);
        Affixes = af.items.ToDictionary(x => x.id);
        Statuses = st.items.ToDictionary(x => x.id);
        SpecialItems = sp.items.ToDictionary(x => x.id);

        DropTables = new Dictionary<string, List<DropDef>>();
        foreach (var d in dr.items)
        {
            List<DropDef> list;
            if (!DropTables.TryGetValue(d.tableId, out list))
            {
                list = new List<DropDef>();
                DropTables[d.tableId] = list;
            }
            list.Add(d);
        }

        IsLoaded = true;
        Debug.Log("[Config] " + Version + " loaded from SO: equip=" + Equipments.Count
            + ", weapon=" + Weapons.Count + ", character=" + Characters.Count
            + ", quality=" + Qualities.Count + ", dropTables=" + DropTables.Count
            + ", dropRows=" + dr.items.Count + ", status=" + Statuses.Count
            + ", specialItem=" + SpecialItems.Count);
    }

    public static bool TryGetDrops(string tableId, out List<DropDef> rows)
    {
        if (DropTables != null && tableId != null) return DropTables.TryGetValue(tableId, out rows);
        rows = null;
        return false;
    }

    public static List<DropDef> GetDrops(string tableId)
    {
        List<DropDef> rows;
        if (TryGetDrops(tableId, out rows)) return rows;
        return new List<DropDef>();
    }
}
