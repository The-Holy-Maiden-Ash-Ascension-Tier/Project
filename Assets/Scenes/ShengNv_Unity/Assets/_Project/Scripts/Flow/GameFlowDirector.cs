using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Core;
using ShengNv.Data;

namespace ShengNv
{
    public enum CampaignStage
    {
        Unknown = 0,
        Boot = 1,
        Hell = 2,
        Mortal = 3,
        Celestial = 4,
        Ended = 5
    }

    /// <summary>
    /// 成员 C 的主线流程/任务状态机：地狱 → 人间 → 天界，固定三关与双结局。
    /// 场景切换、存档恢复、任务目标读取都收口在本类；不直接操作其他成员的 UI 或数据资产。
    /// 场景持久化对象可直接挂本组件并填写 LevelDef；没有手工挂载时由 GameCombatBootstrap 自动创建，
    /// 此时使用下面的 fallback 场景名/出生点（可按项目调整）。
    /// </summary>
    public class GameFlowDirector : MonoBehaviour
    {
        public static GameFlowDirector Instance { get; private set; }

        [Header("关卡定义（可留空，使用下方占位回退）")]
        public LevelDef hellLevelDef;
        public LevelDef mortalLevelDef;
        public LevelDef celestialLevelDef;

        [Header("占位场景名（与当前工程 Assets/_Project/Scenes 一致）")]
        public string bootSceneName = "Boot";
        public string hellSceneName = "01_Hell";
        public string mortalSceneName = "02_Mortal";
        public string celestialSceneName = "03_Celestial";

        [Header("占位出生点（仅未指定 LevelDef 时使用）")]
        public Vector3 hellFallbackSpawn = new Vector3(0f, 0.1f, -13f);
        public Vector3 mortalFallbackSpawn = new Vector3(0f, 0.1f, 8f);
        public Vector3 celestialFallbackSpawn = new Vector3(0f, 0.1f, 3f);

        [Header("任务判定")]
        [Min(0.05f)] public float progressPollInterval = 0.25f;
        [Tooltip("旗标变化时立刻重新判定任务/结局；关闭后仍会按 progressPollInterval 轮询。")]
        public bool reactToFlagChanges = true;

        public CampaignStage CurrentStage { get; private set; } = CampaignStage.Boot;
        public string CurrentSceneName { get; private set; } = "";
        public string SelectedEndingFlag { get; private set; } = "";
        public string CurrentObjectiveText { get; private set; } = "";
        public int RetryCount { get; private set; }
        public bool IsSessionActive { get; private set; }

        public event Action<CampaignStage> StageChanged;
        public event Action<string> ObjectiveChanged;

        private float pollTimer;
        private bool restoring;
        private bool evaluating;
        private bool endingChoiceNotified;
        private string endingNotified = "";
        private bool sawBootScene;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            EnsureSessionSubscription();
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            GameSession.OnFlagSet -= OnSessionFlagChanged;
            Instance = null;
        }

        private void EnsureSessionSubscription()
        {
            GameSession.OnFlagSet -= OnSessionFlagChanged;
            GameSession.OnFlagSet += OnSessionFlagChanged;
        }

        private void OnSessionFlagChanged(string flag)
        {
            if (!reactToFlagChanges || restoring || !IsSessionActive) return;
            EvaluateProgress();
        }

        private void Update()
        {
            if (!IsSessionActive) return;
            pollTimer -= Time.unscaledDeltaTime;
            if (pollTimer > 0f) return;
            pollTimer = Mathf.Max(0.05f, progressPollInterval);
            EvaluateProgress();
        }

        /// <summary>供自动引导器在运行时创建本组件后补齐当前场景状态。</summary>
        public void InitializeForActiveScene()
        {
            ProcessLoadedScene(SceneManager.GetActiveScene());
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ProcessLoadedScene(scene);
        }

        private void ProcessLoadedScene(Scene scene)
        {
            if (!scene.IsValid()) return;
            CurrentSceneName = scene.name;
            CampaignStage stage = StageFromScene(scene.name);
            pollTimer = Mathf.Max(0.05f, progressPollInterval);

            if (stage == CampaignStage.Boot || stage == CampaignStage.Unknown)
            {
                if (stage == CampaignStage.Boot) sawBootScene = true;
                IsSessionActive = false;
                SetStage(stage);
                endingChoiceNotified = false;
                SaveCoordinator.Instance?.Deactivate();
                RefreshObjective();
                return;
            }

            // 兼容旧 BootMenu 直接 SceneManager.LoadScene(startLevel) 的启动方式：
            // 首次进入任意玩法场景时自动把会话标记为激活并重新订阅旗标。
            bool freshFromBoot = sawBootScene && !IsSessionActive;
            sawBootScene = false;
            if (freshFromBoot)
            {
                // 旧 BootMenu 只调用 GameSession.ResetForNewGame；这里补齐成员 B 新游戏初始化与旧存档清理。
                PlayerItemsPersistence.StartNewGame();
                SaveService.Delete();
            }
            IsSessionActive = true;
            SetStage(stage);
            endingChoiceNotified = false;
            EnsureSessionSubscription();
            StartCoroutine(ActivateSaveAfterSceneStarts());
            EvaluateProgress();
        }

        private IEnumerator ActivateSaveAfterSceneStarts()
        {
            // Wait until ThirdPersonController.Start has consumed spawn override and refreshed checkpoint.
            yield return null;
            if (IsSessionActive && CurrentStage != CampaignStage.Boot && CurrentStage != CampaignStage.Unknown)
                SaveCoordinator.Instance?.Activate();
        }

        private void SetStage(CampaignStage stage)
        {
            if (CurrentStage == stage) return;
            CurrentStage = stage;
            StageChanged?.Invoke(stage);
        }

        public CampaignStage StageFromScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return CampaignStage.Unknown;
            if (sceneName == bootSceneName ||
                (hellLevelDef == null && mortalLevelDef == null && celestialLevelDef == null && sceneName == "Boot"))
                return CampaignStage.Boot;

            if (sceneName == hellSceneName || (hellLevelDef != null && sceneName == hellLevelDef.sceneName))
                return CampaignStage.Hell;
            if (sceneName == mortalSceneName || (mortalLevelDef != null && sceneName == mortalLevelDef.sceneName))
                return CampaignStage.Mortal;
            if (sceneName == celestialSceneName || (celestialLevelDef != null && sceneName == celestialLevelDef.sceneName))
                return CampaignStage.Celestial;
            return CampaignStage.Unknown;
        }

        public void StartNewGame()
        {
            SaveCoordinator.Instance?.Deactivate();
            SaveService.Delete();
            sawBootScene = false;
            PlayerItemsPersistence.StartNewGame();

            restoring = true;
            GameSessionPersistence.ResetAll();
            restoring = false;
            EnsureSessionSubscription();

            string sceneName = ResolveSceneName(CampaignStage.Hell);
            Vector3 spawn = ResolveSpawn(CampaignStage.Hell);
            float yaw = ResolveYaw(CampaignStage.Hell);
            GameSessionPersistence.SetCheckpoint(spawn, yaw);
            GameSession.SetSpawn(spawn, yaw);

            IsSessionActive = true;
            RetryCount = 0;
            SelectedEndingFlag = "";
            endingNotified = "";
            endingChoiceNotified = false;
            CurrentObjectiveText = "";
            SetStage(CampaignStage.Hell);
            LoadLevel(sceneName);
        }

        public bool ContinueGame()
        {
            SaveData data = SaveService.Load();
            if (data == null || string.IsNullOrEmpty(data.sceneName)) return false;

            CampaignStage savedStage = StageFromScene(data.sceneName);
            if (savedStage == CampaignStage.Boot || savedStage == CampaignStage.Unknown)
                return false;

            SaveCoordinator.Instance?.Deactivate();
            restoring = true;
            GameSessionPersistence.Restore(data);
            restoring = false;
            EnsureSessionSubscription();

            // 兼容旧版可能在 Boot 场景误保存出的零坐标检查点。
            if (data.checkpointPosition == Vector3.zero)
            {
                Vector3 fallback = ResolveSpawn(savedStage);
                GameSessionPersistence.SetCheckpoint(fallback, ResolveYaw(savedStage));
                GameSession.SetSpawn(fallback, ResolveYaw(savedStage));
            }

            IsSessionActive = true;
            RetryCount = 0;
            sawBootScene = false;
            SelectedEndingFlag = "";
            endingNotified = "";
            endingChoiceNotified = false;
            SetStage(savedStage);
            LoadLevel(data.sceneName);
            return true;
        }

        public void LoadLevel(LevelDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.sceneName)) return;
            LoadLevel(def.sceneName);
        }

        public void LoadLevel(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return;
            SaveCoordinator.Instance?.Deactivate();
            SceneManager.LoadScene(sceneName);
        }

        public void FailAndRetry()
        {
            if (!IsSessionActive)
            {
                GameSessionPersistence.RespawnAtCheckpoint();
                return;
            }

            RetryCount++;
            SaveCoordinator.Instance?.SaveNow(true);
            SaveCoordinator.Instance?.Deactivate();
            GameSessionPersistence.RespawnAtCheckpoint();
        }

        public void EvaluateProgress()
        {
            if (!IsSessionActive || evaluating) return;
            evaluating = true;
            try
            {
                if (!restoring &&
                    GameSession.HasFlag(FlagIds.SealHell) &&
                    GameSession.HasFlag(FlagIds.SealHeaven) &&
                    !GameSession.HasFlag(CampaignFlags.HeavenGateOpened))
                {
                    GameSession.SetFlag(CampaignFlags.HeavenGateOpened);
                }

                string ending = GameSessionPersistence.GetSelectedEnding();
                if (!string.IsNullOrEmpty(ending))
                {
                    SelectedEndingFlag = ending;
                    SetStage(CampaignStage.Ended);
                    if (endingNotified != ending)
                    {
                        endingNotified = ending;
                        CombatServices.Story?.ShowEnding(ending);
                        SaveCoordinator.Instance?.SaveNow(true);
                    }
                }
                else if (GameSession.HasFlag(FlagIds.BossAngel))
                {
                    SelectedEndingFlag = "";
                    if (!endingChoiceNotified)
                    {
                        endingChoiceNotified = true;
                        CombatServices.Story?.ShowEndingChoice();
                        CombatServices.UI?.ShowEndingChoiceUI();
                    }
                }
                else
                {
                    SelectedEndingFlag = "";
                    if (!GameSession.HasFlag(FlagIds.BossAngel))
                        endingChoiceNotified = false;
                }
            }
            finally
            {
                evaluating = false;
            }

            RefreshObjective();
        }

        public void RefreshObjective()
        {
            string next = BuildObjectiveText();
            if (next == CurrentObjectiveText) return;
            CurrentObjectiveText = next;
            ObjectiveChanged?.Invoke(next);
        }

        public string GetObjectiveText()
        {
            return string.IsNullOrEmpty(CurrentObjectiveText)
                ? BuildObjectiveText()
                : CurrentObjectiveText;
        }

        private string BuildObjectiveText()
        {
            if (!IsSessionActive) return "在火刑场醒来，挣脱循环。";
            if (CurrentStage == CampaignStage.Ended || !string.IsNullOrEmpty(SelectedEndingFlag))
            {
                string ending = GameSessionPersistence.GetSelectedEnding();
                if (ending == FlagIds.EndingBurn) return "结局 · 焚天：火焰倒灌人间。";
                if (ending == FlagIds.EndingStop) return "结局 · 止火：火焰熄灭，循环结束。";
            }

            switch (CurrentStage)
            {
                case CampaignStage.Hell:
                    if (!GameSession.HasFlag(FlagIds.BossGuardian)) return "地狱：击败旧教堂的守火者。";
                    if (!GameSession.HasFlag(FlagIds.SealHell)) return "地狱：取得地狱印。";
                    return "地狱：通过传送门前往人间。";

                case CampaignStage.Mortal:
                    if (!GameSession.HasFlag(FlagIds.BossBishop) &&
                        !GameSession.HasFlag(CampaignFlags.SaintAppeared))
                        return "人间：击败新大教堂的主教。";
                    if (!GameSession.HasFlag(FlagIds.BossSaint))
                        return "人间：圣女？现身保护主教——击败圣女？。";
                    if (!GameSession.HasFlag(FlagIds.BossBishop))
                        return "人间：击败失去庇护的主教，听取真相。";
                    if (!GameSession.HasFlag(FlagIds.SealHeaven)) return "人间：取得天界印。";
                    if (!GameSession.HasFlag(CampaignFlags.HeavenGateOpened))
                        return "人间：集齐地狱印与天界印，打开通往天界之门。";
                    return "人间：双印已齐，前往天界之门。";

                case CampaignStage.Celestial:
                    if (!GameSession.HasFlag(FlagIds.BossAngel))
                        return "天界：击败审判天使（神体）。";
                    if (string.IsNullOrEmpty(GameSessionPersistence.GetSelectedEnding()))
                        return "终局：焚天，还是止火？作出最终选择。";
                    return "终局：选择已记录。";
            }

            return "沿着灰烬指引，完成当前区域的目标。";
        }

        private string ResolveSceneName(CampaignStage stage)
        {
            if (stage == CampaignStage.Hell && hellLevelDef != null && !string.IsNullOrEmpty(hellLevelDef.sceneName))
                return hellLevelDef.sceneName;
            if (stage == CampaignStage.Mortal && mortalLevelDef != null && !string.IsNullOrEmpty(mortalLevelDef.sceneName))
                return mortalLevelDef.sceneName;
            if (stage == CampaignStage.Celestial && celestialLevelDef != null && !string.IsNullOrEmpty(celestialLevelDef.sceneName))
                return celestialLevelDef.sceneName;
            if (stage == CampaignStage.Hell) return hellSceneName;
            if (stage == CampaignStage.Mortal) return mortalSceneName;
            if (stage == CampaignStage.Celestial) return celestialSceneName;
            return bootSceneName;
        }

        private Vector3 ResolveSpawn(CampaignStage stage)
        {
            if (stage == CampaignStage.Hell && hellLevelDef != null) return hellLevelDef.spawnPosition;
            if (stage == CampaignStage.Mortal && mortalLevelDef != null) return mortalLevelDef.spawnPosition;
            if (stage == CampaignStage.Celestial && celestialLevelDef != null) return celestialLevelDef.spawnPosition;
            if (stage == CampaignStage.Hell) return hellFallbackSpawn;
            if (stage == CampaignStage.Mortal) return mortalFallbackSpawn;
            if (stage == CampaignStage.Celestial) return celestialFallbackSpawn;
            return new Vector3(0f, 0.1f, 0f);
        }

        private float ResolveYaw(CampaignStage stage)
        {
            if (stage == CampaignStage.Hell && hellLevelDef != null) return hellLevelDef.spawnYaw;
            if (stage == CampaignStage.Mortal && mortalLevelDef != null) return mortalLevelDef.spawnYaw;
            if (stage == CampaignStage.Celestial && celestialLevelDef != null) return celestialLevelDef.spawnYaw;
            return 0f;
        }
    }
}
