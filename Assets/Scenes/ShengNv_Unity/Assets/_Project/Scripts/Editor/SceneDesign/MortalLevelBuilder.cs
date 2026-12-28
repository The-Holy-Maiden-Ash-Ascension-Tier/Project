using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Data;
using ShengNv.Rendering;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 02_Mortal 关卡装配：
    /// 旧教堂废墟 → 居住区（生活版 + 旧档案库支路）→ 火刑场 → 孤儿院 → 新大教堂（主教 → 圣女？→ 天界印 → 双印门）。
    /// 12-24 写实化（参考中世纪城镇）；14:5x 按用户要求改为阳光明媚的白天：高角度暖白日光 + 冷蓝天光补光 +
    /// MortalSkybox（蓝天白云日间配色）+ MortalSkyline 远景（钟塔/屋顶群/林地）+ 街灯/树/道具场景件 + CinematicPost（MortalPostFx）。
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
            // 12-24 15:1x：新大教堂整体北移 16m（原 z 202..250 → 218..266），与孤儿院之间留出 14m 宽前院大道
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_Front", new Vector3(0f, 0f, 218f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_SideRoom", new Vector3(0f, 0f, 218f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_Nave", new Vector3(0f, 0f, 226f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_Tower", new Vector3(0f, 0f, 221f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatNewCathedral, "Cathedral_SealDoor", new Vector3(0f, 0f, 266f));

            // ---------- Environment：人间写实场景件（12-24） ----------
            // 远景：教堂钟塔 + 层叠民居 + 远北塔群 + 林地（全部在可行走区之外，无碰撞）
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatMortal, "MortalSkyline", Vector3.zero);

            // 街灯（石基座 + 锻铁灯杆 + 灯笼）：Vector4 = x, y, z, yaw（yaw 0 灯臂朝 +x，180 朝 -x）
            Vector4[] lampList =
            {
                // 主街（世界 z 40..140，街宽 x ±4；灯杆贴街边 x ±3.45）
                new Vector4(-3.45f, 0f, 50f, 0f),
                new Vector4(3.45f, 0f, 58f, 180f),
                new Vector4(-3.45f, 0f, 68f, 0f),
                new Vector4(3.45f, 0f, 74f, 180f),
                // 小广场（world z 77..91，x ±7）
                new Vector4(-5.70f, 0f, 78.5f, 0f),
                new Vector4(5.70f, 0f, 89.5f, 180f),
                // 主街后半段
                new Vector4(-3.45f, 0f, 98f, 0f),
                new Vector4(3.45f, 0f, 108f, 180f),
                new Vector4(-3.45f, 0f, 119f, 0f),
                new Vector4(3.45f, 0f, 130f, 180f),
                new Vector4(-3.45f, 0f, 137f, 0f),
                // 居住区 → 火刑场连接走廊 / 火刑场 / 孤儿院北走廊
                new Vector4(-3.30f, 0f, 142.0f, 0f),
                new Vector4(11.80f, 0f, 148.0f, 180f),
                new Vector4(-11.80f, 0f, 170.0f, 0f),
                new Vector4(3.30f, 0f, 176.2f, 180f),
                // 孤儿院院子
                new Vector4(-8.40f, 0f, 183.5f, 0f),
                // 旧教堂废墟入口
                new Vector4(4.60f, 0f, 5.5f, 180f),
                // 新大教堂前院大道两侧（世界 z 198..216.4，x ±7；灯杆贴墙 x ±6.25）
                new Vector4(-6.25f, 0f, 206.5f, 0f),
                new Vector4(6.25f, 0f, 213.5f, 180f),
            };
            float[] lampIntensity = { 1.5f, 1.5f, 1.5f, 1.5f, 1.9f, 1.9f, 1.5f, 1.5f, 1.5f, 1.5f, 1.5f, 1.5f, 1.6f, 1.6f, 1.5f, 1.6f, 1.5f, 1.8f, 1.8f };
            float[] lampRange = { 12f, 12f, 12f, 12f, 15f, 15f, 12f, 12f, 12f, 12f, 12f, 12f, 13f, 13f, 12f, 13f, 12f, 15f, 15f };
            for (int i = 0; i < lampList.Length; i++)
            {
                Vector4 lp = lampList[i];
                Vector3 p = new Vector3(lp.x, lp.y, lp.z);
                Quaternion rot = Quaternion.Euler(0f, lp.w, 0f);
                Greybox.Instantiate("Prop_MortalStreetLamp", AssetPaths.CatMortal, roots.Environment, p, rot, "StreetLamp_" + i);
                Vector3 glass = p + rot * new Vector3(0.46f, 2.62f, 0f);
                // 白天：街灯点光降为 0.42 倍作柔和点缀（灯笼玻璃仍自发光）
                LevelLayout.PointLight(roots.Lighting, "L_Lamp_" + i, glass, new Color(1.0f, 0.70f, 0.45f), lampIntensity[i] * 0.36f, lampRange[i]);
            }

            // 树（阔叶 A / 针叶 B；无碰撞，避开街道中线与灯位）
            string[] treeNames =
            {
                "Prop_MortalTree_A", "Prop_MortalTree_A",
                "Prop_MortalTree_B", "Prop_MortalTree_A",
                "Prop_MortalTree_B", "Prop_MortalTree_B", "Prop_MortalTree_A",
                "Prop_MortalTree_A", "Prop_MortalTree_B",
                "Prop_MortalTree_B", "Prop_MortalTree_A"
            };
            Vector4[] treePos =
            {
                // 小广场两角（广场 x ±7、world z 77..91）
                new Vector4(-5.90f, 0f, 81.0f, 20f), new Vector4(5.95f, 0f, 82.6f, 140f),
                // 孤儿院院子
                new Vector4(7.60f, 0f, 194.0f, 30f), new Vector4(-8.30f, 0f, 180.0f, 110f),
                // 火刑场角落
                new Vector4(-12.40f, 0f, 171.0f, 0f), new Vector4(12.40f, 0f, 147.5f, 80f), new Vector4(12.40f, 0f, 171.0f, 160f),
                // 旧教堂废墟
                new Vector4(-7.70f, 0f, 26.5f, 45f), new Vector4(7.80f, 0f, 10.5f, 125f),
                // 新大教堂前院大道（贴两侧矮墙，避开灯位 206.5 / 213.5）
                new Vector4(-5.30f, 0f, 210.5f, 20f), new Vector4(5.10f, 0f, 202.2f, 140f)
            };
            for (int i = 0; i < treePos.Length; i++)
            {
                Vector4 tp = treePos[i];
                Greybox.Instantiate(treeNames[i], AssetPaths.CatMortal, roots.Environment, new Vector3(tp.x, tp.y, tp.z), Quaternion.Euler(0f, tp.w, 0f), treeNames[i] + "_" + i);
            }

            // 人间道具（柴堆 / 木板车 / 木桶箱笼堆；CatMortal）：成簇贴墙脚，避开房门、灯位与交互点
            string[] mortalPropNames =
            {
                "Prop_FirewoodStack", "Prop_MortalBarrels", "Prop_HandCart", "Prop_FirewoodStack", "Prop_HandCart", "Prop_MortalBarrels",
                "Prop_MortalBarrels", "Prop_FirewoodStack", "Prop_HandCart", "Prop_MortalBarrels", "Prop_FirewoodStack",
                "Prop_MortalBarrels", "Prop_HandCart", "Prop_FirewoodStack",
                "Prop_MortalBarrels", "Prop_HandCart", "Prop_FirewoodStack",
                "Prop_FirewoodStack", "Prop_MortalBarrels"
            };
            Vector4[] mortalPropPos =
            {
                // 主街西侧墙脚（避开房门：门在每栋 z0-4.2；避开灯位 50/68/98/119/137）
                new Vector4(-3.50f, 0f, 53.2f, 90f), new Vector4(-3.50f, 0f, 63.5f, 90f), new Vector4(-3.50f, 0f, 74.3f, 90f),
                new Vector4(-3.50f, 0f, 101.2f, 90f), new Vector4(-3.50f, 0f, 125.6f, 90f), new Vector4(-3.50f, 0f, 130.8f, 90f),
                // 主街东侧墙脚
                new Vector4(3.50f, 0f, 52.3f, 270f), new Vector4(3.50f, 0f, 70.2f, 270f), new Vector4(3.50f, 0f, 110.4f, 270f),
                new Vector4(3.50f, 0f, 124.6f, 270f), new Vector4(3.50f, 0f, 135.6f, 270f),
                // 小广场（避开井 / 摊位 / 雕像 / 告示牌 / 广场树 / 灯位）
                new Vector4(-6.15f, 0f, 86.8f, 90f), new Vector4(6.15f, 0f, 86.4f, 270f), new Vector4(6.10f, 0f, 77.9f, 270f),
                // 孤儿院院子
                new Vector4(8.70f, 0f, 181.6f, 270f), new Vector4(-8.80f, 0f, 188.5f, 90f), new Vector4(8.80f, 0f, 195.5f, 270f),
                // 新大教堂前院大道（贴两侧矮墙，避开灯位 / 树）
                new Vector4(-6.45f, 0f, 214.6f, 90f), new Vector4(6.45f, 0f, 207.2f, 270f)
            };
            for (int i = 0; i < mortalPropPos.Length; i++)
            {
                Vector4 mp = mortalPropPos[i];
                Greybox.Instantiate(mortalPropNames[i], AssetPaths.CatMortal, roots.Environment, new Vector3(mp.x, mp.y, mp.z), Quaternion.Euler(0f, mp.w, 0f), mortalPropNames[i] + "_M" + i);
            }

            // ---------- 破败细节（15:5x）：枯树 / 瓦砾堆 / 枯草丛 ----------
            string[] deadTreeNames = { "Prop_DeadTree_A", "Prop_DeadTree_B", "Prop_DeadTree_A", "Prop_DeadTree_A", "Prop_DeadTree_B", "Prop_DeadTree_B" };
            Vector4[] deadTreePos =
            {
                new Vector4(-6.60f, 0f, 14.0f, 30f),    // 旧教堂废墟
                new Vector4(6.20f, 0f, 23.5f, 200f),
                new Vector4(-5.85f, 0f, 88.4f, 60f),    // 小广场西侧
                new Vector4(-11.60f, 0f, 149.5f, 120f), // 火刑场
                new Vector4(-6.60f, 0f, 185.0f, 10f),   // 孤儿院院子
                new Vector4(-5.30f, 0f, 200.6f, 220f)   // 大教堂前院大道
            };
            for (int i = 0; i < deadTreePos.Length; i++)
            {
                Vector4 dp = deadTreePos[i];
                Greybox.Instantiate(deadTreeNames[i], AssetPaths.CatMortal, roots.Environment, new Vector3(dp.x, dp.y, dp.z), Quaternion.Euler(0f, dp.w, 0f), deadTreeNames[i] + "_" + i);
            }

            string[] rubbleNames = { "Prop_MortalRubble_A", "Prop_MortalRubble_B", "Prop_MortalRubble_A", "Prop_MortalRubble_B", "Prop_MortalRubble_A", "Prop_MortalRubble_B", "Prop_MortalRubble_A", "Prop_MortalRubble_B", "Prop_MortalRubble_A", "Prop_MortalRubble_B", "Prop_MortalRubble_A", "Prop_MortalRubble_B" };
            Vector4[] rubblePos =
            {
                // 主街墙脚（避开房门/灯位/道具）
                new Vector4(-3.55f, 0f, 56.5f, 20f), new Vector4(3.55f, 0f, 66.0f, 140f),
                new Vector4(-3.60f, 0f, 106.5f, 70f), new Vector4(3.55f, 0f, 116.0f, 250f),
                new Vector4(-3.55f, 0f, 134.5f, 10f),
                // 小广场 / 火刑场 / 旧教堂废墟 / 孤儿院 / 前院大道
                new Vector4(-6.30f, 0f, 84.4f, 30f),
                new Vector4(13.20f, 0f, 145.0f, 60f), new Vector4(-13.00f, 0f, 173.0f, 200f),
                new Vector4(-5.50f, 0f, 5.0f, 15f), new Vector4(5.00f, 0f, 20.0f, 80f),
                new Vector4(9.00f, 0f, 189.0f, 120f),
                new Vector4(-6.50f, 0f, 203.2f, 40f)
            };
            for (int i = 0; i < rubblePos.Length; i++)
            {
                Vector4 rp = rubblePos[i];
                Greybox.Instantiate(rubbleNames[i], AssetPaths.CatMortal, roots.Environment, new Vector3(rp.x, rp.y, rp.z), Quaternion.Euler(0f, rp.w, 0f), rubbleNames[i] + "_" + i);
            }

            Vector4[] weedPos =
            {
                // 主街墙脚
                new Vector4(-3.70f, 0f, 46.5f, 0f), new Vector4(3.70f, 0f, 49.5f, 90f), new Vector4(-3.70f, 0f, 61.0f, 30f),
                new Vector4(3.70f, 0f, 76.0f, 120f), new Vector4(-3.70f, 0f, 104.5f, 60f), new Vector4(3.70f, 0f, 121.5f, 150f),
                new Vector4(-3.70f, 0f, 138.0f, 10f),
                // 小广场 / 火刑场 / 孤儿院 / 前院大道 / 废墟
                new Vector4(-6.50f, 0f, 80.0f, 45f), new Vector4(6.60f, 0f, 90.0f, 200f),
                new Vector4(13.50f, 0f, 152.0f, 70f), new Vector4(-13.50f, 0f, 166.0f, 210f),
                new Vector4(-9.50f, 0f, 186.0f, 40f), new Vector4(9.60f, 0f, 192.0f, 170f),
                new Vector4(-6.90f, 0f, 212.0f, 100f), new Vector4(6.90f, 0f, 200.8f, 240f),
                new Vector4(-8.00f, 0f, 8.0f, 20f), new Vector4(8.00f, 0f, 28.0f, 130f)
            };
            for (int i = 0; i < weedPos.Length; i++)
            {
                Vector4 wp = weedPos[i];
                Greybox.Instantiate("Prop_WeedPatch", AssetPaths.CatMortal, roots.Environment, new Vector3(wp.x, wp.y, wp.z), Quaternion.Euler(0f, wp.w, 0f), "Prop_WeedPatch_" + i);
            }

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
            // 12-24 15:1x：新大教堂相关交互点/Boss/传送门随建筑整体北移 16m
            LevelLayout.SpawnInteractable(roots.Gameplay, "Boss_bishop", new Vector3(0f, 0f, 256f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Boss_saint", new Vector3(0f, 0f, 259f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_seal_heaven", new Vector3(0f, 1.5f, 262.5f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_saint_ashes", new Vector3(-15.2f, 1.2f, 222f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_ash_price_list", new Vector3(-14.4f, 1.05f, 222.6f));
            LevelLayout.SpawnPortal(roots.Gameplay, "Portal_MortalToCelestial", new Vector3(0f, 0f, 264.7f));

            // ---------- 检查点 ----------
            LevelLayout.MakeCheckpoint(roots.Gameplay, "旧教堂废墟", new Vector3(0f, 0.1f, 8f), 0f, new Vector3(0f, 0f, 10f), new Vector3(6f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "居住区入口", new Vector3(0f, 0.1f, 42f), 0f, new Vector3(0f, 0f, 44f), new Vector3(8f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "小广场", new Vector3(0f, 0.1f, 80f), 0f, new Vector3(0f, 0f, 82f), new Vector3(8f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "旧档案库门口", new Vector3(-6.5f, 0.1f, 114.5f), 90f, new Vector3(-6.5f, 0f, 114.5f), new Vector3(3f, 3f, 3f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "火刑场入口", new Vector3(0f, 0.1f, 147.5f), 0f, new Vector3(0f, 0f, 145.2f), new Vector3(8f, 3f, 1.6f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "孤儿院", new Vector3(0f, 0.1f, 182f), 0f, new Vector3(0f, 0f, 180.2f), new Vector3(6f, 3f, 1.4f));
            // 新大教堂前厅检查点：随教堂北移 16m（触发点放在台阶前 z=217.0，重生在前厅内 221.2）
            LevelLayout.MakeCheckpoint(roots.Gameplay, "新大教堂前厅", new Vector3(0f, 0.1f, 221.2f), 0f, new Vector3(0f, 0f, 217.0f), new Vector3(6f, 3f, 1.6f));

            // ---------- Lighting：破败阴霾布光（15:5x「破败点，希望渺茫」→ 16:0x 提亮保证看清场景） ----------
            // 云层透下的弱日光（角度略抬高、强度加大，与 MortalSkybox 的 _SunDir (0.32,0.52,0.80) 对应）+ 软阴影
            LevelLayout.DirLight(roots.Lighting, new Vector3(32f, 199f, 0f), new Color(1.0f, 0.94f, 0.84f), 1.15f, true);
            // 冷灰天光补光（西南，无阴影）：阴天漫反射，把阴影面抬到可读的灰冷调而不是死黑
            LevelLayout.DirLight(roots.Lighting, new Vector3(32f, 40f, 0f), new Color(0.56f, 0.62f, 0.72f), 0.55f, false);

            // 原有场景点光：室内（档案库/侧室/前厅/中殿/祭坛）保持明亮；室外灯具白天减弱为点缀
            Color warm = new Color(1f, 0.74f, 0.48f);
            LevelLayout.PointLight(roots.Lighting, "L_Bakery", new Vector3(-3f, 2.6f, 60f), warm, 1.0f, 9f);
            LevelLayout.PointLight(roots.Lighting, "L_Flagmaker", new Vector3(3f, 2.6f, 72f), warm, 0.9f, 9f);
            LevelLayout.PointLight(roots.Lighting, "L_Plaza", new Vector3(0f, 4f, 84f), new Color(1f, 0.78f, 0.52f), 0.9f, 20f);
            LevelLayout.PointLight(roots.Lighting, "L_Street_Mid", new Vector3(0f, 4f, 102f), new Color(1f, 0.76f, 0.50f), 0.6f, 18f);
            LevelLayout.PointLight(roots.Lighting, "L_Archive", new Vector3(-14f, 2.8f, 114.5f), new Color(1f, 0.78f, 0.48f), 1.4f, 12f);
            LevelLayout.PointLight(roots.Lighting, "L_Orphanage", new Vector3(0f, 3.5f, 186f), new Color(1f, 0.76f, 0.48f), 0.8f, 16f);
            // 新大教堂室内（15:3x 哥特室内改造后改暖色烛光为主，配合蓝白高侧彩窗形成冷暖对比）
            LevelLayout.PointLight(roots.Lighting, "L_SideRoom", new Vector3(-14f, 3f, 222f), new Color(1f, 0.84f, 0.60f), 1.3f, 10f);
            LevelLayout.PointLight(roots.Lighting, "L_Narthex", new Vector3(0f, 7f, 222f), new Color(1.0f, 0.88f, 0.70f), 1.15f, 20f);
            LevelLayout.PointLight(roots.Lighting, "L_Nave_1", new Vector3(0f, 13f, 236f), new Color(1.0f, 0.86f, 0.66f), 1.35f, 32f);
            LevelLayout.PointLight(roots.Lighting, "L_Nave_2", new Vector3(0f, 13f, 252f), new Color(1.0f, 0.84f, 0.62f), 1.45f, 34f);
            LevelLayout.PointLight(roots.Lighting, "L_Altar", new Vector3(0f, 9f, 262f), new Color(1.0f, 0.78f, 0.52f), 1.7f, 28f);
            // 新增：祭坛烛台暖光 + 中殿两侧低处烛光 + 正立面门廊两侧暖光
            LevelLayout.PointLight(roots.Lighting, "L_AltarCandles", new Vector3(0f, 2.7f, 263.2f), new Color(1.0f, 0.66f, 0.34f), 1.3f, 12f);
            LevelLayout.PointLight(roots.Lighting, "L_NaveCandle_W", new Vector3(-4.6f, 2.6f, 244.5f), new Color(1.0f, 0.68f, 0.38f), 0.9f, 11f);
            LevelLayout.PointLight(roots.Lighting, "L_NaveCandle_E", new Vector3(4.6f, 2.6f, 244.5f), new Color(1.0f, 0.68f, 0.38f), 0.9f, 11f);
            LevelLayout.PointLight(roots.Lighting, "L_Facade_L", new Vector3(-6.2f, 4.2f, 216.5f), new Color(1.0f, 0.74f, 0.46f), 0.9f, 10f);
            LevelLayout.PointLight(roots.Lighting, "L_Facade_R", new Vector3(6.2f, 4.2f, 216.5f), new Color(1.0f, 0.74f, 0.46f), 0.9f, 10f);
            // 旧教堂废墟 / 火刑场补光（白天减为柔和天光填充，不再是夜间冷蓝主光）
            LevelLayout.PointLight(roots.Lighting, "L_Ruins_Court", new Vector3(0f, 4.5f, 15f), new Color(0.72f, 0.80f, 0.94f), 0.7f, 22f);
            LevelLayout.PointLight(roots.Lighting, "L_PyreYard_Lantern", new Vector3(0f, 4.5f, 159f), new Color(0.72f, 0.80f, 0.94f), 0.8f, 28f);

            // ---------- VFX ----------
            LevelLayout.SpawnVfx(roots.VFX, "FX_ColdAsh", new Vector3(0f, 8f, 159f));
            // 低空薄雾（广场 / 主街中段 / 火刑场 / 孤儿院）
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalMist", new Vector3(0f, 1.6f, 84f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalMist", new Vector3(0f, 1.6f, 110f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalMist", new Vector3(0f, 1.6f, 159f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalMist", new Vector3(0f, 1.6f, 188f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalMist", new Vector3(0f, 1.6f, 208f));
            // 破败氛围：缓慢飘浮的灰白尘絮（主街 / 小广场 / 火刑场 / 前院大道）
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalDust", new Vector3(0f, 4f, 55f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalDust", new Vector3(0f, 4f, 85f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalDust", new Vector3(0f, 4f, 115f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalDust", new Vector3(0f, 4f, 150f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_MortalDust", new Vector3(0f, 4f, 205f));

            // ---------- 场景系统 ----------
            LevelLayout.AddSceneSystems(roots.Gameplay, roots.Lighting, level, level.spawnPosition, level.spawnYaw);

            // ---------- 后处理：破败灰冷电影感（提亮曝光、轻暗角，暖窗/街灯仍是灰调里的微光，仅人间关） ----------
            Camera mainCam = Object.FindObjectOfType<Camera>();
            if (mainCam != null)
            {
                CinematicPost post = mainCam.gameObject.AddComponent<CinematicPost>();
                post.effectMaterial = MaterialLibrary.MortalPostFx;
                post.threshold = 1.0f;
                post.softKnee = 0.6f;
                post.intensity = 0.55f;
                post.iterations = 5;
                post.spread = 0.9f;
                post.exposure = 1.08f;
                post.saturation = 0.86f;
                post.contrast = 1.03f;
                post.tint = new Color(0.99f, 1.0f, 1.02f, 1f);
                post.vignette = 0.24f;
            }

            MortalDawn.Apply();
            EditorSceneManager.SaveScene(scene, AssetPaths.Scene("02_Mortal"));
        }
    }
}
