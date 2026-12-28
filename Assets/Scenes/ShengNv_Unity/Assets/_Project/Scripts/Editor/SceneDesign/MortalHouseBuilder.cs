using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 人间关写实半木构民居 / 广场建筑生成器（2026-12-24）：
    /// 石砌底层（勒脚 / 转角石 / 木门 / 石过梁 / 格窗）+ 朝街悬挑的半木构上层（木立柱 / 腰梁 / 斜撑 / 顶梁）
    /// + 陡坡石板瓦屋顶（山墙朝街 / 檐口朝街两种）+ 山墙木构与阁楼小窗 + 石烟囱与炊烟。
    /// Prefab 名与占地和旧灰盒版完全一致（House_Mortal_A..D 10×8、PlazaBuilding_Mortal_W/E 14×7），
    /// 由 ElementPrefabBuilder.BuildHousePrefabs 调用，供 AreaPrefabBuilder.Street_Mortal 嵌套。
    /// </summary>
    public static class MortalHouseBuilder
    {
        class Spec
        {
            public string name;
            public float widthZ;
            public float depthX;
            public float height;
            public float facing;     // +1 立面朝 +x（西侧房屋），-1 朝 -x（东侧房屋）
            public bool gableStreet; // true = 山墙朝街（屋脊沿 X）；false = 檐口朝街（屋脊沿 Z）
            public int seed;
        }

        static readonly Spec[] Specs =
        {
            new Spec { name = "House_Mortal_A", widthZ = 10f, depthX = 8f, height = 7.5f, facing = +1f, gableStreet = false, seed = 11 },
            new Spec { name = "House_Mortal_B", widthZ = 10f, depthX = 8f, height = 8.7f, facing = +1f, gableStreet = true,  seed = 23 },
            new Spec { name = "House_Mortal_C", widthZ = 10f, depthX = 8f, height = 8.5f, facing = -1f, gableStreet = false, seed = 37 },
            new Spec { name = "House_Mortal_D", widthZ = 10f, depthX = 8f, height = 7.5f, facing = -1f, gableStreet = true,  seed = 41 },
            new Spec { name = "PlazaBuilding_Mortal_W", widthZ = 14f, depthX = 7f, height = 8.0f, facing = +1f, gableStreet = false, seed = 53 },
            new Spec { name = "PlazaBuilding_Mortal_E", widthZ = 14f, depthX = 7f, height = 8.0f, facing = -1f, gableStreet = true,  seed = 67 },
        };

        public static void BuildAll()
        {
            for (int i = 0; i < Specs.Length; i++) Build(Specs[i]);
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
        // 山墙三棱柱网格（单位尺寸：X 为屋脊方向 1、Y 高 1、Z 跨度 1，底面 y=0、屋脊 y=1）
        // =====================================================================

        static Mesh gableMesh;

        public static Mesh GableMesh()
        {
            if (gableMesh != null) return gableMesh;
            string path = AssetPaths.Root + "/Art/Models/Generated/MortalGable.asset";
            gableMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (gableMesh != null) return gableMesh;

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            Vector3[] verts =
            {
                new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(-0.5f, 1f, 0f),
                new Vector3( 0.5f, 0f, -0.5f), new Vector3( 0.5f, 0f, 0.5f), new Vector3( 0.5f, 1f, 0f),
            };
            int[] tris =
            {
                0, 1, 2,        // -x 山墙面
                3, 5, 4,        // +x 山墙面
                1, 4, 5, 1, 5, 2,   // +z 坡
                0, 2, 5, 0, 5, 3,   // -z 坡
            };
            Mesh m = new Mesh();
            m.vertices = verts;
            m.triangles = tris;
            m.RecalculateNormals();
            m.RecalculateBounds();
            AssetDatabase.CreateAsset(m, path);
            gableMesh = m;
            return m;
        }

        public static void AddGableVolume(Transform g, string name, Vector3 pos, Vector3 scale, Quaternion rot, Material mat)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(g, false);
            go.transform.position = pos;
            go.transform.rotation = rot;
            go.transform.localScale = scale;
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = GableMesh();
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
        }

        // =====================================================================
        // 共用部件
        // =====================================================================

        static void AddWindow(Transform g, string name, float faceX, float f, float y, float z, float w, float h, Material paneMat, Material timber, Material trim)
        {
            // 发光窗面（略嵌入墙面）
            Greybox.DecoBox(g, name + "_Pane", new Vector3(faceX + f * 0.02f, y, z), new Vector3(0.05f, h, w), paneMat);
            // 木窗框
            Greybox.DecoBox(g, name + "_Fsill", new Vector3(faceX + f * 0.07f, y - h * 0.5f - 0.05f, z), new Vector3(0.16f, 0.10f, w + 0.22f), timber);
            Greybox.DecoBox(g, name + "_Fhead", new Vector3(faceX + f * 0.07f, y + h * 0.5f + 0.05f, z), new Vector3(0.16f, 0.10f, w + 0.22f), timber);
            Greybox.DecoBox(g, name + "_Fl", new Vector3(faceX + f * 0.07f, y, z - w * 0.5f - 0.05f), new Vector3(0.16f, h + 0.20f, 0.11f), timber);
            Greybox.DecoBox(g, name + "_Fr", new Vector3(faceX + f * 0.07f, y, z + w * 0.5f + 0.05f), new Vector3(0.16f, h + 0.20f, 0.11f), timber);
            // 中梃（竖 + 横）
            Greybox.DecoBox(g, name + "_Mv", new Vector3(faceX + f * 0.06f, y, z), new Vector3(0.06f, h, 0.05f), timber);
            Greybox.DecoBox(g, name + "_Mh", new Vector3(faceX + f * 0.06f, y + h * 0.08f, z), new Vector3(0.06f, 0.05f, w), timber);
            // 石窗台
            Greybox.DecoBox(g, name + "_Sill", new Vector3(faceX + f * 0.11f, y - h * 0.5f - 0.14f, z), new Vector3(0.26f, 0.10f, w + 0.34f), trim);
        }

        /// <summary>在立面平面（YZ）上放一根木斜撑：从 (z0,y0) 到 (z1,y1)。</summary>
        static void AddBrace(Transform g, string name, float x, float f, float z0, float y0, float z1, float y1, Material mat)
        {
            float dz = z1 - z0, dy = y1 - y0;
            float len = Mathf.Sqrt(dz * dz + dy * dy);
            float ang = Mathf.Atan2(-dy, dz) * Mathf.Rad2Deg;
            Greybox.DecoBoxRot(g, name, new Vector3(x + f * 0.02f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f), new Vector3(0.15f, 0.16f, len), new Vector3(ang, 0f, 0f), mat);
        }

        /// <summary>破败细节（15:5x）：给破窗钉木板——两块横板 + 一块斜钉板。</summary>
        static void AddBoards(Transform g, string name, float faceX, float f, float y, float z, float w, float h, Material timber)
        {
            Greybox.DecoBoxRot(g, name + "_0", new Vector3(faceX + f * 0.10f, y - h * 0.20f, z), new Vector3(0.10f, 0.17f, w + 0.40f), new Vector3(5f, 0f, 0f), timber);
            Greybox.DecoBoxRot(g, name + "_1", new Vector3(faceX + f * 0.10f, y + h * 0.20f, z), new Vector3(0.10f, 0.15f, w + 0.32f), new Vector3(-4f, 0f, 0f), timber);
            Greybox.DecoBoxRot(g, name + "_2", new Vector3(faceX + f * 0.12f, y, z), new Vector3(0.10f, 0.15f, w + 0.62f), new Vector3(38f, 0f, 0f), timber);
        }

        /// <summary>破败细节（15:5x）：墙皮剥落补丁（露出深色石底）或攀墙藤蔓块。</summary>
        static void AddFacadePatch(Transform g, string name, float faceX, float f, float y, float z, float w, float h, Material m)
        {
            Greybox.DecoBox(g, name, new Vector3(faceX + f * 0.03f, y, z), new Vector3(0.06f, h, w), m);
        }

        // =====================================================================
        // 单栋民居
        // =====================================================================

        static void Build(Spec s)
        {
            GameObject root = Greybox.CreateRoot(s.name);
            Transform g = root.transform;

            Material stone = MaterialLibrary.WallMortalStone;
            Material trim = MaterialLibrary.MortalStoneTrim;
            Material plaster = MaterialLibrary.WallMortalPlaster;
            Material timber = MaterialLibrary.MortalTimber;
            Material roof = MaterialLibrary.RoofMortal;
            Material doorMat = MaterialLibrary.MortalDoorWood;
            Material iron = MaterialLibrary.MortalIron;
            Material litMat = MaterialLibrary.WindowMortalLit;
            Material dimMat = MaterialLibrary.WindowMortalDim;
            Material darkPane = MaterialLibrary.WindowHellDark;
            Material foliage = MaterialLibrary.MortalFoliage;

            float halfW = s.widthZ * 0.5f;
            float halfD = s.depthX * 0.5f;
            float f = s.facing;
            float groundH = 2.9f;
            float jetty = 0.22f;
            float upperCx = f * jetty;                      // 上层中心 x（朝街悬挑）
            float upperFace = f * (halfD + jetty);          // 上层立面 x
            float groundFace = f * halfD;                   // 底层立面 x
            float roofH = s.gableStreet ? (s.widthZ * 0.34f + 0.42f) : (s.depthX * 0.42f);

            // ---------- 石砌底层 ----------
            Greybox.Box(g, "GroundFloor", new Vector3(0f, groundH * 0.5f, 0f), new Vector3(s.depthX, groundH, s.widthZ), stone);
            Greybox.DecoBox(g, "Plinth", new Vector3(0f, 0.30f, 0f), new Vector3(s.depthX + 0.30f, 0.60f, s.widthZ + 0.16f), trim);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 0; k < 4; k++)
                {
                    float qz = side * (halfW - 0.20f);
                    Greybox.DecoBox(g, "Quoin_" + side + "_" + k, new Vector3(groundFace + f * 0.03f, 0.85f + k * 0.55f, qz),
                        new Vector3(0.14f, 0.46f, (k % 2 == 0 ? 0.46f : 0.30f)), trim);
                }
            }

            // ---------- 悬挑上层（灰泥墙体） ----------
            float upperH = s.height - groundH;
            Greybox.Box(g, "UpperFloor", new Vector3(upperCx, groundH + upperH * 0.5f, 0f), new Vector3(s.depthX, upperH, s.widthZ), plaster);
            // 挑出底梁 + 梁头
            Greybox.DecoBox(g, "JettyBeam", new Vector3(f * (jetty * 0.5f + 0.02f), groundH - 0.11f, 0f), new Vector3(s.depthX + 0.45f, 0.24f, s.widthZ + 0.10f), timber);
            for (int k = 0; k < 6; k++)
            {
                float bz = -halfW + 0.55f + k * ((s.widthZ - 1.1f) / 5f);
                Greybox.DecoBox(g, "JettyJoist_" + k, new Vector3(f * (halfD + 0.12f), groundH - 0.30f, bz), new Vector3(0.34f, 0.22f, 0.16f), timber);
            }

            // ---------- 半木构立面（立柱 / 腰梁 / 顶梁 / 底梁 / 斜撑） ----------
            float beamX = upperFace + f * 0.04f;
            float[] postsZ = s.widthZ >= 12f
                ? new[] { -halfW + 0.13f, -halfW * 0.5f, 0f, halfW * 0.5f, halfW - 0.13f }
                : new[] { -halfW + 0.13f, -halfW * 0.34f, halfW * 0.34f, halfW - 0.13f };
            for (int i = 0; i < postsZ.Length; i++)
            {
                Greybox.DecoBox(g, "Post_" + i, new Vector3(beamX, groundH + upperH * 0.5f, postsZ[i]), new Vector3(0.16f, upperH, 0.20f), timber);
            }
            Greybox.DecoBox(g, "TopPlate", new Vector3(beamX, s.height - 0.12f, 0f), new Vector3(0.16f, 0.24f, s.widthZ + 0.06f), timber);
            Greybox.DecoBox(g, "BottomSill", new Vector3(beamX, groundH + 0.11f, 0f), new Vector3(0.16f, 0.22f, s.widthZ + 0.06f), timber);

            // 两排窗：下排靠近底层顶、上排靠近顶梁
            float row1 = groundH + 1.28f;
            float row2 = s.height - 1.72f;
            bool twoRows = (row2 - row1) >= 1.35f;
            float[] rows = twoRows ? new[] { row1, row2 } : new[] { row1 };
            float midRailY = twoRows ? (row1 + row2) * 0.5f : row2;
            Greybox.DecoBox(g, "MidRail", new Vector3(beamX, midRailY, 0f), new Vector3(0.16f, 0.18f, s.widthZ + 0.06f), timber);

            // 斜撑：左右外侧窗间（下区 + 上区）
            float bz0 = postsZ[0], bz1 = postsZ[1], bz2 = postsZ[postsZ.Length - 2], bz3 = postsZ[postsZ.Length - 1];
            float ya = groundH + 0.26f, yb = midRailY - 0.12f;
            AddBrace(g, "Brace_L1", beamX, f, bz0 + 0.14f, ya, bz1 - 0.14f, yb, timber);
            AddBrace(g, "Brace_R1", beamX, f, bz3 - 0.14f, ya, bz2 + 0.14f, yb, timber);
            float yc = midRailY + 0.12f, yd = s.height - 0.28f;
            AddBrace(g, "Brace_L2", beamX, f, bz0 + 0.14f, yd, bz1 - 0.14f, yc, timber);
            AddBrace(g, "Brace_R2", beamX, f, bz3 - 0.14f, yd, bz2 + 0.14f, yc, timber);

            // 窗（每个窗间一扇；15:5x 破败氛围：约 16% 钉木板破窗，亮窗约 56%，其余为暗窗）
            for (int r = 0; r < rows.Length; r++)
            {
                for (int w = 0; w < postsZ.Length - 1; w++)
                {
                    float wz = (postsZ[w] + postsZ[w + 1]) * 0.5f;
                    float roll = Hash(s.seed, r * 7 + w, 3);
                    bool boarded = roll > 0.84f;
                    bool lit = !boarded && roll < 0.56f;
                    Material paneMat = boarded ? darkPane : (lit ? litMat : dimMat);
                    AddWindow(g, "Win_" + r + "_" + w, upperFace, f, rows[r], wz, 0.92f, 1.08f, paneMat, timber, trim);
                    if (boarded) AddBoards(g, "WinBoard_" + r + "_" + w, upperFace, f, rows[r], wz, 0.92f, 1.08f, timber);
                }
            }

            // ---------- 底层：木门 + 门阶 + 过梁 + 地面层小窗 ----------
            float doorZ = -(halfW * 0.42f);
            Greybox.DecoBox(g, "Door", new Vector3(groundFace + f * 0.04f, 1.08f, doorZ), new Vector3(0.14f, 2.16f, 1.15f), doorMat);
            Greybox.DecoBox(g, "DoorFrame_L", new Vector3(groundFace + f * 0.06f, 1.10f, doorZ - 0.65f), new Vector3(0.22f, 2.30f, 0.16f), timber);
            Greybox.DecoBox(g, "DoorFrame_R", new Vector3(groundFace + f * 0.06f, 1.10f, doorZ + 0.65f), new Vector3(0.22f, 2.30f, 0.16f), timber);
            Greybox.DecoBox(g, "DoorLintel", new Vector3(groundFace + f * 0.08f, 2.38f, doorZ), new Vector3(0.32f, 0.24f, 1.70f), trim);
            Greybox.DecoBox(g, "DoorStep", new Vector3(groundFace + f * 0.42f, 0.09f, doorZ), new Vector3(0.84f, 0.18f, 1.60f), trim);
            Greybox.DecoBox(g, "DoorBrace_T", new Vector3(groundFace + f * 0.12f, 1.58f, doorZ), new Vector3(0.06f, 0.10f, 1.02f), timber);
            Greybox.DecoBox(g, "DoorBrace_B", new Vector3(groundFace + f * 0.12f, 0.58f, doorZ), new Vector3(0.06f, 0.10f, 1.02f), timber);
            Greybox.DecoBox(g, "DoorHandle", new Vector3(groundFace + f * 0.14f, 1.05f, doorZ + 0.38f), new Vector3(0.08f, 0.14f, 0.10f), iron);

            float[] gWinZ = s.widthZ >= 12f
                ? new[] { halfW * 0.26f, halfW * 0.64f }
                : new[] { halfW * 0.30f };
            for (int i = 0; i < gWinZ.Length; i++)
            {
                float gy = 1.90f;
                float gRoll = Hash(s.seed, 31 + i, 5);
                bool gBoarded = gRoll > 0.78f;
                bool gLit = !gBoarded && gRoll < 0.42f;
                AddWindow(g, "GWin_" + i, groundFace, f, gy, gWinZ[i], 0.82f, 0.86f, gBoarded ? darkPane : (gLit ? litMat : dimMat), timber, trim);
                if (gBoarded) AddBoards(g, "GWinBoard_" + i, groundFace, f, gy, gWinZ[i], 0.82f, 0.86f, timber);
                // 石过梁
                Greybox.DecoBox(g, "GWinLintel_" + i, new Vector3(groundFace + f * 0.09f, gy + 0.62f, gWinZ[i]), new Vector3(0.24f, 0.18f, 1.20f), trim);
                // 铁栅（两根竖条）
                Greybox.DecoBox(g, "GWinBar_" + i + "_0", new Vector3(groundFace + f * 0.10f, gy, gWinZ[i] - 0.20f), new Vector3(0.04f, 0.90f, 0.05f), iron);
                Greybox.DecoBox(g, "GWinBar_" + i + "_1", new Vector3(groundFace + f * 0.10f, gy, gWinZ[i] + 0.20f), new Vector3(0.04f, 0.90f, 0.05f), iron);
            }

            // ---------- 破败细节（15:5x）：剥落墙皮 + 墙根污渍 + 攀墙藤蔓 ----------
            // 上排窗下沿与挑出底梁之间露出深色石底的剥落补丁（左右两个窗间）
            for (int k = 0; k < 2; k++)
            {
                float pz = (k == 0) ? (postsZ[0] + postsZ[1]) * 0.5f : (postsZ[postsZ.Length - 2] + postsZ[postsZ.Length - 1]) * 0.5f;
                float pw = 0.72f + 0.30f * Hash(s.seed, 70 + k, 13);
                AddFacadePatch(g, "PlasterPeel_" + k, upperFace, f, 3.33f, pz, pw, 0.40f, stone);
            }
            // 底层墙根水渍/苔痕（暗色石带）
            AddFacadePatch(g, "DampStain_0", groundFace, f, 0.72f, halfW * 0.55f, 1.35f, 0.42f, MaterialLibrary.WallRuin);
            AddFacadePatch(g, "DampStain_1", groundFace, f, 0.66f, -halfW * 0.10f, 0.95f, 0.32f, MaterialLibrary.WallRuin);
            // 攀墙藤蔓（约 2/3 的房屋：沿街角从墙根爬到上层檐下）
            if (s.seed % 3 != 0)
            {
                float ivySide = (s.seed % 2 == 0) ? -1f : 1f;
                float iz = ivySide * (halfW - 0.62f);
                float jx = 0.10f * Hash(s.seed, 81, 17);
                AddFacadePatch(g, "Ivy_0", groundFace, f, 0.62f, iz, 0.78f, 1.10f, foliage);
                AddFacadePatch(g, "Ivy_1", groundFace, f, 1.60f, iz + jx, 0.68f, 1.15f, foliage);
                AddFacadePatch(g, "Ivy_2", groundFace, f, 2.50f, iz - jx * 0.6f, 0.58f, 0.95f, foliage);
                AddFacadePatch(g, "Ivy_3", upperFace, f, 3.38f, iz, 0.66f, 1.30f, foliage);
                AddFacadePatch(g, "Ivy_4", upperFace, f, 4.48f, iz + jx, 0.56f, 1.35f, foliage);
                AddFacadePatch(g, "Ivy_5", upperFace, f, 5.50f, iz - jx * 0.5f, 0.48f, 1.15f, foliage);
                AddFacadePatch(g, "Ivy_6", upperFace, f, 6.32f, iz + jx * 0.4f, 0.36f, 0.85f, foliage);
            }

            // ---------- 陡坡屋顶 + 山墙 ----------
            float x0 = upperCx;
            if (s.gableStreet)
            {
                // 山墙朝街：屋脊沿 X，坡面落向 ±Z
                float halfSpan = halfW + 0.55f;
                float slopeLen = Mathf.Sqrt(halfSpan * halfSpan + roofH * roofH);
                float ang = Mathf.Atan2(roofH, halfSpan) * Mathf.Rad2Deg;

                AddGableVolume(g, "Gable_Attic", new Vector3(x0, s.height, 0f), new Vector3(s.depthX + 0.16f, roofH, s.widthZ + 0.06f), Quaternion.identity, plaster);

                Greybox.DecoBoxRot(g, "Roof_N", new Vector3(x0, s.height + roofH * 0.5f + 0.10f, halfSpan * 0.5f), new Vector3(s.depthX + 1.0f, 0.34f, slopeLen + 0.14f), new Vector3(ang, 0f, 0f), roof);
                Greybox.DecoBoxRot(g, "Roof_S", new Vector3(x0, s.height + roofH * 0.5f + 0.10f, -halfSpan * 0.5f), new Vector3(s.depthX + 1.0f, 0.34f, slopeLen + 0.14f), new Vector3(-ang, 0f, 0f), roof);
                Greybox.DecoBox(g, "RidgeCap", new Vector3(x0, s.height + roofH + 0.18f, 0f), new Vector3(s.depthX + 1.04f, 0.22f, 0.36f), roof);

                // 朝街一侧的封檐板
                float bargeX = x0 + f * (s.depthX * 0.5f + 0.62f);
                Greybox.DecoBoxRot(g, "Barge_N", new Vector3(bargeX, s.height + roofH * 0.5f, halfSpan * 0.5f), new Vector3(0.16f, 0.20f, slopeLen), new Vector3(ang, 0f, 0f), timber);
                Greybox.DecoBoxRot(g, "Barge_S", new Vector3(bargeX, s.height + roofH * 0.5f, -halfSpan * 0.5f), new Vector3(0.16f, 0.20f, slopeLen), new Vector3(-ang, 0f, 0f), timber);

                // 山墙木构：系梁 + 中柱 + 斜撑 + 两扇阁楼小窗
                float gableFace = x0 + f * (s.depthX * 0.5f + 0.09f);
                Greybox.DecoBox(g, "GableTie", new Vector3(gableFace, s.height + 0.14f, 0f), new Vector3(0.16f, 0.22f, s.widthZ * 0.74f), timber);
                float kingH = roofH * 0.86f - 0.24f;
                Greybox.DecoBox(g, "GableKing", new Vector3(gableFace, s.height + 0.25f + kingH * 0.5f, 0f), new Vector3(0.15f, kingH, 0.18f), timber);
                AddBrace(g, "GableBrace_L", gableFace, f, -halfW * 0.33f, s.height + 0.34f, -0.12f, s.height + roofH * 0.56f, timber);
                AddBrace(g, "GableBrace_R", gableFace, f, halfW * 0.33f, s.height + 0.34f, 0.12f, s.height + roofH * 0.56f, timber);
                for (int side = -1; side <= 1; side += 2)
                {
                    float az = side * halfW * 0.22f;
                    bool lit = Hash(s.seed, 61 + side, 9) < 0.45f;
                    AddWindow(g, "AtticWin_" + side, gableFace, f, s.height + roofH * 0.34f, az, 0.50f, 0.66f, lit ? litMat : dimMat, timber, trim);
                }
            }
            else
            {
                // 檐口朝街：屋脊沿 Z，坡面落向 ±X
                float halfSpan = halfD + 0.55f;
                float slopeLen = Mathf.Sqrt(halfSpan * halfSpan + roofH * roofH);
                float ang = Mathf.Atan2(roofH, halfSpan) * Mathf.Rad2Deg;

                AddGableVolume(g, "Gable_Attic", new Vector3(x0, s.height, 0f), new Vector3(s.widthZ + 0.06f, roofH, s.depthX + 0.16f), Quaternion.Euler(0f, 90f, 0f), plaster);

                // +x 侧坡面向 +x 下降 → 绕 Z 轴 -ang；-x 侧 +ang
                Greybox.DecoBoxRot(g, "Roof_E", new Vector3(x0 + halfSpan * 0.5f, s.height + roofH * 0.5f + 0.10f, 0f), new Vector3(slopeLen + 0.14f, 0.34f, s.widthZ + 1.0f), new Vector3(0f, 0f, -ang), roof);
                Greybox.DecoBoxRot(g, "Roof_W", new Vector3(x0 - halfSpan * 0.5f, s.height + roofH * 0.5f + 0.10f, 0f), new Vector3(slopeLen + 0.14f, 0.34f, s.widthZ + 1.0f), new Vector3(0f, 0f, ang), roof);
                Greybox.DecoBox(g, "RidgeCap", new Vector3(x0, s.height + roofH + 0.18f, 0f), new Vector3(0.36f, 0.22f, s.widthZ + 1.04f), roof);
            }

            // ---------- 石烟囱 + 炊烟 ----------
            float chimneyTopY = s.height + roofH + 0.85f;
            float chimneyX, chimneyZ;
            if (s.gableStreet)
            {
                chimneyX = x0 - f * 1.6f;
                chimneyZ = halfW * 0.34f * ((s.seed % 2 == 0) ? 1f : -1f);
            }
            else
            {
                chimneyX = x0 + f * 0.55f;
                chimneyZ = halfW * 0.55f * ((s.seed % 2 == 0) ? 1f : -1f);
            }
            float chBottom = s.height + roofH * 0.35f;
            float chH = chimneyTopY - chBottom;
            Greybox.DecoBox(g, "Chimney", new Vector3(chimneyX, chBottom + chH * 0.5f, chimneyZ), new Vector3(0.72f, chH, 0.72f), stone);
            Greybox.DecoBox(g, "ChimneyCap", new Vector3(chimneyX, chimneyTopY + 0.08f, chimneyZ), new Vector3(0.92f, 0.18f, 0.92f), trim);
            Greybox.DecoBox(g, "ChimneyPot", new Vector3(chimneyX, chimneyTopY + 0.30f, chimneyZ), new Vector3(0.42f, 0.38f, 0.42f), stone);
            Greybox.DecoBox(g, "ChimneyFlue", new Vector3(chimneyX, chimneyTopY + 0.50f, chimneyZ), new Vector3(0.26f, 0.04f, 0.26f), MaterialLibrary.WallRuin);
            Greybox.Particles(g, "ChimneySmoke", new Vector3(chimneyX, chimneyTopY + 0.62f, chimneyZ), MaterialLibrary.FxChimneySmoke,
                new Color(0.44f, 0.48f, 0.56f, 0.30f), 3.5f, 7f, 0.7f, 1.7f, 0.25f, 0.55f, 0.18f, ParticleSystemShapeType.Sphere, default(Vector3), -0.02f);

            Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
            Greybox.SavePrefab(root, AssetPaths.CatResidential, s.name);
        }
    }
}
