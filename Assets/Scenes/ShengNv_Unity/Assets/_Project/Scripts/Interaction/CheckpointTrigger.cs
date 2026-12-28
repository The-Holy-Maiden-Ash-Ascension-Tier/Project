using UnityEngine;
using ShengNv.Core;

namespace ShengNv.Interaction
{
    /// <summary>
    /// 检查点触发器：进入区域自动记录重生点（灰盒阶段无手动存档）。
    /// 重生点属于关卡布局数据，直接序列化在场景中的触发点实例上。
    /// </summary>
    public class CheckpointTrigger : MonoBehaviour
    {
        public string checkpointId = "checkpoint";
        public Vector3 respawnPosition = new Vector3(0f, 0.1f, 0f);
        public float respawnYaw = 0f;

        void OnTriggerEnter(Collider other)
        {
            if (other == null || !other.CompareTag("Player")) return;
            GameSession.CheckpointPosition = respawnPosition;
            GameSession.CheckpointYaw = respawnYaw;
            Hud.Toast("检查点已记录：" + checkpointId);
        }
    }
}
