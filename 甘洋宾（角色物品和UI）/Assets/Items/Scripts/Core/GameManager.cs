using System.Collections.Generic;
using UnityEngine;

namespace ShengNv.Items
{
    /// <summary>
    /// 根管理器（Manager of Managers）：只负责创建、按序初始化、逆序销毁各子管理器，并把它们串起来。
    /// 子管理器：Config（配置）→ Items（物品工厂）→ Inventory（背包）→ Equipment（装备槽）→ Character（角色面板）→ UI（界面）。
    /// 业务代码只跟 GameManager 及其子管理器打交道，不直接持有 Inventory/EquipmentSlots 等状态对象。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public ConfigManager Config { get; private set; }
        public ItemManager Items { get; private set; }
        public InventoryManager Inventory { get; private set; }
        public EquipmentManager Equipment { get; private set; }
        public CharacterManager Character { get; private set; }
        public UIManager UI { get; private set; }

        readonly List<IGameManager> _managers = new List<IGameManager>();

        /// <summary>背包面板是否打开（角色控制器用）。</summary>
        public static bool IsInventoryOpen
        {
            get { return Instance != null && Instance.UI != null && Instance.UI.IsInventoryOpen; }
        }

        /// <summary>刚用 Esc 关闭面板的这一帧：角色控制器不要把这次 Esc 再当成“释放/锁定鼠标”。</summary>
        public static int SuppressEscapeFrame = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Bootstrap()
        {
            if (Instance != null) return;
            var go = new GameObject("[GameManager]");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<GameManager>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 先全部构造（子管理器 Init 时可通过 root 取到任意兄弟），再按依赖顺序 Init
            Config = new ConfigManager();
            Items = new ItemManager();
            Inventory = new InventoryManager();
            Equipment = new EquipmentManager();
            Character = new CharacterManager();
            UI = new UIManager();

            Register(Config);
            Register(Items);
            Register(Inventory);
            Register(Equipment);
            Register(Character);
            Register(UI);

            NewGame();
        }

        void Register(IGameManager m)
        {
            _managers.Add(m);
            m.Init(this);
        }

        void OnDestroy()
        {
            for (int i = _managers.Count - 1; i >= 0; i--)
            {
                try { _managers[i].Shutdown(); }
                catch (System.Exception e) { Debug.LogException(e); }
            }
            _managers.Clear();
            if (Instance == this) Instance = null;
        }

        /// <summary>
        /// 新游戏：清空背包/装备，发初始装备（初始武器 + 少量演示用示例装备），重算角色面板并重置界面选中态。
        /// 以后读档时也走这里：先 NewGame(false)，再按存档把装备/背包灌回去。
        /// </summary>
        public void NewGame(bool demoStarter = true)
        {
            if (Config == null || !Config.IsReady)
            {
                Debug.LogError("[Game] 配置未就绪，无法开始新游戏");
                return;
            }
            Inventory.Clear();
            Equipment.Clear();
            if (demoStarter) SeedStarterKit();
            Character.Recalculate();
            if (UI != null && UI.InventoryPanel != null) UI.InventoryPanel.OnNewGame();
        }

        static void SeedStarterKit()
        {
            var gm = Instance;
            var rng = new System.Random(20261224);
            // 开局武器：长剑·普通（穿上）
            gm.Equipment.SetDirect(EquipSlot.Weapon, gm.Items.Roll("wpn_sword_common", rng));
            // 演示用示例装备：同名普通装 ×2（可堆叠）、精良胸甲、稀有靴子、普通饰品、传说饰品（3 词条）。
            // 掉落/拾取接入后可删掉这一段。
            var kit = new[]
            {
                "itm_head_cloth_common", "itm_head_cloth_common",
                "itm_chest_leather_fine", "itm_boots_leather_rare",
                "itm_acc_common", "itm_acc_legendary"
            };
            for (int i = 0; i < kit.Length; i++)
                gm.Inventory.TryAdd(gm.Items.Roll(kit[i], rng));

            // 演示：全部武器（25 把）各 1 把进背包。合计约 85 重 > 60 负重上限，所以无视负重放入（负重条会显示超重）；
            // 正式版删掉这一段即可。
            foreach (var defId in ConfigDb.Weapons.Keys)
                gm.Inventory.TryAdd(gm.Items.Roll(defId, rng), true);
        }
    }
}
