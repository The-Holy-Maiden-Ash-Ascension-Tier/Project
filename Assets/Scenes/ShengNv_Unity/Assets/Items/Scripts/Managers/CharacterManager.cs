using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShengNv.Items
{
    /// <summary>
    /// 角色管理器：主角基线（CharacterTable.player_saint）+ 最终面板（TotalStats）。
    /// 监听背包/装备变化 → 一律整体重算（StatCalculator），绝不增减；面板/战斗组读 Stats 或订阅 StatsChanged。
    /// </summary>
    public class CharacterManager : IGameManager
    {
        GameManager _root;

        /// <summary>主角基线（只读配置行）。</summary>
        public CharacterDef BaseDef { get; private set; }

        /// <summary>最终面板：基线 + 已穿戴装备/武器/饰品 + 词条。</summary>
        public TotalStats Stats { get; private set; }

        /// <summary>面板任何一项变化时触发。</summary>
        public event Action StatsChanged;

        public void Init(GameManager root)
        {
            _root = root;
            BaseDef = root.Config != null ? root.Config.Player : null;
            if (BaseDef == null)
            {
                Debug.LogError("[Game] 角色表缺少 player_saint，CharacterManager 无法初始化");
                return;
            }
            if (_root.Inventory != null) _root.Inventory.Changed += Recalculate;
            if (_root.Equipment != null) _root.Equipment.Changed += Recalculate;
            Recalculate();
        }

        public void Shutdown()
        {
            if (_root != null)
            {
                if (_root.Inventory != null) _root.Inventory.Changed -= Recalculate;
                if (_root.Equipment != null) _root.Equipment.Changed -= Recalculate;
            }
            StatsChanged = null;
            Stats = null;
            BaseDef = null;
            _root = null;
        }

        /// <summary>唯一重算入口：任何穿脱 / 替换 / 新游戏 / 读档 / 状态变化后都调这里。</summary>
        public void Recalculate()
        {
            if (_root == null || BaseDef == null || _root.Equipment == null) return;
            Stats = StatCalculator.Calculate(BaseDef, _root.Equipment.Slots);
            var h = StatsChanged;
            if (h != null) h();
        }

        /// <summary>假设把 candidate 装到 slot 后，相对当前 Stats 的逐项差值（只返回变化了的项）。</summary>
        public List<StatDiff> PreviewEquipDiff(EquipSlot slot, ItemInstance candidate)
        {
            if (_root == null || BaseDef == null || Stats == null || _root.Equipment == null)
                return new List<StatDiff>();
            TotalStats preview = StatCalculator.CalculatePreview(BaseDef, _root.Equipment.Slots, slot, candidate);
            return StatCalculator.Diff(Stats, preview);
        }
    }
}
