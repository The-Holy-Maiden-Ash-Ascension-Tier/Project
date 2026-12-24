using System;
using System.Collections.Generic;

namespace ShengNv.Items
{
    /// <summary>
    /// 背包管理器：持有 Inventory（列表 + 堆叠 + 负重），对外暴露操作与 Changed 事件。
    /// 外部（UI / 掉落 / 商店）只调这里的方法，不直接改 Inventory 内部。
    /// </summary>
    public class InventoryManager : IGameManager
    {
        GameManager _root;
        readonly Inventory _bag = new Inventory();

        /// <summary>底层数据（给 EquipmentManager / 面板只读遍历用；修改请走本管理器方法）。</summary>
        public Inventory Bag { get { return _bag; } }

        public float MaxWeight { get { return _bag.MaxWeight; } }
        public float TotalWeight { get { return _bag.TotalWeight; } }
        public int StackCount { get { return _bag.Count; } }
        public IReadOnlyList<ItemStack> Stacks { get { return _bag.Stacks; } }

        /// <summary>背包内容变化（放入 / 取出 / 丢弃 / 清空）时触发。</summary>
        public event Action Changed;

        public int ItemCount
        {
            get
            {
                int n = 0;
                var stacks = _bag.Stacks;
                for (int i = 0; i < stacks.Count; i++) n += stacks[i].count;
                return n;
            }
        }

        public void Init(GameManager root)
        {
            _root = root;
            _bag.OnChanged += OnBagChanged;
        }

        public void Shutdown()
        {
            _bag.OnChanged -= OnBagChanged;
            Changed = null;
            _bag.Clear();
            _root = null;
        }

        void OnBagChanged()
        {
            var h = Changed;
            if (h != null) h();
        }

        /// <summary>放入一件；超重返回 false（不改任何状态、不留残留）；同堆叠键的会合并。ignoreWeight=true 时无视负重（仅演示/调试注入用）。</summary>
        public bool TryAdd(ItemInstance item, bool ignoreWeight = false)
        {
            return _bag.TryAdd(item, ignoreWeight);
        }

        /// <summary>从第 index 堆拿出 1 件（装备/丢弃用）；堆空则整行移除。</summary>
        public ItemInstance TakeOne(int index)
        {
            return _bag.TakeOne(index);
        }

        /// <summary>丢弃 1 件（同 TakeOne，语义化命名）。</summary>
        public bool Discard(int index)
        {
            return _bag.TakeOne(index) != null;
        }

        public void Clear()
        {
            _bag.Clear();
        }
    }
}
