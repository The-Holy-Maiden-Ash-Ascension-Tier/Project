using UnityEngine;

namespace ShengNv.Items
{
    /// <summary>
    /// UI 管理器：统一创建 / 持有各个界面（目前是背包面板 InventoryPanel），
    /// 以后加 HUD、对话框、结算面板等也挂在这里，由根管理器统一生命周期。
    /// </summary>
    public class UIManager : IGameManager
    {
        GameManager _root;

        public InventoryPanel InventoryPanel { get; private set; }
        public bool IsInventoryOpen { get { return InventoryPanel != null && InventoryPanel.IsOpen; } }

        public void Init(GameManager root)
        {
            _root = root;
            var go = new GameObject("[InventoryPanel]");
            UnityEngine.Object.DontDestroyOnLoad(go);
            InventoryPanel = go.AddComponent<InventoryPanel>();
            InventoryPanel.Bind(root);
        }

        public void Shutdown()
        {
            if (InventoryPanel != null)
            {
                UnityEngine.Object.Destroy(InventoryPanel.gameObject);
                InventoryPanel = null;
            }
            _root = null;
        }
    }
}
