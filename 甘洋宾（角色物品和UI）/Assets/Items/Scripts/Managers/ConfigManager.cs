using System.Collections.Generic;
using UnityEngine;

namespace ShengNv.Items
{
    /// <summary>
    /// 配置管理器：确保 11 张配置表（CSV → SO）已加载，并对外提供只读目录查询。
    /// 底层仍是 ConfigDb（Resources 加载的 SO），这里不复制数据、不缓存副本，只做初始化与门面。
    /// </summary>
    public class ConfigManager : IGameManager
    {
        public const string PlayerId = "player_saint";

        public bool IsReady { get; private set; }
        public string Version { get { return ConfigDb.IsLoaded ? ConfigDb.Version : "unknown"; } }

        public void Init(GameManager root)
        {
            if (!ConfigDb.IsLoaded) ConfigDb.Load();
            IsReady = ConfigDb.IsLoaded && ConfigDb.Characters != null && ConfigDb.Equipments != null && ConfigDb.Weapons != null;
            if (!IsReady)
                Debug.LogError("[Game] 配置加载失败：请确认 Assets/Resources/Configs 下 11 个 SO 已生成（菜单 Config/重新导入全部 (CSV → SO)）");
        }

        public void Shutdown()
        {
            IsReady = false;
        }

        /// <summary>主角基线（CharacterTable 的 player_saint）。</summary>
        public CharacterDef Player
        {
            get
            {
                CharacterDef c;
                return IsReady && ConfigDb.Characters.TryGetValue(PlayerId, out c) ? c : null;
            }
        }

        public bool TryGetEquip(string id, out EquipmentDef def)
        {
            if (IsReady && !string.IsNullOrEmpty(id)) return ConfigDb.Equipments.TryGetValue(id, out def);
            def = null;
            return false;
        }

        public bool TryGetWeapon(string id, out WeaponDef def)
        {
            if (IsReady && !string.IsNullOrEmpty(id)) return ConfigDb.Weapons.TryGetValue(id, out def);
            def = null;
            return false;
        }

        public bool TryGetQuality(Quality q, out QualityDef def)
        {
            if (IsReady) return ConfigDb.Qualities.TryGetValue(q, out def);
            def = null;
            return false;
        }

        public bool TryGetAffix(string id, out AffixDef def)
        {
            if (IsReady && !string.IsNullOrEmpty(id)) return ConfigDb.Affixes.TryGetValue(id, out def);
            def = null;
            return false;
        }

        public bool TryGetStatus(string id, out StatusDef def)
        {
            if (IsReady && !string.IsNullOrEmpty(id)) return ConfigDb.Statuses.TryGetValue(id, out def);
            def = null;
            return false;
        }

        /// <summary>词条池（只读遍历）。</summary>
        public IEnumerable<AffixDef> AllAffixes
        {
            get { return IsReady && ConfigDb.Affixes != null ? (IEnumerable<AffixDef>)ConfigDb.Affixes.Values : new AffixDef[0]; }
        }

        /// <summary>某张掉落表的全部行（保持 CSV 顺序）；不存在返回空表。</summary>
        public List<DropDef> GetDropTable(string tableId)
        {
            return IsReady ? ConfigDb.GetDrops(tableId) : new List<DropDef>();
        }

        /// <summary>角色/敌人一行（按 id）。</summary>
        public bool TryGetCharacter(string id, out CharacterDef def)
        {
            if (IsReady && !string.IsNullOrEmpty(id)) return ConfigDb.Characters.TryGetValue(id, out def);
            def = null;
            return false;
        }
    }
}
