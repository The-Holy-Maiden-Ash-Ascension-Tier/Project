using UnityEngine;
using ShengNv.Core;
using ShengNv.Data;
using ShengNv.Interaction;
using ShengNv.Level;

namespace ShengNv.EditorTools
{
    public class SceneRoots
    {
        public Transform Environment;
        public Transform Gameplay;
        public Transform Lighting;
        public Transform VFX;
        public Transform Audio;
    }

    /// <summary>
    /// 关卡装配工具：创建场景根节点、摆放模块 Prefab / 交互实体、布光、放检查点、应用氛围数据。
    /// 关卡 Builder 只描述「哪个模块放在哪、哪些交互点在哪」，不直接创建几何体。
    /// </summary>
    public static class LevelLayout
    {
        public static SceneRoots CreateRoots()
        {
            SceneRoots r = new SceneRoots();
            r.Environment = Greybox.CreateRoot("Environment").transform;
            r.Gameplay = Greybox.CreateRoot("Gameplay").transform;
            r.Lighting = Greybox.CreateRoot("Lighting").transform;
            r.VFX = Greybox.CreateRoot("VFX").transform;
            r.Audio = Greybox.CreateRoot("Audio").transform;
            Greybox.Marker(r.Audio, "AudioNote_待接入音频", Vector3.zero);
            return r;
        }

        /// <summary>把 LevelDef 的氛围应用到编辑器预览（运行时由 LevelContext 应用同一份数据）。</summary>
        public static void ApplyLevelPreview(LevelDef level)
        {
            if (level == null) return;
            LevelContext.ApplyAtmosphere(level.atmosphere);
            Camera cam = Camera.main;
            if (cam != null && level.atmosphere != null)
            {
                LevelContext.ApplyCameraSky(cam, level.atmosphere);
            }
        }

        public static GameObject SpawnArea(Transform env, string category, string prefabName, Vector3 anchor)
        {
            return Greybox.Instantiate(prefabName, category, env, anchor, null, prefabName);
        }

        public static GameObject SpawnInteractable(Transform gameplay, string prefabName, Vector3 pos)
        {
            return Greybox.Instantiate(prefabName, AssetPaths.CatInteractables, gameplay, pos, null, prefabName);
        }

        public static GameObject SpawnPortal(Transform gameplay, string prefabName, Vector3 pos)
        {
            return Greybox.Instantiate(prefabName, AssetPaths.CatPortals, gameplay, pos, null, prefabName);
        }

        public static void SpawnVfx(Transform vfx, string prefabName, Vector3 pos)
        {
            Greybox.Instantiate(prefabName, AssetPaths.CatVFX, vfx, pos, null, prefabName);
        }

        /// <summary>敌人位置占位：在 Gameplay/Enemies 下实例化占位 Prefab，并写入组号与顺序。</summary>
        public static GameObject SpawnEnemy(Transform gameplay, string prefabName, string nodeName, Vector3 pos, float yaw, string groupId, int order)
        {
            Transform group = gameplay.Find("Enemies");
            if (group == null) group = Greybox.Group(gameplay, "Enemies");
            GameObject go = Greybox.Instantiate(prefabName, AssetPaths.CatEnemies, group, pos, Quaternion.Euler(0f, yaw, 0f), nodeName);
            if (go != null)
            {
                EnemyPlaceholder ep = go.GetComponent<EnemyPlaceholder>();
                if (ep != null)
                {
                    ep.groupId = groupId;
                    ep.order = order;
                }
            }
            return go;
        }

        public static void MakeCheckpoint(Transform parent, string id, Vector3 respawnPos, float yaw, Vector3 triggerPos, Vector3 triggerSize)
        {
            GameObject go = new GameObject("Checkpoint_" + id);
            go.transform.SetParent(parent, false);
            go.transform.position = triggerPos;
            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            bc.size = triggerSize;
            CheckpointTrigger cp = go.AddComponent<CheckpointTrigger>();
            cp.checkpointId = id;
            cp.respawnPosition = respawnPos;
            cp.respawnYaw = yaw;
        }

        public static Light PointLight(Transform parent, string name, Vector3 pos, Color color, float intensity, float range, bool shadows = false)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            Light l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            return l;
        }

        public static Light DirLight(Transform parent, Vector3 euler, Color color, float intensity, bool shadows = true)
        {
            GameObject go = new GameObject("Directional Light");
            go.transform.SetParent(parent, false);
            go.transform.rotation = Quaternion.Euler(euler);
            Light l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = color;
            l.intensity = intensity;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            return l;
        }

        /// <summary>场景级上下文：Player、Main Camera、HUD、LevelContext。</summary>
        public static void AddSceneSystems(Transform gameplay, Transform lighting, LevelDef level, Vector3 spawnPos, float spawnYaw)
        {
            // Main Camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(gameplay, false);
            camGo.transform.position = spawnPos + new Vector3(0f, 2.6f, -6f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = level != null && level.atmosphere != null ? level.atmosphere.cameraBackground : Color.black;
            if (level != null && level.atmosphere != null) LevelContext.ApplyCameraSky(cam, level.atmosphere);
            cam.farClipPlane = level != null && level.atmosphere != null && level.atmosphere.skybox != null ? 500f : 400f;
            cam.fieldOfView = 60f;
            camGo.AddComponent<AudioListener>();

            // Player（来自 Prefab）
            GameObject player = Greybox.Instantiate("Player", AssetPaths.CatCharacters, gameplay, spawnPos, Quaternion.Euler(0f, spawnYaw, 0f));
            ThirdPersonLink(player, camGo.transform, spawnYaw);

            // HUD（来自 Prefab）
            Greybox.Instantiate("HUD", AssetPaths.CatUI, gameplay, Vector3.zero);

            // LevelContext：运行时应用氛围数据
            GameObject ctxGo = new GameObject("Level");
            ctxGo.transform.SetParent(gameplay.parent, false);
            LevelContext ctx = ctxGo.AddComponent<LevelContext>();
            ctx.level = level;
        }

        static void ThirdPersonLink(GameObject player, Transform cam, float spawnYaw)
        {
            if (player == null) return;
            ShengNv.Player.ThirdPersonController ctrl = player.GetComponent<ShengNv.Player.ThirdPersonController>();
            if (ctrl != null)
            {
                ctrl.cameraTransform = cam;
                ctrl.spawnYaw = spawnYaw;
            }
        }
    }
}
