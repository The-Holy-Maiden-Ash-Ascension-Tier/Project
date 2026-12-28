using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Data;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 03_Celestial 关卡装配：
    /// 入口阶梯 → 审判回廊 → 审判庭/空王座/天平 → 审判天使 → 焚天/止火 → 通往主的门。
    /// </summary>
    public static class CelestialLevelBuilder
    {
        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            LevelDef level = DataAssetBuilder.LoadLevel("03_Celestial");
            LevelLayout.ApplyLevelPreview(level);
            SceneRoots roots = LevelLayout.CreateRoots();

            // ---------- Environment：区域模块 ----------
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatCelestial, "Celestial_Ground", Vector3.zero);
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatCelestial, "Celestial_Stairs", Vector3.zero);
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatCelestial, "Celestial_Corridor", Vector3.zero);
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatCelestial, "Celestial_Hall", Vector3.zero);
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatCelestial, "Celestial_Gate", new Vector3(0f, 0f, 110f));

            // ---------- Gameplay：拾取物 / Boss 占位 / 最终选择 ----------
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_blank_prayer", new Vector3(2f, 1.0f, 45f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_broken_scale_needle", new Vector3(6.2f, 0.9f, 94.8f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_angel_roster", new Vector3(-2f, 1.0f, 100f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Boss_angel", new Vector3(0f, 0f, 90f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Choice_burn", new Vector3(-3.2f, 0f, 99f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Choice_stop", new Vector3(3.2f, 0f, 99f));

            // ---------- 检查点 ----------
            LevelLayout.MakeCheckpoint(roots.Gameplay, "入口阶梯", new Vector3(0f, 0.1f, 3f), 0f, new Vector3(0f, 0f, 5f), new Vector3(8f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "审判回廊", new Vector3(0f, 0.1f, 34f), 0f, new Vector3(0f, 0f, 32f), new Vector3(8f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "审判庭入口", new Vector3(0f, 0.1f, 71f), 0f, new Vector3(0f, 0f, 73f), new Vector3(8f, 3f, 2f));

            // ---------- Lighting ----------
            LevelLayout.DirLight(roots.Lighting, new Vector3(50f, -30f, 0f), new Color(1f, 0.97f, 0.9f), 0.8f, true);
            Color cool = new Color(0.95f, 0.97f, 1f);
            LevelLayout.PointLight(roots.Lighting, "L_Stairs", new Vector3(0f, 8f, 12f), cool, 1.0f, 24f);
            LevelLayout.PointLight(roots.Lighting, "L_Corridor_1", new Vector3(0f, 8f, 42f), cool, 1.1f, 26f);
            LevelLayout.PointLight(roots.Lighting, "L_Corridor_2", new Vector3(0f, 8f, 60f), cool, 1.1f, 26f);
            LevelLayout.PointLight(roots.Lighting, "L_Hall_1", new Vector3(0f, 10f, 84f), cool, 1.3f, 32f);
            LevelLayout.PointLight(roots.Lighting, "L_Hall_2", new Vector3(0f, 10f, 98f), cool, 1.3f, 32f);
            LevelLayout.PointLight(roots.Lighting, "L_Gate", new Vector3(0f, 6f, 108f), cool, 1.6f, 24f);

            // ---------- VFX ----------
            LevelLayout.SpawnVfx(roots.VFX, "FX_LightMotes", new Vector3(0f, 8f, 55f));

            // ---------- 场景系统 ----------
            LevelLayout.AddSceneSystems(roots.Gameplay, roots.Lighting, level, level.spawnPosition, level.spawnYaw);

            EditorSceneManager.SaveScene(scene, AssetPaths.Scene("03_Celestial"));
        }
    }
}
