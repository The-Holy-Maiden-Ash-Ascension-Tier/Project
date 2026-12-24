using UnityEngine;

namespace ShengNv.Data
{
    public enum InteractableKind
    {
        Pickup,          // 固定拾取物/文献
        NPC,             // 普通 NPC
        BossPlaceholder, // 灰盒 Boss 占位（按 E 模拟击败）
        FinalChoice      // 最终选择（焚天 / 止火）
    }

    /// <summary>
    /// 交互内容数据（ScriptableObject）：id、显示名、类型、台词、旗标条件与结果。
    /// 场景只负责摆放位置，Prefab 只负责外观与交互行为，内容全部落在本资产上。
    /// </summary>
    [CreateAssetMenu(menuName = "ShengNv/Interactable Def", fileName = "Item_New")]
    public class InteractableDef : ScriptableObject
    {
        public string id;
        public string displayName = "交互点";
        public InteractableKind kind = InteractableKind.Pickup;
        [TextArea(2, 6)] public string[] lines;
        public string requiredFlag = "";
        public string setFlagOnInteract = "";
        public float interactRadius = 3.2f;
    }
}
