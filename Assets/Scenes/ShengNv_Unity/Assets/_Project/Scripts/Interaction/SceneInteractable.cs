using UnityEngine;
using ShengNv.Core;
using ShengNv.Data;

namespace ShengNv.Interaction
{
    /// <summary>
    /// 通用交互点行为：内容来自 InteractableDef（数据），场景只放 Prefab 实例。
    /// requiredFlag 控制出现时机，setFlagOnInteract 在交互完成后推进剧情。
    /// </summary>
    public class SceneInteractable : MonoBehaviour
    {
        public InteractableDef def;

        int lineIndex;
        bool done;
        bool available = true;
        Transform player;

        void OnEnable()
        {
            GameSession.OnFlagSet += HandleFlag;
        }

        void OnDisable()
        {
            GameSession.OnFlagSet -= HandleFlag;
        }

        void Start()
        {
            if (def == null)
            {
                Debug.LogWarning("[SceneInteractable] 缺少 InteractableDef：" + name, this);
                return;
            }

            if (def.kind == InteractableKind.Pickup && !string.IsNullOrEmpty(def.id) && GameSession.Collected.Contains(def.id))
            {
                gameObject.SetActive(false);
                return;
            }
            RefreshAvailability();
        }

        void HandleFlag(string f)
        {
            RefreshAvailability();
        }

        void RefreshAvailability()
        {
            if (def == null) return;
            bool ok = string.IsNullOrEmpty(def.requiredFlag) || GameSession.HasFlag(def.requiredFlag);
            if (ok == available) return;
            available = ok;
            Renderer[] rends = GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < rends.Length; i++) rends[i].enabled = ok;
            Collider[] cols = GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < cols.Length; i++) cols[i].enabled = ok;
        }

        void Update()
        {
            if (def == null || !available) return;
            if (player == null)
            {
                GameObject go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) player = go.transform;
            }
            if (player == null) return;
            if (Vector3.Distance(player.position, transform.position) > def.interactRadius) return;

            Hud.SetPrompt(PromptText());
            if (Input.GetKeyDown(KeyCode.E)) Interact();
        }

        string PromptText()
        {
            switch (def.kind)
            {
                case InteractableKind.Pickup: return "[E] 拾取：" + def.displayName;
                case InteractableKind.NPC: return "[E] 交谈：" + def.displayName;
                default: return "[E] " + def.displayName;
            }
        }

        void Interact()
        {
            switch (def.kind)
            {
                case InteractableKind.Pickup:
                    if (!string.IsNullOrEmpty(def.id)) GameSession.Collected.Add(def.id);
                    Hud.Toast("已拾取：" + def.displayName);
                    if (!string.IsNullOrEmpty(def.setFlagOnInteract)) GameSession.SetFlag(def.setFlagOnInteract);
                    gameObject.SetActive(false);
                    break;

                case InteractableKind.NPC:
                case InteractableKind.BossPlaceholder:
                case InteractableKind.FinalChoice:
                    if (def.lines != null && def.lines.Length > 0)
                    {
                        int idx = Mathf.Min(lineIndex, def.lines.Length - 1);
                        Hud.ShowBanner(def.lines[idx], def.kind == InteractableKind.FinalChoice ? 9999f : 5f);
                        lineIndex++;
                        if (lineIndex >= def.lines.Length && !done)
                        {
                            done = true;
                            if (!string.IsNullOrEmpty(def.setFlagOnInteract)) GameSession.SetFlag(def.setFlagOnInteract);
                        }
                    }
                    else if (!string.IsNullOrEmpty(def.setFlagOnInteract))
                    {
                        GameSession.SetFlag(def.setFlagOnInteract);
                    }
                    break;
            }
        }
    }
}
