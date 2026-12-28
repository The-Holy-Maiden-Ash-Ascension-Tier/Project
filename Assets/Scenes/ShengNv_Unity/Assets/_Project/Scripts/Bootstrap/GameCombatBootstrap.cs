using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Player;
using ShengNv.Items;

namespace ShengNv
{
    /// <summary>
    /// 成员 C 的自动引导（入口占位）。旧灰盒场景没有挂本组件，因此用 RuntimeInitializeOnLoadMethod
    /// 在进入 Play 时自动补一个常驻引导对象；以后成员 A/D 把组件手工放入 Boot 场景也不会重复。
    /// 它只补齐成员 C 自己的服务，不改旧 UI、场景和成员 D 的绑定；autoAttachPlayerCombat 可关闭以纯手动配置。
    /// </summary>
    public class GameCombatBootstrap : MonoBehaviour
    {
        [Header("玩家战斗自动挂载（旧灰盒无战斗组件时使用）")]
        public bool autoAttachPlayerCombat = true;

        [Header("玩家灰盒属性占位（可被成员 B 的正式 Stats 替换）")]
        public float playerMaxHP = 120f;
        public float playerAttack = 16f;
        public float playerDefense = 4f;
        public float playerMaxStamina = 100f;
        [Tooltip("存在成员 B GameManager 时，玩家攻击/防御/生命/暴击/吸血从 CharacterManager.Stats 读取，覆盖上方灰盒值。")]
        public bool preferMemberBPlayerStats = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureAutoBootstrap()
        {
            if (FindObjectOfType<GameCombatBootstrap>() != null) return;
            GameObject go = new GameObject("GameCombatBootstrap (Auto)");
            go.AddComponent<GameCombatBootstrap>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            EnsureCombatServices();
            EnsurePersistentServices();

            if (GetComponent<PresentationSceneBinder>() == null)
                gameObject.AddComponent<PresentationSceneBinder>();

            bool createdFlow = false;
            if (GameFlowDirector.Instance == null)
            {
                GameObject flowObject = new GameObject("GameFlowDirector (Auto)");
                flowObject.AddComponent<GameFlowDirector>();
                createdFlow = true;
            }

            GameFlowBootBridge bridge = GetComponent<GameFlowBootBridge>();
            if (bridge == null) bridge = gameObject.AddComponent<GameFlowBootBridge>();
            bridge.flowDirector = GameFlowDirector.Instance;

            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;

            if (createdFlow && GameFlowDirector.Instance != null)
                GameFlowDirector.Instance.InitializeForActiveScene();

            EnsurePlayerCombatForActiveScene();
        }

        private void Start()
        {
            // If this component was placed in a scene before other Awakes finished, make one extra idempotent pass.
            EnsurePlayerCombatForActiveScene();
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureCombatServices();
            EnsurePlayerCombatForActiveScene();
        }

        private static void EnsureCombatServices()
        {
            if (CombatServices.PlayerPresentation == null)
                CombatServices.PlayerPresentation = new GreyboxCombatPresentation();
            if (CombatServices.Story == null)
                CombatServices.Story = new GreyboxStoryPresentation();
            if (CombatServices.UI == null)
                CombatServices.UI = new GreyboxUIPresenter();
            if (CombatServices.Calculator == null)
                CombatServices.Calculator = DefaultDamageCalculator.Instance;
        }

        private static void EnsurePersistentServices()
        {
            if (SaveCoordinator.Instance == null)
            {
                var go = new GameObject("SaveCoordinator");
                go.AddComponent<SaveCoordinator>();
            }

            if (SceneStateApplier.Instance == null)
            {
                var go = new GameObject("SceneStateApplier");
                go.AddComponent<SceneStateApplier>();
            }
        }

        private void EnsurePlayerCombatForActiveScene()
        {
            if (!autoAttachPlayerCombat) return;

            ThirdPersonController movement = FindObjectOfType<ThirdPersonController>();
            if (movement == null) return;
            GameObject player = movement.gameObject;

            CombatStats stats = player.GetComponent<CombatStats>();
            bool addedStats = false;
            if (stats == null)
            {
                stats = player.AddComponent<CombatStats>();
                stats.team = Team.Player;
                stats.maxHP = Mathf.Max(1f, playerMaxHP);
                stats.attack = Mathf.Max(0f, playerAttack);
                stats.defense = Mathf.Max(0f, playerDefense);
                stats.maxStamina = Mathf.Max(0f, playerMaxStamina);
                stats.ResetVitals();
                addedStats = true;
            }
            if (preferMemberBPlayerStats && GameManager.Instance != null)
                stats.BindToMemberBCharacterStats();

            PlayerCombatController combat = player.GetComponent<PlayerCombatController>();
            if (combat == null) combat = player.AddComponent<PlayerCombatController>();
            else combat.RebindServices();

            PlayerDamageReceiver receiver = player.GetComponent<PlayerDamageReceiver>();
            if (receiver == null)
            {
                receiver = player.AddComponent<PlayerDamageReceiver>();
                if (addedStats) receiver.BindRuntimeStats(stats);
            }

            if (player.GetComponent<PlayerDeathHandler>() == null)
                player.AddComponent<PlayerDeathHandler>();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }
    }
}
