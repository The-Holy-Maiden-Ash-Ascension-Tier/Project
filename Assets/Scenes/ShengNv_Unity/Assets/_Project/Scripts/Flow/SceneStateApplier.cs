using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Core;
using ShengNv.Data;
using ShengNv.Interaction;

namespace ShengNv
{
    // 读档/重载后：已收集拾取物、已击败 Boss 占位自动隐藏/禁用
    public class SceneStateApplier : MonoBehaviour
    {
        public static SceneStateApplier Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StartCoroutine(ApplyNextFrame());
        }

        private IEnumerator ApplyNextFrame()
        {
            yield return null;
            Apply();
        }

        private void Apply()
        {
            SceneInteractable[] all = FindObjectsOfType<SceneInteractable>(true);

            foreach (var interactable in all)
            {
                if (interactable == null) continue;

                InteractableDef def = interactable.def;
                if (def == null) continue;

                bool isPickup = def.kind.ToString() == "Pickup";
                if (isPickup && GameSessionPersistence.HasCollected(def.id))
                {
                    interactable.gameObject.SetActive(false);
                    continue;
                }

                string flag = def.setFlagOnInteract;
                if (IsBossFlag(flag) && GameSession.HasFlag(flag))
                {
                    interactable.gameObject.SetActive(false);
                }
            }
        }

        private bool IsBossFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return false;

            return flag == FlagIds.BossGuardian
                || flag == FlagIds.BossBishop
                || flag == FlagIds.BossSaint
                || flag == FlagIds.BossAngel;
        }
    }
}
