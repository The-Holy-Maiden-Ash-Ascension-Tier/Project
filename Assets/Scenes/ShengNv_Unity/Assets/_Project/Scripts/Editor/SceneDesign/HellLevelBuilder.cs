using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Data;
using ShengNv.Rendering;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 01_Hell 关卡装配：只摆放区域模块 Prefab、交互实体 Prefab、灯光、VFX 与检查点。
    /// 路线（曲折 + 上下坡，模块见 HellRouteBuilder）：火刑场（46×46）→ 入口小院 → 东向石坡上行(+3.0)
    /// → 东侧高台广场 → 北向石坡下行(0.8) → 西向横街（上坡 2.8、下坡 0.8）→ 西侧转角
    /// → 北向石坡上行(2.6) → 东向长坡下行(0) → 圣门前小院 → 旧教堂前院（26m 宽）→ 旧教堂 → 守火者 → 传送门。
    /// 火刑场放大后，街道及之后的区域相对旧坐标整体北移 DZ=10m。
    /// </summary>
    public static class HellLevelBuilder
    {
        const float DZ = 10f;

        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            LevelDef level = DataAssetBuilder.LoadLevel("01_Hell");
            LevelLayout.ApplyLevelPreview(level);
            SceneRoots roots = LevelLayout.CreateRoots();

            // ---------- Environment：区域模块 ----------
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatBurningGround, "BurningGround_Hell", Vector3.zero);
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatResidential, "Street_Hell", new Vector3(0f, 0f, 25f + DZ));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatResidential, "Forecourt_Hell", new Vector3(0f, 0f, 125f + DZ));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatOldChurch, "OldChurch_Complete", new Vector3(0f, 0f, 130f + DZ));

            // ---------- 地狱美术场景件（红天/熔岩/哥特剪影/巨门/岩堆/教堂哥特加冠） ----------
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatHell, "Skyline_Hell", Vector3.zero);
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatHell, "LavaCracks_Hell", Vector3.zero);
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatHell, "Gate_Hell", new Vector3(-19.2f, 0f, 4.0f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatHell, "Rocks_Hell_A", new Vector3(19.0f, 0f, -19.2f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatHell, "Rocks_Hell_B", new Vector3(-18.8f, 0f, 19.4f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatHell, "Rocks_Hell_C", new Vector3(19.0f, 0f, 19.2f));
            LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatHell, "OldChurch_GothicCrown", new Vector3(0f, 0f, 130f + DZ));

            // ---------- 场景细节：火盆（石座+粒子火焰） ----------
            Vector3[] brazierPos =
            {
                // 火刑场四角 + 巨门两侧
                new Vector3(-15.5f, 0f, -15.5f), new Vector3(15.5f, 0f, -15.5f),
                new Vector3(15.5f, 0f, 15.5f), new Vector3(-15.5f, 0f, 15.5f),
                new Vector3(-15.9f, 0f, 8.8f), new Vector3(-15.9f, 0f, -0.8f),
                // 入口小院两侧
                new Vector3(-6.3f, 0f, 46.5f), new Vector3(6.3f, 0f, 46.5f),
                // 东侧高台广场四角（台面 y=3.0，广场 24..58 × 16..60）
                new Vector3(26.5f, 3.0f, 28.5f), new Vector3(48.5f, 3.0f, 28.5f),
                new Vector3(48.5f, 3.0f, 57.5f), new Vector3(26.5f, 3.0f, 57.5f),
                // 西向横街中段战斗平台（台面 y=2.8，x -12..12, z 84..102）
                new Vector3(10.2f, 2.8f, 86.0f), new Vector3(-10.2f, 2.8f, 99.8f),
                // 西侧转角平台（台面 y=0.8）
                new Vector3(-30.2f, 0.8f, 90.2f), new Vector3(-36.2f, 0.8f, 90.2f),
                // 圣门前小院（地面 y=0）
                new Vector3(-6.3f, 0f, 132f), new Vector3(6.3f, 0f, 132f)
            };
            for (int i = 0; i < brazierPos.Length; i++)
            {
                LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatHell, "Prop_HellBrazier", brazierPos[i]);
            }
            // 火盆光源（火刑场 6 + 入口小院 1 + 广场 2 + 横街 1 + 西转角 1 + 圣门前 1 共 12 盏）
            int[] litBraziers = { 0, 1, 2, 3, 4, 5, 6, 8, 10, 12, 14, 16 };
            for (int i = 0; i < litBraziers.Length; i++)
            {
                Vector3 p = brazierPos[litBraziers[i]];
                LevelLayout.PointLight(roots.Lighting, "L_Brazier_" + litBraziers[i], new Vector3(p.x, p.y + 1.9f, p.z), new Color(1f, 0.44f, 0.17f), 1.28f, 13f);
            }

            // ---------- 场景细节：墙面火把（偏暗路段补光；Vector4 = x, y, z, yaw；y = 该处地面高度 + 挂高，yaw = 墙面朝外方向） ----------
            // 只放在没有主灯直射的暗墙上：火刑场暗角 / 东向石坡 / 东广场围墙 / 横街上坡与中段暗角 / 横街下坡 / 西北转角 / 终点长坡
            Vector4[] torchList =
            {
                // 火刑场北走廊两侧（连接火刑场与入口小院，原先无灯、截图里全黑）
                new Vector4(-5.0f, 1.9f, 27.5f, 90f), new Vector4(5.0f, 1.9f, 31.5f, 270f),
                // 火刑场（墙内表面 x/z = ±23.0，墙高 7.5，挂高 2.6；避开内壁扶壁）：北墙走廊两侧（x=±14）+ 东墙两处（z=±9.25）
                new Vector4(-14f, 2.6f, 23.0f, 180f), new Vector4(14f, 2.6f, 23.0f, 180f),
                new Vector4(23.0f, 2.6f, -9.25f, 270f), new Vector4(23.0f, 2.6f, 9.25f, 270f),
                // 东向石坡（x 8→24，坡面 0→3.0；南墙 z=36.35 朝 +z，北墙 z=45.65 朝 -z）
                new Vector4(12f, 2.90f, 36.35f, 0f), new Vector4(16f, 3.57f, 45.65f, 180f), new Vector4(21f, 4.40f, 36.35f, 0f),
                // 东侧高台广场围墙（台面 y=3.0，墙高 6.0，挂高 2.0）：西墙两段 + 北墙两段（避开西侧坡口 z36..46 与北侧坡口 x28..38）
                new Vector4(24.35f, 5.0f, 24f, 90f), new Vector4(24.35f, 5.0f, 52f, 90f),
                new Vector4(26f, 5.0f, 59.65f, 180f), new Vector4(44f, 5.0f, 59.65f, 180f), new Vector4(52f, 5.0f, 59.65f, 180f),
                // 横街上坡（x 28→12，坡面 0.8→2.8）：南墙 z=88.35 朝 +z，北墙 z=97.65 朝 -z
                new Vector4(16f, 4.20f, 88.35f, 0f), new Vector4(16f, 4.20f, 97.65f, 180f),
                new Vector4(23f, 3.33f, 88.35f, 0f), new Vector4(23f, 3.33f, 97.65f, 180f),
                // 横街中段平台（台面 y=2.8，墙高 6.0，挂高 1.9）：补两处无火盆光的暗角（西南 / 东北）
                new Vector4(-7.5f, 4.7f, 84.35f, 0f), new Vector4(7.5f, 4.7f, 101.65f, 180f),
                // 横街下坡（x -12→-28，坡面 2.8→0.8）
                new Vector4(-18f, 3.95f, 88.35f, 0f), new Vector4(-24f, 3.20f, 97.65f, 180f),
                // 西北转角平台（台面 y=2.6，原先没有专属灯）：西墙 + 北墙
                new Vector4(-37.65f, 4.5f, 118f, 90f), new Vector4(-37.65f, 4.5f, 124f, 90f), new Vector4(-33f, 4.5f, 128.65f, 180f),
                // 终点长坡（x -28→-8，坡面 2.6→0）：南墙 z=119.35 朝 +z，北墙 z=128.65 朝 -z
                new Vector4(-23f, 2.55f, 119.35f, 0f), new Vector4(-19f, 3.07f, 128.65f, 180f), new Vector4(-13f, 3.85f, 119.35f, 0f)
            };
            for (int i = 0; i < torchList.Length; i++)
            {
                Vector4 t = torchList[i];
                Vector3 tp = new Vector3(t.x, t.y, t.z);
                Quaternion tr = Quaternion.Euler(0f, t.w, 0f);
                Greybox.Instantiate("Prop_HellTorch", AssetPaths.CatHell, roots.Environment, tp, tr);
                Vector3 flame = tp + tr * new Vector3(0f, 0.60f, 0.52f);
                LevelLayout.PointLight(roots.Lighting, "L_Torch_" + i, flame, new Color(1f, 0.52f, 0.22f), 1.55f, 11f);
            }

            // ---------- 场景细节：硫磺火口（动态蓝焰 + 上升火星 + 硫烟 + 闪烁蓝光；无碰撞装饰） ----------
            // Vector4 = x, y, z, yaw；scale 见 sulfurScale；光色 (0.42,0.66,1.0)、基础强度 1.5、范围 8.5m，挂 FireFlicker 闪烁
            Vector4[] sulfurList =
            {
                // 火刑场四角内侧（避开火葬柱、火盆与岩堆）
                new Vector4(-10.5f, 0f, 16.5f, 20f), new Vector4(11.0f, 0f, -16.0f, 70f), new Vector4(16.5f, 0f, 10.5f, 140f), new Vector4(-17.0f, 0f, -10.0f, 210f),
                // 东侧高台广场（台面 y=3.0）
                new Vector4(29.0f, 3.0f, 32.0f, 0f), new Vector4(45.5f, 3.0f, 31.5f, 60f), new Vector4(40.5f, 3.0f, 55.5f, 120f),
                // 东转角平台（y=0.8）
                new Vector4(33.0f, 0.8f, 95.5f, 20f),
                // 横街中段平台（台面 y=2.8）
                new Vector4(5.5f, 2.8f, 100.0f, 45f), new Vector4(-5.5f, 2.8f, 86.0f, 225f),
                // 西转角平台（y=0.8）
                new Vector4(-35.5f, 0.8f, 92.8f, 30f),
                // 西北转角平台（台面 y=2.6）
                new Vector4(-30.5f, 2.6f, 116.5f, 0f),
                // 终点平段（y=0）
                new Vector4(-4.5f, 0f, 123.0f, 30f),
                // Boss 房（旧教堂中殿，y=0）：两座分列中轴两侧
                new Vector4(-10.0f, 0f, 149.0f, 40f), new Vector4(10.0f, 0f, 169.0f, 200f)
            };
            float[] sulfurScale = { 1.0f, 1.1f, 0.95f, 1.05f, 1.15f, 1.0f, 1.1f, 1.0f, 1.0f, 1.05f, 0.95f, 1.1f, 1.0f, 1.15f, 1.15f };
            for (int i = 0; i < sulfurList.Length; i++)
            {
                Vector4 s = sulfurList[i];
                Vector3 sp = new Vector3(s.x, s.y, s.z);
                GameObject vent = Greybox.Instantiate("Prop_SulfurVent", AssetPaths.CatHell, roots.Environment, sp, Quaternion.Euler(0f, s.w, 0f));
                if (vent != null) vent.transform.localScale = Vector3.one * sulfurScale[i];
                Light l = LevelLayout.PointLight(roots.Lighting, "L_Sulfur_" + i, sp + new Vector3(0f, 1.15f, 0f), new Color(0.42f, 0.66f, 1.0f), 1.5f, 8.5f);
                FireFlicker flick = l.gameObject.AddComponent<FireFlicker>();
                flick.minFactor = 0.72f;
                flick.maxFactor = 1.22f;
                flick.speed = 5.4f;
                flick.positionJitter = 0.22f;
            }

            // ---------- 场景细节：动态岩浆（不均匀分布：只堆在某些墙脚/角落，其余路段不放，避免满地图铺） ----------
            // 地面熔岩簇：复用 LavaCracks_Small（ShengNv/Lava 流动着色器，贴地 3.5cm、无碰撞）。Vector4 = x, y, z, yaw
            Vector4[] lavaClusterList =
            {
                new Vector4(-4.2f, 0f, 44.0f, 20f),      // 入口小院西侧墙脚
                new Vector4(29.3f, 3.0f, 53.0f, 25f),    // 东侧广场西北角
                new Vector4(45.5f, 3.0f, 28.0f, 70f),    // 东侧广场东南
                new Vector4(31.5f, 0.8f, 85.0f, 15f),    // 东转角平台
                new Vector4(-8.2f, 2.8f, 99.0f, 25f),    // 横街中段平台西北墙脚
                new Vector4(-32.8f, 0.8f, 94.0f, 30f),   // 西转角平台
                new Vector4(-34.5f, 2.6f, 123.0f, 10f),  // 西北转角平台
                new Vector4(2.8f, 0f, 126.0f, 45f),      // 终点平段
                new Vector4(12.8f, 0f, 157.5f, 15f),     // Boss 房东侧墙脚
                new Vector4(-12.8f, 0f, 160.0f, 70f)     // Boss 房西侧墙脚
            };
            float[] lavaClusterScale = { 1.2f, 1.45f, 1.35f, 1.0f, 1.35f, 0.95f, 1.05f, 1.05f, 1.55f, 1.45f };
            for (int i = 0; i < lavaClusterList.Length; i++)
            {
                Vector4 c = lavaClusterList[i];
                Vector3 cp = new Vector3(c.x, c.y, c.z);
                GameObject lava = Greybox.Instantiate("LavaCracks_Small", AssetPaths.CatHell, roots.Environment, cp, Quaternion.Euler(0f, c.w, 0f), "LavaCluster_" + i);
                if (lava != null) lava.transform.localScale = new Vector3(lavaClusterScale[i], 1f, lavaClusterScale[i]);
            }

            // 墙上下淌的熔岩：Prop_LavaFall（墙缝 + 竖直流动 Quad + 墙脚熔池），原点 = 墙上裂缝；Vector4 = x, 地面 y, z, yaw
            Vector4[] lavaFallList =
            {
                new Vector4(-8.0f, 0f, 23.0f, 180f),     // 火刑场北墙（走廊西侧）
                new Vector4(23.0f, 0f, 2.8f, 270f),      // 火刑场东墙（扶壁之间）
                new Vector4(48.0f, 3.0f, 59.65f, 180f),  // 东侧广场北墙
                new Vector4(31.2f, 0.8f, 97.65f, 180f),  // 东转角平台北墙
                new Vector4(-3.2f, 2.8f, 101.65f, 180f), // 横街中段平台北墙
                new Vector4(-37.65f, 0.8f, 95.8f, 90f),  // 西转角平台西墙
                new Vector4(-37.65f, 2.6f, 121.0f, 90f), // 西北转角平台西墙
                new Vector4(-7.65f, 0f, 133.8f, 90f),    // 圣门前小院西墙
                new Vector4(17.7f, 0f, 158.0f, 270f),    // Boss 房东墙（两扇彩窗之间）
                new Vector4(-17.7f, 0f, 159.5f, 90f)     // Boss 房西墙（门洞与立柱之间）
            };
            float[] lavaFallW = { 1.30f, 1.20f, 1.10f, 1.15f, 1.15f, 1.05f, 1.00f, 0.95f, 1.35f, 1.40f };
            float[] lavaFallH = { 1.72f, 1.70f, 0.67f, 1.18f, 0.72f, 1.18f, 0.72f, 0.76f, 2.30f, 2.70f };
            for (int i = 0; i < lavaFallList.Length; i++)
            {
                Vector4 f = lavaFallList[i];
                float ws = lavaFallW[i], hs = lavaFallH[i];
                float h = 4.2f * hs;
                Vector3 top = new Vector3(f.x, f.y + 0.02f + h, f.z);
                Quaternion rot = Quaternion.Euler(0f, f.w, 0f);
                GameObject fall = Greybox.Instantiate("Prop_LavaFall", AssetPaths.CatHell, roots.Environment, top, rot);
                if (fall != null) fall.transform.localScale = new Vector3(ws, hs, 1f);
                Vector3 splash = top + rot * new Vector3(0f, -(h + 0.02f) + 0.03f, 0.52f);
                Light l = LevelLayout.PointLight(roots.Lighting, "L_LavaFall_" + i, splash + new Vector3(0f, 0.8f, 0f), new Color(1f, 0.44f, 0.16f), 1.5f, 8.5f);
                FireFlicker ff = l.gameObject.AddComponent<FireFlicker>();
                ff.minFactor = 0.78f;
                ff.maxFactor = 1.16f;
                ff.speed = 2.3f;
                ff.positionJitter = 0.05f;
            }

            // ---------- 场景细节：地狱装饰物件（木箱/木桶/破板车/骸骨/链柱/残旗/兵器架，纯装饰无碰撞，成簇贴墙摆） ----------
            Vector4[] propList =
            {
                // 火刑场墙脚 / 角落
                new Vector4(20.6f, 0f, 5.8f, 200f), new Vector4(-21.4f, 0f, -6.5f, 35f), new Vector4(-8.6f, 0f, -19.6f, 20f),
                new Vector4(8.4f, 0f, 20.2f, 0f), new Vector4(-18.6f, 0f, 11.2f, 65f), new Vector4(18.6f, 0f, -12.0f, 250f),
                // 入口小院
                new Vector4(5.6f, 0f, 46.4f, 190f), new Vector4(-6.4f, 0f, 38.2f, 100f),
                // 东侧高台广场（台面 y=3.0）
                new Vector4(25.6f, 3f, 19.2f, 25f), new Vector4(56.5f, 3f, 30.2f, 200f), new Vector4(25.4f, 3f, 56.6f, 80f), new Vector4(41.0f, 3f, 58.4f, 0f),
                // 东转角平台
                new Vector4(36.6f, 0.8f, 96.4f, 220f),
                // 横街中段平台（台面 y=2.8）
                new Vector4(10.3f, 2.8f, 85.3f, 300f), new Vector4(-10.9f, 2.8f, 91.0f, 90f), new Vector4(10.8f, 2.8f, 100.6f, 0f),
                // 西转角平台
                new Vector4(-31.0f, 0.8f, 96.8f, 15f),
                // 西北转角平台（台面 y=2.6）
                new Vector4(-36.4f, 2.6f, 126.6f, 60f), new Vector4(-35.8f, 2.6f, 115.6f, 90f),
                // 终点平段 / 圣门前小院
                new Vector4(6.6f, 0f, 121.4f, 250f), new Vector4(-6.4f, 0f, 128.0f, 10f),
                new Vector4(6.4f, 0f, 130.2f, 40f), new Vector4(6.9f, 0f, 133.6f, 270f),
                // 旧教堂前院（x ±13，z 135..140）：贴西墙放破板车，避开前院两只小怪 (-6,137.5)/(6,138) 与教堂门洞
                new Vector4(-10.5f, 0f, 137.4f, 40f)
            };
            string[] propNames =
            {
                "Prop_CrateStack", "Prop_BarrelGroup", "Prop_BonePile", "Prop_ChainPost", "Prop_BrokenCart", "Prop_WeaponRack",
                "Prop_CrateStack", "Prop_BarrelGroup",
                "Prop_CrateStack", "Prop_BarrelGroup", "Prop_BannerPole", "Prop_WeaponRack",
                "Prop_BarrelGroup",
                "Prop_CrateStack", "Prop_ChainPost", "Prop_BonePile",
                "Prop_CrateStack",
                "Prop_BarrelGroup", "Prop_BannerPole",
                "Prop_BarrelGroup", "Prop_CrateStack", "Prop_BonePile", "Prop_BannerPole", "Prop_BrokenCart"
            };
            for (int i = 0; i < propList.Length; i++)
            {
                Vector4 p = propList[i];
                Greybox.Instantiate(propNames[i], AssetPaths.CatHell, roots.Environment, new Vector3(p.x, p.y, p.z), Quaternion.Euler(0f, p.w, 0f), propNames[i] + "_" + i);
            }

            // ---------- 场景细节：碎石堆 ----------
            string[] rubblePrefabs = { "Prop_Rubble_A", "Prop_Rubble_B", "Prop_Rubble_A", "Prop_Rubble_B", "Prop_Rubble_A", "Prop_Rubble_B", "Prop_Rubble_A", "Prop_Rubble_B", "Prop_Rubble_A", "Prop_Rubble_B", "Prop_Rubble_A", "Prop_Rubble_B", "Prop_Rubble_A", "Prop_Rubble_B" };
            Vector3[] rubblePos =
            {
                // 火刑场墙脚（原有）
                new Vector3(-20.6f, 0f, -9.5f), new Vector3(20.4f, 0f, 7f),
                new Vector3(-8.5f, 0f, 20.5f), new Vector3(9.5f, 0f, -20.4f),
                new Vector3(20.3f, 0f, -9f),
                // 入口小院
                new Vector3(-6.8f, 0f, 46.5f), new Vector3(6.8f, 0f, 35f),
                // 东侧高台广场（台面 y=3.0）
                new Vector3(25.4f, 3.0f, 30.5f), new Vector3(49.0f, 3.0f, 30.5f), new Vector3(44.5f, 3.0f, 58.2f),
                // 西向横街中段战斗平台（台面 y=2.8）
                new Vector3(10.8f, 2.8f, 100.3f), new Vector3(-10.8f, 2.8f, 85.6f),
                // 西侧转角平台（台面 y=0.8）
                new Vector3(-36.8f, 0.8f, 96.5f),
                // 圣门前小院（地面 y=0）
                new Vector3(-7.0f, 0f, 128f), new Vector3(7.0f, 0f, 134f)
            };
            for (int i = 0; i < rubblePos.Length; i++)
            {
                LevelLayout.SpawnArea(roots.Environment, AssetPaths.CatHell, rubblePrefabs[i % rubblePrefabs.Length], rubblePos[i]);
            }

            // ---------- Gameplay：交互实体 / 检查点 / 传送门 ----------
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_burn_verdict", new Vector3(1.8f, 0.5f, 1.8f));
            // 亡魂与锁链：东侧高台广场（台面 y=3.0），靠近石坡出口一侧
            LevelLayout.SpawnInteractable(roots.Gameplay, "NPC_soul", new Vector3(31.2f, 3.0f, 53.5f));
            Greybox.Instantiate("SoulChains", AssetPaths.CatOldChurch, roots.Gameplay, new Vector3(28.2f, 3.0f, 54.5f));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_keeper_journal", new Vector3(-20.5f, 1.15f, 156f + DZ));
            // Boss 房（中殿 36×40，x ±18，z 146..186）：只有 Boss，场地中央偏北
            LevelLayout.SpawnInteractable(roots.Gameplay, "Boss_guardian", new Vector3(0f, 0f, 158f + DZ));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_writ_guardian", new Vector3(1.4f, 0.7f, 158f + DZ));
            LevelLayout.SpawnInteractable(roots.Gameplay, "Item_seal_hell", new Vector3(-1.4f, 0.7f, 158f + DZ));
            LevelLayout.SpawnPortal(roots.Gameplay, "Portal_HellToMortal", new Vector3(0f, 0f, 175.4f + DZ));

            LevelLayout.MakeCheckpoint(roots.Gameplay, "火刑场起点", new Vector3(0f, 0.1f, -13f), 0f, new Vector3(0f, 0f, -10f), new Vector3(10f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "居住区入口", new Vector3(0f, 0.1f, 37f), 0f, new Vector3(0f, 0.2f, 35.2f), new Vector3(10f, 3f, 2f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "东侧广场", new Vector3(27f, 3.1f, 39f), 0f, new Vector3(29f, 3.0f, 41f), new Vector3(8f, 3f, 8f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "升降横街", new Vector3(0f, 2.9f, 93f), 270f, new Vector3(12f, 2.9f, 93f), new Vector3(6f, 3f, 8f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "西侧转角", new Vector3(-33f, 0.9f, 91.5f), 0f, new Vector3(-33f, 0.8f, 94.5f), new Vector3(8f, 3f, 3f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "圣门前", new Vector3(0f, 0.1f, 132f), 0f, new Vector3(0f, 0.2f, 129.6f), new Vector3(8f, 3f, 1.4f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "旧教堂前厅", new Vector3(0f, 0.1f, 133f + DZ), 0f, new Vector3(0f, 0f, 131.2f + DZ), new Vector3(4f, 3f, 1.6f));
            LevelLayout.MakeCheckpoint(roots.Gameplay, "Boss场地入口", new Vector3(0f, 0.1f, 143f + DZ), 0f, new Vector3(0f, 0f, 145f + DZ), new Vector3(24f, 3f, 2f));

            // ---------- 敌人位置占位（小怪 33 / 精英 2；先用灰盒物体标位置，无 AI） ----------
            // 说明：group = 同一遭遇组（建议一起触发/清完再开门），yaw 0 朝北(+z)，180 朝南(-z)。
            // Boss 房（中殿）不放任何小怪/精英，只留 Boss_guardian。
            Transform gp = roots.Gameplay;

            // 火刑场（出生点区域）：不放任何小怪/精英 —— 出生保护，2026-12-24 起不再摆怪（原 hell_pyre 组 3 只已删）

            // 入口小院（2 小怪）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_CourtA01", new Vector3(-4.2f, 0f, 41.5f), 180f, "hell_courta", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_CourtA01", new Vector3(4.5f, 0f, 44.5f), 200f, "hell_courta", 1);

            // 东侧高台广场（5 小怪 + 精英·地狱狱卒 1；战斗区约 26×34）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_Plaza01", new Vector3(28.5f, 3f, 39f), 90f, "hell_plaza", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_Plaza02", new Vector3(31f, 3f, 49f), 60f, "hell_plaza", 1);
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_Plaza03", new Vector3(42f, 3f, 50f), 300f, "hell_plaza", 2);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_Plaza01", new Vector3(43f, 3f, 40f), 270f, "hell_plaza", 3);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_Plaza02", new Vector3(33f, 3f, 57.5f), 180f, "hell_plaza", 4);
            LevelLayout.SpawnEnemy(gp, "Elite_HellWarden", "Elite_HellWarden_Plaza", new Vector3(37f, 3f, 43f), 180f, "hell_plaza", 5);

            // 东侧下行坡 + 东转角（2 小怪；y 随坡面）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_EastRoad01", new Vector3(33f, 1.9f, 70f), 180f, "hell_eastroad", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_EastCorner01", new Vector3(32f, 0.8f, 86f), 180f, "hell_eastroad", 1);

            // 横街上坡（2 小怪）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_CrossUp01", new Vector3(20f, 1.8f, 93f), 270f, "hell_cross_east", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_CrossUp01", new Vector3(15.5f, 2.3625f, 93f), 270f, "hell_cross_east", 1);

            // 横街中段战斗平台（5 小怪 + 精英·焚火祭司 1；战斗区 24×18）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_CrossMid01", new Vector3(-8f, 2.8f, 88.5f), 45f, "hell_cross_mid", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_CrossMid02", new Vector3(8f, 2.8f, 89f), 135f, "hell_cross_mid", 1);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_CrossMid01", new Vector3(-8.5f, 2.8f, 98f), 300f, "hell_cross_mid", 2);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_CrossMid02", new Vector3(8.5f, 2.8f, 97.5f), 240f, "hell_cross_mid", 3);
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_CrossMid03", new Vector3(0f, 2.8f, 86.5f), 180f, "hell_cross_mid", 4);
            LevelLayout.SpawnEnemy(gp, "Elite_FlamePriest", "Elite_FlamePriest_CrossMid", new Vector3(0f, 2.8f, 93f), 180f, "hell_cross_mid", 5);

            // 横街下坡（2 小怪）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_CrossDown01", new Vector3(-18f, 2.05f, 93f), 90f, "hell_cross_west", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_CrossDown01", new Vector3(-23f, 1.425f, 93f), 90f, "hell_cross_west", 1);

            // 西侧转角平台（2 小怪）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_WestCorner01", new Vector3(-34f, 0.8f, 95.5f), 0f, "hell_westcorner", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_WestCorner01", new Vector3(-30f, 0.8f, 91.5f), 45f, "hell_westcorner", 1);

            // 西侧上行坡（3 小怪）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_WestRoad01", new Vector3(-33f, 1.475f, 104f), 0f, "hell_westroad", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_WestRoad02", new Vector3(-31f, 1.8125f, 107f), 0f, "hell_westroad", 1);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_WestRoad01", new Vector3(-34.5f, 2.15f, 110f), 180f, "hell_westroad", 2);

            // 西北转角平台（2 小怪）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_NWCorner01", new Vector3(-35.5f, 2.6f, 119.5f), 90f, "hell_nwcorner", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_NWCorner01", new Vector3(-30.5f, 2.6f, 125f), 0f, "hell_nwcorner", 1);

            // 终点长坡下行（3 小怪）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_FinalRoad01", new Vector3(-24f, 2.08f, 124f), 270f, "hell_finalroad", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_FinalRoad02", new Vector3(-18f, 1.3f, 124f), 270f, "hell_finalroad", 1);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_FinalRoad01", new Vector3(-12f, 0.52f, 125.5f), 270f, "hell_finalroad", 2);

            // 终点平段 + 圣门前小院（3 小怪）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_GateCourt01", new Vector3(3f, 0f, 123.5f), 180f, "hell_gatecourt", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_GateCourt01", new Vector3(-4f, 0f, 126f), 150f, "hell_gatecourt", 1);
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_GateCourt02", new Vector3(3.5f, 0f, 131.5f), 180f, "hell_gatecourt", 2);

            // 旧教堂前院（2 小怪）
            LevelLayout.SpawnEnemy(gp, "Mob_HellHusk", "Mob_HellHusk_Forecourt01", new Vector3(-6f, 0f, 137.5f), 135f, "hell_forecourt", 0);
            LevelLayout.SpawnEnemy(gp, "Mob_AshCrawler", "Mob_AshCrawler_Forecourt01", new Vector3(6f, 0f, 138f), 225f, "hell_forecourt", 1);

            // 旧教堂中殿 = Boss 房：只有守火者 Boss，不放小怪/精英（场地 36×40 全空）

            // ---------- Lighting：场景级灯光设计 ----------
            // 12-24 视觉调参：方向光压暗偏红；11:1x 再提回亮度（0.72、更暖），保证整体能看清路
            LevelLayout.DirLight(roots.Lighting, new Vector3(52f, -28f, 0f), new Color(1.0f, 0.42f, 0.26f), 0.72f, true);
            LevelLayout.PointLight(roots.Lighting, "L_Pyre", new Vector3(0f, 8.8f, 0f), new Color(1f, 0.40f, 0.14f), 3.2f, 46f, true);
            LevelLayout.PointLight(roots.Lighting, "L_PyreFill", new Vector3(0f, 2.2f, -1.8f), new Color(1f, 0.42f, 0.15f), 1.4f, 16f);
            LevelLayout.PointLight(roots.Lighting, "L_Gate", new Vector3(-17.4f, 2.6f, 4.0f), new Color(1f, 0.38f, 0.13f), 1.9f, 16f);
            // 曲折主街：各段光源（位置随台面抬高）
            LevelLayout.PointLight(roots.Lighting, "L_CourtA", new Vector3(0f, 3.6f, 41f), new Color(1f, 0.42f, 0.17f), 1.85f, 22f);
            LevelLayout.PointLight(roots.Lighting, "L_PlazaEast", new Vector3(38f, 7.0f, 42f), new Color(1f, 0.43f, 0.18f), 2.9f, 40f);
            LevelLayout.PointLight(roots.Lighting, "L_EastRoad", new Vector3(33f, 5.8f, 72f), new Color(1f, 0.40f, 0.16f), 2.15f, 26f);
            LevelLayout.PointLight(roots.Lighting, "L_EastCorner", new Vector3(33f, 4.2f, 89f), new Color(1f, 0.42f, 0.17f), 1.7f, 22f);
            LevelLayout.PointLight(roots.Lighting, "L_CrossMid", new Vector3(0f, 6.4f, 93f), new Color(1f, 0.44f, 0.19f), 2.8f, 36f);
            LevelLayout.PointLight(roots.Lighting, "L_WestCorner", new Vector3(-33f, 4.0f, 93f), new Color(1f, 0.42f, 0.17f), 1.8f, 22f);
            LevelLayout.PointLight(roots.Lighting, "L_WestRoad", new Vector3(-33f, 5.6f, 107f), new Color(1f, 0.40f, 0.16f), 2.05f, 26f);
            LevelLayout.PointLight(roots.Lighting, "L_FinalCourt", new Vector3(0f, 3.6f, 131f), new Color(1f, 0.45f, 0.19f), 2.05f, 24f);
            // 前院 / 旧教堂（原有）
            LevelLayout.PointLight(roots.Lighting, "L_Forecourt", new Vector3(0f, 5f, 127f + DZ), new Color(1f, 0.42f, 0.17f), 2.15f, 25f);
            LevelLayout.PointLight(roots.Lighting, "L_Narthex", new Vector3(0f, 5f, 133f + DZ), new Color(1f, 0.48f, 0.22f), 1.1f, 14f);
            LevelLayout.PointLight(roots.Lighting, "L_Nave_1", new Vector3(0f, 11f, 144f + DZ), new Color(1f, 0.46f, 0.21f), 2.2f, 38f);
            LevelLayout.PointLight(roots.Lighting, "L_Nave_2", new Vector3(0f, 11f, 158f + DZ), new Color(1f, 0.45f, 0.19f), 2.6f, 44f);
            LevelLayout.PointLight(roots.Lighting, "L_Nave_3", new Vector3(0f, 11f, 170f + DZ), new Color(1f, 0.50f, 0.23f), 2.2f, 38f);
            LevelLayout.PointLight(roots.Lighting, "L_Inquisition", new Vector3(-20.5f, 3.2f, 145f + DZ), new Color(1f, 0.46f, 0.23f), 0.9f, 13f);
            LevelLayout.PointLight(roots.Lighting, "L_KeeperRoom", new Vector3(-20.5f, 3.2f, 156f + DZ), new Color(1f, 0.52f, 0.27f), 1.0f, 13f);
            LevelLayout.PointLight(roots.Lighting, "L_Portal", new Vector3(0f, 2f, 175f + DZ), new Color(1f, 0.55f, 0.23f), 1.9f, 13f);
            for (int i = 0; i < 4; i++)
            {
                float x = (i % 2 == 0) ? -15.5f : 15.5f;
                float z = (i < 2) ? 147f + DZ : 167f + DZ;
                LevelLayout.PointLight(roots.Lighting, "L_NaveBrazier_" + i, new Vector3(x, 1.8f, z), new Color(1f, 0.45f, 0.18f), 1.0f, 11f);
            }

            // ---------- VFX：粒子 Prefab ----------
            LevelLayout.SpawnVfx(roots.VFX, "FX_PyreFire", new Vector3(0f, 1.2f, 0f));
            GameObject gateFire = Greybox.Instantiate("FX_PyreFire", AssetPaths.CatVFX, roots.VFX, new Vector3(-18.3f, 2.0f, 4.0f));
            if (gateFire != null) gateFire.transform.localScale = new Vector3(0.85f, 1.45f, 1.15f);
            LevelLayout.SpawnVfx(roots.VFX, "FX_Embers", new Vector3(0f, 2f, 0f));
            GameObject ash = Greybox.Instantiate("FX_Ash", AssetPaths.CatVFX, roots.VFX, new Vector3(0f, 11f, 0f));
            if (ash != null) ash.transform.localScale = new Vector3(1.6f, 1f, 1.6f);
            LevelLayout.SpawnVfx(roots.VFX, "FX_ChurchDust", new Vector3(0f, 12f, 158f + DZ));
            LevelLayout.SpawnVfx(roots.VFX, "FX_Smoke", new Vector3(0f, 6.8f, 0f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_Smoke", new Vector3(-19.0f, 4.6f, 4.0f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_Smoke", new Vector3(38f, 9.0f, 42f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_Smoke", new Vector3(0f, 9.6f, 93f));
            LevelLayout.SpawnVfx(roots.VFX, "FX_Smoke", new Vector3(-33f, 7.0f, 107f));

            // ---------- 场景系统 ----------
            LevelLayout.AddSceneSystems(roots.Gameplay, roots.Lighting, level, level.spawnPosition, level.spawnYaw);

            // ---------- 后处理：暗红电影感（泛光/ACES/调色/暗角，仅地狱关） ----------
            Camera mainCam = Object.FindObjectOfType<Camera>();
            if (mainCam != null)
            {
                CinematicPost post = mainCam.gameObject.AddComponent<CinematicPost>();
                post.effectMaterial = MaterialLibrary.HellPostFx;
                // 11:1x：整体提亮（exposure 0.76→0.95、contrast 1.18→1.08、vignette 0.56→0.42、bloom 0.72），保证夜间也能看清路面
                post.threshold = 0.98f;
                post.softKnee = 0.5f;
                post.intensity = 0.72f;
                post.iterations = 5;
                post.spread = 0.9f;
                post.exposure = 0.95f;
                post.saturation = 1.05f;
                post.contrast = 1.08f;
                post.tint = new Color(1.03f, 0.98f, 0.94f, 1f);
                post.vignette = 0.42f;
            }

            EditorSceneManager.SaveScene(scene, AssetPaths.Scene("01_Hell"));
        }
    }
}
