using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

// CSV → ScriptableObject 导入器（仅 Editor 可用）。
// 用法：菜单 Config/重新导入全部 (CSV → SO)。校验不通过时一个资产都不写，旧 SO 保持不变。
// 资产输出到 Assets/Resources/Configs/*.asset；已存在则原地清空 items 再填（不删除重建，保住 GUID）。

public static class ConfigImporter
{
    private const string CsvDir = "Assets/Configs/Csv";
    private const string OutDir = "Assets/Resources/Configs";

    [MenuItem("Config/重新导入全部 (CSV → SO)")]
    public static void ImportAll()
    {
        Run(true);
    }

    [MenuItem("Config/仅校验 CSV（不写资产）")]
    public static void ValidateOnly()
    {
        Run(false);
    }

    // 自动补齐：工程里还没有生成过 SO 资产、或资产是旧版字段/丢失脚本引用时，
    // 等编辑器空闲（非 Play、非编译）后自动导入一次；已是最新则什么都不做。
    [InitializeOnLoadMethod]
    private static void AutoImportIfMissing()
    {
        if (!AssetsNeedImport()) return;
        EditorApplication.update += AutoImportTick;
    }

    private static bool AssetsNeedImport()
    {
        string path = OutDir + "/EquipmentTable.asset";
        if (!File.Exists(path)) return true;
        try
        {
            string ch = File.Exists(OutDir + "/CharacterTable.asset") ? File.ReadAllText(OutDir + "/CharacterTable.asset", Encoding.UTF8) : "";
            if (ch.Contains("maxStamina") || ch.Contains("staminaRegen")) return true;
            // 任一资产丢失脚本引用（m_Script: {fileID: 0}）或数据为空（items: []）→ 需要重导自愈
            foreach (var name in TableNames)
            {
                string p = OutDir + "/" + name + ".asset";
                if (!File.Exists(p)) return true;
                string txt = File.ReadAllText(p, Encoding.UTF8);
                if (txt.Contains("m_Script: {fileID: 0}") || txt.Contains("items: []")) return true;
            }
        }
        catch { }
        return false;
    }

    private static readonly string[] TableNames =
    {
        "EquipmentTable", "WeaponTable", "CharacterTable", "QualityTable", "ArmorTypeTable", "SlotBaseTable",
        "WeaponTypeTable", "AffixTable", "DropTable", "StatusTable", "SpecialItemTable"
    };

    private static void AutoImportTick()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (Application.isPlaying) return;                 // 正在 Play 就先等着，退出 Play 后立即导入
        EditorApplication.update -= AutoImportTick;
        if (AssetsNeedImport()) ImportAll();
    }

    private static void Run(bool writeAssets)
    {
        var errors = new List<string>();
        if (!Directory.Exists(CsvDir))
        {
            Debug.LogError("[Config] 找不到 CSV 目录：" + CsvDir);
            return;
        }

        var equip = ConfigCsvParser.ReadFile<EquipmentDef>(Path.Combine(CsvDir, "EquipmentTable.csv"), errors);
        var weapon = ConfigCsvParser.ReadFile<WeaponDef>(Path.Combine(CsvDir, "WeaponTable.csv"), errors);
        var chars = ConfigCsvParser.ReadFile<CharacterDef>(Path.Combine(CsvDir, "CharacterTable.csv"), errors);
        var qualities = ConfigCsvParser.ReadFile<QualityDef>(Path.Combine(CsvDir, "QualityTable.csv"), errors);
        var armorTypes = ConfigCsvParser.ReadFile<ArmorTypeDef>(Path.Combine(CsvDir, "ArmorTypeTable.csv"), errors);
        var slotBases = ConfigCsvParser.ReadFile<SlotBaseDef>(Path.Combine(CsvDir, "SlotBaseTable.csv"), errors);
        var weaponTypes = ConfigCsvParser.ReadFile<WeaponTypeDef>(Path.Combine(CsvDir, "WeaponTypeTable.csv"), errors);
        var affixes = ConfigCsvParser.ReadFile<AffixDef>(Path.Combine(CsvDir, "AffixTable.csv"), errors);
        var drops = ConfigCsvParser.ReadFile<DropDef>(Path.Combine(CsvDir, "DropTable.csv"), errors);
        var statuses = ConfigCsvParser.ReadFile<StatusDef>(Path.Combine(CsvDir, "StatusTable.csv"), errors);
        var specials = ConfigCsvParser.ReadFile<SpecialItemDef>(Path.Combine(CsvDir, "SpecialItemTable.csv"), errors);

        if (errors.Count == 0)
        {
            Validate(equip, weapon, chars, qualities, armorTypes, slotBases, weaponTypes, affixes, drops, statuses, specials, errors);
        }

        if (errors.Count > 0)
        {
            foreach (var e in errors) Debug.LogError("[Config] " + e);
            Debug.LogError("[Config] 导入失败：共 " + errors.Count + " 个错误，"
                + (writeAssets ? "未写入任何 SO，旧资产保持不变。" : "仅校验，未写资产。"));
            return;
        }

        if (!writeAssets)
        {
            Debug.Log("[Config] CSV 校验通过：装备 " + equip.Count + "，武器 " + weapon.Count + "，角色 " + chars.Count
                + "，词条 " + affixes.Count + "，掉落 " + drops.Count + " 行，状态 " + statuses.Count
                + "，特殊物品 " + specials.Count + "。");
            return;
        }

        string ver, exportedAt;
        if (!ReadManifest(out ver, out exportedAt))
        {
            Debug.LogWarning("[Config] 未找到 manifest.json，version 记为 unknown");
        }

        EnsureFolder("Assets/Resources");
        EnsureFolder(OutDir);

        WriteTable<EquipmentTableSO, EquipmentDef>("EquipmentTable", ver, exportedAt, equip,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<WeaponTableSO, WeaponDef>("WeaponTable", ver, exportedAt, weapon,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<CharacterTableSO, CharacterDef>("CharacterTable", ver, exportedAt, chars,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<QualityTableSO, QualityDef>("QualityTable", ver, exportedAt, qualities,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<ArmorTypeTableSO, ArmorTypeDef>("ArmorTypeTable", ver, exportedAt, armorTypes,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<SlotBaseTableSO, SlotBaseDef>("SlotBaseTable", ver, exportedAt, slotBases,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<WeaponTypeTableSO, WeaponTypeDef>("WeaponTypeTable", ver, exportedAt, weaponTypes,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<AffixTableSO, AffixDef>("AffixTable", ver, exportedAt, affixes,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<DropTableSO, DropDef>("DropTable", ver, exportedAt, drops,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<StatusTableSO, StatusDef>("StatusTable", ver, exportedAt, statuses,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });
        WriteTable<SpecialItemTableSO, SpecialItemDef>("SpecialItemTable", ver, exportedAt, specials,
            (so, rows) => { so.items.Clear(); so.items.AddRange(rows); });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[Config] 导入完成 " + ver + "：装备 " + equip.Count + "，武器 " + weapon.Count
            + "，角色 " + chars.Count + "，品质 " + qualities.Count + "，护甲类型 " + armorTypes.Count
            + "，部位系数 " + slotBases.Count + "，武器类型 " + weaponTypes.Count + "，词条 " + affixes.Count
            + "，掉落 " + drops.Count + " 行/" + drops.Select(d => d.tableId).Distinct().Count() + " 表，状态 "
            + statuses.Count + "，特殊物品 " + specials.Count + " → " + OutDir);
    }

    // ───────────────────────── 写资产 ─────────────────────────

    private static void WriteTable<TSO, TDef>(string assetName, string version, string exportedAt,
        List<TDef> rows, Action<TSO, List<TDef>> fill) where TSO : ConfigTableSO
    {
        string path = OutDir + "/" + assetName + ".asset";
        // 资产丢失脚本引用（m_Script: {fileID: 0}）时 LoadAssetAtPath 仍会返回"缺脚本"的空对象，
        // 直接填数据也写不回正确的脚本 GUID —— 必须删掉重建（meta 会重新生成，资源按路径名加载不受影响）。
        bool brokenScript = false;
        if (File.Exists(path))
        {
            try { brokenScript = File.ReadAllText(path, Encoding.UTF8).Contains("m_Script: {fileID: 0}"); } catch { }
        }

        TSO so = brokenScript ? null : AssetDatabase.LoadAssetAtPath<TSO>(path);
        if (so == null)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            so = ScriptableObject.CreateInstance<TSO>();
            AssetDatabase.CreateAsset(so, path);
        }
        so.version = version;
        so.exportedAt = exportedAt;
        fill(so, rows);
        EditorUtility.SetDirty(so);
    }

    private static void EnsureFolder(string assetFolderPath)
    {
        if (AssetDatabase.IsValidFolder(assetFolderPath)) return;
        string parent = Path.GetDirectoryName(assetFolderPath).Replace('\\', '/');
        string leaf = Path.GetFileName(assetFolderPath);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, leaf);
    }

    private static bool ReadManifest(out string version, out string exportedAt)
    {
        version = "unknown";
        exportedAt = "";
        string path = Path.Combine(CsvDir, "manifest.json");
        if (!File.Exists(path)) return false;
        string json = File.ReadAllText(path, Encoding.UTF8);
        var mv = Regex.Match(json, "\"configVersion\"\\s*:\\s*\"([^\"]+)\"");
        if (mv.Success) version = mv.Groups[1].Value;
        var me = Regex.Match(json, "\"exportedAt\"\\s*:\\s*\"([^\"]+)\"");
        if (me.Success) exportedAt = me.Groups[1].Value;
        return true;
    }

    // ───────────────────────── 校验 ─────────────────────────

    private static void Validate(List<EquipmentDef> equip, List<WeaponDef> weapon, List<CharacterDef> chars,
        List<QualityDef> qualities, List<ArmorTypeDef> armorTypes, List<SlotBaseDef> slotBases,
        List<WeaponTypeDef> weaponTypes, List<AffixDef> affixes, List<DropDef> drops,
        List<StatusDef> statuses, List<SpecialItemDef> specials, List<string> errors)
    {
        // 1) 主键唯一
        CheckUnique(equip.Select(x => x.id), "装备表.id", errors);
        CheckUnique(weapon.Select(x => x.id), "武器表.id", errors);
        CheckUnique(qualities.Select(x => x.quality.ToString()), "品质表.quality", errors);
        CheckUnique(armorTypes.Select(x => x.armorType.ToString()), "护甲类型表.armorType", errors);
        CheckUnique(slotBases.Select(x => x.slot.ToString()), "部位系数表.slot", errors);
        CheckUnique(weaponTypes.Select(x => x.weaponType.ToString()), "武器类型表.weaponType", errors);
        CheckUnique(affixes.Select(x => x.id), "词条表.id", errors);
        CheckUnique(statuses.Select(x => x.id), "状态表.id", errors);
        CheckUnique(specials.Select(x => x.id), "特殊物品表.id", errors);

        var equipIds = new HashSet<string>(equip.Select(x => x.id));
        var weaponIds = new HashSet<string>(weapon.Select(x => x.id));
        var specialIds = new HashSet<string>(specials.Select(x => x.id));
        foreach (var id in equipIds.Where(weaponIds.Contains)) errors.Add("[id 冲突] 装备表与武器表重复：" + id);
        foreach (var id in specialIds.Where(equipIds.Contains).Concat(specialIds.Where(weaponIds.Contains)))
            errors.Add("[id 冲突] 特殊物品表与装备/武器表重复：" + id);

        // 2) 维度表齐全
        foreach (Quality q in Enum.GetValues(typeof(Quality)))
            if (!qualities.Any(x => x.quality == q)) errors.Add("[品质表] 缺少品质：" + q);
        foreach (ArmorType t in Enum.GetValues(typeof(ArmorType)))
            if (!armorTypes.Any(x => x.armorType == t)) errors.Add("[护甲类型表] 缺少甲类：" + t);
        foreach (SlotType t in Enum.GetValues(typeof(SlotType)))
            if (!slotBases.Any(x => x.slot == t)) errors.Add("[部位系数表] 缺少部位：" + t);
        foreach (WeaponType t in Enum.GetValues(typeof(WeaponType)))
            if (!weaponTypes.Any(x => x.weaponType == t)) errors.Add("[武器类型表] 缺少武器类型：" + t);

        var levels = new HashSet<int>();
        foreach (var q in qualities)
        {
            if (q.gearLevel < 1 || q.gearLevel > 5 || !levels.Add(q.gearLevel))
                errors.Add("[品质表] " + q.quality + " 的 gearLevel=" + q.gearLevel + " 非法或重复（应为 1–5 且唯一）");
            if (q.statFactor <= 0f) errors.Add("[品质表] " + q.quality + "：statFactor 必须 > 0");
        }

        // 3) 装备表
        foreach (var e in equip)
        {
            if (string.IsNullOrEmpty(e.id)) errors.Add("[装备表] 存在空 id");
            if (e.baseDefense < 0f || e.baseHp < 0 || e.baseAttack < 0f || e.baseCritRate < 0f || e.baseCritDmg < 0f || e.weight < 0f || e.sellPrice < 0)
                errors.Add("[装备表] " + e.id + "：数值不能为负");
            if (e.slot == SlotType.Accessory && e.armorType != ArmorType.None)
                errors.Add("[装备表] " + e.id + "：饰品（Accessory）的 armorType 应为 None");
            if (e.slot != SlotType.Accessory && e.armorType == ArmorType.None)
                errors.Add("[装备表] " + e.id + "：非饰品不能使用 armorType=None");
        }

        // 4) 武器表
        foreach (var w in weapon)
        {
            if (string.IsNullOrEmpty(w.id)) errors.Add("[武器表] 存在空 id");
            WeaponTypeDef wt;
            if (!weaponTypes.Any(x => x.weaponType == w.weaponType))
                errors.Add("[武器表] " + w.id + "：weaponType=" + w.weaponType + " 在武器类型表不存在");
            else
            {
                wt = weaponTypes.First(x => x.weaponType == w.weaponType);
                if (wt.handType != w.handType)
                    errors.Add("[武器表] " + w.id + "：handType=" + w.handType + " 与武器类型表(" + wt.handType + ")不一致");
            }
            if (w.baseDamage <= 0f) errors.Add("[武器表] " + w.id + "：baseDamage 必须 > 0");
            if (w.attackSpeed <= 0f) errors.Add("[武器表] " + w.id + "：attackSpeed 必须 > 0");
            if (w.weight < 0f || w.armorPen < 0f || w.stagger < 0f || w.critRateBonus < 0f || w.sellPrice < 0)
                errors.Add("[武器表] " + w.id + "：数值不能为负");
            if (!string.IsNullOrEmpty(w.passiveId) && w.passiveId != "-" && !statuses.Any(s => s.id == w.passiveId))
                errors.Add("[武器表] " + w.id + "：passiveId=" + w.passiveId + " 在状态表不存在（无被动请写 -）");
        }

        // 5) 角色基础属性表
        var dropTableIds = new HashSet<string>(drops.Select(d => d.tableId));
        foreach (var c in chars)
        {
            if (string.IsNullOrEmpty(c.id)) errors.Add("[角色基础属性表] 存在空 id");
            if (c.maxHp <= 0f) errors.Add("[角色基础属性表] " + c.id + "：maxHp 必须 > 0");
            if (c.kind == UnitKind.Player)
            {
                if (!string.IsNullOrEmpty(c.dropTableId)) errors.Add("[角色基础属性表] " + c.id + "（Player）：dropTableId 应为空");
                if (c.tier != "-") errors.Add("[角色基础属性表] " + c.id + "（Player）：tier 应为 \"-\"");
            }
            else
            {
                if (c.tier != "Normal" && c.tier != "Elite" && c.tier != "Boss")
                    errors.Add("[角色基础属性表] " + c.id + "：tier=\"" + c.tier + "\" 非法（Normal / Elite / Boss）");
                if (string.IsNullOrEmpty(c.dropTableId)) errors.Add("[角色基础属性表] " + c.id + "：dropTableId 必填");
                else if (!dropTableIds.Contains(c.dropTableId))
                    errors.Add("[角色基础属性表] " + c.id + "：dropTableId=" + c.dropTableId + " 在掉落表不存在");
            }
        }

        // 6) 词条表
        foreach (var a in affixes)
        {
            if (a.minValue > a.maxValue) errors.Add("[词条表] " + a.id + "：minValue > maxValue");
            if (a.mode == AffixMode.Percent && a.maxValue > 1f)
                errors.Add("[词条表] " + a.id + "：Percent 词条请写小数（0.05 = 5%），当前 maxValue=" + a.maxValue.ToString(CultureInfo.InvariantCulture));
            if (!string.IsNullOrEmpty(a.allowedSlots) && a.allowedSlots != "Any")
            {
                foreach (var tk in a.allowedSlots.Split('|'))
                {
                    if (tk == "Any" || tk == "Weapon") continue;
                    SlotType st;
                    if (!Enum.TryParse(tk, true, out st) || !Enum.IsDefined(typeof(SlotType), st))
                        errors.Add("[词条表] " + a.id + "：allowedSlots 出现未知部位 \"" + tk + "\"");
                }
            }
        }

        // 7) 掉落表
        foreach (var g in drops.GroupBy(d => d.tableId))
        {
            string tid = g.Key;
            var rows = g.ToList();
            if (string.IsNullOrEmpty(tid)) { errors.Add("[掉落表] 存在空 tableId"); continue; }

            var modes = rows.Select(r => r.dropMode).Distinct().ToList();
            if (modes.Count > 1) errors.Add("[掉落表] " + tid + "：同一张表混用了 dropMode");
            var chances = rows.Select(r => r.chance).Distinct().ToList();
            if (chances.Count > 1) errors.Add("[掉落表] " + tid + "：chance 必须全表一致，当前有 " + chances.Count + " 个不同值");
            if (rows[0].chance <= 0f || rows[0].chance > 1f)
                errors.Add("[掉落表] " + tid + "：chance=" + rows[0].chance.ToString(CultureInfo.InvariantCulture) + " 应在 (0,1] 内");

            var seenItems = new HashSet<string>();
            foreach (var r in rows)
            {
                if (!seenItems.Add(r.itemId)) errors.Add("[掉落表] " + tid + "：itemId 重复 " + r.itemId);
                if (!equipIds.Contains(r.itemId) && !weaponIds.Contains(r.itemId))
                    errors.Add("[掉落表] " + tid + "：itemId=" + r.itemId + " 在装备表/武器表都不存在");
                if (r.dropMode == DropMode.Weighted && r.weight <= 0)
                    errors.Add("[掉落表] " + tid + "：Weighted 行 weight 必须 > 0（" + r.itemId + "）");
                if (r.dropMode == DropMode.Guaranteed && r.weight != 1)
                    errors.Add("[掉落表] " + tid + "：Guaranteed 行 weight 请填 1（" + r.itemId + " 当前 " + r.weight + "）");
            }
            if (modes.Count == 1 && modes[0] == DropMode.Weighted && rows.Sum(r => (long)r.weight) <= 0)
                errors.Add("[掉落表] " + tid + "：Weighted 表权重合计必须 > 0");
        }

        // 8) 状态表
        foreach (var s in statuses)
        {
            if (s.duration < 0f) errors.Add("[状态表] " + s.id + "：duration 不能为负");
            if (s.maxStacks < 1) errors.Add("[状态表] " + s.id + "：maxStacks 必须 ≥ 1");
        }
    }

    private static void CheckUnique(IEnumerable<string> keys, string name, List<string> errors)
    {
        var seen = new HashSet<string>();
        foreach (var k in keys)
        {
            if (string.IsNullOrEmpty(k)) { errors.Add("[" + name + "] 存在空值"); continue; }
            if (!seen.Add(k)) errors.Add("[" + name + "] 重复：" + k);
        }
    }
}
