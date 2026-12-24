using UnityEngine;
using ShengNv.Core;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 区域模块 Prefab 生成器：每个模块以「区域入口锚点」为局部原点，可被关卡装配器摆到任意位置。
    /// 模块只包含静态几何与嵌套的元素 Prefab；灯光、粒子、交互点由关卡装配器负责。
    /// </summary>
    public static class AreaPrefabBuilder
    {
        static Vector3 P(float x, float y, float z, float anchorZ)
        {
            return new Vector3(x, y, z - anchorZ);
        }

        public static void BuildAll()
        {
            BuildBurningGrounds();
            BuildArchive();
            BuildStreets();
            HellRouteBuilder.Build();   // 地狱曲折主街（Street_Hell），替代旧直线街道
            BuildLinks();
            BuildOldChurchComplete();
            BuildOldChurchRuins();
            BuildCathedralModules();
            BuildOrphanageModules();
            BuildCelestialModules();
        }

        // =====================================================================
        // 火刑场：地狱（燃烧）/ 人间（已熄灭）
        // =====================================================================

        static void BuildBurningGrounds()
        {
            BuildBurningGround("BurningGround_Hell", 0f, true, false, true, 12f);   // 走廊长 12m，正好接到北移后的街道（z=35）
            BuildBurningGround("BurningGround_Mortal", 159f, false, true, true, 4f);
        }

        /// <summary>墙内侧扶壁：沿墙方向的墩柱 + 收分压顶 + 底部加厚。alongX=true 表示墙沿 X 方向延伸（南/北墙）。</summary>
        static void AddButtress(Transform parent, string name, Vector3 basePos, bool alongX, float height, Material stone, Material trim)
        {
            Vector3 pierSize = alongX ? new Vector3(1.1f, height, 0.8f) : new Vector3(0.8f, height, 1.1f);
            Greybox.Box(parent, name, basePos + new Vector3(0f, height * 0.5f, 0f), pierSize, stone);
            Vector3 baseSize = alongX ? new Vector3(1.3f, 0.9f, 1.0f) : new Vector3(1.0f, 0.9f, 1.3f);
            Greybox.Box(parent, name + "_Base", basePos + new Vector3(0f, 0.45f, 0f), baseSize, stone);
            Vector3 capSize = alongX ? new Vector3(1.28f, 0.32f, 0.56f) : new Vector3(0.56f, 0.32f, 1.28f);
            Greybox.DecoBox(parent, name + "_Cap", basePos + new Vector3(0f, height + 0.16f, 0f), capSize, trim);
            Vector3 tipSize = alongX ? new Vector3(1.0f, 0.22f, 0.34f) : new Vector3(0.34f, 0.22f, 1.0f);
            Greybox.DecoBox(parent, name + "_CapTip", basePos + new Vector3(0f, height + 0.42f, 0f), tipSize, trim);
        }

        static void BuildBurningGround(string prefabName, float az, bool burning, bool openSouth, bool openNorth, float corridorLen)
        {
            GameObject root = Greybox.CreateRoot(prefabName);
            Transform g = root.transform;

            Material groundMat = burning ? MaterialLibrary.GroundHell : MaterialLibrary.GroundMortal;
            Material wall = burning ? MaterialLibrary.WallHellDark : MaterialLibrary.WallRuin;
            Material pillarMat = burning ? MaterialLibrary.WoodDark : MaterialLibrary.WoodCharred;
            Material ashMat = MaterialLibrary.Ash;
            Material stoneMat = MaterialLibrary.WallHellStone;
            Material grassMat = MaterialLibrary.Grass;

            // 地狱火刑场放大到 46×46（半边长 23，墙高 7.5），人间维持 30×30
            float half = burning ? 23f : 15f;
            float wallH = burning ? 7.5f : 6f;
            float wallT = 0.6f;
            float openHalf = burning ? 5f : 4f;       // 走廊净宽的一半
            float corrHalf = openHalf + 0.3f;          // 走廊墙中心
            float segLen = half + 0.3f - openHalf;     // 南/北墙被门洞切开后的单段长度
            float segCtr = (half + 0.3f + openHalf) * 0.5f;

            Greybox.Box(g, "Ground", P(0f, -0.1f, az, az), new Vector3(half * 2f, 0.2f, half * 2f), groundMat);
            Greybox.WallX(g, "Wall_West", -(half + 0.3f), 0f, half * 2f, wallH, wallT, wall);
            Greybox.WallX(g, "Wall_East", half + 0.3f, 0f, half * 2f, wallH, wallT, wall);

            if (openSouth)
            {
                Greybox.WallZ(g, "Wall_South_L", -(half + 0.3f), -segCtr, segLen, wallH, wallT, wall);
                Greybox.WallZ(g, "Wall_South_R", -(half + 0.3f), segCtr, segLen, wallH, wallT, wall);
                Greybox.Box(g, "Corridor_S_Ground", new Vector3(0f, -0.1f, -half - corridorLen * 0.5f), new Vector3(openHalf * 2f, 0.2f, corridorLen), groundMat);
                Greybox.WallX(g, "Corridor_S_Wall_L", -corrHalf, -half - corridorLen * 0.5f, corridorLen, wallH, wallT, wall);
                Greybox.WallX(g, "Corridor_S_Wall_R", corrHalf, -half - corridorLen * 0.5f, corridorLen, wallH, wallT, wall);
            }
            else
            {
                Greybox.WallZ(g, "Wall_South", -(half + 0.3f), 0f, half * 2f + 0.6f, wallH, wallT, wall);
            }

            if (openNorth)
            {
                Greybox.WallZ(g, "Wall_North_L", half + 0.3f, -segCtr, segLen, wallH, wallT, wall);
                Greybox.WallZ(g, "Wall_North_R", half + 0.3f, segCtr, segLen, wallH, wallT, wall);
                Greybox.Box(g, "Corridor_N_Ground", new Vector3(0f, -0.1f, half + corridorLen * 0.5f), new Vector3(openHalf * 2f, 0.2f, corridorLen), groundMat);
                Greybox.WallX(g, "Corridor_N_Wall_L", -corrHalf, half + corridorLen * 0.5f, corridorLen, wallH, wallT, wall);
                Greybox.WallX(g, "Corridor_N_Wall_R", corrHalf, half + corridorLen * 0.5f, corridorLen, wallH, wallT, wall);
            }
            else
            {
                Greybox.WallZ(g, "Wall_North", half + 0.3f, 0f, half * 2f + 0.6f, wallH, wallT, wall);
            }

            // 火刑柱与基座
            Greybox.Cyl(g, "Pyre_Base", new Vector3(0f, 0.2f, 0f), 3f, 0.4f, stoneMat);
            Greybox.Cyl(g, "Pyre_Pillar", new Vector3(0f, 3.2f, 0f), 1f, 6f, pillarMat);
            Greybox.Box(g, "Pyre_Crossbar", new Vector3(0f, 4.6f, 0f), new Vector3(1.8f, 0.25f, 0.25f), pillarMat);

            // 断链
            GameObject c1 = Greybox.Cyl(g, "Chain_1", new Vector3(-1.6f, 0.3f, 1.2f), 0.12f, 3.2f, wall);
            c1.transform.rotation = Quaternion.Euler(0f, 30f, 78f);
            GameObject c2 = Greybox.Cyl(g, "Chain_2", new Vector3(1.8f, 0.3f, -1.0f), 0.12f, 3.0f, wall);
            c2.transform.rotation = Quaternion.Euler(0f, -40f, 80f);
            GameObject c3 = Greybox.Cyl(g, "Chain_3", new Vector3(0.6f, 0.3f, 2.2f), 0.12f, 2.8f, wall);
            c3.transform.rotation = Quaternion.Euler(0f, 70f, 75f);

            // 灰烬堆
            Greybox.Sph(g, "AshPile_1", new Vector3(-6f, 0.15f, 5f), new Vector3(3f, 0.6f, 2.5f), ashMat, false);
            Greybox.Sph(g, "AshPile_2", new Vector3(7f, 0.15f, -4f), new Vector3(2.5f, 0.5f, 2f), ashMat, false);
            Greybox.Sph(g, "AshPile_3", new Vector3(3f, 0.1f, 8f), new Vector3(2f, 0.4f, 2f), ashMat, false);

            if (burning)
            {
                Greybox.DecoSphere(g, "Pyre_FlameCore", new Vector3(0f, 1.6f, 0f), new Vector3(1.4f, 2.6f, 1.4f), MaterialLibrary.FireEmissive);

                // 墙顶压顶石 / 墙脚勒脚 / 内侧扶壁：打破 6~7.5m 平墙的盒子感
                Material trim = MaterialLibrary.HellGateTrim;
                Greybox.WallX(g, "Coping_W", -(half + 0.3f), 0f, half * 2f + 0.6f, 0.45f, 1.1f, trim, wallH);
                Greybox.WallX(g, "Coping_E", half + 0.3f, 0f, half * 2f + 0.6f, 0.45f, 1.1f, trim, wallH);
                Greybox.WallZ(g, "Coping_N_L", half + 0.3f, -segCtr, segLen + 0.6f, 0.45f, 1.1f, trim, wallH);
                Greybox.WallZ(g, "Coping_N_R", half + 0.3f, segCtr, segLen + 0.6f, 0.45f, 1.1f, trim, wallH);
                Greybox.WallZ(g, "Coping_S_L", -(half + 0.3f), -segCtr, segLen + 0.6f, 0.45f, 1.1f, trim, wallH);
                Greybox.WallZ(g, "Coping_S_R", -(half + 0.3f), segCtr, segLen + 0.6f, 0.45f, 1.1f, trim, wallH);

                Greybox.WallX(g, "Plinth_W", -(half - 0.12f), 0f, half * 2f, 0.55f, 0.55f, stoneMat);
                Greybox.WallX(g, "Plinth_E", half - 0.12f, 0f, half * 2f, 0.55f, 0.55f, stoneMat);

                float[] bz = { -19f, -12.5f, -6f, 6f, 12.5f, 19f };
                for (int i = 0; i < bz.Length; i++)
                {
                    AddButtress(g, "Buttress_W_" + i, new Vector3(-(half - 0.4f), 0f, bz[i]), false, 4.8f, stoneMat, trim);
                    AddButtress(g, "Buttress_E_" + i, new Vector3(half - 0.4f, 0f, bz[i]), false, 4.8f, stoneMat, trim);
                }
                float[] bx = { -17f, -11f, 11f, 17f };
                for (int i = 0; i < bx.Length; i++)
                {
                    AddButtress(g, "Buttress_N_" + i, new Vector3(bx[i], 0f, half - 0.4f), true, 4.8f, stoneMat, trim);
                    AddButtress(g, "Buttress_S_" + i, new Vector3(bx[i], 0f, -(half - 0.4f)), true, 4.8f, stoneMat, trim);
                }
            }
            else
            {
                Greybox.DecoBox(g, "Weeds_1", new Vector3(-4f, 0.04f, 3f), new Vector3(3f, 0.08f, 2f), grassMat);
                Greybox.DecoBox(g, "Weeds_2", new Vector3(5f, 0.04f, -2f), new Vector3(2.5f, 0.08f, 2.5f), grassMat);
                Greybox.DecoBox(g, "Weeds_3", new Vector3(0f, 0.04f, 9f), new Vector3(4f, 0.08f, 1.5f), grassMat);
                Greybox.DecoBox(g, "Flower_1", new Vector3(-2.6f, 0.22f, 2.2f), new Vector3(0.18f, 0.3f, 0.18f), MaterialLibrary.FlowerWithered);
                Greybox.DecoBox(g, "Flower_2", new Vector3(-2.1f, 0.18f, 2.5f), new Vector3(0.15f, 0.22f, 0.15f), MaterialLibrary.FlowerWithered);
                for (int i = 0; i < 8; i++)
                {
                    float a = i * 45f * Mathf.Deg2Rad;
                    Vector3 p = new Vector3(Mathf.Sin(a) * 4.6f, 0.5f, Mathf.Cos(a) * 4.6f);
                    Greybox.DecoCyl(g, "Fence_Post_" + i, p, 0.14f, 1.0f, wall);
                }
            }

            Greybox.SavePrefab(root, AssetPaths.CatBurningGround, prefabName);
        }

        // =====================================================================
        // 旧档案库（人间居住区支路，锚点 z = 40）
        // =====================================================================

        static void BuildArchive()
        {
            float az = 40f;
            GameObject root = Greybox.CreateRoot("Archive_Room");
            Transform g = root.transform;

            Greybox.Box(g, "Ground", new Vector3(-13.5f, -0.1f, 34.5f), new Vector3(9f, 0.2f, 11f), MaterialLibrary.GroundMortal);
            Greybox.WallX(g, "Wall_W", -18.3f, 34.5f, 11f, 5f, 0.6f, MaterialLibrary.WallRuin);
            Greybox.WallZ(g, "Wall_S", 29.3f, -13.5f, 9.6f, 5f, 0.6f, MaterialLibrary.WallRuin);
            Greybox.WallZ(g, "Wall_N", 39.7f, -13.5f, 9.6f, 5f, 0.6f, MaterialLibrary.WallRuin);
            Greybox.WallX(g, "Wall_E1", -9.3f, 31.3f, 4.4f, 5f, 0.6f, MaterialLibrary.WallRuin);
            Greybox.WallX(g, "Wall_E2", -9.3f, 37.7f, 4.4f, 5f, 0.6f, MaterialLibrary.WallRuin);
            Greybox.Box(g, "Ceiling", new Vector3(-13.5f, 5.2f, 34.5f), new Vector3(9.6f, 0.4f, 11.6f), MaterialLibrary.RoofMortal);
            Greybox.Box(g, "Shelf_1", new Vector3(-17.5f, 1.5f, 32f), new Vector3(0.6f, 3f, 3f), MaterialLibrary.WoodLight);
            Greybox.Box(g, "Shelf_2", new Vector3(-17.5f, 1.5f, 36f), new Vector3(0.6f, 3f, 3f), MaterialLibrary.WoodLight);
            Greybox.Box(g, "Shelf_3", new Vector3(-14f, 1.5f, 39.2f), new Vector3(3f, 3f, 0.6f), MaterialLibrary.WoodLight);
            Greybox.Box(g, "Desk", new Vector3(-13.2f, 0.4f, 32.5f), new Vector3(2.2f, 0.8f, 1f), MaterialLibrary.WoodLight);
            Greybox.SavePrefab(root, AssetPaths.CatResidential, "Archive_Room");
        }

        // =====================================================================
        // 居住区街道：地狱空城 / 人间生活（嵌套民居与道具 Prefab）
        // =====================================================================

        static void BuildStreets()
        {
            // 地狱街道改由 HellRouteBuilder.Build() 生成（曲折 + 上下坡）；这里只保留人间直线街道
            BuildStreet("Street_Mortal", 40f, true);
        }

        static void BuildStreet(string prefabName, float az, bool life)
        {
            GameObject root = Greybox.CreateRoot(prefabName);
            Transform g = root.transform;

            Material ground = life ? MaterialLibrary.GroundMortal : MaterialLibrary.GroundHell;
            Material ruinWall = life ? MaterialLibrary.WallRuin : MaterialLibrary.WallHellDark;

            // 地狱街道加宽到 12m、广场加宽到 24m；人间保持原尺寸
            float halfW = life ? 4f : 6f;
            float streetW = halfW * 2f;
            float houseX = halfW + 4f;
            float boundX = halfW + 0.3f;
            float plazaW = life ? 14f : 24f;
            float plazaD = life ? 14f : 20f;
            float plazaBuildingX = life ? 10.5f : 15.5f;

            // 街道与广场地面（局部坐标 = 世界 z - az）
            Greybox.Box(g, "Street_Ground", new Vector3(0f, -0.1f, 50f), new Vector3(streetW, 0.2f, 100f), ground);
            Greybox.Box(g, "Plaza_Ground", new Vector3(0f, -0.1f, 44f), new Vector3(plazaW, 0.2f, plazaD), ground);

            // 两侧民居：同位置同结构，按地狱/人间选 Prefab 变体
            float[] centers = { 8f, 20f, 32f, 56f, 68f, 81f, 93f };
            for (int i = 0; i < centers.Length; i++)
            {
                float lz = centers[i];
                string westPrefab = life ? (i % 2 == 0 ? "House_Mortal_A" : "House_Mortal_B") : (i % 2 == 0 ? "House_Hell_A" : "House_Hell_B");
                string eastPrefab = life ? (i % 2 == 0 ? "House_Mortal_C" : "House_Mortal_D") : (i % 2 == 0 ? "House_Hell_C" : "House_Hell_D");
                string westName = (life && Mathf.Approximately(lz, 20f)) ? "Shop_Bakery" : "House_West_" + i;
                string eastName = (life && Mathf.Approximately(lz, 32f)) ? "Shop_Flagmaker" : "House_East_" + i;
                Greybox.Instantiate(westPrefab, AssetPaths.CatResidential, g, new Vector3(-houseX, 0f, lz), null, westName);
                Greybox.Instantiate(eastPrefab, AssetPaths.CatResidential, g, new Vector3(houseX, 0f, lz), null, eastName);
            }

            // 广场两侧建筑
            string pw = life ? "PlazaBuilding_Mortal_W" : "PlazaBuilding_Hell_W";
            string pe = life ? "PlazaBuilding_Mortal_E" : "PlazaBuilding_Hell_E";
            Greybox.Instantiate(pw, AssetPaths.CatResidential, g, new Vector3(-plazaBuildingX, 0f, 44f), null, "Plaza_West_Building");
            Greybox.Instantiate(pe, AssetPaths.CatResidential, g, new Vector3(plazaBuildingX, 0f, 44f), null, "Plaza_East_Building");

            // 街道边界墙：封住房屋之间的缺口（西侧 73..76 留作支巷）
            float[] westGaps = { 0f, 3f, 13f, 2f, 25f, 2f, 61f, 2f, 86f, 2f, 98f, 2f };
            for (int i = 0; i < westGaps.Length; i += 2)
            {
                Greybox.WallX(g, "Bound_W_" + (i / 2), -boundX, westGaps[i] + westGaps[i + 1] * 0.5f, westGaps[i + 1], 5.5f, 0.4f, ruinWall);
            }
            float[] eastGaps = { 0f, 3f, 13f, 2f, 25f, 2f, 61f, 2f, 73f, 3f, 86f, 2f, 98f, 2f };
            for (int i = 0; i < eastGaps.Length; i += 2)
            {
                Greybox.WallX(g, "Bound_E_" + (i / 2), boundX, eastGaps[i] + eastGaps[i + 1] * 0.5f, eastGaps[i + 1], 5.5f, 0.4f, ruinWall);
            }

            // 西侧支巷（73..76）
            float alleyX = -(halfW + 2.5f);
            float alleyW = life ? 5f : 7f;
            Greybox.Box(g, "Alley_Ground", new Vector3(alleyX, -0.1f, 74.5f), new Vector3(alleyW, 0.2f, 3f), ground);
            Greybox.WallZ(g, "Alley_Wall_S", 73f, alleyX, alleyW, 5f, 0.4f, ruinWall);
            Greybox.WallZ(g, "Alley_Wall_N", 76f, alleyX, alleyW, 5f, 0.4f, ruinWall);

            if (life)
            {
                // 旧档案库作为独立模块嵌套（同锚点 40，因此局部位置为 0）
                Greybox.Instantiate("Archive_Room", AssetPaths.CatResidential, g, Vector3.zero, null, "Archive_Room");

                // 广场生活道具
                Greybox.Instantiate("Prop_Well", AssetPaths.CatResidential, g, new Vector3(-4.6f, 0f, 44f));
                Greybox.Instantiate("Prop_Stall_Red", AssetPaths.CatResidential, g, new Vector3(-4.8f, 0f, 48f));
                Greybox.Instantiate("Prop_Stall_Cloth", AssetPaths.CatResidential, g, new Vector3(4.8f, 0f, 40f));
                Greybox.Instantiate("Prop_NoticeBoard", AssetPaths.CatResidential, g, new Vector3(6.85f, 0f, 39.5f));
                Greybox.Instantiate("Prop_Statue_BrokenSaint", AssetPaths.CatResidential, g, new Vector3(4.6f, 0f, 45f));
                Greybox.Instantiate("Prop_LaundryLine", AssetPaths.CatResidential, g, new Vector3(0f, 0f, 30f));
                Greybox.Instantiate("Prop_LaundryLine", AssetPaths.CatResidential, g, new Vector3(0f, 0f, 64f));
                Greybox.Instantiate("Prop_MudPuddle", AssetPaths.CatResidential, g, new Vector3(-1.5f, 0f, 54f));
                Greybox.Instantiate("Prop_MudPuddle", AssetPaths.CatResidential, g, new Vector3(1.8f, 0f, 84f));

                // 卫兵与领救济队伍（占位）
                Greybox.Box(g, "Prop_GuardPost_1", new Vector3(6.2f, 0.8f, 48f), new Vector3(0.7f, 1.6f, 0.7f), MaterialLibrary.ClothRed);
                Greybox.Box(g, "Prop_GuardPost_2", new Vector3(6.2f, 0.8f, 50f), new Vector3(0.7f, 1.6f, 0.7f), MaterialLibrary.ClothRed);
                for (int i = 0; i < 4; i++)
                {
                    Greybox.Box(g, "Prop_ReliefQueue_" + i, new Vector3(1.6f + i * 0.9f, 0.75f, 38.5f), new Vector3(0.5f, 1.5f, 0.4f), MaterialLibrary.ClothLight);
                }
            }
            else
            {
                Greybox.WallX(g, "Alley_Collapsed", -9.3f, 74.5f, 3.4f, 5f, 0.6f, ruinWall);
                Greybox.Instantiate("Prop_AshPile", AssetPaths.CatResidential, g, new Vector3(3.5f, 0f, 44f));
                Greybox.DecoBox(g, "BrokenStall_1", new Vector3(-4.8f, 0.5f, 46f), new Vector3(2f, 0.8f, 1.2f), MaterialLibrary.WoodLight);
                Greybox.DecoBox(g, "BrokenStall_2", new Vector3(4.6f, 0.35f, 42f), new Vector3(1.6f, 0.5f, 1.4f), MaterialLibrary.WoodLight);
            }

            Greybox.SavePrefab(root, AssetPaths.CatResidential, prefabName);
        }

        // =====================================================================
        // 连接模块：地狱旧教堂前院 / 人间各段连接走廊
        // =====================================================================

        static void BuildLinks()
        {
            // 地狱：居住区 → 旧教堂前院（锚点 z = 125）
            {
                GameObject root = Greybox.CreateRoot("Forecourt_Hell");
                Transform f = root.transform;
                Material ground = MaterialLibrary.GroundHell;
                Material wall = MaterialLibrary.WallHellDark;
                // 前院加宽到 26m（半宽 13），墙高 7.5；南侧留 12m 接街道，北侧留 4m 接教堂门洞
                float fh = 13f;
                float fhH = 7.5f;
                float sSeg = fh + 0.3f - 6f;              // 南侧单段长 7.3
                float sCtr = (fh + 0.3f + 6f) * 0.5f;      // 南侧单段中心 9.65
                float nSeg = fh + 0.3f - 2f;              // 北侧单段长 11.3
                float nCtr = (fh + 0.3f + 2f) * 0.5f;      // 北侧单段中心 7.65
                Greybox.Box(f, "Ground", new Vector3(0f, -0.1f, 2.5f), new Vector3(fh * 2f, 0.2f, 5f), ground);
                Greybox.WallX(f, "Wall_W", -(fh + 0.3f), 2.5f, 5f, fhH, 0.6f, wall);
                Greybox.WallX(f, "Wall_E", fh + 0.3f, 2.5f, 5f, fhH, 0.6f, wall);
                Greybox.WallZ(f, "Wall_S_L", -0.3f, -sCtr, sSeg, fhH, 0.6f, wall);
                Greybox.WallZ(f, "Wall_S_R", -0.3f, sCtr, sSeg, fhH, 0.6f, wall);
                Greybox.WallZ(f, "Wall_N_L", 5.3f, -nCtr, nSeg, fhH, 0.6f, wall);
                Greybox.WallZ(f, "Wall_N_R", 5.3f, nCtr, nSeg, fhH, 0.6f, wall);
                Greybox.SavePrefab(root, AssetPaths.CatResidential, "Forecourt_Hell");
            }

            // 人间：旧教堂废墟 → 居住区（锚点 z = 30）
            {
                GameObject root = Greybox.CreateRoot("Link_RuinToResidential");
                Greybox.Box(root.transform, "Ground", new Vector3(0f, -0.1f, 5f), new Vector3(8f, 0.2f, 10f), MaterialLibrary.GroundMortal);
                Greybox.WallX(root.transform, "Wall_W", -4.3f, 5f, 10f, 5f, 0.6f, MaterialLibrary.WallRuin);
                Greybox.WallX(root.transform, "Wall_E", 4.3f, 5f, 10f, 5f, 0.6f, MaterialLibrary.WallRuin);
                Greybox.SavePrefab(root, AssetPaths.CatResidential, "Link_RuinToResidential");
            }

            // 人间：居住区 → 火刑场（锚点 z = 140）
            {
                GameObject root = Greybox.CreateRoot("Link_ResidentialToBurning");
                Greybox.Box(root.transform, "Ground", new Vector3(0f, -0.1f, 2f), new Vector3(8f, 0.2f, 4f), MaterialLibrary.GroundMortal);
                Greybox.WallX(root.transform, "Wall_W", -4.3f, 2f, 4f, 6f, 0.6f, MaterialLibrary.WallRuin);
                Greybox.WallX(root.transform, "Wall_E", 4.3f, 2f, 4f, 6f, 0.6f, MaterialLibrary.WallRuin);
                Greybox.SavePrefab(root, AssetPaths.CatResidential, "Link_ResidentialToBurning");
            }

            // 人间：孤儿院 → 新大教堂（锚点 z = 198，x 偏 4.5 走右侧通道）
            {
                GameObject root = Greybox.CreateRoot("Link_OrphanageToCathedral");
                Greybox.Box(root.transform, "Ground", new Vector3(4.5f, -0.1f, 2f), new Vector3(5f, 0.2f, 4f), MaterialLibrary.GroundMortal);
                Greybox.WallX(root.transform, "Wall_W", 1.7f, 2f, 4f, 4f, 0.5f, MaterialLibrary.WallRuin);
                Greybox.WallX(root.transform, "Wall_E", 7.3f, 2f, 4f, 4f, 0.5f, MaterialLibrary.WallRuin);
                Greybox.SavePrefab(root, AssetPaths.CatResidential, "Link_OrphanageToCathedral");
            }
        }

        // =====================================================================
        // 旧教堂（完整版，锚点 z = 130） / 废墟（锚点 z = 0）
        // =====================================================================

        static void BuildOldChurchComplete()
        {
            float az = 130f;
            GameObject root = Greybox.CreateRoot("OldChurch_Complete");
            Transform c = root.transform;
            Material stone = MaterialLibrary.ChurchStoneHell;

            // 地面（中殿 = Boss 房，放大到 36×40：x ±18，z 136..176；前厅/假阶梯单独铺地，侧厅随之外移到 x -23..-18）
            // 各块地面只在墙下相接、互不重叠，避免共面闪面
            Greybox.Box(c, "Floor_Nave", P(0f, -0.1f, 156.3f, az), new Vector3(36.6f, 0.2f, 40.6f), stone);
            Greybox.Box(c, "Floor_SideRooms", P(-20.8f, -0.1f, 150f, az), new Vector3(5.0f, 0.2f, 20.6f), stone);

            // 前厅（z 130..136）
            Greybox.WallZ(c, "Narthex_Front_L", 129.7f - az, -5f, 6f, 10f, 0.6f, stone);
            Greybox.WallZ(c, "Narthex_Front_R", 129.7f - az, 5f, 6f, 10f, 0.6f, stone);
            Greybox.WallZ(c, "Narthex_Front_Lintel", 129.7f - az, 0f, 4f, 5f, 0.6f, stone, 5f);
            Greybox.WallX(c, "Narthex_Wall_W", -8.3f, 133f - az, 6f, 10f, 0.6f, stone);
            Greybox.WallX(c, "Narthex_Wall_E", 8.3f, 133f - az, 6f, 10f, 0.6f, stone);
            Greybox.Box(c, "Narthex_Ceiling", P(0f, 10.2f, 133f, az), new Vector3(17f, 0.4f, 6.4f), stone);

            // 中殿 = Boss 房（z 136..176，x ±18，净空 36×40，墙高 16；只放 Boss，无杂兵）
            Greybox.WallZ(c, "Nave_Front_L", 136f - az, -12f, 12f, 16f, 0.6f, stone);
            Greybox.WallZ(c, "Nave_Front_R", 136f - az, 12f, 12f, 16f, 0.6f, stone);
            Greybox.WallZ(c, "Nave_Front_Lintel", 136f - az, 0f, 12f, 10f, 0.6f, stone, 6f);
            Greybox.WallX(c, "Nave_Wall_E", 18f, 156f - az, 40f, 16f, 0.6f, stone);
            // 西墙留两处门洞（z 144..146 / 155..157）通往侧厅
            Greybox.WallX(c, "Nave_Wall_W1", -18f, 140f - az, 8f, 16f, 0.6f, stone);
            Greybox.WallX(c, "Nave_Wall_W2", -18f, 150.5f - az, 9f, 16f, 0.6f, stone);
            Greybox.WallX(c, "Nave_Wall_W3", -18f, 166.5f - az, 19f, 16f, 0.6f, stone);
            // 北墙只留假阶梯通道口（x ±3.3），两侧封死防止走出场景
            Greybox.WallZ(c, "Nave_North_L", 176.3f - az, -10.5f, 15f, 16f, 0.6f, stone);
            Greybox.WallZ(c, "Nave_North_R", 176.3f - az, 10.5f, 15f, 16f, 0.6f, stone);
            Greybox.WallZ(c, "Nave_North_Lintel", 176.3f - az, 0f, 6.6f, 8f, 0.6f, stone, 8f);
            Greybox.Box(c, "Nave_Ceiling", P(0f, 16.2f, 156f, az), new Vector3(36.6f, 0.4f, 40.6f), stone);
            Greybox.Box(c, "Floor_Narthex", P(0f, -0.1f, 133f, az), new Vector3(17.2f, 0.2f, 6f), stone);
            Greybox.Box(c, "Floor_FakeStairs", P(0f, -0.1f, 179.6f, az), new Vector3(7.2f, 0.2f, 6f), stone);

            // 侧厅（随中殿加宽西移：x -23..-18）
            Greybox.WallX(c, "Side_Wall_W", -23f, 150f - az, 20f, 6f, 0.6f, stone);
            Greybox.WallZ(c, "Side_Wall_S", 140.3f - az, -20.5f, 5f, 6f, 0.6f, stone);
            Greybox.WallZ(c, "Side_Wall_Mid", 150.3f - az, -20.5f, 5f, 6f, 0.6f, stone);
            Greybox.WallZ(c, "Side_Wall_N", 160.3f - az, -20.5f, 5f, 6f, 0.6f, stone);
            Greybox.Box(c, "Side_Ceiling", P(-20.5f, 6.2f, 150f, az), new Vector3(5.6f, 0.4f, 20.6f), stone);

            // 空的异端审判庭
            Greybox.Box(c, "Inquisition_Platform", P(-20.5f, 0.2f, 145f, az), new Vector3(5f, 0.4f, 9.4f), stone);
            Greybox.Box(c, "Inquisition_Desk", P(-21.6f, 0.9f, 147f, az), new Vector3(2.4f, 1.0f, 0.8f), MaterialLibrary.WoodDark);
            Greybox.Box(c, "Inquisition_Chair", P(-21.6f, 1.4f, 148f, az), new Vector3(0.8f, 1.6f, 0.6f), MaterialLibrary.WoodDark);
            Greybox.Marker(c, "Marker_空置审判庭", P(-20.5f, 0.5f, 145f, az));

            // 守火者房间
            Greybox.Box(c, "Keeper_Bed", P(-22.3f, 0.3f, 157.5f, az), new Vector3(1.2f, 0.4f, 2.2f), MaterialLibrary.WoodDark);
            Greybox.Box(c, "Keeper_Table", P(-20.5f, 0.4f, 156f, az), new Vector3(1.5f, 0.8f, 0.8f), MaterialLibrary.WoodDark);
            Greybox.Box(c, "Keeper_Hourglass", P(-20.5f, 0.95f, 156f, az), new Vector3(0.22f, 0.3f, 0.22f), MaterialLibrary.PickupGlow);
            for (int i = 0; i < 6; i++)
            {
                Greybox.DecoBox(c, "Keeper_Tally_" + i, P(-22.7f, 1.6f + (i % 2) * 0.5f, 152.5f + i * 1.1f, az), new Vector3(0.05f, 0.4f, 0.06f), MaterialLibrary.TallyMark);
            }
            Greybox.Marker(c, "Marker_守火者房间", P(-20.5f, 0.5f, 155f, az));

            // 立柱（嵌套元素 Prefab；贴两侧墙，中央 30m 宽全空给 Boss 战；柱高随墙高 14→16 拉伸）
            for (int i = 0; i < 4; i++)
            {
                float lz = 142f - az + i * 10f;
                GameObject colW = Greybox.Instantiate("Column_Church", AssetPaths.CatOldChurch, c, new Vector3(-16.2f, 0f, lz));
                if (colW != null) colW.transform.localScale = new Vector3(1f, 16f / 14f, 1f);
                GameObject colE = Greybox.Instantiate("Column_Church", AssetPaths.CatOldChurch, c, new Vector3(16.2f, 0f, lz));
                if (colE != null) colE.transform.localScale = new Vector3(1f, 16f / 14f, 1f);
            }
            // 长椅全部移除：Boss 房只留 Boss，不放任何占位障碍

            // 祭坛（贴北墙西侧，避开传送门）
            Greybox.Box(c, "Altar", P(-7f, 0.55f, 173f, az), new Vector3(3.4f, 1.1f, 1.4f), stone);
            Greybox.Box(c, "Altar_Platform", P(-7f, 0.12f, 173f, az), new Vector3(5f, 0.24f, 2.6f), stone);

            // 彩窗（东墙 + 北墙断翅/空位彩窗）
            for (int i = 0; i < 4; i++)
            {
                Greybox.DecoBox(c, "StainedGlass_E_" + i, P(17.66f, 9f, 143f + i * 10f, az), new Vector3(0.08f, 5f, 3f), MaterialLibrary.StainedHell);
            }
            Greybox.DecoBox(c, "StainedGlass_BrokenWing", P(0f, 12f, 175.94f, az), new Vector3(5f, 5f, 0.08f), MaterialLibrary.StainedBrokenWing);
            Greybox.Marker(c, "Marker_断翅空位彩窗_仅视觉暗示", P(0f, 12f, 175.9f, az));

            // 假阶梯与封死的门（整体北移 12m 到 z 176.5..182.3）
            for (int i = 0; i < 6; i++)
            {
                Greybox.Box(c, "FakeStairs_Step_" + i, new Vector3(0f, 0.15f + 0.3f * i, 176.5f - az + i), new Vector3(6f, 0.3f, 1.0f), stone);
            }
            Greybox.WallX(c, "FakeStairs_Wall_W", -3.3f, 179.3f - az, 6.6f, 8f, 0.6f, stone);
            Greybox.WallX(c, "FakeStairs_Wall_E", 3.3f, 179.3f - az, 6.6f, 8f, 0.6f, stone);
            Greybox.WallZ(c, "FakeStairs_BackWall", 182.3f - az, 0f, 7.2f, 8f, 0.6f, stone);
            Greybox.DecoBox(c, "FakeStairs_SealedDoor", P(0f, 4f, 181.95f, az), new Vector3(3f, 4.6f, 0.2f), MaterialLibrary.WoodDark);
            Greybox.Marker(c, "Marker_假阶梯_封死的门", P(0f, 2f, 181f, az));

            // Boss 场地火盆（嵌套元素 Prefab；贴两侧墙柱之间）
            for (int i = 0; i < 4; i++)
            {
                float x = (i % 2 == 0) ? -15.5f : 15.5f;
                float lz = (i < 2 ? 147f : 167f) - az;
                Greybox.Instantiate("Prop_Brazier", AssetPaths.CatOldChurch, c, new Vector3(x, 0f, lz));
            }

            Greybox.SavePrefab(root, AssetPaths.CatOldChurch, "OldChurch_Complete");
        }

        static void BuildOldChurchRuins()
        {
            GameObject root = Greybox.CreateRoot("OldChurch_Ruins");
            Transform a = root.transform;
            Material ruinWall = MaterialLibrary.WallRuin;
            Material woodDark = MaterialLibrary.WoodDark;

            Greybox.Box(a, "Ground", new Vector3(0f, -0.1f, 15f), new Vector3(20f, 0.2f, 30f), MaterialLibrary.GroundMortal);
            Greybox.WallX(a, "Ruin_Wall_W1", -9.3f, 4f, 8f, 5f, 0.6f, ruinWall);
            Greybox.WallX(a, "Ruin_Wall_W2", -9.3f, 14f, 10f, 3.4f, 0.6f, ruinWall);
            Greybox.WallX(a, "Ruin_Wall_W3", -9.3f, 25f, 8f, 4.6f, 0.6f, ruinWall);
            Greybox.WallX(a, "Ruin_Wall_E1", 9.3f, 5f, 10f, 4f, 0.6f, ruinWall);
            Greybox.WallX(a, "Ruin_Wall_E2", 9.3f, 17f, 12f, 2.6f, 0.6f, ruinWall);
            Greybox.WallX(a, "Ruin_Wall_E3", 9.3f, 26f, 6f, 5f, 0.6f, ruinWall);
            Greybox.WallZ(a, "Ruin_Wall_Front_L", -0.3f, -6f, 6f, 4f, 0.6f, ruinWall);
            Greybox.WallZ(a, "Ruin_Wall_Front_R", -0.3f, 6f, 6f, 4f, 0.6f, ruinWall);
            Greybox.WallZ(a, "Ruin_Wall_North_L", 30.3f, -6.5f, 5f, 4f, 0.6f, ruinWall);
            Greybox.WallZ(a, "Ruin_Wall_North_R", 30.3f, 6.5f, 5f, 4f, 0.6f, ruinWall);

            Greybox.DecoBoxRot(a, "Ruin_Beam_1", new Vector3(-2f, 5f, 8f), new Vector3(9f, 0.3f, 0.4f), new Vector3(0f, 20f, 18f), woodDark);
            Greybox.DecoBoxRot(a, "Ruin_Beam_2", new Vector3(3f, 3.2f, 20f), new Vector3(8f, 0.3f, 0.4f), new Vector3(0f, -30f, -24f), woodDark);
            Greybox.DecoBox(a, "Ruin_Rubble_1", new Vector3(-4f, 0.25f, 12f), new Vector3(1.4f, 0.5f, 1.0f), ruinWall);
            Greybox.DecoBox(a, "Ruin_Rubble_2", new Vector3(4.5f, 0.2f, 18f), new Vector3(1.8f, 0.4f, 1.2f), ruinWall);
            Greybox.DecoBox(a, "Ruin_Rubble_3", new Vector3(-2.5f, 0.18f, 24f), new Vector3(1.2f, 0.36f, 1.0f), ruinWall);
            Greybox.DecoBox(a, "Ruin_Grass_1", new Vector3(3f, 0.03f, 6f), new Vector3(3f, 0.06f, 2f), MaterialLibrary.Grass);
            Greybox.DecoBox(a, "Ruin_Grass_2", new Vector3(-4f, 0.03f, 21f), new Vector3(2.5f, 0.06f, 2.5f), MaterialLibrary.Grass);
            Greybox.DecoBox(a, "Ruin_Grass_3", new Vector3(0f, 0.03f, 28f), new Vector3(3.5f, 0.06f, 1.6f), MaterialLibrary.Grass);
            Greybox.DecoBox(a, "Ruin_StainedGlass_N", new Vector3(0f, 5.6f, 30.05f), new Vector3(3.6f, 3.6f, 0.08f), MaterialLibrary.StainedRuin);
            Greybox.DecoBox(a, "Ruin_StainedGlass_E", new Vector3(8.98f, 5.5f, 14f), new Vector3(0.08f, 3f, 2.2f), MaterialLibrary.StainedRuin);
            Greybox.DecoBox(a, "Ruin_Pew_1", new Vector3(-3f, 0.2f, 10f), new Vector3(2.4f, 0.4f, 0.6f), woodDark);
            Greybox.DecoBox(a, "Ruin_Pew_2", new Vector3(3f, 0.2f, 14f), new Vector3(2.4f, 0.4f, 0.6f), woodDark);
            Greybox.Marker(a, "Marker_旧教堂废墟_与地狱旧教堂同址同构", new Vector3(0f, 0f, 15f));

            Greybox.SavePrefab(root, AssetPaths.CatOldChurch, "OldChurch_Ruins");
        }

        // =====================================================================
        // 新大教堂模块：前厅（含台阶）/ 侧室 / 中殿 / 塔楼 / 双印门
        // =====================================================================

        static void BuildCathedralModules()
        {
            Material stone = MaterialLibrary.CathedralStone;
            Material dark = MaterialLibrary.CathedralDark;

            // ---- 前厅 + 台阶（锚点 z = 202）----
            {
                float az = 202f;
                GameObject root = Greybox.CreateRoot("Cathedral_Front");
                Transform e = root.transform;
                Greybox.Box(e, "Steps_1", P(0f, 0.06f, 201.2f, az), new Vector3(16f, 0.12f, 1.6f), stone);
                Greybox.Box(e, "Steps_2", P(0f, 0.16f, 201.5f, az), new Vector3(16f, 0.12f, 1.0f), stone);
                Greybox.Box(e, "Floor_Narthex", P(0f, -0.1f, 206f, az), new Vector3(25f, 0.2f, 8.6f), stone);
                Greybox.WallZ(e, "Narthex_Front_L", 201.7f - az, -7.5f, 9f, 12f, 0.6f, stone);
                Greybox.WallZ(e, "Narthex_Front_R", 201.7f - az, 7.5f, 9f, 12f, 0.6f, stone);
                Greybox.WallZ(e, "Narthex_Front_Lintel", 201.7f - az, 0f, 6f, 6f, 0.6f, stone, 6f);
                Greybox.WallX(e, "Narthex_Wall_E", 12.3f, 206f - az, 8f, 12f, 0.6f, stone);
                Greybox.WallX(e, "Narthex_Wall_W1", -12.3f, 203.5f - az, 3f, 12f, 0.6f, stone);
                Greybox.WallX(e, "Narthex_Wall_W2", -12.3f, 208.5f - az, 3f, 12f, 0.6f, stone);
                Greybox.Box(e, "Narthex_Ceiling", P(0f, 12.2f, 206f, az), new Vector3(25f, 0.4f, 8.6f), stone);
                Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_Front");
            }

            // ---- 侧室（圣物柜/库房，锚点 z = 202）----
            {
                float az = 202f;
                GameObject root = Greybox.CreateRoot("Cathedral_SideRoom");
                Transform e = root.transform;
                Greybox.Box(e, "Floor", P(-14f, -0.1f, 206f, az), new Vector3(4.6f, 0.2f, 8.6f), stone);
                Greybox.WallX(e, "Wall_W", -16.3f, 206f - az, 8f, 6f, 0.6f, stone);
                Greybox.WallZ(e, "Wall_S", 201.7f - az, -14f, 4.6f, 6f, 0.6f, stone);
                Greybox.WallZ(e, "Wall_N", 210.3f - az, -14f, 4.6f, 6f, 0.6f, stone);
                Greybox.Box(e, "Ceiling", P(-14f, 6.2f, 206f, az), new Vector3(4.6f, 0.4f, 8.6f), stone);
                Greybox.Box(e, "RelicCabinet", P(-15.7f, 1.5f, 206f, az), new Vector3(0.7f, 3f, 4f), MaterialLibrary.WoodDark);
                Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_SideRoom");
            }

            // ---- 中殿（锚点 z = 210）----
            {
                float az = 210f;
                GameObject root = Greybox.CreateRoot("Cathedral_Nave");
                Transform e = root.transform;
                Greybox.Box(e, "Floor_Nave", P(0f, -0.1f, 230f, az), new Vector3(16.6f, 0.2f, 40.6f), stone);
                Greybox.WallZ(e, "Nave_Front_L", 210f - az, -6f, 4f, 20f, 0.6f, stone);
                Greybox.WallZ(e, "Nave_Front_R", 210f - az, 6f, 4f, 20f, 0.6f, stone);
                Greybox.WallZ(e, "Nave_Front_Lintel", 210f - az, 0f, 8f, 12f, 0.6f, stone, 8f);
                Greybox.WallX(e, "Nave_Wall_W", -8.3f, 230f - az, 40f, 20f, 0.6f, stone);
                Greybox.WallX(e, "Nave_Wall_E", 8.3f, 230f - az, 40f, 20f, 0.6f, stone);
                Greybox.WallZ(e, "Nave_North_Wall", 250.3f - az, 0f, 16.6f, 20f, 0.6f, stone);
                Greybox.Box(e, "Nave_Ceiling", P(0f, 20.2f, 230f, az), new Vector3(16.6f, 0.4f, 40.6f), stone);

                for (int i = 0; i < 5; i++)
                {
                    float lz = 215f - az + i * 7f;
                    Greybox.Instantiate("Column_Cathedral", AssetPaths.CatNewCathedral, e, new Vector3(-5.5f, 0f, lz));
                    Greybox.Instantiate("Column_Cathedral", AssetPaths.CatNewCathedral, e, new Vector3(5.5f, 0f, lz));
                    Greybox.DecoBox(e, "WhiteFlag_W_" + i, new Vector3(-4.7f, 8.5f, lz), new Vector3(0.08f, 3.2f, 1.2f), MaterialLibrary.FlagWhite);
                    Greybox.DecoBox(e, "WhiteFlag_E_" + i, new Vector3(4.7f, 8.5f, lz), new Vector3(0.08f, 3.2f, 1.2f), MaterialLibrary.FlagWhite);
                }
                for (int i = 0; i < 6; i++)
                {
                    float lz = 214f - az + i * 2.5f;
                    Greybox.Instantiate("Pew_Cathedral", AssetPaths.CatNewCathedral, e, new Vector3(-2.8f, 0f, lz));
                    Greybox.Instantiate("Pew_Cathedral", AssetPaths.CatNewCathedral, e, new Vector3(2.8f, 0f, lz));
                }
                Greybox.Box(e, "Altar_Platform", P(0f, 0.15f, 246f, az), new Vector3(8f, 0.3f, 4f), stone);
                Greybox.Box(e, "Altar", P(0f, 0.9f, 246.5f, az), new Vector3(5f, 1.2f, 1.8f), stone);

                for (int i = 0; i < 4; i++)
                {
                    float lz = 218f - az + i * 8f;
                    Greybox.DecoBox(e, "StainedGlass_W_" + i, new Vector3(-7.96f, 12f, lz), new Vector3(0.08f, 5f, 3f), MaterialLibrary.StainedWhite);
                    Greybox.DecoBox(e, "StainedGlass_E_" + i, new Vector3(7.96f, 12f, lz), new Vector3(0.08f, 5f, 3f), MaterialLibrary.StainedWhite);
                }
                Greybox.DecoBox(e, "RoseWindow", P(0f, 14.5f, 249.9f, az), new Vector3(5f, 5f, 0.08f), MaterialLibrary.StainedWhite);
                Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_Nave");
            }

            // ---- 塔楼（锚点 z = 205）----
            {
                float az = 205f;
                GameObject root = Greybox.CreateRoot("Cathedral_Tower");
                Greybox.Box(root.transform, "Tower_Body", new Vector3(15.5f, 19f, 0f), new Vector3(5f, 38f, 6f), stone);
                Greybox.Box(root.transform, "Tower_Spire", new Vector3(15.5f, 41f, 0f), new Vector3(3.2f, 6f, 4f), dark);
                Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_Tower");
            }

            // ---- 双印门（锚点 z = 250）----
            {
                float az = 250f;
                GameObject root = Greybox.CreateRoot("Cathedral_SealDoor");
                Transform e = root.transform;
                Greybox.DecoBox(e, "SealDoor", P(0f, 5f, 249.85f, az), new Vector3(6f, 10f, 0.35f), MaterialLibrary.SealDoor);
                Greybox.DecoBox(e, "Frame_L", P(-3.4f, 5.25f, 249.7f, az), new Vector3(0.8f, 10.5f, 0.8f), dark);
                Greybox.DecoBox(e, "Frame_R", P(3.4f, 5.25f, 249.7f, az), new Vector3(0.8f, 10.5f, 0.8f), dark);
                GameObject socketL = Greybox.DecoCyl(e, "SealSocket_Hell", P(-0.9f, 4.2f, 249.6f, az), 0.9f, 0.2f, MaterialLibrary.SealDark);
                socketL.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                GameObject socketR = Greybox.DecoCyl(e, "SealSocket_Heaven", P(0.9f, 4.2f, 249.6f, az), 0.9f, 0.2f, MaterialLibrary.SealLight);
                socketR.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                Greybox.Marker(e, "Marker_双印门_两枚印槽", P(0f, 4.2f, 249.5f, az));
                Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_SealDoor");
            }
        }

        // =====================================================================
        // 孤儿院：院子（锚点 z = 178） / 小楼（锚点 z = 190）
        // =====================================================================

        static void BuildOrphanageModules()
        {
            // ---- 院子 ----
            {
                float az = 178f;
                GameObject root = Greybox.CreateRoot("Orphanage_Yard");
                Transform d = root.transform;
                Material ruinWall = MaterialLibrary.WallRuin;
                Material wood = MaterialLibrary.WoodLight;

                Greybox.Box(d, "Ground", P(0f, -0.1f, 188f, az), new Vector3(20f, 0.2f, 20f), MaterialLibrary.GroundMortal);
                Greybox.WallX(d, "Yard_Wall_W", -10.3f, 188f - az, 20f, 2.6f, 0.5f, ruinWall);
                Greybox.WallX(d, "Yard_Wall_E", 10.3f, 188f - az, 20f, 2.6f, 0.5f, ruinWall);
                Greybox.WallZ(d, "Yard_Wall_S_L", 177.7f - az, -7f, 6f, 2.6f, 0.5f, ruinWall);
                Greybox.WallZ(d, "Yard_Wall_S_R", 177.7f - az, 7f, 6f, 2.6f, 0.5f, ruinWall);
                Greybox.WallZ(d, "Yard_Wall_N_1", 198.3f - az, 1.5f, 1f, 2.6f, 0.5f, ruinWall);
                Greybox.WallZ(d, "Yard_Wall_N_2", 198.3f - az, 8.5f, 3f, 2.6f, 0.5f, ruinWall);

                Greybox.Box(d, "Table", P(3f, 0.3f, 184f, az), new Vector3(1.4f, 0.6f, 1.0f), wood);
                for (int i = 0; i < 4; i++)
                {
                    Greybox.DecoBox(d, "Stool_" + i, P(1.8f + (i % 2) * 2.4f, 0.2f, 182.8f + (i / 2) * 2.2f, az), new Vector3(0.4f, 0.4f, 0.4f), wood);
                }
                Greybox.Instantiate("Prop_LaundryLine", AssetPaths.CatResidential, d, new Vector3(5f, 0f, 186f - az), null, "Yard_LaundryLine");
                Greybox.DecoBox(d, "Toy_1", P(4.2f, 0.15f, 181f, az), new Vector3(0.3f, 0.3f, 0.3f), wood);
                Greybox.DecoBox(d, "Toy_2", P(5.0f, 0.12f, 181.6f, az), new Vector3(0.24f, 0.24f, 0.24f), wood);
                Greybox.DecoBox(d, "DoctrineBoard", P(-8.95f, 1.7f, 190f, az), new Vector3(0.12f, 1.8f, 1.6f), MaterialLibrary.WoodDark);
                Greybox.SavePrefab(root, AssetPaths.CatOrphanage, "Orphanage_Yard");
            }

            // ---- 小楼 ----
            {
                float az = 190f;
                GameObject root = Greybox.CreateRoot("Orphanage_Building");
                Transform d = root.transform;
                Greybox.Box(d, "Body", new Vector3(-3.5f, 3.5f, 4f), new Vector3(9f, 7f, 8f), MaterialLibrary.OrphanageWall);
                Greybox.Box(d, "Roof", new Vector3(-3.5f, 7.25f, 4f), new Vector3(9.8f, 0.5f, 8.8f), MaterialLibrary.RoofMortal);
                Greybox.DecoBox(d, "Door", P(-1.5f, 1.1f, 189.95f, az), new Vector3(1.3f, 2.2f, 0.12f), MaterialLibrary.WoodLight);
                Greybox.DecoBox(d, "Win_1", P(-5.5f, 2.2f, 189.95f, az), new Vector3(1.1f, 1.2f, 0.12f), MaterialLibrary.WindowMortalLit);
                Greybox.DecoBox(d, "Win_2", P(0f, 2.2f, 189.95f, az), new Vector3(1.1f, 1.2f, 0.12f), MaterialLibrary.WindowMortalLit);
                Greybox.DecoBox(d, "Win_3", P(-5.5f, 5.0f, 189.95f, az), new Vector3(1.1f, 1.2f, 0.12f), MaterialLibrary.WindowMortalLit);
                Greybox.DecoBox(d, "Win_4", P(-1.5f, 5.0f, 189.95f, az), new Vector3(1.1f, 1.2f, 0.12f), MaterialLibrary.WindowMortalLit);
                Greybox.SavePrefab(root, AssetPaths.CatOrphanage, "Orphanage_Building");
            }
        }

        // =====================================================================
        // 天界：地面 / 阶梯 / 回廊 / 审判庭 / 门
        // =====================================================================

        static void BuildCelestialModules()
        {
            Material marble = MaterialLibrary.CelestialMarble;
            Material marbleDark = MaterialLibrary.CelestialMarbleDark;
            Material gold = MaterialLibrary.CelestialGold;

            // ---- 地面 ----
            {
                GameObject root = Greybox.CreateRoot("Celestial_Ground");
                Greybox.Box(root.transform, "Floor", new Vector3(0f, -0.1f, 55f), new Vector3(40f, 0.2f, 120f), marbleDark);
                Greybox.SavePrefab(root, AssetPaths.CatCelestial, "Celestial_Ground");
            }

            // ---- 入口阶梯（z 0..30）----
            {
                GameObject root = Greybox.CreateRoot("Celestial_Stairs");
                Transform a = root.transform;
                for (int i = 0; i < 6; i++)
                {
                    Greybox.Box(a, "Stair_" + i, new Vector3(0f, 0.06f + i * 0.08f, 2f + i * 1.4f), new Vector3(8f, 0.12f, 1.6f), marble);
                }
                for (int i = 0; i < 6; i++)
                {
                    float z = 6f + i * 4f;
                    Greybox.Instantiate("StairPillar", AssetPaths.CatCelestial, a, new Vector3(-5.5f, 0f, z));
                    Greybox.Instantiate("StairPillar", AssetPaths.CatCelestial, a, new Vector3(5.5f, 0f, z));
                    Greybox.DecoBox(a, "Banner_L_" + i, new Vector3(-4.6f, 5.5f, z), new Vector3(0.08f, 2.6f, 1.1f), MaterialLibrary.FlagWhite);
                    Greybox.DecoBox(a, "Banner_R_" + i, new Vector3(4.6f, 5.5f, z), new Vector3(0.08f, 2.6f, 1.1f), MaterialLibrary.FlagWhite);
                }
                Greybox.SavePrefab(root, AssetPaths.CatCelestial, "Celestial_Stairs");
            }

            // ---- 审判回廊（z 30..70）----
            {
                GameObject root = Greybox.CreateRoot("Celestial_Corridor");
                Transform b = root.transform;
                for (int i = 0; i < 5; i++)
                {
                    float z = 34f + i * 8f;
                    Greybox.Instantiate("CorridorColumn", AssetPaths.CatCelestial, b, new Vector3(-5.5f, 0f, z));
                    Greybox.Instantiate("CorridorColumn", AssetPaths.CatCelestial, b, new Vector3(5.5f, 0f, z));
                    Greybox.DecoBox(b, "Banner_L_" + i, new Vector3(-4.7f, 6.5f, z), new Vector3(0.08f, 3.2f, 1.2f), MaterialLibrary.FlagWhite);
                    Greybox.DecoBox(b, "Banner_R_" + i, new Vector3(4.7f, 6.5f, z), new Vector3(0.08f, 3.2f, 1.2f), MaterialLibrary.FlagWhite);
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float z = 38f + i * 14f;
                        Greybox.Instantiate("AngelStatue", AssetPaths.CatCelestial, b, new Vector3(side * 7.8f, 0f, z));
                    }
                }
                Greybox.SavePrefab(root, AssetPaths.CatCelestial, "Celestial_Corridor");
            }

            // ---- 审判庭（z 70..110）----
            {
                GameObject root = Greybox.CreateRoot("Celestial_Hall");
                Transform c = root.transform;
                Greybox.DecoCyl(c, "Hall_Floor", new Vector3(0f, 0.05f, 90f), 32f, 0.2f, marble);
                for (int k = 0; k < 10; k++)
                {
                    float ang = k * 36f;
                    if (ang < 25f || ang > 155f) continue;
                    float rad = ang * Mathf.Deg2Rad;
                    Vector3 p = new Vector3(Mathf.Sin(rad) * 14f, 0f, 90f + Mathf.Cos(rad) * 14f);
                    Greybox.Instantiate("HallColumn", AssetPaths.CatCelestial, c, p);
                }
                Greybox.Instantiate("Throne_Empty", AssetPaths.CatCelestial, c, new Vector3(0f, 0f, 104.6f));
                Greybox.Instantiate("Scale_Celestial", AssetPaths.CatCelestial, c, new Vector3(-8f, 0f, 94f));
                Greybox.Instantiate("Scale_Celestial", AssetPaths.CatCelestial, c, new Vector3(8f, 0f, 94f));
                Greybox.SavePrefab(root, AssetPaths.CatCelestial, "Celestial_Hall");
            }

            // ---- 通往主的门（z 110）----
            {
                GameObject root = Greybox.CreateRoot("Celestial_Gate");
                Transform gate = root.transform;
                Greybox.Box(gate, "Gate_Pillar_L", new Vector3(-5f, 7f, 0f), new Vector3(2f, 14f, 2f), gold);
                Greybox.Box(gate, "Gate_Pillar_R", new Vector3(5f, 7f, 0f), new Vector3(2f, 14f, 2f), gold);
                Greybox.Box(gate, "Gate_Lintel", new Vector3(0f, 14f, 0f), new Vector3(12f, 2f, 2f), gold);
                Greybox.DecoBox(gate, "Gate_Glow", new Vector3(0f, 6f, 0f), new Vector3(8f, 12f, 0.3f), MaterialLibrary.CelestialGlow);
                Greybox.Marker(gate, "Marker_通往主的门_门后只有光", new Vector3(0f, 6f, 0f));
                Greybox.SavePrefab(root, AssetPaths.CatCelestial, "Celestial_Gate");
            }
        }
    }
}
