using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ShengNv
{
    [Serializable]
    public class EnemySpawnEntry
    {
        [Tooltip("用于运行时提示/预留正式敌人 ID，可随意替换。")]
        public string label = "";
        [Tooltip("可选：成员 B CharacterTable.id（如 mob_hell_wraith / mob_church_guard）。填写后用该行基线覆盖 Archetype 占位数值与掉落表。")]
        public string memberBCharacterId = "";
        [Tooltip("正式 Prefab；留空会生成 Capsule 灰盒敌人，便于先跑通流程。")]
        public GameObject enemyPrefab;
        [Tooltip("优先使用此 Archetype 资产；留空则用下方 fallbackArchetype 内置值。")]
        public EnemyArchetype archetype;
        public EnemyArchetypeKind fallbackArchetype = EnemyArchetypeKind.Bandit;
        [Min(1)] public int count = 1;
        [Tooltip("留空则使用 EncounterDirector.spawnPoints 或本对象位置。")]
        public Transform spawnPoint;
        public float scatterRadius = 1.2f;
    }

    [Serializable]
    public class EnemyWave
    {
        public string waveName = "";
        [Min(0f)] public float delayBeforeWave = 0f;
        public EnemySpawnEntry[] spawns = new EnemySpawnEntry[0];
        [Tooltip("默认等本波全部被击败后再进入下一波。")]
        public bool waitForClear = true;
        [Min(0f)] public float delayAfterClear = 0.5f;
    }

    /// <summary>
    /// 成员 C 的分波遭遇战：支持玩家靠近自动触发、手动 StartEncounter、
    /// 强盗/雇佣兵/重甲骑士占位 Archetype、Prefab 或灰盒 Capsule 回退、逐波等待清场。
    /// Inspector 可直接填 Prefab/Archetype/刷新点；UnityEvent 可对接成员 D 的演出、门或奖励。
    /// </summary>
    [DisallowMultipleComponent]
    public class EncounterDirector : MonoBehaviour
    {
        [Header("身份与触发（可填写/替换）")]
        public string encounterId = "encounter_placeholder";
        public bool autoStartOnPlayerNear = true;
        public float triggerRadius = 9f;

        [Header("刷新点/波次")]
        public Transform[] spawnPoints;
        public float defaultScatterRadius = 2f;
        public EnemyWave[] waves = new EnemyWave[0];

        [Header("Inspector 对接事件（可选）")]
        public UnityEvent onEncounterStarted;
        public UnityEvent onWaveStarted;
        public UnityEvent onEncounterCleared;

        public bool IsRunning { get; private set; }
        public bool IsCleared { get; private set; }
        public int CurrentWaveIndex { get; private set; } = -1;

        public event Action<EncounterDirector> EncounterStarted;
        public event Action<int> WaveStarted;
        public event Action<EncounterDirector> EncounterCleared;

        private readonly List<EnemyController> livingEnemies = new List<EnemyController>();
        private readonly List<GameObject> spawnedObjects = new List<GameObject>();
        private Transform trackedPlayer;
        private float nextProbeTime;
        private int nextSpawnPoint;
        private Coroutine runRoutine;

        public int LivingCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < livingEnemies.Count; i++)
                {
                    if (livingEnemies[i] != null && livingEnemies[i].IsAlive) count++;
                }
                return count;
            }
        }

        public int WaveCount => waves != null ? waves.Length : 0;

        private void Update()
        {
            if (!autoStartOnPlayerNear || IsRunning || IsCleared) return;
            if (Time.unscaledTime < nextProbeTime) return;
            nextProbeTime = Time.unscaledTime + 0.2f;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;
            Vector3 delta = player.transform.position - transform.position;
            delta.y = 0f;
            if (delta.sqrMagnitude <= triggerRadius * triggerRadius)
                StartEncounter();
        }

        public bool StartEncounter()
        {
            if (IsRunning || IsCleared) return false;
            if (waves == null || waves.Length == 0)
            {
                Debug.LogWarning("[EncounterDirector] 未配置任何敌人波次：" + name, this);
                return false;
            }

            trackedPlayer = ResolvePlayer();
            runRoutine = StartCoroutine(RunEncounter());
            return true;
        }

        /// <summary>清理本遭遇生成的对象并恢复未开始状态（重试/场景演出可调用）。</summary>
        public void ResetEncounter(bool destroySpawned = true)
        {
            if (runRoutine != null) StopCoroutine(runRoutine);
            runRoutine = null;
            for (int i = 0; i < livingEnemies.Count; i++)
            {
                if (livingEnemies[i] != null)
                    livingEnemies[i].Defeated -= OnEnemyDefeated;
            }
            livingEnemies.Clear();
            IsRunning = false;
            IsCleared = false;
            CurrentWaveIndex = -1;
            nextSpawnPoint = 0;
            if (!destroySpawned) return;
            for (int i = 0; i < spawnedObjects.Count; i++)
            {
                if (spawnedObjects[i] != null) Destroy(spawnedObjects[i]);
            }
            spawnedObjects.Clear();
        }

        private IEnumerator RunEncounter()
        {
            IsRunning = true;
            IsCleared = false;
            NextObj(onEncounterStarted);
            EncounterStarted?.Invoke(this);

            for (int i = 0; i < waves.Length; i++)
            {
                EnemyWave wave = waves[i];
                if (wave == null) continue;
                CurrentWaveIndex = i;
                if (wave.delayBeforeWave > 0f)
                    yield return new WaitForSeconds(wave.delayBeforeWave);

                NextObj(onWaveStarted);
                WaveStarted?.Invoke(i);
                SpawnWave(wave, i);
                yield return null;

                if (wave.waitForClear)
                {
                    while (LivingCount > 0)
                        yield return null;
                }

                if (wave.delayAfterClear > 0f)
                    yield return new WaitForSeconds(wave.delayAfterClear);
            }

            runRoutine = null;
            IsRunning = false;
            IsCleared = true;
            NextObj(onEncounterCleared);
            EncounterCleared?.Invoke(this);
        }

        private static void NextObj(UnityEvent evt)
        {
            if (evt != null) evt.Invoke();
        }

        private void SpawnWave(EnemyWave wave, int waveIndex)
        {
            if (wave.spawns == null) return;

            for (int e = 0; e < wave.spawns.Length; e++)
            {
                EnemySpawnEntry entry = wave.spawns[e];
                if (entry == null) continue;

                for (int n = 0; n < Mathf.Max(1, entry.count); n++)
                {
                    Transform point = entry.spawnPoint;
                    if (point == null && spawnPoints != null && spawnPoints.Length > 0)
                    {
                        point = spawnPoints[nextSpawnPoint % spawnPoints.Length];
                        nextSpawnPoint++;
                    }
                    if (point == null) point = transform;

                    float scatter = entry.scatterRadius > 0f ? entry.scatterRadius : defaultScatterRadius;
                    Vector2 offset = UnityEngine.Random.insideUnitCircle * Mathf.Max(0f, scatter);
                    Vector3 pos = point.position + new Vector3(offset.x, 0f, offset.y);
                    Quaternion rot = point.rotation;

                    GameObject go;
                    if (entry.enemyPrefab != null)
                    {
                        go = Instantiate(entry.enemyPrefab, pos, rot, transform);
                    }
                    else
                    {
                        go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                        go.name = "PlaceholderEnemy_" + waveIndex + "_" + e + "_" + n;
                        go.transform.SetParent(transform, true);
                        go.transform.SetPositionAndRotation(pos, rot);
                    }

                    if (go.GetComponent<CombatStats>() == null)
                        go.AddComponent<CombatStats>();
                    EnemyController controller = go.GetComponent<EnemyController>();
                    if (controller == null)
                        controller = go.AddComponent<EnemyController>();

                    // 不修改共享的 Archetype 资产：复制一份运行时参数再 Apply。
                    EnemyArchetype archetype = entry.archetype != null
                        ? Instantiate(entry.archetype)
                        : EnemyArchetype.CreateBuiltin(entry.fallbackArchetype);
                    if (!string.IsNullOrEmpty(entry.memberBCharacterId))
                        archetype.memberBCharacterId = entry.memberBCharacterId;
                    archetype.ApplyTo(controller);
                    Destroy(archetype);
                    if (trackedPlayer != null)
                        controller.SetAggroTarget(trackedPlayer);

                    controller.Defeated += OnEnemyDefeated;
                    livingEnemies.Add(controller);
                    spawnedObjects.Add(go);
                }
            }
        }

        private void OnEnemyDefeated(EnemyController enemy)
        {
            if (enemy != null) enemy.Defeated -= OnEnemyDefeated;
            livingEnemies.Remove(enemy);
        }

        private Transform ResolvePlayer()
        {
            if (trackedPlayer != null) return trackedPlayer;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            return player != null ? player.transform : null;
        }

        private void OnDestroy()
        {
            for (int i = 0; i < livingEnemies.Count; i++)
            {
                if (livingEnemies[i] != null)
                    livingEnemies[i].Defeated -= OnEnemyDefeated;
            }
            livingEnemies.Clear();
        }
    }
}
