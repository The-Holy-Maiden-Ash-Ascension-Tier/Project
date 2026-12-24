using System;

// 配置表行数据类 —— 字段名必须与 CSV 表头一字不差（ConfigCsvParser 按字段名映射）。
// 枚举值在 CSV 里写英文代码；品质规则见 QualityTable.csv。

public enum SlotType { Head, Chest, Legs, Boots, Accessory }
public enum ArmorType { Cloth, Leather, Mail, Plate, None }
public enum Quality { Common, Fine, Rare, Epic, Legendary }
public enum WeaponType { Sword, Axe, Hammer, Bow, Crossbow }
public enum HandType { OneHand, TwoHand }
public enum UnitKind { Player, Mob, Boss }
public enum AffixStat { Attack, MaxHp, Defense, CritRate, CritDamage, MoveSpeed, LifeSteal }
public enum AffixMode { Flat, Percent }
public enum DropMode { Weighted, Guaranteed }
public enum StatusKind { Buff, Debuff, Control }
public enum StackRule { Refresh, Stack, Independent }
public enum ControlFlag { None, Stun, Slow }

/// <summary>装备/饰品基础定义（EquipmentTable.csv，85 行）。武器不在这张表，见 WeaponDef。</summary>
[Serializable]
public class EquipmentDef
{
    public string id;
    public string name;
    public SlotType slot;
    public ArmorType armorType;
    public Quality quality;
    public string setID;          // 预留：套装，7 天版为空
    public float baseDefense;
    public int baseHp;
    public float baseAttack;      // 饰品用；防具为 0
    public float baseCritRate;    // 0.02 = 2%
    public float baseCritDmg;     // 0.05 = +5%（加算到暴击伤害）
    public float weight;
    public int sockets;           // 预留：镶嵌孔
    public int sellPrice;
    public string iconPath;       // 预留
    public string prefabPath;     // 预留
}

/// <summary>武器定义（WeaponTable.csv，25 行 = 5 类 × 5 品质）。</summary>
[Serializable]
public class WeaponDef
{
    public string id;
    public string name;
    public WeaponType weaponType;
    public HandType handType;
    public Quality quality;
    public float baseDamage;
    public float attackSpeed;     // 次/秒
    public float range;
    public float combo1, combo2, combo3;
    public float weight;
    public float critRateBonus;   // 0.05 = +5%
    public float armorPen;        // 0.10 = 破甲 10%
    public float stagger;         // 削韧值
    public string passiveId;      // "-" 表示无被动；否则对应 StatusTable.id
    public int sellPrice;
    public string iconPath;
    public string prefabPath;
}

/// <summary>角色/敌人基础属性（CharacterTable.csv，11 行：主角 1 + 小怪 6 + Boss 4）。只存基线，不含装备加成。</summary>
[Serializable]
public class CharacterDef
{
    public string id;
    public string name;
    public UnitKind kind;
    public string chapter;        // 主角 / 地狱 / 人间 / 天界
    public float maxHp;
    public float attack;
    public float defense;
    public float critRate;        // 0.05 = 5%
    public float critDmg;         // 1.5 = 150%
    public float moveSpeed;       // 固定值，仅作读表常量，不展示、不参与加成
    public float staggerResist;   // 韧性
    public string note;
    public string tier;           // "-" / Normal / Elite / Boss
    public string dropTableId;    // 指向 DropTable.tableId；主角为空
}

/// <summary>品质档位规则（QualityTable.csv，5 行）。gearLevel 即「装备等级」1–5。</summary>
[Serializable]
public class QualityDef
{
    public Quality quality;
    public string name;
    public float statFactor;
    public int affixCount;
    public int enhanceMax;
    public int socketMax;
    public float priceFactor;
    public int gearLevel;
}

/// <summary>护甲类型系数（ArmorTypeTable.csv，5 行：布/皮/锁/板 + 饰品用的 None）。</summary>
[Serializable]
public class ArmorTypeDef
{
    public ArmorType armorType;
    public string name;
    public float defenseFactor;
    public float weightFactor;
    public string note;
}

/// <summary>部位基数（SlotBaseTable.csv，5 行）。</summary>
[Serializable]
public class SlotBaseDef
{
    public SlotType slot;
    public string name;
    public float defBase;
    public int hpBase;
    public float weightBase;
    public int priceBase;
    public string note;
}

/// <summary>武器类型基数（WeaponTypeTable.csv，5 行：长剑/战斧/战锤/长弓/十字弩）。</summary>
[Serializable]
public class WeaponTypeDef
{
    public WeaponType weaponType;
    public string name;
    public HandType handType;
    public float baseDamage;
    public float attackSpeed;
    public float range;
    public float combo1, combo2, combo3;
    public float weight;
    public float critRateBonus;
    public float armorPen;
    public float stagger;
    public string passiveId;
    public int priceBase;
}

/// <summary>随机词条池（AffixTable.csv，8 条）。</summary>
[Serializable]
public class AffixDef
{
    public string id;
    public string name;
    public AffixStat stat;
    public AffixMode mode;
    public float minValue;
    public float maxValue;
    public string allowedSlots;   // "Any" 或竖线分隔：Head|Chest|Legs|Boots / Weapon|Accessory …
}

/// <summary>掉落表（DropTable.csv，113 行）。按 tableId 分组使用。</summary>
[Serializable]
public class DropDef
{
    public string tableId;
    public float chance;          // 表级触发概率，每行重复；0.2 = 20%，1.0 = 必掉
    public string itemId;         // EquipmentTable.id 或 WeaponTable.id
    public int weight;
    public DropMode dropMode;     // Weighted：按 weight 抽 1 件；Guaranteed：本表每行发 1 件
}

/// <summary>增益/减益状态（StatusTable.csv，2 行）。</summary>
[Serializable]
public class StatusDef
{
    public string id;
    public string name;
    public StatusKind kind;
    public float duration;
    public float tickInterval;
    public float valuePerTick;
    public int maxStacks;
    public StackRule stackRule;
    public ControlFlag controlFlag;
    public string note;
}

/// <summary>剧情/收集类独特物品（SpecialItemTable.csv，10 行）。全部为文本字段。</summary>
[Serializable]
public class SpecialItemDef
{
    public string id;
    public string name;
    public string type;
    public string chapter;
    public string obtain;
    public string location;
    public string enterCodex;
    public string summary;
    public string status;
}
