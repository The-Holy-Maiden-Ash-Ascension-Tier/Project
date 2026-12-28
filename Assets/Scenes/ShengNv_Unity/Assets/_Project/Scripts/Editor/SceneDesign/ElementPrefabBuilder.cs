using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using ShengNv.Core;
using ShengNv.Data;
using ShengNv.Interaction;
using ShengNv.Level;
using ShengNv.Player;
using ShengNv.UI;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 元素级 Prefab 生成器：民居、广场建筑、通用道具、VFX、角色/交互实体、传送门、玩家与 HUD。
    /// 这些 Prefab 会被区域模块 Prefab 嵌套引用，或被关卡装配器直接摆放。
    /// </summary>
    public static class ElementPrefabBuilder
    {
        public static void BuildAll()
        {
            BuildHousePrefabs();
            BuildPropPrefabs();
            BuildVfxPrefabs();
            BuildSystemPrefabs();
            BuildEnemyPrefabs();
            BuildInteractablePrefabs();
            BuildPortalPrefabs();
        }

        // =====================================================================
        // 民居 / 广场建筑（数据表 -> Prefab）
        // =====================================================================

        class HouseSpec
        {
            public string name;
            public bool life;
            public bool west;
            public float height;
            public bool plaza;
        }

        static readonly HouseSpec[] HouseSpecs =
        {
            new HouseSpec { name = "House_Hell_A", life = false, west = true,  height = 7.5f },
            new HouseSpec { name = "House_Hell_B", life = false, west = true,  height = 8.7f },
            new HouseSpec { name = "House_Hell_C", life = false, west = false, height = 8.5f },
            new HouseSpec { name = "House_Hell_D", life = false, west = false, height = 7.5f },
            new HouseSpec { name = "House_Mortal_A", life = true, west = true,  height = 7.5f },
            new HouseSpec { name = "House_Mortal_B", life = true, west = true,  height = 8.7f },
            new HouseSpec { name = "House_Mortal_C", life = true, west = false, height = 8.5f },
            new HouseSpec { name = "House_Mortal_D", life = true, west = false, height = 7.5f },
            new HouseSpec { name = "PlazaBuilding_Hell_W", life = false, west = true,  height = 8f, plaza = true },
            new HouseSpec { name = "PlazaBuilding_Hell_E", life = false, west = false, height = 8f, plaza = true },
            new HouseSpec { name = "PlazaBuilding_Mortal_W", life = true, west = true,  height = 8f, plaza = true },
            new HouseSpec { name = "PlazaBuilding_Mortal_E", life = true, west = false, height = 8f, plaza = true },
        };

        static void HouseGeometry(Transform parent, string name, float x, float z, float widthZ, float depthX, float height, float facing, bool life)
        {
            Material wallMat = life
                ? (facing > 0 ? MaterialLibrary.WallMortalPlaster : MaterialLibrary.WallMortalStone)
                : (facing > 0 ? MaterialLibrary.WallHellHouse : MaterialLibrary.WallHellHouse2);
            Material roofMat = life ? MaterialLibrary.RoofMortal : MaterialLibrary.RoofHell;
            Material windowMat = life ? MaterialLibrary.WindowMortalLit : MaterialLibrary.WindowHellDark;
            Material doorMat = life ? MaterialLibrary.WoodLight : MaterialLibrary.WoodDark;

            Greybox.Box(parent, name + "_Body", new Vector3(x, height * 0.5f, z), new Vector3(depthX, height, widthZ), wallMat);
            Greybox.Box(parent, name + "_Roof", new Vector3(x, height + 0.25f, z), new Vector3(depthX + 0.8f, 0.5f, widthZ + 0.8f), roofMat);

            float faceX = x + facing * (depthX * 0.5f + 0.06f);
            Greybox.DecoBox(parent, name + "_Door", new Vector3(faceX, 1.1f, z), new Vector3(0.12f, 2.2f, 1.2f), doorMat);
            for (int floor = 0; floor < 2; floor++)
            {
                float wy = 2.0f + floor * 2.8f;
                if (wy + 0.6f > height) continue;
                for (int k = -1; k <= 1; k += 2)
                {
                    float wz = z + k * (widthZ * 0.28f);
                    Greybox.DecoBox(parent, name + "_Win", new Vector3(faceX, wy, wz), new Vector3(0.12f, 1.1f, 0.9f), windowMat);
                }
            }
        }

        static void BuildHousePrefabs()
        {
            for (int i = 0; i < HouseSpecs.Length; i++)
            {
                HouseSpec spec = HouseSpecs[i];
                // 12-24 人间关写实化：人间民居/广场建筑改由 MortalHouseBuilder 生成半木构版本（Prefab 名与占地不变）
                if (spec.life) continue;
                GameObject root = Greybox.CreateRoot(spec.name);
                float widthZ = spec.plaza ? 14f : 10f;
                float depthX = spec.plaza ? 7f : 8f;
                float facing = spec.west ? 1f : -1f;
                HouseGeometry(root.transform, "Geometry", 0f, 0f, widthZ, depthX, spec.height, facing, spec.life);
                Greybox.SavePrefab(root, AssetPaths.CatResidential, spec.name);
            }
            MortalHouseBuilder.BuildAll();
        }

        // =====================================================================
        // 通用道具 Prefab
        // =====================================================================

        static void BuildPropPrefabs()
        {
            // 水井（12-24 人间写实化：石砌井台 + 木架 + 小坡顶 + 吊桶）
            GameObject well = Greybox.CreateRoot("Prop_Well");
            Transform wt = well.transform;
            Greybox.DecoCyl(wt, "Well", new Vector3(0f, 0.42f, 0f), 1.9f, 0.84f, MaterialLibrary.MortalStoneTrim);
            Greybox.DecoCyl(wt, "WellRim", new Vector3(0f, 0.88f, 0f), 2.02f, 0.14f, MaterialLibrary.MortalStoneTrim);
            Greybox.DecoCyl(wt, "WellWater", new Vector3(0f, 0.94f, 0f), 1.52f, 0.02f, MaterialLibrary.MudPuddle);
            Greybox.DecoBox(wt, "Post_L", new Vector3(-0.86f, 1.85f, 0f), new Vector3(0.16f, 2.0f, 0.16f), MaterialLibrary.MortalTimber);
            Greybox.DecoBox(wt, "Post_R", new Vector3(0.86f, 1.85f, 0f), new Vector3(0.16f, 2.0f, 0.16f), MaterialLibrary.MortalTimber);
            Greybox.DecoCyl(wt, "Axle", new Vector3(0f, 2.30f, 0f), 0.14f, 1.9f, MaterialLibrary.MortalTimber).transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            Greybox.DecoCyl(wt, "Rope", new Vector3(0.14f, 2.05f, 0f), 0.04f, 0.50f, MaterialLibrary.ClothLight);
            Greybox.DecoCyl(wt, "Bucket", new Vector3(0.14f, 1.68f, 0f), 0.34f, 0.36f, MaterialLibrary.WoodLight);
            Greybox.DecoBoxRot(wt, "Roof_L", new Vector3(-0.42f, 2.92f, 0f), new Vector3(0.92f, 0.08f, 2.3f), new Vector3(0f, 0f, 32f), MaterialLibrary.RoofMortal);
            Greybox.DecoBoxRot(wt, "Roof_R", new Vector3(0.42f, 2.92f, 0f), new Vector3(0.92f, 0.08f, 2.3f), new Vector3(0f, 0f, -32f), MaterialLibrary.RoofMortal);
            Greybox.DecoBox(wt, "RoofRidge", new Vector3(0f, 3.18f, 0f), new Vector3(0.18f, 0.12f, 2.34f), MaterialLibrary.MortalTimber);
            Greybox.SavePrefab(well, AssetPaths.CatResidential, "Prop_Well");

            // 摊位（红 / 浅色遮阳棚；12-24：木柱 + 柜台 + 斜棚 + 货物）
            BuildStall("Prop_Stall_Red", MaterialLibrary.ClothRed);
            BuildStall("Prop_Stall_Cloth", MaterialLibrary.ClothLight);

            // 告示牌（12-24：双立柱 + 木牌 + 小坡顶 + 告示纸）
            GameObject notice = Greybox.CreateRoot("Prop_NoticeBoard");
            Transform nt = notice.transform;
            Greybox.DecoBox(nt, "Post_L", new Vector3(-0.80f, 1.05f, 0f), new Vector3(0.12f, 2.1f, 0.12f), MaterialLibrary.MortalTimber);
            Greybox.DecoBox(nt, "Post_R", new Vector3(0.80f, 1.05f, 0f), new Vector3(0.12f, 2.1f, 0.12f), MaterialLibrary.MortalTimber);
            Greybox.DecoBox(nt, "Board", new Vector3(0f, 1.48f, 0f), new Vector3(0.09f, 1.15f, 1.70f), MaterialLibrary.WoodLight);
            Greybox.DecoBoxRot(nt, "Roof_L", new Vector3(-0.26f, 2.34f, 0f), new Vector3(0.62f, 0.07f, 2.02f), new Vector3(0f, 0f, 28f), MaterialLibrary.RoofMortal);
            Greybox.DecoBoxRot(nt, "Roof_R", new Vector3(0.26f, 2.34f, 0f), new Vector3(0.62f, 0.07f, 2.02f), new Vector3(0f, 0f, -28f), MaterialLibrary.RoofMortal);
            Greybox.DecoBox(nt, "Paper_1", new Vector3(0.06f, 1.56f, -0.34f), new Vector3(0.02f, 0.56f, 0.42f), MaterialLibrary.ClothLight);
            Greybox.DecoBox(nt, "Paper_2", new Vector3(0.06f, 1.46f, 0.30f), new Vector3(0.02f, 0.46f, 0.36f), MaterialLibrary.ClothLight);
            Greybox.SavePrefab(notice, AssetPaths.CatResidential, "Prop_NoticeBoard");

            // 残破的圣女像
            GameObject statue = Greybox.CreateRoot("Prop_Statue_BrokenSaint");
            Greybox.Box(statue.transform, "Pedestal", new Vector3(0f, 0.6f, 0f), new Vector3(1.3f, 1.2f, 1.3f), MaterialLibrary.WallHellStone);
            Greybox.DecoCyl(statue.transform, "Torso", new Vector3(0f, 1.9f, 0f), 0.7f, 1.4f, MaterialLibrary.WallHellStone);
            GameObject head = Greybox.DecoSphere(statue.transform, "Head", new Vector3(0.15f, 2.75f, 0.1f), new Vector3(0.5f, 0.5f, 0.5f), MaterialLibrary.WallHellStone);
            head.transform.rotation = Quaternion.Euler(35f, 0f, 25f);
            Greybox.DecoBox(statue.transform, "Debris", new Vector3(1f, 0.12f, 0.8f), new Vector3(0.6f, 0.24f, 0.5f), MaterialLibrary.WallHellStone);
            Greybox.SavePrefab(statue, AssetPaths.CatResidential, "Prop_Statue_BrokenSaint");

            // 晾衣绳
            GameObject laundry = Greybox.CreateRoot("Prop_LaundryLine");
            Transform lt = laundry.transform;
            Greybox.DecoBox(lt, "Post_L", new Vector3(-4f, 2.3f, 0f), new Vector3(0.12f, 4.6f, 0.12f), MaterialLibrary.MortalTimber);
            Greybox.DecoBox(lt, "Post_R", new Vector3(4f, 2.3f, 0f), new Vector3(0.12f, 4.6f, 0.12f), MaterialLibrary.MortalTimber);
            Greybox.DecoBox(lt, "Line", new Vector3(0f, 4.5f, 0f), new Vector3(8f, 0.05f, 0.05f), MaterialLibrary.ClothLight);
            Greybox.DecoBox(lt, "Cloth_1", new Vector3(-1.5f, 3.95f, 0f), new Vector3(0.9f, 1.1f, 0.06f), MaterialLibrary.ClothLight);
            Greybox.DecoBox(lt, "Cloth_2", new Vector3(1.2f, 3.98f, 0f), new Vector3(0.8f, 1.0f, 0.06f), MaterialLibrary.ClothRed);
            Greybox.DecoBox(lt, "Cloth_3", new Vector3(0.1f, 4.02f, 0f), new Vector3(0.7f, 0.9f, 0.06f), MaterialLibrary.ClothLight);
            Greybox.SavePrefab(laundry, AssetPaths.CatResidential, "Prop_LaundryLine");

            // 泥水洼
            GameObject mud = Greybox.CreateRoot("Prop_MudPuddle");
            Greybox.DecoBox(mud.transform, "Puddle", new Vector3(0f, 0.02f, 0f), new Vector3(2.4f, 0.04f, 1.5f), MaterialLibrary.MudPuddle);
            Greybox.SavePrefab(mud, AssetPaths.CatResidential, "Prop_MudPuddle");

            // 灰烬堆
            GameObject ash = Greybox.CreateRoot("Prop_AshPile");
            Greybox.Sph(ash.transform, "Pile", new Vector3(0f, 0.18f, 0f), new Vector3(2.6f, 0.55f, 2.2f), MaterialLibrary.Ash, false);
            Greybox.SavePrefab(ash, AssetPaths.CatResidential, "Prop_AshPile");

            // 火盆（旧教堂 Boss 场地）
            GameObject brazier = Greybox.CreateRoot("Prop_Brazier");
            Greybox.DecoCyl(brazier.transform, "Base", new Vector3(0f, 0.6f, 0f), 0.5f, 1.2f, MaterialLibrary.ChurchStoneHell);
            Greybox.DecoSphere(brazier.transform, "Flame", new Vector3(0f, 1.35f, 0f), new Vector3(0.5f, 0.8f, 0.5f), MaterialLibrary.FireEmissive);
            Greybox.SavePrefab(brazier, AssetPaths.CatOldChurch, "Prop_Brazier");

            // 旧教堂立柱
            GameObject colChurch = Greybox.CreateRoot("Column_Church");
            Greybox.Cyl(colChurch.transform, "Shaft", new Vector3(0f, 7f, 0f), 1.1f, 14f, MaterialLibrary.ChurchStoneHell);
            Greybox.SavePrefab(colChurch, AssetPaths.CatOldChurch, "Column_Church");

            // 旧教堂长椅
            GameObject pew = Greybox.CreateRoot("Pew_Wood");
            Greybox.Box(pew.transform, "Seat", new Vector3(0f, 0.25f, 0f), new Vector3(2.4f, 0.5f, 0.6f), MaterialLibrary.WoodDark);
            Greybox.SavePrefab(pew, AssetPaths.CatOldChurch, "Pew_Wood");

            // 新大教堂立柱（12-24 15:3x 改为哥特束柱：柱础 + 中心柱身 + 4 根附柱 + 柱头 + 柱顶石，高约 11m 到起拱线）
            GameObject colCathedral = Greybox.CreateRoot("Column_Cathedral");
            Transform cct = colCathedral.transform;
            Material cInt = MaterialLibrary.CathedralInteriorStone;
            Material cTrim = MaterialLibrary.CathedralWarmTrim;
            Greybox.Cyl(cct, "Plinth", new Vector3(0f, 0.30f, 0f), 1.76f, 0.60f, cTrim);
            Greybox.DecoCyl(cct, "BaseRing", new Vector3(0f, 0.72f, 0f), 1.50f, 0.26f, cTrim);
            Greybox.DecoCyl(cct, "Shaft", new Vector3(0f, 5.55f, 0f), 0.98f, 9.60f, cInt);
            Greybox.DecoCyl(cct, "ShaftCol_N", new Vector3(0f, 5.55f, 0.52f), 0.30f, 9.45f, cTrim);
            Greybox.DecoCyl(cct, "ShaftCol_S", new Vector3(0f, 5.55f, -0.52f), 0.30f, 9.45f, cTrim);
            Greybox.DecoCyl(cct, "ShaftCol_E", new Vector3(0.52f, 5.55f, 0f), 0.30f, 9.45f, cTrim);
            Greybox.DecoCyl(cct, "ShaftCol_W", new Vector3(-0.52f, 5.55f, 0f), 0.30f, 9.45f, cTrim);
            Greybox.DecoCyl(cct, "CapitalNeck", new Vector3(0f, 10.30f, 0f), 1.22f, 0.22f, cTrim);
            Greybox.DecoCyl(cct, "Capital", new Vector3(0f, 10.56f, 0f), 1.46f, 0.34f, cTrim);
            Greybox.DecoBox(cct, "Abacus", new Vector3(0f, 10.84f, 0f), new Vector3(1.52f, 0.26f, 1.52f), cTrim);
            Greybox.SavePrefab(colCathedral, AssetPaths.CatNewCathedral, "Column_Cathedral");

            // 新大教堂长椅（12-24 15:3x 改为橡木长椅：座板 + 靠背 + 靠背压条 + 两端板 + 踏脚）
            GameObject pewCathedral = Greybox.CreateRoot("Pew_Cathedral");
            Transform pct = pewCathedral.transform;
            Material pWood = MaterialLibrary.CathedralWood;
            Greybox.Box(pct, "Seat", new Vector3(0f, 0.46f, 0f), new Vector3(3.6f, 0.12f, 0.64f), pWood);
            Greybox.DecoBox(pct, "Back", new Vector3(0f, 0.92f, -0.32f), new Vector3(3.6f, 0.92f, 0.10f), pWood);
            Greybox.DecoBox(pct, "BackCap", new Vector3(0f, 1.40f, -0.32f), new Vector3(3.7f, 0.10f, 0.16f), pWood);
            Greybox.DecoBox(pct, "End_L", new Vector3(-1.78f, 0.70f, -0.08f), new Vector3(0.10f, 1.40f, 0.78f), pWood);
            Greybox.DecoBox(pct, "End_R", new Vector3(1.78f, 0.70f, -0.08f), new Vector3(0.10f, 1.40f, 0.78f), pWood);
            Greybox.DecoBox(pct, "Kneeler", new Vector3(0f, 0.12f, 0.48f), new Vector3(3.5f, 0.12f, 0.22f), pWood);
            Greybox.SavePrefab(pewCathedral, AssetPaths.CatNewCathedral, "Pew_Cathedral");

            // 天界：阶梯柱
            GameObject stairPillar = Greybox.CreateRoot("StairPillar");
            Greybox.Cyl(stairPillar.transform, "Shaft", new Vector3(0f, 3.5f, 0f), 1.2f, 7f, MaterialLibrary.CelestialMarble);
            Greybox.DecoSphere(stairPillar.transform, "Cap", new Vector3(0f, 7.2f, 0f), Vector3.one * 0.7f, MaterialLibrary.CelestialGold);
            Greybox.SavePrefab(stairPillar, AssetPaths.CatCelestial, "StairPillar");

            // 天界：回廊柱
            GameObject corridorColumn = Greybox.CreateRoot("CorridorColumn");
            Greybox.Cyl(corridorColumn.transform, "Shaft", new Vector3(0f, 5.5f, 0f), 1.3f, 11f, MaterialLibrary.CelestialMarble);
            Greybox.DecoCyl(corridorColumn.transform, "Base", new Vector3(0f, 0.15f, 0f), 1.9f, 0.3f, MaterialLibrary.CelestialGold);
            Greybox.SavePrefab(corridorColumn, AssetPaths.CatCelestial, "CorridorColumn");

            // 天界：审判庭柱
            GameObject hallColumn = Greybox.CreateRoot("HallColumn");
            Greybox.Cyl(hallColumn.transform, "Shaft", new Vector3(0f, 6f, 0f), 1.4f, 12f, MaterialLibrary.CelestialMarble);
            Greybox.DecoCyl(hallColumn.transform, "Base", new Vector3(0f, 0.25f, 0f), 2f, 0.4f, MaterialLibrary.CelestialGold);
            Greybox.SavePrefab(hallColumn, AssetPaths.CatCelestial, "HallColumn");

            // 天界：天使像
            GameObject angelStatue = Greybox.CreateRoot("AngelStatue");
            Greybox.Box(angelStatue.transform, "Pedestal", new Vector3(0f, 0.8f, 0f), new Vector3(1.6f, 1.6f, 1.6f), MaterialLibrary.CelestialMarbleDark);
            Greybox.DecoCyl(angelStatue.transform, "Body", new Vector3(0f, 3.2f, 0f), 1.1f, 3.2f, MaterialLibrary.CelestialAngel);
            Greybox.DecoSphere(angelStatue.transform, "Head", new Vector3(0f, 5.2f, 0f), Vector3.one * 0.7f, MaterialLibrary.CelestialAngel);
            GameObject wingL = Greybox.DecoBox(angelStatue.transform, "WingL", new Vector3(-0.8f, 4.2f, 0f), new Vector3(0.15f, 2.6f, 1.3f), MaterialLibrary.CelestialAngel);
            wingL.transform.rotation = Quaternion.Euler(0f, 0f, 22f);
            GameObject wingR = Greybox.DecoBox(angelStatue.transform, "WingR", new Vector3(0.8f, 4.2f, 0f), new Vector3(0.15f, 2.6f, 1.3f), MaterialLibrary.CelestialAngel);
            wingR.transform.rotation = Quaternion.Euler(0f, 0f, -22f);
            GameObject statueHalo = Greybox.DecoCyl(angelStatue.transform, "Halo", new Vector3(0f, 5.85f, 0f), 1.1f, 0.08f, MaterialLibrary.CelestialGold);
            statueHalo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            Greybox.SavePrefab(angelStatue, AssetPaths.CatCelestial, "AngelStatue");

            // 天界：天平（单座）
            GameObject scale = Greybox.CreateRoot("Scale_Celestial");
            Greybox.Box(scale.transform, "Base", new Vector3(0f, 0.2f, 0f), new Vector3(2f, 0.4f, 2f), MaterialLibrary.CelestialMarbleDark);
            Greybox.Cyl(scale.transform, "Pillar", new Vector3(0f, 3.2f, 0f), 0.4f, 6f, MaterialLibrary.CelestialGold);
            Greybox.DecoBox(scale.transform, "Beam", new Vector3(0f, 6.15f, 0f), new Vector3(6f, 0.25f, 0.3f), MaterialLibrary.CelestialGold);
            for (int p = -1; p <= 1; p += 2)
            {
                Greybox.DecoCyl(scale.transform, "Rod_" + p, new Vector3(p * 2.6f, 5.3f, 0f), 0.06f, 1.6f, MaterialLibrary.CelestialGold);
                Greybox.DecoCyl(scale.transform, "Pan_" + p, new Vector3(p * 2.6f, 4.45f, 0f), 1.8f, 0.15f, MaterialLibrary.CelestialGold);
            }
            Greybox.SavePrefab(scale, AssetPaths.CatCelestial, "Scale_Celestial");

            // 天界：空王座
            GameObject throne = Greybox.CreateRoot("Throne_Empty");
            Greybox.Box(throne.transform, "Step_1", new Vector3(0f, 0.15f, -0.6f), new Vector3(12f, 0.3f, 5f), MaterialLibrary.CelestialMarble);
            Greybox.Box(throne.transform, "Step_2", new Vector3(0f, 0.45f, -0.1f), new Vector3(10f, 0.6f, 4f), MaterialLibrary.CelestialMarble);
            Greybox.Box(throne.transform, "Step_3", new Vector3(0f, 0.9f, 0.4f), new Vector3(8f, 0.9f, 3f), MaterialLibrary.CelestialMarble);
            Greybox.Box(throne.transform, "Back", new Vector3(0f, 4.5f, 2.4f), new Vector3(5f, 9f, 0.8f), MaterialLibrary.CelestialMarble);
            Greybox.Box(throne.transform, "Seat", new Vector3(0f, 1.9f, 0f), new Vector3(5f, 1.2f, 3f), MaterialLibrary.CelestialMarble);
            Greybox.Box(throne.transform, "Armrest_L", new Vector3(-2.5f, 2.4f, 0f), new Vector3(0.7f, 2.4f, 3f), MaterialLibrary.CelestialMarble);
            Greybox.Box(throne.transform, "Armrest_R", new Vector3(2.5f, 2.4f, 0f), new Vector3(0.7f, 2.4f, 3f), MaterialLibrary.CelestialMarble);
            Greybox.DecoBox(throne.transform, "GoldTrim_Top", new Vector3(0f, 9.05f, 2.4f), new Vector3(5.4f, 0.25f, 1.0f), MaterialLibrary.CelestialGold);
            Greybox.DecoBox(throne.transform, "GoldTrim_Seat", new Vector3(0f, 2.55f, 0f), new Vector3(5.2f, 0.15f, 3.2f), MaterialLibrary.CelestialGold);
            Greybox.Marker(throne.transform, "Marker_空王座_主不回应", new Vector3(0f, 1.6f, 0f));
            Greybox.SavePrefab(throne, AssetPaths.CatCelestial, "Throne_Empty");

            // 地狱：亡魂处的墙边锁链
            GameObject soulChains = Greybox.CreateRoot("SoulChains");
            GameObject c1 = Greybox.Cyl(soulChains.transform, "Chain_1", new Vector3(0f, 1.6f, 0.6f), 0.1f, 1.6f, MaterialLibrary.WallHellDark, false, false);
            c1.transform.rotation = Quaternion.Euler(0f, 0f, 70f);
            GameObject c2 = Greybox.Cyl(soulChains.transform, "Chain_2", new Vector3(0f, 1.2f, -0.6f), 0.1f, 1.6f, MaterialLibrary.WallHellDark, false, false);
            c2.transform.rotation = Quaternion.Euler(0f, 0f, 110f);
            Greybox.SavePrefab(soulChains, AssetPaths.CatOldChurch, "SoulChains");
        }

        static void BuildStall(string name, Material awningMat)
        {
            GameObject stall = Greybox.CreateRoot(name);
            Transform t = stall.transform;
            Material wood = MaterialLibrary.WoodLight;
            Material timber = MaterialLibrary.MortalTimber;

            // 四根木柱
            Greybox.DecoBox(t, "Post_FL", new Vector3(-0.98f, 1.25f, -0.55f), new Vector3(0.10f, 2.50f, 0.10f), timber);
            Greybox.DecoBox(t, "Post_FR", new Vector3(0.98f, 1.25f, -0.55f), new Vector3(0.10f, 2.50f, 0.10f), timber);
            Greybox.DecoBox(t, "Post_BL", new Vector3(-0.98f, 1.25f, 0.55f), new Vector3(0.10f, 2.50f, 0.10f), timber);
            Greybox.DecoBox(t, "Post_BR", new Vector3(0.98f, 1.25f, 0.55f), new Vector3(0.10f, 2.50f, 0.10f), timber);
            // 柜台：台面 + 前挡板 + 后板
            Greybox.DecoBox(t, "Table", new Vector3(0f, 0.88f, 0.05f), new Vector3(2.10f, 0.10f, 0.96f), wood);
            Greybox.DecoBox(t, "CounterFront", new Vector3(0f, 0.46f, 0.50f), new Vector3(2.00f, 0.74f, 0.08f), timber);
            Greybox.DecoBox(t, "CounterBack", new Vector3(0f, 0.46f, -0.42f), new Vector3(2.00f, 0.74f, 0.06f), wood);
            // 斜棚 + 垂帘
            Greybox.DecoBoxRot(t, "Awning", new Vector3(0f, 2.52f, 0.04f), new Vector3(2.50f, 0.08f, 1.56f), new Vector3(10f, 0f, 0f), awningMat);
            Greybox.DecoBox(t, "AwningValance", new Vector3(0f, 2.28f, 0.78f), new Vector3(2.50f, 0.26f, 0.05f), awningMat);
            // 货物
            Greybox.DecoSphere(t, "Goods_1", new Vector3(-0.56f, 1.00f, 0.10f), new Vector3(0.42f, 0.22f, 0.36f), wood);
            Greybox.DecoSphere(t, "Goods_2", new Vector3(0.12f, 0.99f, 0.16f), new Vector3(0.38f, 0.20f, 0.34f), wood);
            Greybox.DecoBox(t, "Goods_3", new Vector3(0.66f, 1.02f, 0.06f), new Vector3(0.24f, 0.24f, 0.50f), MaterialLibrary.ClothLight);
            Greybox.SavePrefab(stall, AssetPaths.CatResidential, name);
        }

        // =====================================================================
        // VFX Prefab
        // =====================================================================

        static void BuildVfxPrefabs()
        {
            GameObject fire = Greybox.CreateRoot("FX_PyreFire");
            Greybox.Particles(fire.transform, "Particles", Vector3.zero, MaterialLibrary.FxFire, new Color(1f, 0.50f, 0.16f), 38f, 0.9f, 0.22f, 0.6f, 0.3f, 1.0f, 1.1f, ParticleSystemShapeType.Sphere, default(Vector3), -0.5f);
            Greybox.SavePrefab(fire, AssetPaths.CatVFX, "FX_PyreFire");

            GameObject embers = Greybox.CreateRoot("FX_Embers");
            Greybox.Particles(embers.transform, "Particles", Vector3.zero, MaterialLibrary.FxEmbers, new Color(1f, 0.60f, 0.22f), 24f, 4.5f, 0.04f, 0.1f, 0.5f, 1.7f, 7f, ParticleSystemShapeType.Sphere, default(Vector3), -0.03f);
            Greybox.SavePrefab(embers, AssetPaths.CatVFX, "FX_Embers");

            GameObject ash = Greybox.CreateRoot("FX_Ash");
            Greybox.Particles(ash.transform, "Particles", Vector3.zero, MaterialLibrary.FxAsh, new Color(0.72f, 0.64f, 0.56f, 0.85f), 30f, 9f, 0.04f, 0.1f, 0.1f, 0.5f, 0f, ParticleSystemShapeType.Box, new Vector3(34f, 2f, 34f), 0.05f);
            Greybox.SavePrefab(ash, AssetPaths.CatVFX, "FX_Ash");

            GameObject coldAsh = Greybox.CreateRoot("FX_ColdAsh");
            Greybox.Particles(coldAsh.transform, "Particles", Vector3.zero, MaterialLibrary.FxAsh, new Color(0.7f, 0.68f, 0.64f, 0.6f), 12f, 10f, 0.04f, 0.1f, 0.05f, 0.3f, 0f, ParticleSystemShapeType.Box, new Vector3(34f, 2f, 34f), 0.04f);
            Greybox.SavePrefab(coldAsh, AssetPaths.CatVFX, "FX_ColdAsh");

            GameObject churchDust = Greybox.CreateRoot("FX_ChurchDust");
            Greybox.Particles(churchDust.transform, "Particles", Vector3.zero, MaterialLibrary.FxAsh, new Color(0.7f, 0.6f, 0.5f, 0.55f), 14f, 9f, 0.04f, 0.1f, 0.05f, 0.3f, 0f, ParticleSystemShapeType.Box, new Vector3(16f, 2f, 30f), 0.04f);
            Greybox.SavePrefab(churchDust, AssetPaths.CatVFX, "FX_ChurchDust");

            GameObject motes = Greybox.CreateRoot("FX_LightMotes");
            Greybox.Particles(motes.transform, "Particles", Vector3.zero, MaterialLibrary.FxLightMotes, new Color(1f, 0.97f, 0.85f), 18f, 8f, 0.05f, 0.14f, 0.05f, 0.3f, 0f, ParticleSystemShapeType.Box, new Vector3(16f, 6f, 100f), -0.01f);
            Greybox.SavePrefab(motes, AssetPaths.CatVFX, "FX_LightMotes");
        }

        // =====================================================================
        // 系统 Prefab：玩家 / HUD
        // =====================================================================

        static void BuildSystemPrefabs()
        {
            // Player
            GameObject player = Greybox.CreateRoot("Player");
            player.tag = "Player";
            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.35f;
            cc.slopeLimit = 45f;
            BuildSaintVisual(player.transform);
            player.AddComponent<ThirdPersonController>();
            Greybox.SavePrefab(player, AssetPaths.CatCharacters, "Player");

            // HUD
            GameObject hud = Greybox.CreateRoot("HUD");
            hud.AddComponent<GameHud>();
            Greybox.SavePrefab(hud, AssetPaths.CatUI, "HUD");
        }

        /// <summary>黑圣女模型脚底相对根节点的偏移（单位 m，VRM 根在脚踝上方，脚底 y≈-0.085）。</summary>
        const float SaintFeetOffsetY = 0.085f;

        /// <summary>
        /// 把黑圣女 VRM 1.0 角色模型作为嵌套 Prefab 挂到 Player 根下，替代原灰盒胶囊 + 球头。
        /// 模型面朝 +Z（与 ThirdPersonController 的移动朝向一致）、缩放 1；根节点带 Vrm10Instance + Animator，
        /// 自动眨眼组件必须挂在该根节点上。
        /// </summary>
        static GameObject BuildSaintVisual(Transform parent)
        {
            GameObject vrm = AssetDatabase.LoadAssetAtPath<GameObject>(AssetPaths.SaintCharacterVrm);
            if (vrm == null)
            {
                Debug.LogError("[SceneDesign] 找不到黑圣女模型：" + AssetPaths.SaintCharacterVrm);
                return null;
            }
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(vrm);
            visual.name = "Visual";
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = new Vector3(0f, SaintFeetOffsetY, 0f);
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one;
            visual.AddComponent<Unity自动眨眼>();
            return visual;
        }

        // =====================================================================
        // 敌人占位 Prefab（小怪 / 精英）：只标位置与可读外观，不含 AI / 战斗
        // =====================================================================

        class EnemySpec
        {
            public string prefabName;
            public EnemyTier tier;
            public string title;
        }

        static readonly EnemySpec[] EnemySpecs =
        {
            new EnemySpec { prefabName = "Mob_HellHusk", tier = EnemyTier.Mob, title = "焦骸（小怪）" },
            new EnemySpec { prefabName = "Mob_AshCrawler", tier = EnemyTier.Mob, title = "灰烬爬行体（小怪）" },
            new EnemySpec { prefabName = "Elite_HellWarden", tier = EnemyTier.Elite, title = "地狱狱卒（精英）" },
            new EnemySpec { prefabName = "Elite_FlamePriest", tier = EnemyTier.Elite, title = "焚火祭司（精英）" },
        };

        static void BuildEnemyPrefabs()
        {
            for (int i = 0; i < EnemySpecs.Length; i++)
            {
                EnemySpec spec = EnemySpecs[i];
                GameObject root = Greybox.CreateRoot(spec.prefabName);
                Transform t = root.transform;

                if (spec.prefabName == "Mob_HellHusk") BuildHellHusk(t);
                else if (spec.prefabName == "Mob_AshCrawler") BuildAshCrawler(t);
                else if (spec.prefabName == "Elite_HellWarden") BuildHellWarden(t);
                else BuildFlamePriest(t);

                EnemyPlaceholder ep = root.AddComponent<EnemyPlaceholder>();
                ep.tier = spec.tier;
                ep.title = spec.title;
                Greybox.SavePrefab(root, AssetPaths.CatEnemies, spec.prefabName);
            }
        }

        /// <summary>占位标识：脚下细环（标示占位半径）+ 头顶菱形标记。纯装饰无碰撞。</summary>
        static void EnemyMark(Transform t, float ringDiameter, float markerY, float markerSize, Material ringMat, Material markerMat)
        {
            Greybox.DecoCyl(t, "Ring", new Vector3(0f, 0.02f, 0f), ringDiameter, 0.03f, ringMat);
            Greybox.DecoBoxRot(t, "Marker", new Vector3(0f, markerY, 0f), Vector3.one * markerSize, new Vector3(45f, 45f, 0f), markerMat);
        }

        /// <summary>小怪·焦骸：瘦削前倾的炭化人形（约 1.8m）。</summary>
        static void BuildHellHusk(Transform t)
        {
            Material body = MaterialLibrary.MobHusk;
            Material accent = MaterialLibrary.EnemyAccent;
            Greybox.DecoBox(t, "Leg_L", new Vector3(-0.2f, 0.42f, 0f), new Vector3(0.22f, 0.84f, 0.26f), body);
            Greybox.DecoBox(t, "Leg_R", new Vector3(0.2f, 0.42f, 0f), new Vector3(0.22f, 0.84f, 0.26f), body);
            Greybox.DecoBoxRot(t, "Torso", new Vector3(0f, 1.15f, 0.05f), new Vector3(0.62f, 0.78f, 0.4f), new Vector3(12f, 0f, 0f), body);
            Greybox.DecoSphere(t, "Head", new Vector3(0f, 1.66f, 0.16f), Vector3.one * 0.4f, body);
            Greybox.DecoBoxRot(t, "Arm_L", new Vector3(-0.42f, 1.12f, 0.18f), new Vector3(0.18f, 0.8f, 0.22f), new Vector3(28f, 0f, -10f), body);
            Greybox.DecoBoxRot(t, "Arm_R", new Vector3(0.42f, 1.12f, 0.2f), new Vector3(0.18f, 0.8f, 0.22f), new Vector3(34f, 0f, 10f), body);
            Greybox.DecoBox(t, "Eye_L", new Vector3(-0.09f, 1.7f, 0.33f), new Vector3(0.07f, 0.05f, 0.05f), accent);
            Greybox.DecoBox(t, "Eye_R", new Vector3(0.09f, 1.7f, 0.33f), new Vector3(0.07f, 0.05f, 0.05f), accent);
            EnemyMark(t, 1.5f, 2.35f, 0.2f, MaterialLibrary.EnemyRingMob, accent);
        }

        /// <summary>小怪·灰烬爬行体：低矮四足，背部燃着余烬（约 1.5m 长）。</summary>
        static void BuildAshCrawler(Transform t)
        {
            Material body = MaterialLibrary.MobAsh;
            Material accent = MaterialLibrary.EnemyAccent;
            Greybox.DecoBox(t, "Body", new Vector3(0f, 0.62f, 0f), new Vector3(0.82f, 0.48f, 1.35f), body);
            Greybox.DecoBox(t, "Head", new Vector3(0f, 0.72f, 0.82f), new Vector3(0.54f, 0.4f, 0.5f), body);
            Greybox.DecoBox(t, "Jaw", new Vector3(0f, 0.5f, 0.95f), new Vector3(0.4f, 0.14f, 0.3f), body);
            Greybox.DecoBox(t, "Leg_FL", new Vector3(-0.5f, 0.28f, 0.48f), new Vector3(0.16f, 0.56f, 0.2f), body);
            Greybox.DecoBox(t, "Leg_FR", new Vector3(0.5f, 0.28f, 0.48f), new Vector3(0.16f, 0.56f, 0.2f), body);
            Greybox.DecoBox(t, "Leg_BL", new Vector3(-0.5f, 0.28f, -0.48f), new Vector3(0.16f, 0.56f, 0.2f), body);
            Greybox.DecoBox(t, "Leg_BR", new Vector3(0.5f, 0.28f, -0.48f), new Vector3(0.16f, 0.56f, 0.2f), body);
            Greybox.DecoBoxRot(t, "Spine_1", new Vector3(0f, 0.96f, 0.28f), new Vector3(0.1f, 0.36f, 0.1f), new Vector3(0f, 0f, 45f), accent);
            Greybox.DecoBoxRot(t, "Spine_2", new Vector3(0f, 1.0f, -0.08f), new Vector3(0.1f, 0.44f, 0.1f), new Vector3(0f, 0f, 45f), accent);
            Greybox.DecoBoxRot(t, "Spine_3", new Vector3(0f, 0.94f, -0.42f), new Vector3(0.1f, 0.32f, 0.1f), new Vector3(0f, 0f, 45f), accent);
            Greybox.DecoBox(t, "Eye_L", new Vector3(-0.15f, 0.78f, 1.08f), new Vector3(0.07f, 0.05f, 0.05f), accent);
            Greybox.DecoBox(t, "Eye_R", new Vector3(0.15f, 0.78f, 1.08f), new Vector3(0.07f, 0.05f, 0.05f), accent);
            EnemyMark(t, 1.9f, 1.75f, 0.2f, MaterialLibrary.EnemyRingMob, accent);
        }

        /// <summary>精英·地狱狱卒：重甲巨躯，持长戟（约 3.4m）。</summary>
        static void BuildHellWarden(Transform t)
        {
            Material iron = MaterialLibrary.EliteWarden;
            Material accent = MaterialLibrary.EnemyEliteAccent;
            Material wood = MaterialLibrary.WoodDark;
            Greybox.DecoBox(t, "Leg_L", new Vector3(-0.38f, 0.85f, 0f), new Vector3(0.4f, 1.7f, 0.46f), iron);
            Greybox.DecoBox(t, "Leg_R", new Vector3(0.38f, 0.85f, 0f), new Vector3(0.4f, 1.7f, 0.46f), iron);
            Greybox.DecoBox(t, "Torso", new Vector3(0f, 2.2f, 0f), new Vector3(1.25f, 1.2f, 0.8f), iron);
            Greybox.DecoBox(t, "Belt", new Vector3(0f, 1.62f, 0f), new Vector3(1.35f, 0.18f, 0.9f), accent);
            Greybox.DecoBox(t, "Pauldron_L", new Vector3(-0.92f, 2.72f, 0f), new Vector3(0.6f, 0.44f, 1.0f), iron);
            Greybox.DecoBox(t, "Pauldron_R", new Vector3(0.92f, 2.72f, 0f), new Vector3(0.6f, 0.44f, 1.0f), iron);
            Greybox.DecoBox(t, "Arm_L", new Vector3(-0.96f, 1.95f, 0.12f), new Vector3(0.32f, 1.15f, 0.36f), iron);
            Greybox.DecoBox(t, "Arm_R", new Vector3(0.96f, 1.95f, 0.12f), new Vector3(0.32f, 1.15f, 0.36f), iron);
            Greybox.DecoSphere(t, "Helm", new Vector3(0f, 3.1f, 0f), new Vector3(0.6f, 0.62f, 0.6f), iron);
            Greybox.DecoBox(t, "Visor", new Vector3(0f, 3.1f, 0.28f), new Vector3(0.4f, 0.1f, 0.08f), accent);
            Greybox.DecoBox(t, "Horn_L", new Vector3(-0.32f, 3.35f, 0f), new Vector3(0.12f, 0.42f, 0.12f), accent);
            Greybox.DecoBox(t, "Horn_R", new Vector3(0.32f, 3.35f, 0f), new Vector3(0.12f, 0.42f, 0.12f), accent);
            Greybox.DecoCyl(t, "Halberd_Pole", new Vector3(1.38f, 1.95f, 0.28f), 0.1f, 3.9f, wood);
            Greybox.DecoBoxRot(t, "Halberd_Blade", new Vector3(1.38f, 3.45f, 0.28f), new Vector3(0.72f, 0.34f, 0.08f), new Vector3(0f, 0f, 28f), accent);
            EnemyMark(t, 4.6f, 4.25f, 0.42f, MaterialLibrary.EnemyRingElite, accent);
        }

        /// <summary>精英·焚火祭司：曳地长袍 + 兜帽 + 火冠 + 长杖（约 3.5m）。</summary>
        static void BuildFlamePriest(Transform t)
        {
            Material robe = MaterialLibrary.ElitePriest;
            Material accent = MaterialLibrary.EnemyEliteAccent;
            Material dark = MaterialLibrary.WindowHellDark;
            Material wood = MaterialLibrary.WoodDark;
            Greybox.DecoCyl(t, "Robe_Base", new Vector3(0f, 0.7f, 0f), 1.6f, 1.4f, robe);
            Greybox.DecoCyl(t, "Robe_Mid", new Vector3(0f, 1.75f, 0f), 1.28f, 1.1f, robe);
            Greybox.DecoCyl(t, "Robe_Chest", new Vector3(0f, 2.6f, 0f), 0.95f, 0.85f, robe);
            Greybox.DecoCyl(t, "Sash", new Vector3(0f, 1.38f, 0f), 1.62f, 0.14f, accent);
            Greybox.DecoCyl(t, "Collar", new Vector3(0f, 2.98f, 0f), 1.25f, 0.12f, accent);
            Greybox.DecoSphere(t, "Hood", new Vector3(0f, 3.24f, 0f), new Vector3(0.62f, 0.64f, 0.62f), robe);
            Greybox.DecoBox(t, "Face_Void", new Vector3(0f, 3.24f, 0.27f), new Vector3(0.3f, 0.36f, 0.1f), dark);
            Greybox.DecoBox(t, "Eye_L", new Vector3(-0.08f, 3.27f, 0.33f), new Vector3(0.07f, 0.06f, 0.04f), accent);
            Greybox.DecoBox(t, "Eye_R", new Vector3(0.08f, 3.27f, 0.33f), new Vector3(0.07f, 0.06f, 0.04f), accent);
            Greybox.DecoCyl(t, "Crown_Halo", new Vector3(0f, 3.72f, 0f), 1.3f, 0.08f, accent);
            Greybox.DecoCyl(t, "Staff_Pole", new Vector3(0.98f, 1.75f, 0.22f), 0.1f, 3.5f, wood);
            Greybox.DecoSphere(t, "Staff_Orb", new Vector3(0.98f, 3.58f, 0.22f), Vector3.one * 0.32f, accent);
            EnemyMark(t, 4.2f, 4.35f, 0.42f, MaterialLibrary.EnemyRingElite, accent);
        }

        // =====================================================================
        // 交互实体 Prefab（内容 Def + 视觉）
        // =====================================================================

        static void BuildInteractablePrefabs()
        {
            List<InteractableSpec> specs = InteractableCatalog.All();
            for (int i = 0; i < specs.Count; i++)
            {
                InteractableSpec s = specs[i];
                GameObject root = Greybox.CreateRoot(s.prefabName);
                Transform t = root.transform;

                if (s.visual == InteractableVisual.Cube)
                {
                    Greybox.DecoBox(t, "Visual", Vector3.zero, Vector3.one * s.size, s.bodyMat);
                    Greybox.DecoBox(t, "Marker", new Vector3(0f, 0.45f, 0f), Vector3.one * 0.12f, MaterialLibrary.InteractMarker);
                }
                else if (s.visual == InteractableVisual.Disc)
                {
                    Greybox.DecoCyl(t, "Visual", Vector3.zero, s.size * 1.6f, 0.16f, s.bodyMat);
                    Greybox.DecoBox(t, "Marker", new Vector3(0f, 0.45f, 0f), Vector3.one * 0.12f, MaterialLibrary.InteractMarker);
                }
                else
                {
                    BuildCharacterVisual(t, s);
                }

                SceneInteractable si = root.AddComponent<SceneInteractable>();
                si.def = DataAssetBuilder.LoadInteractable(s.id);
                Greybox.SavePrefab(root, AssetPaths.CatInteractables, s.prefabName);
            }
        }

        static void BuildCharacterVisual(Transform t, InteractableSpec s)
        {
            float h = s.size;
            Greybox.Prim(PrimitiveType.Cylinder, t, "Body", new Vector3(0f, h * 0.5f, 0f), new Vector3(0.9f, h * 0.5f, 0.9f), s.bodyMat, false, false);
            Greybox.Prim(PrimitiveType.Sphere, t, "Head", new Vector3(0f, h + 0.12f, 0f), new Vector3(0.52f, 0.52f, 0.52f), s.bodyMat, false, false);
            Greybox.DecoBoxRot(t, "Marker", new Vector3(0f, h + 0.9f, 0f), new Vector3(0.24f, 0.24f, 0.24f), new Vector3(45f, 45f, 0f), MaterialLibrary.InteractMarker);
            if (s.glow)
            {
                GameObject glowGo = new GameObject("Glow");
                glowGo.transform.SetParent(t, false);
                glowGo.transform.localPosition = new Vector3(0f, h + 0.6f, 0f);
                Light l = glowGo.AddComponent<Light>();
                l.type = LightType.Point;
                l.color = new Color(1f, 0.85f, 0.55f);
                l.intensity = 1.6f;
                l.range = 9f;
                l.shadows = LightShadows.None;
            }
            if (s.angelParts)
            {
                GameObject halo = Greybox.DecoCyl(t, "Halo", new Vector3(0f, 3.5f, -0.9f), 2.8f, 0.08f, MaterialLibrary.CelestialGold);
                halo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                GameObject wingL = Greybox.DecoBox(t, "Wing_L", new Vector3(-1.4f, 2.2f, -0.4f), new Vector3(0.2f, 3.6f, 1.8f), MaterialLibrary.CelestialAngel);
                wingL.transform.rotation = Quaternion.Euler(0f, 0f, 20f);
                GameObject wingR = Greybox.DecoBox(t, "Wing_R", new Vector3(1.4f, 2.2f, -0.4f), new Vector3(0.2f, 3.6f, 1.8f), MaterialLibrary.CelestialAngel);
                wingR.transform.rotation = Quaternion.Euler(0f, 0f, -20f);
            }
        }

        // =====================================================================
        // 传送门 Prefab（视觉 + 触发器 + 目标关卡数据）
        // =====================================================================

        static void BuildPortalPrefabs()
        {
            // 地狱 → 人间
            GameObject hellPortal = Greybox.CreateRoot("Portal_HellToMortal");
            Transform hp = hellPortal.transform;
            Greybox.DecoCyl(hp, "Pillar_L", new Vector3(-2.2f, 2f, 0f), 0.5f, 4f, MaterialLibrary.PortalGlow);
            Greybox.DecoCyl(hp, "Pillar_R", new Vector3(2.2f, 2f, 0f), 0.5f, 4f, MaterialLibrary.PortalGlow);
            Greybox.DecoBox(hp, "Top", new Vector3(0f, 4.2f, 0f), new Vector3(5f, 0.5f, 0.5f), MaterialLibrary.PortalGlow);
            Greybox.DecoBox(hp, "Glow", new Vector3(0f, 1.9f, 0f), new Vector3(3.4f, 3.6f, 0.1f), MaterialLibrary.PortalGlow);
            BoxCollider hc = hellPortal.AddComponent<BoxCollider>();
            hc.isTrigger = true;
            hc.center = new Vector3(0f, 1.5f, 0f);
            hc.size = new Vector3(5f, 3f, 1.6f);
            PortalTrigger hpt = hellPortal.AddComponent<PortalTrigger>();
            hpt.targetLevel = DataAssetBuilder.LoadLevel("02_Mortal");
            hpt.requiredFlag = FlagIds.BossGuardian;
            hpt.lockedHint = "传送门尚未开启。请回到教堂中殿，靠近守火者按 E，完成三段对话后再走入传送门。";
            hpt.portalName = "地狱传送门";
            Greybox.SavePrefab(hellPortal, AssetPaths.CatPortals, "Portal_HellToMortal");

            // 人间 → 天界（双印门，触发区贴住北墙）
            GameObject heavenPortal = Greybox.CreateRoot("Portal_MortalToCelestial");
            BoxCollider hvc = heavenPortal.AddComponent<BoxCollider>();
            hvc.isTrigger = true;
            hvc.center = new Vector3(0f, 1.5f, 0f);
            hvc.size = new Vector3(6f, 3f, 2.6f);
            PortalTrigger hvt = heavenPortal.AddComponent<PortalTrigger>();
            hvt.targetLevel = DataAssetBuilder.LoadLevel("03_Celestial");
            hvt.requiredFlag = FlagIds.SealHeaven;
            hvt.secondRequiredFlag = FlagIds.SealHell;
            hvt.lockedHint = "双印门尚未开启：需要集齐地狱印与天界印。";
            hvt.portalName = "通往天界的门";
            Greybox.SavePrefab(heavenPortal, AssetPaths.CatPortals, "Portal_MortalToCelestial");
        }
    }
}
