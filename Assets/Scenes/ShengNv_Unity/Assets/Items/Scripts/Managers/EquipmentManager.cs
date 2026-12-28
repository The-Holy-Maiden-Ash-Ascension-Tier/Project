using System;

namespace ShengNv.Items
{
    /// <summary>
    /// 装备管理器：持有 6 个装备槽（武器 / 头 / 胸 / 腿 / 靴 / 饰品），
    /// 负责「从背包穿上 / 卸回背包」并维护负重硬上限（背包 + 已穿戴 ≤ 60）。
    /// </summary>
    public class EquipmentManager : IGameManager
    {
        GameManager _root;
        readonly EquipmentSlots _slots = new EquipmentSlots();

        /// <summary>底层槽位（给 CharacterManager / 面板只读遍历用；修改请走本管理器方法）。</summary>
        public EquipmentSlots Slots { get { return _slots; } }

        /// <summary>任意槽位变化（穿上 / 卸下 / 替换 / 清空）时触发。</summary>
        public event Action Changed;

        public ItemInstance Get(EquipSlot slot) { return _slots.Get(slot); }
        public ItemInstance this[EquipSlot slot] { get { return _slots[slot]; } }

        public void Init(GameManager root)
        {
            _root = root;
            _slots.OnChanged += OnSlotsChanged;
        }

        public void Shutdown()
        {
            _slots.OnChanged -= OnSlotsChanged;
            Changed = null;
            _slots.Clear();
            _root = null;
        }

        void OnSlotsChanged()
        {
            var h = Changed;
            if (h != null) h();
        }

        /// <summary>已穿戴装备的总重量。</summary>
        public float TotalWeight
        {
            get
            {
                float w = 0f;
                for (int i = 0; i < EquipmentSlots.SlotCount; i++)
                {
                    var it = _slots[(EquipSlot)i];
                    if (it != null) w += ItemView.Weight(it.defId);
                }
                return w;
            }
        }

        /// <summary>背包 + 已穿戴的总重量（负重硬上限按这个算）。</summary>
        public float TotalWeightWithBag
        {
            get
            {
                float bag = _root != null && _root.Inventory != null ? _root.Inventory.TotalWeight : 0f;
                return bag + TotalWeight;
            }
        }

        /// <summary>
        /// 把背包第 stackIndex 堆里的 1 件装备上；原装备放回背包（同堆叠键会合并）。
        /// 穿装备只是把该件从背包挪进槽位、旧装备从槽位挪回背包：总负重（背包 + 已穿戴）不变，
        /// 所以只校验「当前总负重是否超上限」即可。放不回旧装备则整次失败、状态不变，返回 false。
        /// </summary>
        public bool EquipFromStack(int stackIndex)
        {
            if (_root == null || _root.Inventory == null) return false;
            var bag = _root.Inventory.Bag;
            if (stackIndex < 0 || stackIndex >= bag.Count) return false;

            var stack = bag.Stacks[stackIndex];
            EquipSlot slot = ItemView.SlotOf(stack.sample.defId);

            // 修正：新装备本来就在背包里、重量已计入总负重，不能再用「+ 新装备重量」重复加一遍
            //（旧写法 bag + equip − 旧装备 + 新装备 会把新装备算两次，导致总重略低于 60 时装备重武器被误判超重）。
            float total = bag.TotalWeight + TotalWeight;
            if (total > Inventory.DefaultMaxWeight + 0.0001f) return false;   // 当前总负重已超上限 → 拒绝

            var item = bag.TakeOne(stackIndex);
            if (item == null) return false;
            if (!_slots.Equip(item, bag))
            {
                bag.TryAdd(item);   // 放不回（超重）→ 还原
                return false;
            }
            return true;
        }

        /// <summary>卸下某槽，放回背包；放不回（超重）返回 false。</summary>
        public bool Unequip(EquipSlot slot)
        {
            if (_root == null || _root.Inventory == null) return false;
            return _slots.Unequip(slot, _root.Inventory.Bag);
        }

        /// <summary>直接写入某槽（初始化 / 读档 / 掉落展示用，不碰背包）。</summary>
        public void SetDirect(EquipSlot slot, ItemInstance item)
        {
            _slots.SetDirect(slot, item);
        }

        public void Clear()
        {
            _slots.Clear();
        }
    }
}
