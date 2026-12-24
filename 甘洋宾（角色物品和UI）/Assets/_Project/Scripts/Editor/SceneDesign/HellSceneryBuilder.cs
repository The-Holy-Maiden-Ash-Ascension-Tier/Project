using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 地狱关专属美术场景件（参照设计参考图的红天/熔岩/哥特剪影）：
    ///   Skyline_Hell   远景：深黑哥特主教座堂剪影 + 两侧嶙峋尖峰山脊 + 近景岩柱
    ///   Gate_Hell      火刑场左侧的巨型石门（门内火光）
    ///   LavaCracks_Hell / LavaCracks_Small  地面熔岩裂缝
    ///   Rocks_Hell_A/B/C 火刑场四角的可碰撞岩堆
    /// 全部是 Prefab，可在关卡装配器里摆位；不改变原有模块几何与路线。
    /// </summary>
    public static class HellSceneryBuilder
    {
        public static void BuildAll()
        {
            BuildSkyline();
            BuildGate();
            BuildLava();
            BuildLavaFall();
            BuildRocks();
            BuildGothicCrown();
            BuildBrazier();
            BuildTorch();
            BuildSulfurVent();
            BuildHellProps();
            BuildRubble();
            BuildSmoke();
        }

        static GameObject RotBox(Transform p, string n, Vector3 c, Vector3 s, Vector3 euler, Material m, bool collider, bool isStatic = false)
        {
            GameObject go = Greybox.Prim(PrimitiveType.Cube, p, n, c, s, m, collider || isStatic, collider);
            go.transform.rotation = Quaternion.Euler(euler);
            return go;
        }

        // =====================================================================
        // 远景：哥特主教座堂剪影 + 山脊尖峰
        // =====================================================================

        static void BuildSkyline()
        {
            GameObject root = Greybox.CreateRoot("Skyline_Hell");
            Transform t = root.transform;
            Material sil = MaterialLibrary.HellSilhouette;

            // ---------- 主教座堂剪影（正立面朝 -z，中心 x=0，正面约 z=295） ----------
            Transform cath = Greybox.Group(t, "Cathedral_Silhouette");

            // 台基与中殿主体
            RotBox(cath, "Terrace", new Vector3(0f, 3f, 306f), new Vector3(96f, 6f, 32f), Vector3.zero, sil, false, true);
            RotBox(cath, "Nave_Body", new Vector3(0f, 17f, 308f), new Vector3(62f, 22f, 16f), Vector3.zero, sil, false, true);
            RotBox(cath, "Nave_Roof", new Vector3(0f, 30f, 308f), new Vector3(48f, 5f, 10f), Vector3.zero, sil, false, true);
            RotBox(cath, "Aisle_Front", new Vector3(0f, 11f, 297.5f), new Vector3(54f, 10f, 4f), Vector3.zero, sil, false, true);

            // 正面柱廊
            for (int i = 0; i < 9; i++)
            {
                float x = -24f + i * 6f;
                RotBox(cath, "Colonnade_Pier_" + i, new Vector3(x, 15f, 294.8f), new Vector3(2.2f, 18f, 2.2f), Vector3.zero, sil, false, true);
                RotBox(cath, "Colonnade_Cap_" + i, new Vector3(x, 24.2f, 294.8f), new Vector3(3.1f, 1.2f, 3.1f), Vector3.zero, sil, false, true);
            }

            // 中央穹顶
            Greybox.Prim(PrimitiveType.Cylinder, cath, "Dome_Drum", new Vector3(0f, 37f, 305f), new Vector3(22f, 8f, 22f), sil, true, false);
            Greybox.Prim(PrimitiveType.Sphere, cath, "Dome_Cap", new Vector3(0f, 46f, 305f), new Vector3(23f, 21f, 23f), sil, true, false);
            Greybox.Prim(PrimitiveType.Cylinder, cath, "Dome_Lantern", new Vector3(0f, 59.5f, 305f), new Vector3(4.6f, 4f, 4.6f), sil, true, false);
            ConeOn(cath, "Dome_Spire", new Vector3(0f, 63.5f, 305f), 5.2f, 13f, sil, "Spire_A");

            // 双塔（尖顶层层收分）
            for (int s = -1; s <= 1; s += 2)
            {
                float tx = s * 27.5f;
                float tz = 300f;
                string side = s < 0 ? "L" : "R";
                RotBox(cath, "Tower_Base_" + side, new Vector3(tx, 25f, tz), new Vector3(11f, 38f, 11f), Vector3.zero, sil, false, true);
                RotBox(cath, "Tower_Belfry_" + side, new Vector3(tx, 47f, tz), new Vector3(9f, 8f, 9f), Vector3.zero, sil, false, true);
                RotBox(cath, "Tower_Cornice_" + side, new Vector3(tx, 51.4f, tz), new Vector3(10.4f, 0.9f, 10.4f), Vector3.zero, sil, false, true);
                ConeOn(cath, "Tower_Spire_" + side, new Vector3(tx, 51.8f, tz), 9.2f, 21f, sil, "Spire_A");
                // 塔角小尖顶
                for (int cx = -1; cx <= 1; cx += 2)
                {
                    for (int cz = -1; cz <= 1; cz += 2)
                    {
                        ConeOn(cath, "Tower_Pinnacle_" + side + cx + cz, new Vector3(tx + cx * 4.4f, 51.6f, tz + cz * 4.4f), 2.2f, 9f, sil, "Spire_B");
                    }
                }
            }

            // 两翼尖塔群
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "L" : "R";
                float x1 = s * 41f;
                RotBox(cath, "Flank_Tower_Base_" + side, new Vector3(x1, 20f, 307f), new Vector3(7f, 34f, 7f), Vector3.zero, sil, false, true);
                RotBox(cath, "Flank_Tower_Mid_" + side, new Vector3(x1, 39f, 307f), new Vector3(4.6f, 6f, 4.6f), Vector3.zero, sil, false, true);
                ConeOn(cath, "Flank_Tower_Spire_" + side, new Vector3(x1, 41.5f, 307f), 6.4f, 16f, sil, "Spire_B");

                float x2 = s * 49f;
                RotBox(cath, "Far_Tower_Base_" + side, new Vector3(x2, 15f, 304f), new Vector3(6f, 24f, 6f), Vector3.zero, sil, false, true);
                ConeOn(cath, "Far_Tower_Spire_" + side, new Vector3(x2, 26.5f, 304f), 6.2f, 14f, sil, "Spire_A");
            }

            // 屋脊小尖塔列
            for (int i = 0; i < 7; i++)
            {
                float x = -24f + i * 8f;
                ConeOn(cath, "Ridge_Pinnacle_" + i, new Vector3(x, 32f, 301f), 2.6f, 9.5f, sil, "Spire_B");
            }

            // ---------- 嶙峋尖峰山脊（远景两侧 + 中景两侧，逐根做确定性伪随机） ----------
            Transform ridges = Greybox.Group(t, "Mountain_Spires");
            System.Random rng = new System.Random(20261223);

            // 远景山脊：左右两片（更密、更瘦，三段收分）
            for (int i = 0; i < 30; i++)
            {
                bool left = i % 2 == 0;
                float x = (left ? -1f : 1f) * (34f + (float)rng.NextDouble() * 56f);
                float z = 214f + (float)rng.NextDouble() * 84f;
                float w = 4f + (float)rng.NextDouble() * 5f;
                float d = 3.5f + (float)rng.NextDouble() * 4.5f;
                float h = 24f + (float)rng.NextDouble() * 36f;
                if (Mathf.Abs(x) < 56f) h += 14f; // 靠近座堂两侧的山更高
                MakeSpire(ridges, (left ? "Ridge_L_" : "Ridge_R_") + i, x, z, w, d, h, (float)rng.NextDouble() * 40f, ((float)rng.NextDouble() - 0.5f) * 16f, sil);
            }
            // 细长尖刺（山脊上的针状岩）
            for (int i = 0; i < 22; i++)
            {
                bool left = i % 2 == 0;
                float x = (left ? -1f : 1f) * (36f + (float)rng.NextDouble() * 46f);
                float z = 222f + (float)rng.NextDouble() * 70f;
                float w = 1.8f + (float)rng.NextDouble() * 1.8f;
                float h = 36f + (float)rng.NextDouble() * 26f;
                MakeSpire(ridges, (left ? "Needle_L_" : "Needle_R_") + i, x, z, w, w, h, (float)rng.NextDouble() * 45f, ((float)rng.NextDouble() - 0.5f) * 14f, sil);
            }

            // 中景：曲折街区两侧墙外的岩柱（街区最宽到 x +58，外移到 x 68..88，z 10..175）
            for (int i = 0; i < 26; i++)
            {
                bool left = i % 2 == 0;
                float x = (left ? -1f : 1f) * (68f + (float)rng.NextDouble() * 20f);
                float z = 10f + (float)rng.NextDouble() * 165f;
                float w = 3.5f + (float)rng.NextDouble() * 3f;
                float h = 15f + (float)rng.NextDouble() * 17f;
                MakeSpire(ridges, (left ? "Mid_L_" : "Mid_R_") + i, x, z, w, w, h, (float)rng.NextDouble() * 45f, ((float)rng.NextDouble() - 0.5f) * 16f, sil);
            }
            // 火刑场墙外两侧的近景岩壁（火刑场 46×46 外移到 x 27..34，z 上限收到 6 避开东侧高台 z=16 起）
            for (int i = 0; i < 16; i++)
            {
                bool left = i % 2 == 0;
                float x = (left ? -1f : 1f) * (27f + (float)rng.NextDouble() * 7f);
                float z = -36f + (float)rng.NextDouble() * 42f;
                float w = 4.5f + (float)rng.NextDouble() * 3.5f;
                float h = 12f + (float)rng.NextDouble() * 12f;
                MakeSpire(ridges, "Near_" + i, x, z, w, w + 2f, h, (float)rng.NextDouble() * 45f, ((float)rng.NextDouble() - 0.5f) * 18f, sil);
            }

            Greybox.SavePrefab(root, AssetPaths.CatHell, "Skyline_Hell");
        }

        static readonly Dictionary<string, Mesh> spireCache = new Dictionary<string, Mesh>();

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

        /// <summary>单位尖峰网格：底面半径 0.5、顶点 y=1；中段折线收分 + 随机扰动，看起来像嶙峋岩峰/哥特尖顶。</summary>
        static Mesh GetSpireMesh(string name, int sides, float jitter, int seed)
        {
            if (spireCache.TryGetValue(name, out Mesh cached) && cached != null) return cached;
            string path = AssetPaths.Root + "/Art/Models/Generated/" + name + ".asset";
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                mesh = BuildSpireMesh(sides, jitter, seed);
                AssetDatabase.CreateAsset(mesh, path);
            }
            spireCache[name] = mesh;
            return mesh;
        }

        static Mesh BuildSpireMesh(int sides, float jitter, int seed)
        {
            Vector3 apex = new Vector3(0.05f * Mathf.Sin(seed * 1.7f), 1f, 0.05f * Mathf.Cos(seed * 2.3f));
            Vector3[] verts = new Vector3[sides * 2 + 1];
            for (int i = 0; i < sides; i++)
            {
                float a = (i / (float)sides) * Mathf.PI * 2f;
                float r = 0.5f * (0.70f + 0.60f * Hash(i, seed, 31));
                float y = 0.16f * (Hash(i, seed, 53) - 0.5f) * jitter;
                verts[i] = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
                float a2 = ((i + 0.5f) / sides) * Mathf.PI * 2f;
                float r2 = r * (0.36f + 0.16f * Hash(i, seed, 71));
                verts[sides + i] = new Vector3(Mathf.Cos(a2) * r2, 0.5f + 0.14f * (Hash(i, seed, 97) - 0.5f) * jitter, Mathf.Sin(a2) * r2);
            }
            verts[sides * 2] = apex;

            List<int> tris = new List<int>();
            for (int i = 0; i < sides; i++)
            {
                int i1 = (i + 1) % sides;
                tris.Add(i); tris.Add(sides + i); tris.Add(sides + i1);
                tris.Add(i); tris.Add(sides + i1); tris.Add(i1);
                tris.Add(sides + i); tris.Add(sides * 2); tris.Add(sides + i1);
            }
            Mesh m = new Mesh();
            m.vertices = verts;
            m.triangles = tris.ToArray();
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        static void ConeOn(Transform parent, string name, Vector3 basePos, float width, float height, Material mat, string meshName)
        {
            Mesh mesh = meshName == "Spire_B"
                ? GetSpireMesh("Spire_B", 6, 0.85f, 77)
                : GetSpireMesh("Spire_A", 8, 0.6f, 23);
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = basePos;
            go.transform.localScale = new Vector3(width, height, width);
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            go.isStatic = true;
        }

        static void MakeSpire(Transform parent, string name, float x, float z, float w, float d, float h, float yaw, float tilt, Material mat)
        {
            bool needle = name.StartsWith("Needle");
            Mesh mesh = needle ? GetSpireMesh("Spire_B", 6, 0.85f, 77) : GetSpireMesh("Spire_A", 8, 0.6f, 23);
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, -1.5f, z);
            go.transform.rotation = Quaternion.Euler(tilt * 0.4f, yaw, tilt);
            go.transform.localScale = new Vector3(w, h + 1.5f, d);
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            go.isStatic = true;
        }

        // =====================================================================
        // 巨型石门（局部原点 = 门基座中心，开口朝 +x）
        // =====================================================================

        static void BuildGate()
        {
            GameObject root = Greybox.CreateRoot("Gate_Hell");
            Transform g = root.transform;
            Material stone = MaterialLibrary.HellGateStone;
            Material trim = MaterialLibrary.HellGateTrim;
            Material glow = MaterialLibrary.HellGateGlow;
            Material dark = MaterialLibrary.WallHellDark;

            // 基座与台阶
            Greybox.Box(g, "Plinth", new Vector3(0f, 0.25f, 0f), new Vector3(2.9f, 0.5f, 8.2f), stone);
            Greybox.DecoBox(g, "Step_1", new Vector3(1.75f, 0.13f, 0f), new Vector3(1.2f, 0.26f, 5.4f), trim);
            Greybox.DecoBox(g, "Step_2", new Vector3(2.3f, 0.07f, 0f), new Vector3(0.9f, 0.14f, 5.8f), trim);

            // 两根巨柱
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "S" : "N";
                float pz = s * 2.6f;
                Greybox.Box(g, "Pillar_" + side, new Vector3(0f, 4.75f, pz), new Vector3(2.4f, 8.5f, 1.6f), stone);
                Greybox.Box(g, "Pillar_Base_" + side, new Vector3(0f, 0.9f, pz), new Vector3(2.9f, 1.8f, 2.0f), trim);
                Greybox.Box(g, "Pillar_Cap_" + side, new Vector3(0f, 8.55f, pz), new Vector3(2.8f, 0.7f, 2.0f), trim);
                // 正面壁柱与浮雕凹槽
                Greybox.DecoBox(g, "Front_Panel_" + side, new Vector3(1.22f, 4.6f, pz), new Vector3(0.10f, 5.6f, 0.86f), dark);
                Greybox.DecoBox(g, "Front_Frame_T_" + side, new Vector3(1.24f, 7.55f, pz), new Vector3(0.08f, 0.22f, 1.14f), trim);
                Greybox.DecoBox(g, "Front_Frame_B_" + side, new Vector3(1.24f, 1.72f, pz), new Vector3(0.08f, 0.22f, 1.14f), trim);
                Greybox.DecoBox(g, "Front_Frame_L_" + side, new Vector3(1.24f, 4.6f, pz - 0.52f), new Vector3(0.08f, 5.6f, 0.14f), trim);
                Greybox.DecoBox(g, "Front_Frame_R_" + side, new Vector3(1.24f, 4.6f, pz + 0.52f), new Vector3(0.08f, 5.6f, 0.14f), trim);

                // 门洞侧壁与拱形叠涩
                Greybox.Box(g, "Jamb_" + side, new Vector3(0f, 4.0f, s * 1.78f), new Vector3(1.9f, 7.6f, 0.38f), trim);
                Greybox.Box(g, "Corbel_1_" + side, new Vector3(0f, 7.2f, s * 1.50f), new Vector3(2.2f, 0.7f, 0.62f), stone);
                Greybox.Box(g, "Corbel_2_" + side, new Vector3(0f, 7.9f, s * 1.22f), new Vector3(2.2f, 0.7f, 0.62f), stone);
                Greybox.Box(g, "Corbel_3_" + side, new Vector3(0f, 8.45f, s * 0.94f), new Vector3(2.2f, 0.5f, 0.56f), stone);

                // 门楣两端的尖顶小塔（cresting）
                Greybox.DecoBox(g, "Crest_Side_" + side, new Vector3(0f, 12.1f, s * 3.1f), new Vector3(2.0f, 2.0f, 1.2f), stone);
                Greybox.DecoBox(g, "Crest_Side_T_" + side, new Vector3(0f, 13.6f, s * 3.1f), new Vector3(1.2f, 1.2f, 0.8f), trim);
                Greybox.DecoBox(g, "Crest_Side_Tip_" + side, new Vector3(0f, 14.5f, s * 3.1f), new Vector3(0.6f, 0.9f, 0.5f), stone);

                // 门柱前的火盆：石座 + 火盆 + 余烬 + 粒子火焰（替代纯色发光球）
                Greybox.Box(g, "Brazier_Base_" + side, new Vector3(1.55f, 0.35f, s * 3.55f), new Vector3(0.9f, 0.7f, 0.9f), trim);
                Greybox.DecoCyl(g, "Brazier_Stem_" + side, new Vector3(1.55f, 0.95f, s * 3.55f), 0.55f, 0.6f, trim);
                Greybox.DecoCyl(g, "Brazier_Bowl_" + side, new Vector3(1.55f, 1.35f, s * 3.55f), 1.0f, 0.28f, stone);
                Greybox.DecoSphere(g, "Brazier_Embers_" + side, new Vector3(1.55f, 1.5f, s * 3.55f), new Vector3(0.62f, 0.28f, 0.62f), glow);
                Greybox.Particles(g, "Brazier_Fire_" + side, new Vector3(1.55f, 1.55f, s * 3.55f), MaterialLibrary.FxFire, new Color(1f, 0.55f, 0.2f), 16f, 0.6f, 0.22f, 0.5f, 0.3f, 0.8f, 0.28f, ParticleSystemShapeType.Sphere, default(Vector3), -0.2f);
            }

            // 门楣 / 檐口 / 顶部山花
            Greybox.Box(g, "Entablature", new Vector3(0f, 9.25f, 0f), new Vector3(2.9f, 1.5f, 8.2f), stone);
            Greybox.Box(g, "Cornice", new Vector3(0f, 10.15f, 0f), new Vector3(3.4f, 0.55f, 9.0f), trim);
            Greybox.DecoBox(g, "Attic", new Vector3(0f, 11.55f, 0f), new Vector3(2.5f, 2.3f, 6.6f), stone);
            Greybox.DecoBox(g, "Attic_Crest", new Vector3(0f, 13.2f, 0f), new Vector3(2.1f, 1.2f, 4.2f), trim);
            Greybox.DecoBox(g, "Attic_Crest_2", new Vector3(0f, 14.1f, 0f), new Vector3(1.5f, 0.7f, 2.2f), stone);
            Greybox.DecoBox(g, "Frieze_Relief_1", new Vector3(1.46f, 9.25f, -2.2f), new Vector3(0.08f, 0.7f, 1.3f), dark);
            Greybox.DecoBox(g, "Frieze_Relief_2", new Vector3(1.46f, 9.25f, 0f), new Vector3(0.08f, 0.7f, 1.3f), dark);
            Greybox.DecoBox(g, "Frieze_Relief_3", new Vector3(1.46f, 9.25f, 2.2f), new Vector3(0.08f, 0.7f, 1.3f), dark);

            // 门洞内部：后壁 + 顶 + 深处微光 + 炭床 + 粒子火焰 + 铁栅
            Greybox.Box(g, "Passage_Back", new Vector3(-0.95f, 3.6f, 0f), new Vector3(0.3f, 7.2f, 3.9f), stone);
            Greybox.Box(g, "Passage_Ceiling", new Vector3(0f, 7.15f, 0f), new Vector3(2.2f, 0.35f, 3.9f), stone);
            Greybox.DecoBox(g, "Fire_BackGlow", new Vector3(-0.82f, 2.2f, 0f), new Vector3(0.06f, 3.4f, 2.0f), glow);
            Greybox.DecoSphere(g, "Ember_Bed", new Vector3(-0.25f, 0.22f, 0f), new Vector3(1.5f, 0.35f, 2.4f), glow);
            Greybox.Particles(g, "Gate_Fire_1", new Vector3(-0.15f, 1.6f, -0.55f), MaterialLibrary.FxFire, new Color(1f, 0.5f, 0.16f), 26f, 0.85f, 0.35f, 0.8f, 0.35f, 1.0f, 0.55f, ParticleSystemShapeType.Sphere, default(Vector3), -0.28f);
            Greybox.Particles(g, "Gate_Fire_2", new Vector3(-0.15f, 1.6f, 0.55f), MaterialLibrary.FxFire, new Color(1f, 0.52f, 0.18f), 26f, 0.85f, 0.35f, 0.8f, 0.35f, 1.0f, 0.55f, ParticleSystemShapeType.Sphere, default(Vector3), -0.28f);
            // 铁栅栏
            for (int i = 0; i < 5; i++)
            {
                float gz = -1.25f + i * 0.625f;
                Greybox.DecoBox(g, "Grate_Bar_" + i, new Vector3(0.55f, 3.3f, gz), new Vector3(0.12f, 6.6f, 0.12f), dark);
            }
            Greybox.DecoBox(g, "Grate_Cross_1", new Vector3(0.55f, 2.2f, 0f), new Vector3(0.12f, 0.14f, 3.1f), dark);
            Greybox.DecoBox(g, "Grate_Cross_2", new Vector3(0.55f, 4.4f, 0f), new Vector3(0.12f, 0.14f, 3.1f), dark);

            Greybox.SavePrefab(root, AssetPaths.CatHell, "Gate_Hell");
        }

        // =====================================================================
        // 熔岩裂缝（贴地发光薄片，无碰撞）
        // =====================================================================

        static void BuildLava()
        {
            Material lava = MaterialLibrary.HellLava;

            // 大火刑场：放射状 + 弧形 + 角落熔池（覆盖半径约 14m）
            GameObject root = Greybox.CreateRoot("LavaCracks_Hell");
            Transform t = root.transform;
            float y = 0.035f;

            float[] radialAngles = { 16f, 70f, 126f, 198f, 250f, 310f };
            float[] radialWidths = { 3.2f, 2.4f, 2.9f, 2.2f, 2.7f, 2.3f };
            for (int i = 0; i < radialAngles.Length; i++)
            {
                float a = radialAngles[i] * Mathf.Deg2Rad;
                float r0 = 4.2f;
                float len = 15.5f + (i % 3) * 2.0f;
                float rm = r0 + len * 0.5f;
                Vector3 c = new Vector3(Mathf.Sin(a) * rm, y, Mathf.Cos(a) * rm);
                RotatedStrip(t, "Fissure_Radial_" + i, c, radialWidths[i], len, radialAngles[i], lava);
            }

            // 分支短缝
            float[,] branches =
            {
                { 7.0f, 4.0f, 2.4f, 5.0f, 38f },
                { 12.5f, 40f, -1.8f, 4.4f, 118f },
                { 8.2f, 195f, 2.8f, 4.6f, 210f },
                { 13.4f, 262f, 2.2f, 4.0f, 255f },
                { 14.2f, 330f, -2.6f, 4.8f, 298f },
                { 16.5f, 156f, 2.0f, 4.2f, 176f },
                { 10.2f, 100f, -2.8f, 3.8f, 80f },
                { 15.0f, 22f, 2.4f, 4.0f, 6f },
                { 18.5f, 60f, 1.8f, 4.2f, 48f },
                { 18.0f, 228f, -2.0f, 4.0f, 240f }
            };
            for (int i = 0; i < branches.GetLength(0); i++)
            {
                float r = branches[i, 0];
                float ang = branches[i, 1] * Mathf.Deg2Rad;
                Vector3 c = new Vector3(Mathf.Sin(ang) * r + branches[i, 2], y + 0.002f, Mathf.Cos(ang) * r);
                RotatedStrip(t, "Fissure_Branch_" + i, c, 1.7f, branches[i, 3] + 2.2f, branches[i, 4], lava);
            }

            // 角落熔池（叠几片宽条做出不规则形状；火刑场放大后外移到 ±19 附近）
            float[,] pools =
            {
                { -18.6f, -18.2f, 4.4f, 3.8f, 30f },
                { -16.0f, -19.6f, 3.2f, 4.4f, -20f },
                { 18.8f, 16.6f, 4.0f, 4.0f, 55f },
                { 16.2f, 19.4f, 2.8f, 4.6f, 15f },
                { 18.2f, -18.0f, 3.8f, 3.2f, 70f },
                { -19.2f, 17.4f, 3.0f, 3.4f, 10f }
            };
            for (int i = 0; i < pools.GetLength(0); i++)
            {
                Vector3 c = new Vector3(pools[i, 0], y + 0.004f, pools[i, 1]);
                RotatedStrip(t, "Lava_Pool_" + i, c, pools[i, 2] + 2.2f, pools[i, 3] + 2.2f, pools[i, 4], lava);
            }

            // 立体熔岩：熔池中心发光熔丘 + 旁边小鼓包 + 焦黑岩块，配上升火星（打破纯贴地平面的贴纸感）
            Material molten = MaterialLibrary.LavaGlow;
            Material rock = MaterialLibrary.HellRockDark;
            for (int i = 0; i < pools.GetLength(0); i++)
            {
                Greybox.DecoSphere(t, "Pool_Dome_" + i, new Vector3(pools[i, 0], 0.09f, pools[i, 1]), new Vector3(pools[i, 2] * 1.05f, 0.22f, pools[i, 3] * 1.05f), molten);
                Greybox.DecoSphere(t, "Pool_Blob_" + i, new Vector3(pools[i, 0] + 1.3f, 0.10f, pools[i, 1] - 0.8f), new Vector3(1.05f, 0.20f, 0.85f), molten);
                Greybox.DecoBoxRot(t, "Pool_Rock_" + i, new Vector3(pools[i, 0] - pools[i, 2] * 0.72f, 0.16f, pools[i, 1] + pools[i, 3] * 0.55f), new Vector3(0.62f, 0.42f, 0.5f), new Vector3(0f, i * 37f, 14f), rock);
            }
            Greybox.Particles(t, "Lava_Embers", new Vector3(0f, 0.25f, 0f), MaterialLibrary.FxEmbers, new Color(1f, 0.58f, 0.2f), 16f, 2.6f, 0.03f, 0.08f, 0.35f, 1.05f, 13f, ParticleSystemShapeType.Sphere, default(Vector3), -0.05f);
            Greybox.SavePrefab(root, AssetPaths.CatHell, "LavaCracks_Hell");

            // 街道 / 前厅的小型裂缝
            GameObject small = Greybox.CreateRoot("LavaCracks_Small");
            Transform st = small.transform;
            float[,] strips =
            {
                { -2.6f, 0.4f, 0.45f, 3.4f, 8f },
                { 2.2f, 3.2f, 0.4f, 2.8f, -12f },
                { -1.1f, -2.8f, 0.36f, 2.4f, 22f },
                { 1.7f, -3.4f, 0.3f, 1.8f, -30f },
                { 0.4f, 1.6f, 0.3f, 1.5f, 65f }
            };
            for (int i = 0; i < strips.GetLength(0); i++)
            {
                Vector3 c = new Vector3(strips[i, 0], y, strips[i, 1]);
                RotatedStrip(st, "Crack_" + i, c, strips[i, 2] + 0.8f, strips[i, 3] + 1.4f, strips[i, 4], lava);
            }
            // 立体熔岩：发光熔核 + 焦黑岩块 + 上升火星（避免只是贴在地上的平面贴纸）
            Greybox.DecoSphere(st, "Molten_1", new Vector3(-2.5f, 0.07f, 0.45f), new Vector3(0.72f, 0.14f, 0.52f), molten);
            Greybox.DecoSphere(st, "Molten_2", new Vector3(2.05f, 0.07f, 3.05f), new Vector3(0.60f, 0.13f, 0.46f), molten);
            Greybox.DecoSphere(st, "Molten_3", new Vector3(-1.0f, 0.07f, -2.65f), new Vector3(0.52f, 0.12f, 0.42f), molten);
            Greybox.DecoSphere(st, "Molten_4", new Vector3(1.65f, 0.07f, -3.25f), new Vector3(0.44f, 0.11f, 0.36f), molten);
            Greybox.DecoBoxRot(st, "Crust_1", new Vector3(1.55f, 0.14f, 1.1f), new Vector3(0.46f, 0.28f, 0.36f), new Vector3(0f, 28f, 12f), rock);
            Greybox.DecoBoxRot(st, "Crust_2", new Vector3(-2.1f, 0.12f, 1.75f), new Vector3(0.38f, 0.22f, 0.32f), new Vector3(0f, 64f, -10f), rock);
            Greybox.DecoBoxRot(st, "Crust_3", new Vector3(0.15f, 0.11f, -1.05f), new Vector3(0.34f, 0.20f, 0.28f), new Vector3(0f, 12f, 9f), rock);
            Greybox.Particles(st, "Embers", new Vector3(0f, 0.18f, 0f), MaterialLibrary.FxEmbers, new Color(1f, 0.58f, 0.2f), 7f, 1.9f, 0.025f, 0.06f, 0.25f, 0.80f, 3.0f, ParticleSystemShapeType.Sphere, default(Vector3), -0.05f);
            Greybox.SavePrefab(small, AssetPaths.CatHell, "LavaCracks_Small");
        }

        static void RotatedStrip(Transform parent, string name, Vector3 center, float width, float length, float yawDeg, Material mat)
        {
            // 用 Quad（UV 0..1）配合熔岩着色器的边缘淡出，得到不规则有机轮廓
            GameObject go = Greybox.Prim(PrimitiveType.Quad, parent, name, center, new Vector3(width, length, 1f), mat, false, false);
            go.transform.rotation = Quaternion.Euler(90f, yawDeg, 0f);
        }

        // =====================================================================
        // 墙面下淌熔岩：裂缝发光条 + 竖直流动 Quad（ShengNv/WallLava）+ 墙脚熔池 Quad（ShengNv/Lava）
        // 原点 = 墙面上的裂缝中心（上沿），+z = 墙外（街道）方向；整块可非等比缩放（x 改宽度、y 改落差）。
        // =====================================================================

        static void BuildLavaFall()
        {
            GameObject root = Greybox.CreateRoot("Prop_LavaFall");
            Transform g = root.transform;
            Material glow = MaterialLibrary.HellGateGlow;
            Material wallLava = MaterialLibrary.HellWallLava;
            Material wallCore = MaterialLibrary.HellWallLavaCore;
            Material groundLava = MaterialLibrary.HellLava;
            Material molten = MaterialLibrary.LavaGlow;
            Material rock = MaterialLibrary.HellRockDark;

            // 墙面裂缝：主缝 + 两侧短支缝（轻微发光，说明熔岩从墙缝里涌出）
            Greybox.DecoBox(g, "Crack_Main", new Vector3(0f, 0.02f, 0.04f), new Vector3(1.55f, 0.24f, 0.10f), glow);
            Greybox.DecoBox(g, "Crack_Side_L", new Vector3(-0.90f, 0.13f, 0.035f), new Vector3(0.62f, 0.13f, 0.08f), glow);
            Greybox.DecoBox(g, "Crack_Side_R", new Vector3(0.82f, 0.10f, 0.035f), new Vector3(0.52f, 0.12f, 0.08f), glow);

            // 外层岩流（宽、偏暗）+ 内层亮核（窄、更亮、更快，叠在前方 9cm）→ 双层视差，形成厚度
            GameObject flow = Greybox.Prim(PrimitiveType.Quad, g, "Flow", new Vector3(0f, -2.1f, 0.05f), new Vector3(2.2f, 4.2f, 1f), wallLava, false, false);
            flow.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            GameObject core = Greybox.Prim(PrimitiveType.Quad, g, "Flow_Core", new Vector3(0f, -2.1f, 0.14f), new Vector3(1.15f, 4.2f, 1f), wallCore, false, false);
            core.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            // 立体熔岩鼓包（3D 发光椭球，凸出墙面 0.2m 左右，聚在外层岩流表面）+ 两侧挂壁岩块
            Greybox.DecoSphere(g, "Drip_1", new Vector3(0.08f, -0.52f, 0.17f), new Vector3(0.52f, 0.55f, 0.30f), molten);
            Greybox.DecoSphere(g, "Drip_2", new Vector3(-0.30f, -1.42f, 0.21f), new Vector3(0.44f, 0.82f, 0.30f), molten);
            Greybox.DecoSphere(g, "Drip_3", new Vector3(0.28f, -2.22f, 0.23f), new Vector3(0.48f, 0.66f, 0.32f), molten);
            Greybox.DecoSphere(g, "Drip_4", new Vector3(-0.08f, -3.05f, 0.25f), new Vector3(0.58f, 0.86f, 0.36f), molten);
            Greybox.DecoSphere(g, "Drip_5", new Vector3(0.20f, -3.70f, 0.27f), new Vector3(0.42f, 0.52f, 0.28f), molten);
            Greybox.DecoBoxRot(g, "Crust_L", new Vector3(-0.92f, -1.95f, 0.10f), new Vector3(0.36f, 0.72f, 0.20f), new Vector3(0f, 0f, 18f), rock);
            Greybox.DecoBoxRot(g, "Crust_R", new Vector3(0.94f, -2.75f, 0.10f), new Vector3(0.40f, 0.86f, 0.22f), new Vector3(0f, 0f, -14f), rock);

            // 墙脚熔池：贴地 Quad + 立体熔岩丘（凸起 0.25m）+ 飞溅小块
            GameObject splash = Greybox.Prim(PrimitiveType.Quad, g, "Splash", new Vector3(0f, -4.17f, 0.52f), new Vector3(2.7f, 1.25f, 1f), groundLava, false, false);
            splash.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            Greybox.DecoSphere(g, "Splash_Mound", new Vector3(0f, -4.02f, 0.46f), new Vector3(1.70f, 0.30f, 0.95f), molten);
            Greybox.DecoSphere(g, "Splash_Blob_L", new Vector3(-0.62f, -4.08f, 0.72f), new Vector3(0.52f, 0.16f, 0.38f), molten);
            Greybox.DecoSphere(g, "Splash_Blob_R", new Vector3(0.58f, -4.10f, 0.66f), new Vector3(0.44f, 0.14f, 0.32f), molten);

            // 动态粒子：顶部滴落的熔滴（重力向下）+ 沿流动上升的火星 + 墙脚热汽
            Greybox.Particles(g, "Drips", new Vector3(0f, -0.18f, 0.16f), MaterialLibrary.FxEmbers,
                new Color(1f, 0.58f, 0.20f), 9f, 1.2f, 0.04f, 0.09f, 0.05f, 0.22f, 0.34f, ParticleSystemShapeType.Sphere, default(Vector3), 0.6f);
            Greybox.Particles(g, "Embers", new Vector3(0f, -3.30f, 0.40f), MaterialLibrary.FxEmbers,
                new Color(1f, 0.60f, 0.22f), 8f, 2.4f, 0.03f, 0.07f, 0.40f, 1.20f, 0.55f, ParticleSystemShapeType.Sphere, default(Vector3), -0.08f);
            Greybox.Particles(g, "Steam", new Vector3(0f, -3.90f, 0.55f), MaterialLibrary.FxSmoke,
                new Color(0.52f, 0.24f, 0.13f, 0.34f), 3f, 3.2f, 0.60f, 1.40f, 0.30f, 0.70f, 0.50f, ParticleSystemShapeType.Sphere, default(Vector3), -0.05f);

            Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_LavaFall");
        }

        // =====================================================================
        // 旧教堂哥特式外观加冠（屋顶/山花/钟塔尖顶/扶壁/小尖塔，局部锚点 z = 130）
        // =====================================================================

        static Vector3 CP(float x, float y, float z)
        {
            return new Vector3(x, y, z - 130f);
        }

        static void BuildGothicCrown()
        {
            GameObject root = Greybox.CreateRoot("OldChurch_GothicCrown");
            Transform t = root.transform;
            Material stone = MaterialLibrary.ChurchStoneHell;
            Material trim = MaterialLibrary.HellGateTrim;
            Material slate = MaterialLibrary.RoofHell;
            Material dark = MaterialLibrary.WindowHellDark;

            // 中殿双坡屋顶（Boss 房放大到 36×40 后：屋脊 y=26，檐口 y=16，檐口 x=±18.9，坡角 27.9°）
            Greybox.DecoBoxRot(t, "Roof_East", CP(9.45f, 21f, 156f), new Vector3(21.6f, 0.5f, 41f), new Vector3(0f, 0f, -27.9f), slate);
            Greybox.DecoBoxRot(t, "Roof_West", CP(-9.45f, 21f, 156f), new Vector3(21.6f, 0.5f, 41f), new Vector3(0f, 0f, 27.9f), slate);
            Greybox.DecoBox(t, "Ridge_Beam", CP(0f, 26.1f, 156f), new Vector3(0.5f, 0.5f, 41.2f), trim);

            // 前山花（阶梯收分近似三角；自檐口 y=16 收到屋脊 y=26）
            Greybox.DecoBox(t, "Gable_1", CP(0f, 17.25f, 136.1f), new Vector3(28.0f, 2.5f, 0.6f), stone);
            Greybox.DecoBox(t, "Gable_2", CP(0f, 19.75f, 136.1f), new Vector3(18.5f, 2.5f, 0.6f), stone);
            Greybox.DecoBox(t, "Gable_3", CP(0f, 22.25f, 136.1f), new Vector3(9.0f, 2.5f, 0.6f), stone);
            Greybox.DecoBox(t, "Gable_4", CP(0f, 24.75f, 136.1f), new Vector3(2.5f, 2.5f, 0.6f), stone);
            Greybox.DecoBox(t, "Gable_Rose", CP(0f, 20.5f, 135.75f), new Vector3(3.0f, 3.0f, 0.12f), dark);

            // 前部钟塔 + 尖顶（随中殿抬高：塔身 y 10..22，尖顶越过屋脊）
            Greybox.Box(t, "Tower_Body", CP(0f, 16f, 132.5f), new Vector3(6.5f, 12f, 6.5f), stone);
            Greybox.Box(t, "Tower_Belfry", CP(0f, 24.5f, 132.5f), new Vector3(5.2f, 5.2f, 5.2f), stone);
            Greybox.DecoBox(t, "Tower_Cornice", CP(0f, 27.3f, 132.5f), new Vector3(6.0f, 0.5f, 6.0f), trim);
            Greybox.DecoBox(t, "Tower_Louver_F", CP(0f, 24.7f, 129.85f), new Vector3(1.3f, 2.4f, 0.12f), dark);
            Greybox.DecoBox(t, "Tower_Louver_E", CP(2.68f, 24.7f, 132.5f), new Vector3(0.12f, 2.4f, 1.3f), dark);
            Greybox.DecoBox(t, "Tower_Louver_W", CP(-2.68f, 24.7f, 132.5f), new Vector3(0.12f, 2.4f, 1.3f), dark);
            ConeOn(t, "Tower_Spire", CP(0f, 27.5f, 132.5f), 8.2f, 18.5f, slate, "Spire_A");
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    ConeOn(t, "Tower_Pinnacle_" + sx + sz, CP(sx * 3.1f, 27.5f, 132.5f + sz * 3.1f), 2.0f, 6.0f, stone, "Spire_B");
                }
            }

            // 屋脊小尖塔（屋脊 y=26，沿 40m 屋脊均布 4 根）
            float[] ridgeZ = { 143f, 152f, 161f, 170f };
            for (int i = 0; i < ridgeZ.Length; i++)
            {
                ConeOn(t, "Ridge_Spire_" + i, CP(0f, 26.0f, ridgeZ[i]), 2.2f, 5.5f, trim, "Spire_B");
            }

            // 两侧扶壁（贴中殿外墙 x ±18.45，自 y=7.2 升到檐口 16）+ 扶壁尖塔
            float[] bz = { 140f, 148f, 156f, 164f, 172f };
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "W" : "E";
                for (int i = 0; i < bz.Length; i++)
                {
                    float bx = s * 18.45f;
                    Greybox.DecoBox(t, "Buttress_" + side + i, CP(bx, 11.6f, bz[i]), new Vector3(1.0f, 8.8f, 1.5f), stone);
                    Greybox.DecoBox(t, "Buttress_Cap_" + side + i, CP(bx, 16.15f, bz[i]), new Vector3(1.25f, 0.5f, 1.75f), trim);
                    ConeOn(t, "Buttress_Pinnacle_" + side + i, CP(bx, 16.4f, bz[i]), 1.7f, 5.0f, trim, "Spire_B");
                }
            }

            Greybox.SavePrefab(root, AssetPaths.CatHell, "OldChurch_GothicCrown");
        }

        // =====================================================================
        // 火盆（石座 + 火盆 + 余烬 + 粒子火焰）
        // =====================================================================

        static void BuildBrazier()
        {
            GameObject root = Greybox.CreateRoot("Prop_HellBrazier");
            Transform g = root.transform;
            Material stone = MaterialLibrary.HellGateStone;
            Material trim = MaterialLibrary.HellGateTrim;
            Material glow = MaterialLibrary.HellGateGlow;

            Greybox.Box(g, "Base", new Vector3(0f, 0.2f, 0f), new Vector3(1.05f, 0.4f, 1.05f), stone);
            Greybox.DecoCyl(g, "Stem", new Vector3(0f, 0.8f, 0f), 0.55f, 0.8f, trim);
            Greybox.DecoCyl(g, "Bowl", new Vector3(0f, 1.32f, 0f), 1.05f, 0.3f, stone);
            Greybox.DecoSphere(g, "Embers", new Vector3(0f, 1.48f, 0f), new Vector3(0.66f, 0.3f, 0.66f), glow);
            Greybox.Particles(g, "Flame", new Vector3(0f, 1.55f, 0f), MaterialLibrary.FxFire, new Color(1f, 0.55f, 0.2f), 18f, 0.6f, 0.22f, 0.5f, 0.3f, 0.8f, 0.28f, ParticleSystemShapeType.Sphere, default(Vector3), -0.2f);

            Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_HellBrazier");
        }

        // =====================================================================
        // 墙面火把（铁托架 + 斜撑 + 炭化木柄 + 火盆头 + 余烬 + 粒子火焰）
        // 本地坐标：原点 = 贴墙点（墙面中心），+z = 朝墙外（街道方向）；摆放由 HellLevelBuilder 按墙面 yaw 旋转。
        // =====================================================================

        static void BuildTorch()
        {
            GameObject root = Greybox.CreateRoot("Prop_HellTorch");
            Transform g = root.transform;
            Material iron = MaterialLibrary.HellGateTrim;
            Material wood = MaterialLibrary.WoodCharred;
            Material glow = MaterialLibrary.HellGateGlow;

            // 铁托架：贴墙底板 + 悬挑支臂 + 斜撑
            Greybox.DecoBox(g, "Plate", new Vector3(0f, 0f, 0.03f), new Vector3(0.34f, 0.44f, 0.06f), iron);
            Greybox.DecoBox(g, "Arm", new Vector3(0f, -0.14f, 0.22f), new Vector3(0.10f, 0.10f, 0.42f), iron);
            Greybox.DecoBoxRot(g, "Brace", new Vector3(0f, -0.23f, 0.10f), new Vector3(0.07f, 0.42f, 0.07f), new Vector3(42f, 0f, 0f), iron);

            // 火把：炭化木柄（略前倾）+ 铁箍 + 火盆头 + 余烬 + 火焰粒子
            Greybox.DecoBoxRot(g, "Handle", new Vector3(0f, 0.08f, 0.43f), new Vector3(0.10f, 0.60f, 0.10f), new Vector3(12f, 0f, 0f), wood);
            Greybox.DecoCyl(g, "Cup", new Vector3(0f, 0.36f, 0.49f), 0.34f, 0.20f, iron);
            Greybox.DecoSphere(g, "Embers", new Vector3(0f, 0.47f, 0.50f), new Vector3(0.26f, 0.10f, 0.26f), glow);
            Greybox.Particles(g, "Flame", new Vector3(0f, 0.54f, 0.50f), MaterialLibrary.FxFire, new Color(1f, 0.52f, 0.18f), 16f, 0.55f, 0.14f, 0.34f, 0.25f, 0.65f, 0.14f, ParticleSystemShapeType.Sphere, default(Vector3), -0.15f);

            Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_HellTorch");
        }

        // =====================================================================
        // 硫磺火口（动态）：环形碎岩 + 焦黑坑口 + 硫磺余烬发光核 + 青蓝火焰 + 上升火星 + 淡硫烟
        // 原点 = 地面中心；粒子均为世界空间，火焰/火星持续上升，配合 FireFlicker 的闪烁蓝光。
        // =====================================================================

        static void BuildSulfurVent()
        {
            GameObject root = Greybox.CreateRoot("Prop_SulfurVent");
            Transform g = root.transform;
            Material rock = MaterialLibrary.HellRockDark;
            Material iron = MaterialLibrary.HellGateTrim;
            Material glow = MaterialLibrary.SulfurEmissive;

            // 碎岩围边（8 块，高低错落，留出中间喷口）
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f * Mathf.Deg2Rad;
                float r = 0.64f + ((i % 2 == 0) ? 0.08f : -0.04f);
                Greybox.DecoBoxRot(g, "Rim_" + i, new Vector3(Mathf.Cos(a) * r, 0.13f, Mathf.Sin(a) * r),
                    new Vector3(0.36f, 0.26f, 0.24f), new Vector3((i % 3) * 7f, -i * 45f, 10f + (i % 2) * 6f), rock);
            }
            // 焦黑坑口 + 硫磺余烬发光核（被蓝焰包裹的亮核）
            Greybox.DecoCyl(g, "Pit", new Vector3(0f, 0.03f, 0f), 0.98f, 0.06f, iron);
            Greybox.DecoSphere(g, "Core", new Vector3(0f, 0.10f, 0f), new Vector3(0.64f, 0.14f, 0.64f), glow);

            // 动态粒子：外焰（青蓝）+ 内焰亮核 + 上升火星 + 硫烟
            Greybox.Particles(g, "Flame", new Vector3(0f, 0.16f, 0f), MaterialLibrary.FxSulfurFlame,
                new Color(0.55f, 0.78f, 1f, 1f), 22f, 0.75f, 0.26f, 0.60f, 0.35f, 1.05f, 0.30f, ParticleSystemShapeType.Sphere, default(Vector3), -0.28f);
            Greybox.Particles(g, "CoreFlame", new Vector3(0f, 0.12f, 0f), MaterialLibrary.FxSulfurCore,
                new Color(0.85f, 0.95f, 1f, 1f), 16f, 0.45f, 0.12f, 0.28f, 0.25f, 0.75f, 0.14f, ParticleSystemShapeType.Sphere, default(Vector3), -0.18f);
            Greybox.Particles(g, "Embers", new Vector3(0f, 0.28f, 0f), MaterialLibrary.FxSulfurEmbers,
                new Color(0.72f, 0.88f, 1f, 1f), 9f, 2.6f, 0.03f, 0.07f, 0.6f, 1.7f, 0.28f, ParticleSystemShapeType.Sphere, default(Vector3), -0.12f);
            Greybox.Particles(g, "Smoke", new Vector3(0f, 0.3f, 0f), MaterialLibrary.FxSulfurSmoke,
                new Color(0.20f, 0.26f, 0.38f, 0.30f), 4f, 4.5f, 0.8f, 1.8f, 0.35f, 0.8f, 0.4f, ParticleSystemShapeType.Sphere, default(Vector3), -0.02f);

            Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_SulfurVent");
        }

        // =====================================================================
        // 地狱装饰物件（纯装饰无碰撞，成簇摆在墙脚/角落丰富场景）：
        //   Prop_CrateStack 破木箱堆 / Prop_BarrelGroup 木桶堆 / Prop_BrokenCart 破板车
        //   Prop_BonePile 骸骨堆 / Prop_ChainPost 链柱 / Prop_BannerPole 残破红旗杆 / Prop_WeaponRack 兵器架
        // =====================================================================

        static void BuildHellProps()
        {
            Material wood = MaterialLibrary.WoodDark;
            Material charred = MaterialLibrary.WoodCharred;
            Material stone = MaterialLibrary.WallHellStone;
            Material iron = MaterialLibrary.HellGateTrim;
            Material ash = MaterialLibrary.Ash;
            Material cloth = MaterialLibrary.ClothRed;

            // 1) 破木箱堆：两只落地箱 + 一只叠上去，带铁箍
            {
                GameObject root = Greybox.CreateRoot("Prop_CrateStack");
                Transform g = root.transform;
                Greybox.DecoBoxRot(g, "Crate_A", new Vector3(0f, 0.45f, 0f), new Vector3(1.10f, 0.90f, 1.10f), new Vector3(0f, 8f, 0f), wood);
                Greybox.DecoBoxRot(g, "Strap_A", new Vector3(0f, 0.45f, 0f), new Vector3(1.14f, 0.10f, 1.14f), new Vector3(0f, 8f, 0f), iron);
                Greybox.DecoBoxRot(g, "Crate_B", new Vector3(0.26f, 0.42f, 1.16f), new Vector3(1.00f, 0.84f, 1.00f), new Vector3(0f, -18f, 0f), charred);
                Greybox.DecoBoxRot(g, "Strap_B", new Vector3(0.26f, 0.42f, 1.16f), new Vector3(1.04f, 0.10f, 1.04f), new Vector3(0f, -18f, 0f), iron);
                Greybox.DecoBoxRot(g, "Crate_C", new Vector3(0.04f, 1.16f, 0.14f), new Vector3(0.82f, 0.52f, 0.82f), new Vector3(0f, 28f, 0f), wood);
                Greybox.DecoBoxRot(g, "Strap_C", new Vector3(0.04f, 1.16f, 0.14f), new Vector3(0.86f, 0.08f, 0.86f), new Vector3(0f, 28f, 0f), iron);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_CrateStack");
            }

            // 2) 木桶堆：两只立桶 + 一只倒桶 + 碎木板
            {
                GameObject root = Greybox.CreateRoot("Prop_BarrelGroup");
                Transform g = root.transform;
                Greybox.DecoCyl(g, "Barrel_A", new Vector3(0f, 0.52f, 0f), 0.72f, 1.04f, charred);
                Greybox.DecoCyl(g, "Barrel_A_Hoop1", new Vector3(0f, 0.28f, 0f), 0.77f, 0.08f, iron);
                Greybox.DecoCyl(g, "Barrel_A_Hoop2", new Vector3(0f, 0.76f, 0f), 0.77f, 0.08f, iron);
                Greybox.DecoCyl(g, "Barrel_B", new Vector3(0.78f, 0.50f, 0.28f), 0.68f, 1.00f, wood);
                Greybox.DecoCyl(g, "Barrel_B_Hoop1", new Vector3(0.78f, 0.28f, 0.28f), 0.73f, 0.08f, iron);
                Greybox.DecoCyl(g, "Barrel_B_Hoop2", new Vector3(0.78f, 0.72f, 0.28f), 0.73f, 0.08f, iron);
                GameObject tipped = Greybox.Prim(PrimitiveType.Cylinder, g, "Barrel_C_Tipped", new Vector3(-0.86f, 0.36f, 0.56f), new Vector3(0.70f, 0.50f, 0.70f), charred, false, false);
                tipped.transform.rotation = Quaternion.Euler(0f, 35f, 90f);
                Greybox.DecoBoxRot(g, "Debris_Plank", new Vector3(-0.25f, 0.05f, 1.05f), new Vector3(0.95f, 0.08f, 0.16f), new Vector3(0f, 24f, 0f), wood);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_BarrelGroup");
            }

            // 3) 破板车：斜车板 + 缺一侧车轮（两根车辕向前伸出）+ 车上残布 / 头骨
            {
                GameObject root = Greybox.CreateRoot("Prop_BrokenCart");
                Transform g = root.transform;
                Greybox.DecoBoxRot(g, "Bed", new Vector3(0f, 0.78f, 0f), new Vector3(2.20f, 0.16f, 1.20f), new Vector3(0f, 0f, 8f), wood);
                Greybox.DecoBoxRot(g, "Side_L", new Vector3(0f, 1.02f, -0.58f), new Vector3(2.20f, 0.50f, 0.10f), new Vector3(0f, 0f, 8f), charred);
                Greybox.DecoBoxRot(g, "Side_R_Broken", new Vector3(0.25f, 1.00f, 0.58f), new Vector3(1.20f, 0.46f, 0.10f), new Vector3(0f, 0f, 8f), charred);
                GameObject wheel1 = Greybox.Prim(PrimitiveType.Cylinder, g, "Wheel_A", new Vector3(-0.62f, 0.55f, -0.72f), new Vector3(1.10f, 0.09f, 1.10f), charred, false, false);
                wheel1.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                GameObject wheel2 = Greybox.Prim(PrimitiveType.Cylinder, g, "Wheel_B", new Vector3(0.62f, 0.55f, -0.72f), new Vector3(1.10f, 0.09f, 1.10f), charred, false, false);
                wheel2.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                Greybox.DecoBox(g, "Axle_Stub", new Vector3(0f, 0.56f, 0.62f), new Vector3(0.10f, 0.10f, 0.85f), iron);
                Greybox.DecoBoxRot(g, "Shaft_L", new Vector3(1.65f, 0.64f, -0.36f), new Vector3(1.35f, 0.10f, 0.10f), new Vector3(0f, 0f, 14f), wood);
                Greybox.DecoBoxRot(g, "Shaft_R", new Vector3(1.65f, 0.60f, 0.36f), new Vector3(1.35f, 0.10f, 0.10f), new Vector3(0f, 0f, 14f), charred);
                Greybox.DecoBoxRot(g, "Rag", new Vector3(-0.40f, 0.92f, 0.10f), new Vector3(0.95f, 0.06f, 0.72f), new Vector3(0f, 12f, 6f), cloth);
                Greybox.DecoSphere(g, "Skull_Cargo", new Vector3(0.55f, 0.98f, 0.10f), new Vector3(0.30f, 0.28f, 0.34f), ash);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_BrokenCart");
            }

            // 4) 骸骨堆：三个头骨 + 散骨 + 简化胸腔 + 断剑
            {
                GameObject root = Greybox.CreateRoot("Prop_BonePile");
                Transform g = root.transform;
                Greybox.DecoSphere(g, "Skull_1", new Vector3(0f, 0.16f, 0f), new Vector3(0.32f, 0.30f, 0.36f), ash);
                Greybox.DecoSphere(g, "Skull_2", new Vector3(0.42f, 0.14f, 0.24f), new Vector3(0.28f, 0.26f, 0.32f), ash);
                Greybox.DecoSphere(g, "Skull_3", new Vector3(-0.34f, 0.13f, 0.30f), new Vector3(0.26f, 0.24f, 0.30f), ash);
                Greybox.DecoSphere(g, "Rib_Cage", new Vector3(-0.08f, 0.24f, 0.20f), new Vector3(0.52f, 0.22f, 0.42f), ash);
                Greybox.DecoBoxRot(g, "Bone_1", new Vector3(0.15f, 0.07f, -0.42f), new Vector3(0.09f, 0.09f, 0.85f), new Vector3(0f, 24f, 4f), ash);
                Greybox.DecoBoxRot(g, "Bone_2", new Vector3(-0.45f, 0.07f, -0.25f), new Vector3(0.08f, 0.08f, 0.72f), new Vector3(0f, -38f, 6f), ash);
                Greybox.DecoBoxRot(g, "Bone_3", new Vector3(0.55f, 0.06f, 0.60f), new Vector3(0.08f, 0.08f, 0.66f), new Vector3(0f, 74f, -5f), ash);
                Greybox.DecoBoxRot(g, "BrokenSword", new Vector3(0.85f, 0.05f, -0.15f), new Vector3(0.07f, 0.05f, 0.95f), new Vector3(0f, 12f, 0f), iron);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_BonePile");
            }

            // 5) 链柱：两根石柱 + 下垂铁链（三段）+ 中间挂铁镣
            {
                GameObject root = Greybox.CreateRoot("Prop_ChainPost");
                Transform g = root.transform;
                for (int s = -1; s <= 1; s += 2)
                {
                    string side = s < 0 ? "L" : "R";
                    Greybox.DecoBox(g, "Post_" + side, new Vector3(s * 1.6f, 0.8f, 0f), new Vector3(0.46f, 1.6f, 0.46f), stone);
                    Greybox.DecoBox(g, "Post_" + side + "_Cap", new Vector3(s * 1.6f, 1.66f, 0f), new Vector3(0.62f, 0.16f, 0.62f), iron);
                }
                Greybox.DecoBoxRot(g, "Chain_L", new Vector3(-0.80f, 1.26f, 0f), new Vector3(1.05f, 0.075f, 0.075f), new Vector3(0f, 0f, -13f), iron);
                Greybox.DecoBoxRot(g, "Chain_R", new Vector3(0.80f, 1.26f, 0f), new Vector3(1.05f, 0.075f, 0.075f), new Vector3(0f, 0f, 13f), iron);
                Greybox.DecoBox(g, "Chain_Mid", new Vector3(0f, 1.12f, 0f), new Vector3(0.62f, 0.075f, 0.075f), iron);
                Greybox.DecoBox(g, "Link", new Vector3(0f, 1.01f, 0f), new Vector3(0.07f, 0.20f, 0.07f), iron);
                Greybox.DecoBox(g, "Shackle_Top", new Vector3(0f, 0.90f, 0f), new Vector3(0.36f, 0.06f, 0.30f), iron);
                Greybox.DecoBox(g, "Shackle_Bottom", new Vector3(0f, 0.60f, 0f), new Vector3(0.36f, 0.06f, 0.30f), iron);
                Greybox.DecoBox(g, "Shackle_L", new Vector3(-0.16f, 0.75f, 0f), new Vector3(0.06f, 0.36f, 0.26f), iron);
                Greybox.DecoBox(g, "Shackle_R", new Vector3(0.16f, 0.75f, 0f), new Vector3(0.06f, 0.36f, 0.26f), iron);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_ChainPost");
            }

            // 6) 残破红旗杆：石座 + 木杆 + 横杆 + 两层撕裂红布 + 铁顶饰
            {
                GameObject root = Greybox.CreateRoot("Prop_BannerPole");
                Transform g = root.transform;
                Greybox.DecoBox(g, "Base", new Vector3(0f, 0.14f, 0f), new Vector3(0.56f, 0.28f, 0.56f), stone);
                Greybox.DecoCyl(g, "Pole", new Vector3(0f, 1.84f, 0f), 0.12f, 3.40f, wood);
                Greybox.DecoBox(g, "Crossbar", new Vector3(0.55f, 3.16f, 0f), new Vector3(1.30f, 0.10f, 0.10f), charred);
                Greybox.DecoSphere(g, "Finial", new Vector3(0f, 3.60f, 0f), new Vector3(0.18f, 0.22f, 0.18f), iron);
                Greybox.DecoBoxRot(g, "Banner_Main", new Vector3(0.55f, 2.58f, 0.04f), new Vector3(0.62f, 1.05f, 0.05f), new Vector3(0f, 0f, 2f), cloth);
                Greybox.DecoBoxRot(g, "Banner_Torn", new Vector3(0.44f, 1.92f, 0.045f), new Vector3(0.30f, 0.55f, 0.05f), new Vector3(0f, 0f, -7f), cloth);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_BannerPole");
            }

            // 7) 兵器架：木底座 + 三支斜靠长矛（铁尖）
            {
                GameObject root = Greybox.CreateRoot("Prop_WeaponRack");
                Transform g = root.transform;
                Greybox.DecoBox(g, "Base_Bar", new Vector3(0f, 0.55f, 0f), new Vector3(1.50f, 0.12f, 0.14f), wood);
                Greybox.DecoBox(g, "Leg_L", new Vector3(-0.62f, 0.30f, 0f), new Vector3(0.12f, 0.60f, 0.50f), charred);
                Greybox.DecoBox(g, "Leg_R", new Vector3(0.62f, 0.30f, 0f), new Vector3(0.12f, 0.60f, 0.50f), charred);
                float[] sx = { -0.45f, 0.00f, 0.42f };
                float[] tilt = { 7f, -4f, 10f };
                for (int i = 0; i < 3; i++)
                {
                    Greybox.DecoBoxRot(g, "Shaft_" + i, new Vector3(sx[i], 1.25f, 0.10f), new Vector3(0.055f, 2.30f, 0.055f), new Vector3(0f, 0f, tilt[i]), wood);
                    float a = tilt[i] * Mathf.Deg2Rad;
                    float tx = sx[i] - 1.30f * Mathf.Sin(a);
                    float ty = 1.25f + 1.30f * Mathf.Cos(a);
                    Greybox.DecoBoxRot(g, "Tip_" + i, new Vector3(tx, ty, 0.10f), new Vector3(0.10f, 0.34f, 0.10f), new Vector3(0f, 0f, tilt[i]), iron);
                }
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_WeaponRack");
            }
        }

        // =====================================================================
        // 碎石堆（贴墙脚摆放的落石，无碰撞）
        // =====================================================================

        static void BuildRubble()
        {
            Material stone = MaterialLibrary.HellGateStone;
            Material rock = MaterialLibrary.HellRockDark;

            // A：大块落石 + 碎渣
            {
                GameObject root = Greybox.CreateRoot("Prop_Rubble_A");
                Transform t = root.transform;
                RotBox(t, "Chunk_1", new Vector3(0f, 0.34f, 0f), new Vector3(1.1f, 0.7f, 0.9f), new Vector3(8f, 24f, -6f), stone, false);
                RotBox(t, "Chunk_2", new Vector3(1.0f, 0.22f, 0.5f), new Vector3(0.7f, 0.45f, 0.6f), new Vector3(-6f, 58f, 9f), stone, false);
                RotBox(t, "Chunk_3", new Vector3(-0.85f, 0.18f, 0.55f), new Vector3(0.55f, 0.36f, 0.5f), new Vector3(12f, -16f, 4f), rock, false);
                RotBox(t, "Chunk_4", new Vector3(0.35f, 0.12f, 1.15f), new Vector3(0.42f, 0.24f, 0.38f), new Vector3(4f, 35f, 10f), stone, false);
                RotBox(t, "Chunk_5", new Vector3(-0.25f, 0.1f, -0.95f), new Vector3(0.36f, 0.2f, 0.34f), new Vector3(0f, 50f, 6f), rock, false);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_Rubble_A");
            }

            // B：低矮碎石堆
            {
                GameObject root = Greybox.CreateRoot("Prop_Rubble_B");
                Transform t = root.transform;
                RotBox(t, "Chunk_1", new Vector3(0f, 0.2f, 0f), new Vector3(0.8f, 0.42f, 0.7f), new Vector3(6f, 20f, -4f), stone, false);
                RotBox(t, "Chunk_2", new Vector3(0.75f, 0.15f, 0.35f), new Vector3(0.5f, 0.3f, 0.46f), new Vector3(-5f, 44f, 7f), rock, false);
                RotBox(t, "Chunk_3", new Vector3(-0.65f, 0.13f, 0.3f), new Vector3(0.46f, 0.26f, 0.4f), new Vector3(5f, -18f, 3f), stone, false);
                RotBox(t, "Chunk_4", new Vector3(0.15f, 0.09f, 0.85f), new Vector3(0.3f, 0.18f, 0.28f), new Vector3(2f, 30f, 8f), rock, false);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Prop_Rubble_B");
            }
        }

        // =====================================================================
        // 烟尘粒子（配合火光上升的浓烟）
        // =====================================================================

        static void BuildSmoke()
        {
            GameObject root = Greybox.CreateRoot("FX_Smoke");
            Greybox.Particles(root.transform, "Particles", Vector3.zero, MaterialLibrary.FxSmoke,
                new Color(0.30f, 0.13f, 0.11f, 0.48f), 6f, 7.5f, 2.0f, 4.0f, 0.7f, 1.5f, 0.9f, ParticleSystemShapeType.Sphere, default(Vector3), -0.015f);
            Greybox.SavePrefab(root, AssetPaths.CatVFX, "FX_Smoke");
        }

        // =====================================================================
        // 火刑场角落岩堆（带碰撞，兼作场景遮挡）
        // =====================================================================

        static void BuildRocks()
        {
            Material rock = MaterialLibrary.HellRockDark;

            // A：中型嶙峋岩堆
            {
                GameObject root = Greybox.CreateRoot("Rocks_Hell_A");
                Transform t = root.transform;
                RotBox(t, "Rock_1", new Vector3(0f, 1.0f, 0f), new Vector3(2.8f, 2.6f, 2.4f), new Vector3(7f, 24f, -6f), rock, true);
                RotBox(t, "Rock_2", new Vector3(1.95f, 0.6f, 0.7f), new Vector3(1.8f, 1.6f, 1.7f), new Vector3(-6f, 58f, 8f), rock, true);
                RotBox(t, "Rock_3", new Vector3(-1.45f, 0.42f, 1.2f), new Vector3(1.3f, 1.15f, 1.2f), new Vector3(10f, -16f, 5f), rock, true);
                RotBox(t, "Rock_4_Deco", new Vector3(0.7f, 0.28f, 1.95f), new Vector3(0.85f, 0.6f, 0.75f), new Vector3(4f, 35f, 12f), rock, false);
                RotBox(t, "Rock_Spike_Deco", new Vector3(-1.2f, 1.6f, -1.1f), new Vector3(0.75f, 2.6f, 0.7f), new Vector3(-8f, 20f, 10f), rock, false);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Rocks_Hell_A");
            }

            // B：高耸岩柱
            {
                GameObject root = Greybox.CreateRoot("Rocks_Hell_B");
                Transform t = root.transform;
                RotBox(t, "Rock_1", new Vector3(0f, 1.75f, 0f), new Vector3(2.2f, 4.4f, 2.1f), new Vector3(4f, 38f, -5f), rock, true);
                RotBox(t, "Rock_2", new Vector3(1.7f, 0.8f, 0.8f), new Vector3(2.5f, 2.0f, 2.2f), new Vector3(-6f, 14f, 7f), rock, true);
                RotBox(t, "Rock_3", new Vector3(-1.35f, 0.52f, 0.9f), new Vector3(1.5f, 1.4f, 1.4f), new Vector3(9f, -22f, 4f), rock, true);
                RotBox(t, "Rock_Spike_Deco", new Vector3(0.35f, 3.6f, -0.3f), new Vector3(0.8f, 3.4f, 0.75f), new Vector3(6f, 30f, -8f), rock, false);
                RotBox(t, "Rock_4_Deco", new Vector3(-1.7f, 0.32f, -0.7f), new Vector3(0.9f, 0.65f, 0.8f), new Vector3(0f, 50f, 6f), rock, false);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Rocks_Hell_B");
            }

            // C：低矮宽岩
            {
                GameObject root = Greybox.CreateRoot("Rocks_Hell_C");
                Transform t = root.transform;
                RotBox(t, "Rock_1", new Vector3(0f, 0.52f, 0f), new Vector3(3.2f, 1.5f, 2.5f), new Vector3(6f, 20f, -4f), rock, true);
                RotBox(t, "Rock_2", new Vector3(2.0f, 0.45f, 0.5f), new Vector3(1.8f, 1.2f, 1.6f), new Vector3(-4f, 44f, 6f), rock, true);
                RotBox(t, "Rock_3", new Vector3(-1.8f, 0.35f, 0.35f), new Vector3(1.6f, 0.9f, 1.4f), new Vector3(5f, -18f, 3f), rock, true);
                RotBox(t, "Rock_Spike_Deco", new Vector3(0.6f, 1.5f, -0.6f), new Vector3(0.7f, 2.2f, 0.65f), new Vector3(-6f, 24f, 12f), rock, false);
                Greybox.SavePrefab(root, AssetPaths.CatHell, "Rocks_Hell_C");
            }
        }
    }
}
