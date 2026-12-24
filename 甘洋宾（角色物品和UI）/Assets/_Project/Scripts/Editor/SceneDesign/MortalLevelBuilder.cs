using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Data;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 02_Mortal 关卡装配：
    /// 旧教堂废墟 → 居住区（生活版 + 旧档案库支路）→ 火刑场 → 孤儿院 → 新大教堂（主教 → 圣女？→ 天界印 → 双印门）。
    /// </summary>
    public static class MortalLevelBuilder
    {
        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            LevelDef level = DataAssetBuilder.LoadLevel("02_Mortal");
            LevelLayout.ApplyLevelPreview(level);
            SceneRoots roots = LevelLayout.CreateRoots();

            // ---------- Environment：区域模块 ----------
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatOldChurch, "OldChurch_Ruins", Vector3.zero);
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatResidential, "Link_RuinToResidential", new Vector3(0f, 0f, 30f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatResidential, "Street_Mortal", new Vector3(0f, 0f, 40f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatResidential, "Link_ResidentialToBurning", new Vector3(0f, 0f, 140f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatBurningGround, "BurningGround_Mortal", new Vector3(0f, 0f, 159f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatOrphanage, "Orphanage_Yard", new Vector3(0f, 0f, 178f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatOrphanage, "Orphanage_Building", new Vector3(0f, 0f, 190f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatResidential, "Link_OrphanageToCathedral", new Vector3(0f, 0f, 198f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_Front", new Vector3(0f, 0f, 202f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_SideRoom", new Vector3(0f, 0f, 202f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_Nave", new Vector3(0f, 0f, 210f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_Tower", new Vector3(0f, 0f, 205f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_SealDoor", new Vector3(0f, 0f, 250f));

            // ---------- Gameplay：NPC / 拾取物 / Boss 占位 / 传送门 ----------
            LevelLayout.SpawnInteractable(roots.Gameplay, "NPC_baker", new Vector3(-3.2f, 0f, 60f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "NPC_flagmaker", new Vector3(3.2f, 0f, 72f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "NPC_clerk", new Vector3(-14.5f, 0f, 115f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "NPC_monk", new Vector3(0f, 0f, 186f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_broken_statue", new Vector3(4.6f, 1.3f, 85f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_old_flag", new Vector3(3.4f, 1.2f, 72f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_consecration_scroll", new Vector3(-16.8f, 1.3f, 117f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_forged_confession", new Vector3(-13.2f, 1.0f, 112.5f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_bishop_seal_order", new Vector3(6.55f, 1.6f, 79.5f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_prayer_tablet", new Vector3(-3f, 0.45f, 147f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Boss_bishop", new Vector3(0f, 0f, 240f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Boss_saint", new Vector3(0f, 0f, 243f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_seal_heaven", new Vector3(0f, 1.5f, 246.5f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_saint_ashes", new Vector3(-15.2f, 1.2f, 206f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_ash_price_list", new Vector3(-14.4f, 1.05f, 206.6f));
            LevelLayout.SpawnPortal(roots.Gameplay, "Portal_MortalToCelestial", new Vector3(0f, 0f, 248.7f));

            // ---------- 检查点 ----------
            LevelLayout.MakeCheckpoint(roots.Gameplay, "旧教堂废墟", new Vector3(0f, 0.1f, 8f), 0f, new Vector3(0f, 0f, 10f), new Vector3(6f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "居住区入口", new Vector3(0f, 0.1f, 42f), 0f, new Vector3(0f, 0f, 44f), new Vector3(8f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "小广场", new Vector3(0f, 0.1f, 80f), 0f, new Vector3(0f, 0f, 82f), new Vector3(8f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "旧档案库门口", new Vector3(-6.5f, 0.1f, 114.5f), 90f, new Vector3(-6.5f, 0f, 114.5f), new Vector3(3f, 3f, 3f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "火刑场入口", new Vector3(0f, 0.1f, 147.5f), 0f, new Vector3(0f, 0f, 145.2f), new Vector3(8f, 3f, 1.6f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "孤儿院", new Vector3(0f, 0.1f, 182f), 0f, new Vector3(0f, 0f, 180.2f), new Vector3(6f, 3f, 1.4f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "新大教堂前厅", new Vector3(0f, 0.1f, 205f), 0f, new Vector3(0f, 0f, 203.2f), new Vector3(5f, 3f, 1.4f));

            // ---------- Lighting ----------
            LevelLayout.DirLight(roots.Lighting, new Vector3(45f, -40f, 0f), new Color(0.9f, 0.92f, 1f), 0.65f, true);
            LevelLayout.PointLight(roots.Lighting, "L_Bakery", new Vector3(-3f, 2.6f, 60f), new Color(1f, 0.72f, 0.4f), 1.7f, 9f);
            LevelLayout.PointLight(roots.Lighting, "L_Flagmaker", new Vector3(3f, 2.6f, 72f), new Color(1f, 0.72f, 0.4f), 1.5f, 9f);
            LevelLayout.PointLight(roots.Lighting, "L_Plaza", new Vector3(0f, 4f, 84f), new Color(1f, 0.75f, 0.48f), 1.5f, 20f);
            LevelLayout.PointLight(roots.Lighting, "L_Street_Mid", new Vector3(0f, 4f, 102f), new Color(0.9f, 0.78f, 0.62f), 1.0f, 18f);
            LevelLayout.PointLight(roots.Lighting, "L_Archive", new Vector3(-14f, 2.8f, 114.5f), new Color(1f, 0.78f, 0.45f), 1.5f, 12f);
            LevelLayout.PointLight(roots.Lighting, "L_Orphanage", new Vector3(0f, 3.5f, 186f), new Color(1f, 0.75f, 0.45f), 1.2f, 16f);
            LevelLayout.PointLight(roots.Lighting, "L_SideRoom", new Vector3(-14f, 3f, 206f), new Color(1f, 0.85f, 0.6f), 1.4f, 10f);
            LevelLayout.PointLight(roots.Lighting, "L_Narthex", new Vector3(0f, 7f, 206f), new Color(0.92f, 0.95f, 1f), 1.0f, 20f);
            LevelLayout.PointLight(roots.Lighting, "L_Nave_1", new Vector3(0f, 13f, 220f), new Color(0.92f, 0.95f, 1f), 1.2f, 30f);
            LevelLayout.PointLight(roots.Lighting, "L_Nave_2", new Vector3(0f, 13f, 236f), new Color(0.92f, 0.95f, 1f), 1.3f, 32f);
            LevelLayout.PointLight(roots.Lighting, "L_Altar", new Vector3(0f, 10f, 246f), new Color(0.95f, 0.97f, 1f), 1.4f, 26f);

            // ---------- VFX ----------
            LevelLayout.SpawnVfx(roots.VFX, "FX_ColdAsh", new Vector3(0f, 8f, 159f));

            // ---------- 场景系统 ----------
            LevelLayout.AddSceneSystems(roots.Gameplay, roots.Lighting, level, level.spawnPosition, level.spawnYaw);

            EditorSceneManager.SaveScene(scene, AssetPaths.Scene("02_Mortal"));
        }
    }
}
