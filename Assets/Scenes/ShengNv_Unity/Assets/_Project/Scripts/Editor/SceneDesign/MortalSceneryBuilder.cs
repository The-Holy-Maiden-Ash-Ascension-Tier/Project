using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 人间关写实美术场景件生成器（2026-12-24，参考「蓝灰暮色下的中世纪城镇：钟塔、层叠尖顶、暖黄窗光、街灯、炊烟」）：
    ///   MortalSkyline        远景：教堂钟塔（主地标）+ 层叠山墙民居 + 远北钟塔群 + 林地山坡（都在关卡可行走区之外）
    ///   Prop_MortalStreetLamp 街灯（石基座 + 锻铁灯杆 + 卷臂 + 灯笼，灯笼玻璃自发光，点光由关卡装配器挂）
    ///   Prop_MortalTree_A/B  阔叶树 / 针叶树
    ///   Prop_FirewoodStack / Prop_HandCart / Prop_MortalBarrels  柴堆 / 木板车 / 木桶箱笼堆
    ///   FX_MortalMist        街巷薄雾
    /// 全部 Prefab，由 MortalLevelBuilder 摆位。
    /// </summary>
    public static class MortalSceneryBuilder
    {
        public static void BuildAll()
        {
            BuildSkyline();
            BuildStreetLamp();
            BuildTrees();
            BuildProps();
            BuildMist();
            BuildDecay();
        }

        /// <summary>两点之间的圆柱（树枝 / 倒木，无碰撞）。</summary>
        static void AddBranch(Transform g, string name, Vector3 a, Vector3 b, float dia, Material m)
        {
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.01f) return;
            GameObject go = Greybox.DecoCyl(g, name, (a + b) * 0.5f, dia, len, m);
            go.transform.rotation = Quaternion.FromToRotation(Vector3.up, d.normalized);
        }

        static float Hash(int a, int b, int c)
        {
            unchecked
            {
                uint h = (uint)(a * 374761393) + (uint)(b * 668265263) + (uint)(c * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        // =====================================================================
        // 四棱锥网格（钟塔尖顶 / 角塔小尖顶 / 针叶树）：单位尺寸底面 1×1、顶点 y=1
        // =====================================================================

        static Mesh pyramidMesh;

        static Mesh PyramidMesh()
        {
            if (pyramidMesh != null) return pyramidMesh;
            string path = AssetPaths.Root + "/Art/Models/Generated/MortalPyramid.asset";
            pyramidMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (pyramidMesh != null) return pyramidMesh;
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            Vector3[] verts =
            {
                new Vector3(-0.5f, 0f, -0.5f), new Vector3(0.5f, 0f, -0.5f),
                new Vector3(0.5f, 0f, 0.5f), new Vector3(-0.5f, 0f, 0.5f),
                new Vector3(0f, 1f, 0f),
            };
            int[] tris = { 1, 0, 4, 2, 1, 4, 3, 2, 4, 0, 3, 4 };
            Mesh m = new Mesh();
            m.vertices = verts;
            m.triangles = tris;
            m.RecalculateNormals();
            m.RecalculateBounds();
            AssetDatabase.CreateAsset(m, path);
            pyramidMesh = m;
            return m;
        }

        public static GameObject AddPyramid(Transform parent, string name, Vector3 pos, Vector3 scale, float yaw, Material mat)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = scale;
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = PyramidMesh();
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            return go;
        }

        // =====================================================================
        // 远景：钟塔 + 层叠民居 + 远北塔群 + 林地
        // =====================================================================

        static void BuildSkyline()
        {
            GameObject root = Greybox.CreateRoot("MortalSkyline");
            Transform t = root.transform;
            Material stone = MaterialLibrary.WallMortalStone;
            Material ruin = MaterialLibrary.WallRuin;
            Material trim = MaterialLibrary.MortalStoneTrim;
            Material roof = MaterialLibrary.MortalRoofFar;
            Material roofNear = MaterialLibrary.RoofMortal;
            Material timber = MaterialLibrary.MortalTimber;
            Material lit = MaterialLibrary.WindowMortalLit;
            Material dim = MaterialLibrary.WindowMortalDim;
            Material iron = MaterialLibrary.MortalIron;
            Material farLeaf = MaterialLibrary.MortalFoliageFar;
            Material nearLeaf = MaterialLibrary.MortalFoliage;

            // 远景大地面（低于所有模块地面 0.25m，只填屋群脚下的空隙，无碰撞）
            Greybox.DecoBox(t, "SkylineGround", new Vector3(0f, -0.40f, 150f), new Vector3(360f, 0.2f, 440f), MaterialLibrary.MortalRoofFar);

            // ---------- 教堂钟塔（主地标：场景东北外侧，从主街抬头越过屋顶可见） ----------
            {
                Transform tower = Greybox.Group(t, "BellTower");
                tower.localPosition = new Vector3(25f, 0f, 170f);
                // 台基 + 塔身 + 角部扶壁
                Greybox.DecoBox(tower, "Plinth", new Vector3(0f, 0.8f, 0f), new Vector3(9.6f, 1.6f, 9.6f), trim);
                Greybox.DecoBox(tower, "Body", new Vector3(0f, 12.6f, 0f), new Vector3(8.4f, 22f, 8.4f), stone);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        Greybox.DecoBox(tower, "Buttress_" + sx + "_" + sz, new Vector3(sx * 4.35f, 12.0f, sz * 4.35f), new Vector3(1.1f, 22.4f, 1.1f), trim);
                    }
                }
                Greybox.DecoBox(tower, "Band_1", new Vector3(0f, 8.4f, 0f), new Vector3(9.0f, 0.5f, 9.0f), trim);
                Greybox.DecoBox(tower, "Band_2", new Vector3(0f, 23.4f, 0f), new Vector3(8.9f, 0.45f, 8.9f), trim);
                // 钟楼上部（钟室）+ 四面百叶 + 高窗（暖光，参考图里钟塔上部的大亮窗）
                Greybox.DecoBox(tower, "Belfry", new Vector3(0f, 26.4f, 0f), new Vector3(7.0f, 6.4f, 7.0f), stone);
                for (int s = -1; s <= 1; s += 2)
                {
                    // 朝 -z / +z
                    Greybox.DecoBox(tower, "Louver_Z" + s, new Vector3(0f, 26.2f, s * 3.52f), new Vector3(3.0f, 4.0f, 0.10f), ruin);
                    Greybox.DecoBox(tower, "Louver_X" + s, new Vector3(s * 3.52f, 26.2f, 0f), new Vector3(0.10f, 4.0f, 3.0f), ruin);
                }
                // 朝街（-z，南向）的高窗与小窗
                Greybox.DecoBox(tower, "LitWindow_High", new Vector3(0f, 26.3f, -3.60f), new Vector3(1.35f, 3.5f, 0.10f), lit);
                Greybox.DecoBox(tower, "LitWindow_HighFrame_L", new Vector3(-0.80f, 26.3f, -3.58f), new Vector3(0.16f, 3.9f, 0.14f), timber);
                Greybox.DecoBox(tower, "LitWindow_HighFrame_R", new Vector3(0.80f, 26.3f, -3.58f), new Vector3(0.16f, 3.9f, 0.14f), timber);
                Greybox.DecoBox(tower, "LitWindow_HighMullion", new Vector3(0f, 26.3f, -3.58f), new Vector3(0.08f, 3.5f, 0.14f), timber);
                float[] ly = { 8.0f, 13.2f, 18.4f };
                for (int i = 0; i < ly.Length; i++)
                {
                    Greybox.DecoBox(tower, "LitWindow_Body_" + i, new Vector3(0f, ly[i], -4.26f), new Vector3(1.0f, 2.7f, 0.10f), i == 1 ? dim : lit);
                    Greybox.DecoBox(tower, "LitWindow_BodySill_" + i, new Vector3(0f, ly[i] - 1.5f, -4.30f), new Vector3(1.5f, 0.18f, 0.20f), trim);
                }
                Greybox.DecoBox(tower, "Cornice", new Vector3(0f, 29.9f, 0f), new Vector3(8.0f, 0.6f, 8.0f), trim);
                // 尖顶 + 角部小尖顶 + 十字架
                AddPyramid(tower, "Spire", new Vector3(0f, 30.2f, 0f), new Vector3(7.8f, 15.5f, 7.8f), 0f, roof);
                Greybox.DecoBox(tower, "SpireBand", new Vector3(0f, 30.4f, 0f), new Vector3(6.0f, 0.3f, 6.0f), ruin);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        AddPyramid(tower, "Pinnacle_" + sx + "_" + sz, new Vector3(sx * 3.35f, 30.2f, sz * 3.35f), new Vector3(1.2f, 3.6f, 1.2f), 0f, trim);
                    }
                }
                Greybox.DecoBox(tower, "Cross_V", new Vector3(0f, 46.6f, 0f), new Vector3(0.14f, 1.9f, 0.14f), iron);
                Greybox.DecoBox(tower, "Cross_H", new Vector3(0f, 46.9f, 0f), new Vector3(0.85f, 0.14f, 0.14f), iron);
            }

            // ---------- 侧翼钟楼（小一号，西北外侧 z≈186） ----------
            {
                Transform b = Greybox.Group(t, "SideTower");
                b.localPosition = new Vector3(-27f, 0f, 184f);
                Greybox.DecoBox(b, "Body", new Vector3(0f, 10.5f, 0f), new Vector3(5.6f, 21f, 5.6f), stone);
                Greybox.DecoBox(b, "Band", new Vector3(0f, 21.2f, 0f), new Vector3(6.0f, 0.45f, 6.0f), trim);
                Greybox.DecoBox(b, "Belfry", new Vector3(0f, 23.2f, 0f), new Vector3(4.8f, 4.0f, 4.8f), stone);
                Greybox.DecoBox(b, "LitWindow", new Vector3(0f, 23.2f, -2.44f), new Vector3(1.0f, 2.3f, 0.10f), lit);
                Greybox.DecoBox(b, "LitWindow_Low", new Vector3(0f, 8.5f, -2.84f), new Vector3(0.8f, 2.1f, 0.10f), dim);
                AddPyramid(b, "Spire", new Vector3(0f, 25.2f, 0f), new Vector3(5.4f, 11.5f, 5.4f), 0f, roof);
            }

            // ---------- 远北天际线塔群（在落地大教堂之后，形成「城镇向远处爬升」的层次） ----------
            // 12-24 15:1x：新大教堂整体北移 16m（z 218..266），远北塔群/民居/林带同步北移 16m 让出位置
            Vector3[] farTowers =
            {
                new Vector3(-52f, 0f, 284f), new Vector3(4f, 0f, 310f), new Vector3(46f, 0f, 290f), new Vector3(-18f, 0f, 320f), new Vector3(74f, 0f, 314f)
            };
            float[] farTowerH = { 20f, 27f, 22f, 24f, 21f };
            for (int i = 0; i < farTowers.Length; i++)
            {
                float th = farTowerH[i];
                Transform ft = Greybox.Group(t, "FarTower_" + i);
                ft.localPosition = farTowers[i];
                Greybox.DecoBox(ft, "Body", new Vector3(0f, th * 0.5f, 0f), new Vector3(5.6f, th, 5.6f), ruin);
                Greybox.DecoBox(ft, "Belfry", new Vector3(0f, th + 2.2f, 0f), new Vector3(4.2f, 4.4f, 4.2f), ruin);
                Greybox.DecoBox(ft, "Win", new Vector3(0f, th + 2.2f, -2.14f), new Vector3(1.1f, 2.4f, 0.10f), lit);
                AddPyramid(ft, "Spire", new Vector3(0f, th + 4.4f, 0f), new Vector3(4.8f, 12f + (i % 3) * 2f, 4.8f), 0f, roof);
            }

            // ---------- 层叠民居群（左右两翼 + 远北） ----------
            System.Random rng = new System.Random(20261224);
            int idx = 0;
            for (int i = 0; i < 9; i++)
            {
                float x = -26f - (float)rng.NextDouble() * 26f;
                float z = 30f + (float)rng.NextDouble() * 120f;
                float w = 6.4f + (float)rng.NextDouble() * 3.4f;
                float d = 5.6f + (float)rng.NextDouble() * 2.4f;
                float h = 6.5f + (float)rng.NextDouble() * 5.5f + Mathf.Clamp01((x + 52f) / 26f) * 3f;
                float yaw = ((float)rng.NextDouble() - 0.5f) * 26f;
                DistantHouse(t, "Town_L_" + idx, new Vector3(x, 0f, z), yaw, w, d, h, 100 + idx * 7);
                idx++;
            }
            for (int i = 0; i < 9; i++)
            {
                float x = 25f + (float)rng.NextDouble() * 28f;
                float z = 24f + (float)rng.NextDouble() * 122f;
                float w = 6.4f + (float)rng.NextDouble() * 3.4f;
                float d = 5.6f + (float)rng.NextDouble() * 2.4f;
                float h = 6.5f + (float)rng.NextDouble() * 5.5f + Mathf.Clamp01((54f - x) / 29f) * 3f;
                float yaw = ((float)rng.NextDouble() - 0.5f) * 26f;
                DistantHouse(t, "Town_R_" + idx, new Vector3(x, 0f, z), yaw, w, d, h, 100 + idx * 7);
                idx++;
            }
            // 北翼两簇（火刑场 / 孤儿院外墙之外、新大教堂两侧）
            for (int i = 0; i < 5; i++)
            {
                float x = -22f - (float)rng.NextDouble() * 22f;
                float z = 150f + (float)rng.NextDouble() * 52f;
                float w = 6.8f + (float)rng.NextDouble() * 3.0f;
                float d = 5.8f + (float)rng.NextDouble() * 2.0f;
                float h = 7.5f + (float)rng.NextDouble() * 5.0f;
                float yaw = ((float)rng.NextDouble() - 0.5f) * 22f;
                DistantHouse(t, "Town_NL_" + idx, new Vector3(x, 0f, z), yaw, w, d, h, 100 + idx * 7);
                idx++;
            }
            for (int i = 0; i < 4; i++)
            {
                float x = 36f + (float)rng.NextDouble() * 22f;
                float z = 150f + (float)rng.NextDouble() * 52f;
                float w = 6.8f + (float)rng.NextDouble() * 3.0f;
                float d = 5.8f + (float)rng.NextDouble() * 2.0f;
                float h = 7.5f + (float)rng.NextDouble() * 5.0f;
                float yaw = ((float)rng.NextDouble() - 0.5f) * 22f;
                DistantHouse(t, "Town_NR_" + idx, new Vector3(x, 0f, z), yaw, w, d, h, 100 + idx * 7);
                idx++;
            }
            // 远北（新大教堂之后，z 282..326）
            for (int i = 0; i < 10; i++)
            {
                float x = -82f + i * 18f + ((float)rng.NextDouble() - 0.5f) * 8f;
                float z = 282f + (float)rng.NextDouble() * 44f;
                float w = 7.5f + (float)rng.NextDouble() * 3.0f;
                float d = 6.0f + (float)rng.NextDouble() * 2.0f;
                float h = 8f + (float)rng.NextDouble() * 6f;
                float yaw = ((float)rng.NextDouble() - 0.5f) * 18f;
                DistantHouse(t, "Town_Far_" + idx, new Vector3(x, 0f, z), yaw, w, d, h, 100 + idx * 7);
                idx++;
            }

            // ---------- 林地（针叶树剪影，围着城镇外圈与山坡） ----------
            Material[] leaves = { farLeaf, nearLeaf };
            int treeIdx = 0;
            // 东侧山坡林地（参考图右侧的暗色树林）
            for (int i = 0; i < 16; i++)
            {
                float x = 33f + (float)rng.NextDouble() * 28f;
                float z = 18f + (float)rng.NextDouble() * 120f;
                float h = 9f + (float)rng.NextDouble() * 8f;
                float w = h * (0.32f + (float)rng.NextDouble() * 0.10f);
                AddPyramid(t, "Conifer_E_" + treeIdx, new Vector3(x, 0f, z), new Vector3(w, h, w), (float)rng.NextDouble() * 45f, leaves[treeIdx % 3 == 0 ? 1 : 0]);
                treeIdx++;
            }
            // 西侧林地
            for (int i = 0; i < 12; i++)
            {
                float x = -34f - (float)rng.NextDouble() * 24f;
                float z = 34f + (float)rng.NextDouble() * 130f;
                float h = 8f + (float)rng.NextDouble() * 8f;
                float w = h * (0.32f + (float)rng.NextDouble() * 0.10f);
                AddPyramid(t, "Conifer_W_" + treeIdx, new Vector3(x, 0f, z), new Vector3(w, h, w), (float)rng.NextDouble() * 45f, leaves[treeIdx % 3 == 0 ? 1 : 0]);
                treeIdx++;
            }
            // 远北林带
            for (int i = 0; i < 18; i++)
            {
                float x = -88f + i * 10.5f + ((float)rng.NextDouble() - 0.5f) * 6f;
                float z = 272f + (float)rng.NextDouble() * 30f;
                float h = 11f + (float)rng.NextDouble() * 9f;
                float w = h * (0.30f + (float)rng.NextDouble() * 0.10f);
                AddPyramid(t, "Conifer_N_" + treeIdx, new Vector3(x, 0f, z), new Vector3(w, h, w), (float)rng.NextDouble() * 45f, farLeaf);
                treeIdx++;
            }
            // 火刑场南侧走廊外两株近景树（填补教堂前院两侧的空白，放在外墙之外）
            AddPyramid(t, "Conifer_Court_W", new Vector3(-9.5f, 0f, 143.5f), new Vector3(2.2f, 7.5f, 2.2f), 20f, nearLeaf);
            AddPyramid(t, "Conifer_Court_E", new Vector3(9.5f, 0f, 141.5f), new Vector3(2.0f, 6.6f, 2.0f), 50f, nearLeaf);

            Greybox.DisableAllShadows(root);
            Greybox.SavePrefab(root, AssetPaths.CatMortal, "MortalSkyline");
        }

        /// <summary>远景民居：石/灰泥墙体 + 陡坡山墙屋顶（山墙朝 -z）+ 烟囱 + 暖黄小窗。</summary>
        static void DistantHouse(Transform parent, string name, Vector3 pos, float yaw, float w, float d, float h, int seed)
        {
            Transform g = Greybox.Group(parent, name);
            g.localPosition = pos;
            g.localRotation = Quaternion.Euler(0f, yaw, 0f);

            Material wall = Hash(seed, 1, 3) < 0.55f ? MaterialLibrary.WallMortalPlaster : MaterialLibrary.WallRuin;
            Material roof = MaterialLibrary.MortalRoofFar;
            float roofH = w * 0.40f + 0.35f;

            Greybox.DecoBox(g, "Plinth", new Vector3(0f, 0.5f, 0f), new Vector3(w + 0.16f, 1.0f, d + 0.16f), MaterialLibrary.WallRuin);
            Greybox.DecoBox(g, "Body", new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d), wall);
            // 山墙阁楼（屋脊沿 Z）
            MortalHouseBuilder.AddGableVolume(g, "Attic", new Vector3(0f, h, 0f), new Vector3(d + 0.25f, roofH, w + 0.35f), Quaternion.Euler(0f, 90f, 0f), wall);
            float halfSpan = w * 0.5f + 0.38f;
            float slopeLen = Mathf.Sqrt(halfSpan * halfSpan + roofH * roofH);
            float ang = Mathf.Atan2(roofH, halfSpan) * Mathf.Rad2Deg;
            Greybox.DecoBoxRot(g, "Roof_E", new Vector3(halfSpan * 0.5f, h + roofH * 0.5f + 0.08f, 0f), new Vector3(slopeLen + 0.12f, 0.28f, d + 0.6f), new Vector3(0f, 0f, -ang), roof);
            Greybox.DecoBoxRot(g, "Roof_W", new Vector3(-halfSpan * 0.5f, h + roofH * 0.5f + 0.08f, 0f), new Vector3(slopeLen + 0.12f, 0.28f, d + 0.6f), new Vector3(0f, 0f, ang), roof);
            if (Hash(seed, 2, 3) < 0.6f)
            {
                Greybox.DecoBox(g, "Chimney", new Vector3(w * 0.24f, h + roofH * 0.62f, d * 0.22f), new Vector3(0.62f, 2.0f, 0.62f), MaterialLibrary.WallRuin);
            }
            // 朝 -z 立面的暖窗
            int rows = h >= 10f ? 3 : 2;
            int cols = w >= 8.5f ? 3 : 2;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    float wx = (-(cols - 1) * 0.5f + c) * (w / (cols + 0.4f));
                    float wy = h * (0.30f + r * 0.26f);
                    bool isLit = Hash(seed, 10 + r * 5 + c, 7) < 0.66f;
                    Material wm = isLit
                        ? (Hash(seed, 30 + r * 5 + c, 11) < 0.55f ? MaterialLibrary.WindowMortalLit : MaterialLibrary.WindowMortalDim)
                        : MaterialLibrary.WallRuin;
                    Greybox.DecoBox(g, "Win_" + r + "_" + c, new Vector3(wx, wy, -d * 0.5f - 0.05f), new Vector3(0.72f, 0.92f, 0.08f), wm);
                }
            }
        }

        // =====================================================================
        // 街灯：石基座 + 锻铁灯杆 + 卷臂 + 四角灯笼（玻璃自发光；点光在关卡装配器里挂）
        // 本地坐标：原点 = 灯杆基座中心，灯臂与灯笼朝 +x（0.46, 2.62, 0）
        // =====================================================================

        static void BuildStreetLamp()
        {
            GameObject root = Greybox.CreateRoot("Prop_MortalStreetLamp");
            Transform g = root.transform;
            Material iron = MaterialLibrary.MortalIron;
            Material trim = MaterialLibrary.MortalStoneTrim;
            Material glass = MaterialLibrary.MortalLampGlass;

            // 石基座
            Greybox.DecoCyl(g, "Base", new Vector3(0f, 0.16f, 0f), 0.44f, 0.32f, trim);
            Greybox.DecoCyl(g, "Plinth", new Vector3(0f, 0.38f, 0f), 0.30f, 0.14f, iron);
            Greybox.DecoCyl(g, "FootCollar", new Vector3(0f, 0.62f, 0f), 0.18f, 0.12f, iron);
            // 灯杆（分两段收分）
            Greybox.DecoCyl(g, "Shaft_Lower", new Vector3(0f, 1.10f, 0f), 0.12f, 0.96f, iron);
            Greybox.DecoCyl(g, "Shaft_Upper", new Vector3(0f, 2.40f, 0f), 0.085f, 1.70f, iron);
            Greybox.DecoCyl(g, "Collar", new Vector3(0f, 1.60f, 0f), 0.15f, 0.09f, iron);
            Greybox.DecoCyl(g, "Ring", new Vector3(0f, 3.02f, 0f), 0.17f, 0.08f, iron);

            // 卷臂（横臂 + 斜撑 + 吊环）
            Greybox.DecoBox(g, "Arm", new Vector3(0.22f, 3.08f, 0f), new Vector3(0.54f, 0.07f, 0.07f), iron);
            Greybox.DecoBoxRot(g, "ArmBrace", new Vector3(0.15f, 2.89f, 0f), new Vector3(0.40f, 0.05f, 0.05f), new Vector3(0f, 0f, 44f), iron);
            Greybox.DecoBox(g, "Hook", new Vector3(0.46f, 2.97f, 0f), new Vector3(0.045f, 0.22f, 0.045f), iron);

            // 灯笼：顶盖 + 小屋顶 + 玻璃 + 四根角柱 + 底托 + 顶饰
            Greybox.DecoBox(g, "LanternCap", new Vector3(0.46f, 2.88f, 0f), new Vector3(0.42f, 0.08f, 0.42f), iron);
            Greybox.DecoBox(g, "LanternRoof", new Vector3(0.46f, 2.97f, 0f), new Vector3(0.26f, 0.10f, 0.26f), iron);
            Greybox.DecoBox(g, "LanternGlass", new Vector3(0.46f, 2.62f, 0f), new Vector3(0.24f, 0.42f, 0.24f), glass);
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Greybox.DecoBox(g, "LanternBar_" + sx + "_" + sz, new Vector3(0.46f + sx * 0.135f, 2.62f, sz * 0.135f), new Vector3(0.04f, 0.46f, 0.04f), iron);
                }
            }
            Greybox.DecoBox(g, "LanternBase", new Vector3(0.46f, 2.37f, 0f), new Vector3(0.38f, 0.06f, 0.38f), iron);
            Greybox.DecoBox(g, "Finial", new Vector3(0.46f, 3.06f, 0f), new Vector3(0.08f, 0.12f, 0.08f), iron);

            Greybox.DisableAllShadows(root);
            Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_MortalStreetLamp");
        }

        // =====================================================================
        // 树：A 阔叶树（树干 + 团簇树冠）/ B 针叶树（树干 + 三层圆锥）
        // =====================================================================

        static void BuildTrees()
        {
            // A 阔叶树
            {
                GameObject root = Greybox.CreateRoot("Prop_MortalTree_A");
                Transform g = root.transform;
                Material bark = MaterialLibrary.MortalBark;
                Material leaf = MaterialLibrary.MortalFoliage;
                Greybox.DecoCyl(g, "Trunk", new Vector3(0f, 1.35f, 0f), 0.46f, 2.70f, bark);
                Greybox.DecoCyl(g, "Branch_L", new Vector3(-0.55f, 2.85f, 0.15f), 0.20f, 1.35f, bark).transform.localRotation = Quaternion.Euler(0f, 0f, 35f);
                Greybox.DecoCyl(g, "Branch_R", new Vector3(0.50f, 2.95f, -0.12f), 0.19f, 1.25f, bark).transform.localRotation = Quaternion.Euler(0f, 0f, -38f);
                Greybox.DecoSphere(g, "Canopy_Core", new Vector3(0f, 4.35f, 0f), new Vector3(3.7f, 3.2f, 3.7f), leaf);
                Greybox.DecoSphere(g, "Canopy_L", new Vector3(-1.25f, 3.75f, 0.35f), new Vector3(2.5f, 2.2f, 2.5f), leaf);
                Greybox.DecoSphere(g, "Canopy_R", new Vector3(1.20f, 3.85f, -0.35f), new Vector3(2.4f, 2.1f, 2.4f), leaf);
                Greybox.DecoSphere(g, "Canopy_Top", new Vector3(0.20f, 5.55f, -0.25f), new Vector3(2.3f, 1.9f, 2.3f), leaf);
                Greybox.DecoSphere(g, "Canopy_Front", new Vector3(-0.35f, 4.35f, 1.15f), new Vector3(2.0f, 1.7f, 2.0f), leaf);
                Greybox.DecoSphere(g, "Canopy_Back", new Vector3(0.45f, 4.15f, -1.20f), new Vector3(2.1f, 1.8f, 2.1f), leaf);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_MortalTree_A");
            }
            // B 针叶树
            {
                GameObject root = Greybox.CreateRoot("Prop_MortalTree_B");
                Transform g = root.transform;
                Material bark = MaterialLibrary.MortalBark;
                Material leaf = MaterialLibrary.MortalFoliage;
                Greybox.DecoCyl(g, "Trunk", new Vector3(0f, 0.95f, 0f), 0.38f, 1.90f, bark);
                AddPyramid(g, "Cone_1", new Vector3(0f, 1.10f, 0f), new Vector3(3.4f, 4.0f, 3.4f), 45f, leaf);
                AddPyramid(g, "Cone_2", new Vector3(0f, 3.35f, 0f), new Vector3(2.6f, 3.3f, 2.6f), 45f, leaf);
                AddPyramid(g, "Cone_3", new Vector3(0f, 5.20f, 0f), new Vector3(1.7f, 2.7f, 1.7f), 45f, leaf);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_MortalTree_B");
            }
        }

        // =====================================================================
        // 人间道具：柴堆 / 木板车 / 木桶箱笼堆（纯装饰无碰撞，成簇贴墙摆）
        // =====================================================================

        static void BuildProps()
        {
            Material wood = MaterialLibrary.WoodLight;
            Material timber = MaterialLibrary.MortalTimber;
            Material iron = MaterialLibrary.MortalIron;
            Material cloth = MaterialLibrary.ClothLight;

            // 1) 柴堆：交错堆叠的原木（轴沿 Z）+ 两端木桩
            {
                GameObject root = Greybox.CreateRoot("Prop_FirewoodStack");
                Transform g = root.transform;
                float[] rowY = { 0.14f, 0.38f, 0.62f };
                int[] rowCount = { 6, 5, 4 };
                for (int r = 0; r < 3; r++)
                {
                    for (int i = 0; i < rowCount[r]; i++)
                    {
                        float lx = (-(rowCount[r] - 1) * 0.5f + i) * 0.25f;
                        GameObject log = Greybox.Prim(PrimitiveType.Cylinder, g, "Log_" + r + "_" + i, new Vector3(lx, rowY[r], 0f), new Vector3(0.24f, 0.52f, 0.24f), (i + r) % 2 == 0 ? wood : timber, false, false);
                        log.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    }
                }
                Greybox.DecoBox(g, "Stake_L", new Vector3(-0.86f, 0.42f, 0f), new Vector3(0.10f, 0.84f, 0.10f), timber);
                Greybox.DecoBox(g, "Stake_R", new Vector3(0.86f, 0.42f, 0f), new Vector3(0.10f, 0.84f, 0.10f), timber);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_FirewoodStack");
            }

            // 2) 木板车：车板 + 两侧挡板 + 两只铁箍木轮 + 车辕 + 车上麻袋货
            {
                GameObject root = Greybox.CreateRoot("Prop_HandCart");
                Transform g = root.transform;
                Greybox.DecoBox(g, "Bed", new Vector3(0f, 0.72f, 0f), new Vector3(1.90f, 0.14f, 1.10f), wood);
                Greybox.DecoBox(g, "Side_L", new Vector3(0f, 0.96f, -0.52f), new Vector3(1.90f, 0.44f, 0.09f), timber);
                Greybox.DecoBox(g, "Side_R", new Vector3(0f, 0.96f, 0.52f), new Vector3(1.90f, 0.44f, 0.09f), timber);
                Greybox.DecoBox(g, "End_B", new Vector3(-0.92f, 0.96f, 0f), new Vector3(0.09f, 0.44f, 1.04f), timber);
                for (int s = -1; s <= 1; s += 2)
                {
                    GameObject wheel = Greybox.Prim(PrimitiveType.Cylinder, g, "Wheel_" + s, new Vector3(0.10f, 0.48f, s * 0.66f), new Vector3(0.92f, 0.06f, 0.92f), timber, false, false);
                    wheel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    Greybox.DecoBox(g, "WheelSpoke_" + s, new Vector3(0.10f, 0.48f, s * 0.70f), new Vector3(0.78f, 0.07f, 0.10f), wood);
                    Greybox.DecoBox(g, "WheelSpokeV_" + s, new Vector3(0.10f, 0.48f, s * 0.70f), new Vector3(0.10f, 0.78f, 0.07f), wood);
                    Greybox.DecoBox(g, "Axle_" + s, new Vector3(0.10f, 0.48f, s * 0.30f), new Vector3(0.10f, 0.10f, 0.42f), iron);
                    Greybox.DecoBoxRot(g, "Shaft_" + s, new Vector3(1.45f, 0.60f, s * 0.36f), new Vector3(1.15f, 0.09f, 0.09f), new Vector3(0f, 0f, 12f), wood);
                }
                Greybox.DecoSphere(g, "Sack_1", new Vector3(-0.38f, 0.95f, 0.05f), new Vector3(0.72f, 0.50f, 0.62f), cloth);
                Greybox.DecoSphere(g, "Sack_2", new Vector3(0.30f, 0.94f, -0.12f), new Vector3(0.68f, 0.46f, 0.58f), cloth);
                Greybox.DecoSphere(g, "Sack_3", new Vector3(0.02f, 1.18f, 0.14f), new Vector3(0.56f, 0.40f, 0.50f), cloth);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_HandCart");
            }

            // 3) 木桶箱笼堆：两只立桶 + 一只木箱 + 麻袋
            {
                GameObject root = Greybox.CreateRoot("Prop_MortalBarrels");
                Transform g = root.transform;
                for (int i = 0; i < 2; i++)
                {
                    Vector3 p = i == 0 ? new Vector3(0f, 0.52f, 0f) : new Vector3(0.80f, 0.48f, 0.26f);
                    float dia = i == 0 ? 0.72f : 0.66f;
                    float hh = i == 0 ? 1.04f : 0.96f;
                    Greybox.DecoCyl(g, "Barrel_" + i, p, dia, hh, timber);
                    Greybox.DecoCyl(g, "BarrelHoopA_" + i, new Vector3(p.x, p.y - 0.28f, p.z), dia + 0.05f, 0.08f, iron);
                    Greybox.DecoCyl(g, "BarrelHoopB_" + i, new Vector3(p.x, p.y + 0.28f, p.z), dia + 0.05f, 0.08f, iron);
                }
                Greybox.DecoBoxRot(g, "Crate", new Vector3(-0.80f, 0.38f, 0.55f), new Vector3(0.74f, 0.76f, 0.74f), new Vector3(0f, 16f, 0f), wood);
                Greybox.DecoBoxRot(g, "CrateStrap", new Vector3(-0.80f, 0.38f, 0.55f), new Vector3(0.78f, 0.09f, 0.78f), new Vector3(0f, 16f, 0f), iron);
                Greybox.DecoSphere(g, "Sack", new Vector3(-0.15f, 0.24f, 1.00f), new Vector3(0.62f, 0.48f, 0.54f), cloth);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_MortalBarrels");
            }
        }

        // =====================================================================
        // 街巷薄雾
        // =====================================================================

        static void BuildMist()
        {
            GameObject root = Greybox.CreateRoot("FX_MortalMist");
            Greybox.Particles(root.transform, "Particles", Vector3.zero, MaterialLibrary.FxMortalMist,
                new Color(0.62f, 0.66f, 0.70f, 0.09f), 4f, 12f, 4.0f, 9.0f, 0.05f, 0.18f, 9.0f, ParticleSystemShapeType.Sphere, default(Vector3), -0.004f);
            Greybox.SavePrefab(root, AssetPaths.CatVFX, "FX_MortalMist");
        }

        // =====================================================================
        // 破败细节（15:5x 用户："破败点，希望渺茫"）：
        //   Prop_DeadTree_A/B 枯树（光秃分叉）/ 断桩倒木
        //   Prop_MortalRubble_A/B 瓦砾堆（碎石 + 断梁 / 塌落屋面板）
        //   Prop_WeedPatch 枯草丛（墙根/石缝里的枯黄杂草与枯灌木）
        //   FX_MortalDust 缓慢飘浮的灰白尘絮
        // =====================================================================

        static void BuildDecay()
        {
            Material bark = MaterialLibrary.MortalBark;
            Material timber = MaterialLibrary.MortalTimber;
            Material wood = MaterialLibrary.WoodLight;
            Material stone = MaterialLibrary.WallRuin;
            Material trim = MaterialLibrary.MortalStoneTrim;
            Material roof = MaterialLibrary.RoofMortal;
            Material weed = MaterialLibrary.Grass;

            // 1) 枯树 A：光秃主干 + 三根主枝 + 细枝 + 根瘤
            {
                GameObject root = Greybox.CreateRoot("Prop_DeadTree_A");
                Transform g = root.transform;
                AddBranch(g, "Trunk", new Vector3(0f, 0f, 0f), new Vector3(0.16f, 3.25f, 0.05f), 0.52f, bark);
                AddBranch(g, "Root_1", new Vector3(0f, 0.25f, 0f), new Vector3(-0.75f, 0.02f, 0.35f), 0.22f, bark);
                AddBranch(g, "Root_2", new Vector3(0f, 0.22f, 0f), new Vector3(0.62f, 0.02f, -0.45f), 0.20f, bark);
                AddBranch(g, "Root_3", new Vector3(0f, 0.22f, 0f), new Vector3(0.18f, 0.02f, 0.72f), 0.18f, bark);
                AddBranch(g, "Branch_1", new Vector3(0.08f, 2.55f, 0.02f), new Vector3(-1.55f, 5.05f, 0.55f), 0.27f, bark);
                AddBranch(g, "Branch_2", new Vector3(0.12f, 2.90f, 0.04f), new Vector3(1.35f, 5.45f, -0.42f), 0.24f, bark);
                AddBranch(g, "Branch_3", new Vector3(0.10f, 2.20f, 0f), new Vector3(0.42f, 4.85f, 1.05f), 0.20f, bark);
                AddBranch(g, "Twig_1", new Vector3(-0.72f, 3.82f, 0.26f), new Vector3(-1.95f, 4.85f, 0.92f), 0.10f, bark);
                AddBranch(g, "Twig_2", new Vector3(0.78f, 4.22f, -0.20f), new Vector3(1.92f, 4.95f, -0.82f), 0.10f, bark);
                AddBranch(g, "Twig_3", new Vector3(-1.50f, 4.98f, 0.52f), new Vector3(-2.25f, 5.90f, 0.42f), 0.08f, bark);
                AddBranch(g, "Twig_4", new Vector3(1.30f, 5.38f, -0.40f), new Vector3(1.85f, 6.30f, -0.52f), 0.08f, bark);
                AddBranch(g, "Twig_5", new Vector3(0.30f, 4.10f, 0.62f), new Vector3(0.20f, 5.45f, 1.30f), 0.08f, bark);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_DeadTree_A");
            }

            // 2) 枯树 B：折断的树桩 + 倒伏枯枝
            {
                GameObject root = Greybox.CreateRoot("Prop_DeadTree_B");
                Transform g = root.transform;
                AddBranch(g, "Stump", new Vector3(0f, 0f, 0f), new Vector3(0.06f, 1.15f, 0.02f), 0.58f, bark);
                AddPyramid(g, "StumpJag", new Vector3(0.06f, 1.10f, 0.02f), new Vector3(0.44f, 0.55f, 0.44f), 25f, bark);
                AddBranch(g, "Stub_1", new Vector3(0.05f, 0.72f, 0f), new Vector3(-0.70f, 1.55f, 0.28f), 0.17f, bark);
                AddBranch(g, "Fallen_1", new Vector3(0.55f, 0.14f, 0.22f), new Vector3(2.45f, 0.28f, 0.95f), 0.22f, bark);
                AddBranch(g, "Fallen_2", new Vector3(1.55f, 0.22f, 0.58f), new Vector3(2.20f, 0.62f, 1.62f), 0.10f, bark);
                AddBranch(g, "Fallen_3", new Vector3(1.85f, 0.24f, 0.74f), new Vector3(2.80f, 0.12f, 0.55f), 0.09f, bark);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_DeadTree_B");
            }

            // 3) 瓦砾堆 A：大块落石 + 碎渣 + 两根断梁
            {
                GameObject root = Greybox.CreateRoot("Prop_MortalRubble_A");
                Transform g = root.transform;
                Greybox.DecoBoxRot(g, "Chunk_1", new Vector3(0f, 0.34f, 0f), new Vector3(1.10f, 0.68f, 0.90f), new Vector3(8f, 24f, -6f), stone);
                Greybox.DecoBoxRot(g, "Chunk_2", new Vector3(1.02f, 0.22f, 0.48f), new Vector3(0.70f, 0.44f, 0.60f), new Vector3(-6f, 58f, 9f), trim);
                Greybox.DecoBoxRot(g, "Chunk_3", new Vector3(-0.86f, 0.18f, 0.54f), new Vector3(0.56f, 0.36f, 0.50f), new Vector3(12f, -16f, 4f), stone);
                Greybox.DecoBoxRot(g, "Chunk_4", new Vector3(0.36f, 0.11f, 1.12f), new Vector3(0.42f, 0.22f, 0.38f), new Vector3(4f, 35f, 10f), stone);
                Greybox.DecoBoxRot(g, "Chunk_5", new Vector3(-0.24f, 0.10f, -0.92f), new Vector3(0.36f, 0.20f, 0.34f), new Vector3(0f, 50f, 6f), trim);
                Greybox.DecoBoxRot(g, "Beam_1", new Vector3(0.30f, 0.52f, 0.20f), new Vector3(2.10f, 0.16f, 0.16f), new Vector3(0f, 22f, 14f), timber);
                Greybox.DecoBoxRot(g, "Beam_2", new Vector3(-0.45f, 0.34f, -0.35f), new Vector3(1.40f, 0.14f, 0.14f), new Vector3(0f, -38f, -8f), wood);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_MortalRubble_A");
            }

            // 4) 瓦砾堆 B：低矮碎石 + 塌落屋面板 + 断椽
            {
                GameObject root = Greybox.CreateRoot("Prop_MortalRubble_B");
                Transform g = root.transform;
                Greybox.DecoBoxRot(g, "Chunk_1", new Vector3(0f, 0.20f, 0f), new Vector3(0.82f, 0.42f, 0.72f), new Vector3(6f, 20f, -4f), stone);
                Greybox.DecoBoxRot(g, "Chunk_2", new Vector3(0.78f, 0.15f, 0.34f), new Vector3(0.52f, 0.30f, 0.46f), new Vector3(-5f, 44f, 7f), trim);
                Greybox.DecoBoxRot(g, "Chunk_3", new Vector3(-0.66f, 0.13f, 0.30f), new Vector3(0.46f, 0.26f, 0.40f), new Vector3(5f, -18f, 3f), stone);
                Greybox.DecoBoxRot(g, "Slab", new Vector3(-0.15f, 0.52f, 0.10f), new Vector3(1.50f, 0.10f, 0.95f), new Vector3(22f, 18f, -12f), roof);
                Greybox.DecoBoxRot(g, "Rafter", new Vector3(0.55f, 0.40f, -0.45f), new Vector3(1.60f, 0.10f, 0.10f), new Vector3(0f, -30f, 20f), timber);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_MortalRubble_B");
            }

            // 5) 枯草丛：枯黄细锥草叶簇 + 枯灌木球 + 歪倒枯茎
            {
                GameObject root = Greybox.CreateRoot("Prop_WeedPatch");
                Transform g = root.transform;
                Vector3[] tuftPos =
                {
                    new Vector3(0f, 0f, 0f), new Vector3(0.42f, 0f, 0.26f), new Vector3(-0.38f, 0f, 0.30f),
                    new Vector3(0.18f, 0f, -0.42f), new Vector3(-0.52f, 0f, -0.18f), new Vector3(0.62f, 0f, -0.10f),
                    new Vector3(-0.12f, 0f, 0.58f)
                };
                float[] tuftH = { 0.95f, 0.72f, 0.80f, 0.66f, 0.58f, 0.62f, 0.54f };
                for (int i = 0; i < tuftPos.Length; i++)
                {
                    AddPyramid(g, "Tuft_" + i, tuftPos[i], new Vector3(0.34f, tuftH[i], 0.34f), i * 23f, weed);
                }
                Greybox.DecoSphere(g, "Bush_1", new Vector3(-0.62f, 0.28f, 0.42f), new Vector3(0.56f, 0.46f, 0.52f), weed);
                Greybox.DecoSphere(g, "Bush_2", new Vector3(0.70f, 0.22f, 0.40f), new Vector3(0.42f, 0.36f, 0.40f), weed);
                AddBranch(g, "Stalk_1", new Vector3(0.10f, 0.05f, 0.10f), new Vector3(0.55f, 1.25f, 0.30f), 0.045f, bark);
                AddBranch(g, "Stalk_2", new Vector3(-0.20f, 0.05f, -0.10f), new Vector3(-0.62f, 1.05f, -0.22f), 0.04f, bark);
                Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
                Greybox.SavePrefab(root, AssetPaths.CatMortal, "Prop_WeedPatch");
            }

            // 6) 飘尘（世界空间缓慢下沉的灰白尘絮）
            {
                GameObject root = Greybox.CreateRoot("FX_MortalDust");
                Greybox.Particles(root.transform, "Particles", Vector3.zero, MaterialLibrary.FxMortalDust,
                    new Color(0.80f, 0.78f, 0.74f, 0.55f), 16f, 10f, 0.03f, 0.09f, 0.08f, 0.35f, 0f, ParticleSystemShapeType.Box, new Vector3(30f, 4f, 30f), 0.015f);
                Greybox.SavePrefab(root, AssetPaths.CatVFX, "FX_MortalDust");
            }
        }
    }
}
