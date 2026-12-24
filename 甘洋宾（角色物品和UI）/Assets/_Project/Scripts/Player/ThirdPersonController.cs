using UnityEngine;
using ShengNv.Core;

namespace ShengNv.Player
{
    /// <summary>
    /// 灰盒阶段的极简第三人称控制器：WASD 移动、鼠标视角、Shift 奔跑、空格跳跃、R 回检查点。
    /// 仅用于走通场景路线与触发交互，不替代正式的玩家控制/战斗系统。
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonController : MonoBehaviour
    {
        public float walkSpeed = 5f;
        public float runSpeed = 8f;
        public float turnSpeed = 12f;
        public float jumpSpeed = 6f;
        public float gravity = 20f;
        public float mouseSensitivity = 2.4f;
        public float cameraDistance = 6.5f;
        public float cameraHeight = 2.2f;
        public float minPitch = -15f;
        public float maxPitch = 70f;
        public Transform cameraTransform;
        public float spawnYaw = 0f;

        CharacterController cc;
        float yaw;
        float pitch = 8f;
        float vy;
        bool cursorLocked = true;

        void Start()
        {
            cc = GetComponent<CharacterController>();

            if (GameSession.HasSpawnOverride)
            {
                cc.enabled = false;
                transform.position = GameSession.SpawnPosition;
                transform.rotation = Quaternion.Euler(0f, GameSession.SpawnYaw, 0f);
                cc.enabled = true;
                GameSession.HasSpawnOverride = false;
            }

            GameSession.CheckpointPosition = transform.position;
            GameSession.CheckpointYaw = transform.eulerAngles.y;
            yaw = transform.eulerAngles.y;

            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            // 背包面板打开时：不响应移动/视角/快捷键（光标由背包面板接管）
            if (ShengNv.Items.GameManager.IsInventoryOpen) return;

            if (Input.GetKeyDown(KeyCode.Escape) && ShengNv.Items.GameManager.SuppressEscapeFrame != Time.frameCount)
            {
                cursorLocked = !cursorLocked;
                Cursor.lockState = cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
                Cursor.visible = !cursorLocked;
            }

            if (cursorLocked)
            {
                yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
                pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, minPitch, maxPitch);
            }

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Vector3 input = new Vector3(h, 0f, v);
            if (input.sqrMagnitude > 1f) input.Normalize();

            Quaternion yawRot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 move = yawRot * input;
            float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

            if (cc.isGrounded)
            {
                if (vy < 0f) vy = -2f;
                if (Input.GetKeyDown(KeyCode.Space)) vy = jumpSpeed;
            }
            vy -= gravity * Time.deltaTime;

            cc.Move((move * speed + Vector3.up * vy) * Time.deltaTime);

            if (move.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(move);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
            }

            if (transform.position.y < -25f) Respawn();
            if (Input.GetKeyDown(KeyCode.R)) Respawn();
        }

        void LateUpdate()
        {
            if (cameraTransform == null) return;
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            cameraTransform.position = transform.position + Vector3.up * cameraHeight + rot * new Vector3(0f, 0f, -cameraDistance);
            cameraTransform.rotation = Quaternion.LookRotation((transform.position + Vector3.up * 1.5f) - cameraTransform.position);
        }

        public void Respawn()
        {
            cc.enabled = false;
            transform.position = GameSession.CheckpointPosition;
            transform.rotation = Quaternion.Euler(0f, GameSession.CheckpointYaw, 0f);
            cc.enabled = true;
            vy = 0f;
            yaw = GameSession.CheckpointYaw;
            Hud.Toast("从检查点重来");
        }
    }
}
