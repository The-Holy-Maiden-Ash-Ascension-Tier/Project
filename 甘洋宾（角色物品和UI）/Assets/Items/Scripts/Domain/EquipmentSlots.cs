using System;

namespace ShengNv.Items
{
    /// <summary>
    /// 6 个装备槽（武器 / 头 / 胸 / 腿 / 靴 / 饰品）。穿戴/卸下会改动背包并广播 OnChanged。
    /// </summary>
    public class EquipmentSlots
    {
        public const int SlotCount = 6;
        readonly ItemInstance[] _slots = new ItemInstance[SlotCount];

        public event Action OnChanged;

        public ItemInstance Get(EquipSlot slot) { return _slots[(int)slot]; }
        public ItemInstance this[EquipSlot slot] { get { return _slots[(int)slot]; } }

        /// <summary>
        /// 把 item 装到它对应的槽位；原来那件放回背包（同堆叠键会合并回原堆）。
        /// 放不回（超重）则整次操作失败、状态不变，返回 false。
        /// </summary>
        public bool Equip(ItemInstance item, Inventory bag)
        {
            if (item == null || bag == null) return false;
            EquipSlot slot = ItemView.SlotOf(item.defId);
            var old = _slots[(int)slot];
            if (old != null)
            {
                if (!bag.TryAdd(old)) return false;   // 旧装备放不回背包 → 拒绝
            }
            _slots[(int)slot] = item;
            Raise();
            return true;
        }

        /// <summary>卸下某槽：放回背包，失败（超重）则状态不变返回 false。</summary>
        public bool Unequip(EquipSlot slot, Inventory bag)
        {
            if (bag == null) return false;
            var old = _slots[(int)slot];
            if (old == null) return false;
            if (!bag.TryAdd(old)) return false;
            _slots[(int)slot] = null;
            Raise();
            return true;
        }

        /// <summary>直接写入某槽（初始化/读档用，不碰背包）。</summary>
        public void SetDirect(EquipSlot slot, ItemInstance item)
        {
            _slots[(int)slot] = item;
            Raise();
        }

        public void Clear()
        {
            for (int i = 0; i < SlotCount; i++) _slots[i] = null;
            Raise();
        }

        public ItemInstance CloneSlot(EquipSlot slot)
        {
            var it = _slots[(int)slot];
            return it != null ? it.Clone() : null;
        }

        void Raise()
        {
            var h = OnChanged;
            if (h != null) h();
        }
    }
}
