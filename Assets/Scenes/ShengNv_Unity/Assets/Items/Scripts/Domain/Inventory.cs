using System;
using System.Collections.Generic;

namespace ShengNv.Items
{
    /// <summary>背包里的一“堆”：同一堆叠键的多件完全相同的装备。</summary>
    public class ItemStack
    {
        public ItemInstance sample;   // 代表实例（堆叠键相同的所有件完全一样）
        public int count;

        public string Key { get { return Inventory.StackKey(sample); } }
    }

    /// <summary>
    /// 列表式背包（参考《天国：拯救2》）：没有固定格子，只有负重上限 + 堆叠。
    /// 堆叠键 = defId + 强化等级 + 按 affixId 排序的词条（值保留 3 位小数）全同才叠。
    /// </summary>
    public class Inventory
    {
        public const float DefaultMaxWeight = 60f;
        public const int MaxStack = 99;

        readonly List<ItemStack> _stacks = new List<ItemStack>();

        public float MaxWeight = DefaultMaxWeight;
        public float TotalWeight { get; private set; }
        public event Action OnChanged;
        public IReadOnlyList<ItemStack> Stacks { get { return _stacks; } }
        public int Count { get { return _stacks.Count; } }

        public static string StackKey(ItemInstance it)
        {
            if (it == null) return "";
            var parts = new List<string>();
            if (it.affixes != null)
            {
                for (int i = 0; i < it.affixes.Count; i++)
                    parts.Add(it.affixes[i].affixId + ":" + (int)Math.Round(it.affixes[i].value * 1000.0));
            }
            parts.Sort(StringComparer.Ordinal);
            return it.defId + "|" + it.enhanceLevel + "|" + string.Join(",", parts.ToArray());
        }

        public bool CanCarry(float weight)
        {
            return TotalWeight + weight <= MaxWeight + 0.0001f;
        }

        /// <summary>放入一件：超重返回 false（不改任何状态、不留残留）；否则并入已有同类堆或新起一行。ignoreWeight=true 时无视负重上限（仅演示/调试注入用）。</summary>
        public bool TryAdd(ItemInstance item, bool ignoreWeight = false)
        {
            if (item == null) return false;
            float w = ItemView.Weight(item.defId);
            if (!ignoreWeight && !CanCarry(w)) return false;

            string key = StackKey(item);
            for (int i = 0; i < _stacks.Count; i++)
            {
                var s = _stacks[i];
                if (s.count < MaxStack && s.Key == key)
                {
                    s.count++;
                    TotalWeight += w;
                    Raise();
                    return true;
                }
            }
            _stacks.Add(new ItemStack { sample = item, count = 1 });
            TotalWeight += w;
            Raise();
            return true;
        }

        /// <summary>从某一堆拿 1 件出来（装备/丢弃用）；堆空则整行移除。索引非法返回 null。</summary>
        public ItemInstance TakeOne(int stackIndex)
        {
            if (stackIndex < 0 || stackIndex >= _stacks.Count) return null;
            var s = _stacks[stackIndex];
            var item = s.sample.Clone();
            s.count--;
            float w = ItemView.Weight(s.sample.defId);
            TotalWeight = Math.Max(0f, TotalWeight - w);
            if (s.count <= 0) _stacks.RemoveAt(stackIndex);
            Raise();
            return item;
        }

        public void Clear()
        {
            _stacks.Clear();
            TotalWeight = 0f;
            Raise();
        }

        void Raise()
        {
            var h = OnChanged;
            if (h != null) h();
        }
    }
}
