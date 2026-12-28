using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 新大教堂写实化建模（2026-12-24 15:3x，参考两张图：
    ///   外观 = 巴洛克式暖砂岩立面 + 三座穹顶钟楼（中央高、两侧低）+ 拱形大门列柱 + 山花 + 十字架；
    ///   室内 = 哥特式束柱、尖拱横拱与拱廊、肋架拱顶 + 拱顶石、高侧尖拱彩窗、侧廊窗、橡木长椅、金色祭坛屏与烛台）。
    /// 仍然生成 5 个既有 Prefab（Cathedral_Front / SideRoom / Nave / Tower / SealDoor），名称、锚点与可行走范围不变：
    ///   设计坐标沿用旧版约定（Front/SideRoom az=202、Nave az=210、SealDoor az=250；场景锚点分别 218 / 226 / 266，即世界 z = 设计 z + 16），
    ///   Tower 为锚点 221 上的纯装饰上部结构（从 y=12.4 前厅屋顶起，不含碰撞）。
    /// </summary>
    public static class MortalCathedralBuilder
    {
        public static void BuildAll()
        {
            BuildFront();
            BuildSideRoom();
            BuildNave();
            BuildTowers();
            BuildSealDoor();
        }

        static Vector3 P(float x, float y, float z, float anchorZ)
        {
            return new Vector3(x, y, z - anchorZ);
        }

        // =====================================================================
        // 通用构件
        // =====================================================================

        /// <summary>两点之间的方梁（无碰撞）：thickness 沿局部 X，depth 沿局部 Y（近似径向），长度沿 a→b。</summary>
        static void AddBeam(Transform g, string name, Vector3 a, Vector3 b, float thickness, float depth, Material m)
        {
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.001f) return;
            GameObject go = Greybox.Prim(PrimitiveType.Cube, g, name, (a + b) * 0.5f, new Vector3(thickness, depth, len), m, false, false);
            go.transform.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        }

        /// <summary>横向尖拱（X-Y 平面，固定 z）：左右两段折线在 (0, apexY) 相交。</summary>
        static void AddArchAcross(Transform g, string name, float az, float designZ, float springY, float apexY, float halfSpanX, float thickness, float depth, Material m)
        {
            float z = designZ - az;
            Vector3 apex = new Vector3(0f, apexY, z);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 a = new Vector3(s * halfSpanX, springY, z);
                Vector3 mid = new Vector3(s * halfSpanX * 0.46f, springY + (apexY - springY) * 0.78f, z);
                AddBeam(g, name + "_" + s + "a", a, mid, thickness, depth, m);
                AddBeam(g, name + "_" + s + "b", mid, apex, thickness, depth, m);
            }
        }

        /// <summary>纵向尖拱（Y-Z 平面，固定 x）：从 (x, springY, z0) 经顶点到 (x, springY, z1)。</summary>
        static void AddArchAlong(Transform g, string name, float x, float az, float z0Design, float z1Design, float springY, float apexY, float thickness, float depth, Material m)
        {
            float z0 = z0Design - az, z1 = z1Design - az;
            float zc = (z0 + z1) * 0.5f;
            Vector3 apex = new Vector3(x, apexY, zc);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 a = new Vector3(x, springY, s < 0 ? z0 : z1);
                Vector3 mid = new Vector3(x, springY + (apexY - springY) * 0.78f, zc + s * (z1 - z0) * 0.27f);
                AddBeam(g, name + "_" + s + "a", a, mid, thickness, depth, m);
                AddBeam(g, name + "_" + s + "b", mid, apex, thickness, depth, m);
            }
        }

        /// <summary>侧墙上的尖拱窗（玻璃 + 石框 + 中梃 + 横档 + 尖拱顶）；side = -1 西墙 / +1 东墙（墙内表面 x = ±8.0）。</summary>
        static void AddLancetWindow(Transform g, string name, float side, float az, float designZ, float yBottom, float height, float width, Material glass, Material frame)
        {
            float z = designZ - az;
            float x = side * 7.94f;
            float yc = yBottom + height * 0.5f;
            float yTop = yBottom + height;
            float apexY = yTop + width * 0.62f;
            Greybox.DecoBox(g, name + "_Pane", new Vector3(x, yc, z), new Vector3(0.08f, height, width), glass);
            AddBeam(g, name + "_HeadL", new Vector3(x, yTop, z - width * 0.5f), new Vector3(x, apexY, z), 0.08f, 0.16f, glass);
            AddBeam(g, name + "_HeadR", new Vector3(x, yTop, z + width * 0.5f), new Vector3(x, apexY, z), 0.08f, 0.16f, glass);
            float fx = side * 7.84f;
            Greybox.DecoBox(g, name + "_JambL", new Vector3(fx, yc + 0.1f, z - width * 0.5f - 0.11f), new Vector3(0.26f, height + 0.2f, 0.22f), frame);
            Greybox.DecoBox(g, name + "_JambR", new Vector3(fx, yc + 0.1f, z + width * 0.5f + 0.11f), new Vector3(0.26f, height + 0.2f, 0.22f), frame);
            Greybox.DecoBox(g, name + "_Sill", new Vector3(fx, yBottom - 0.12f, z), new Vector3(0.36f, 0.22f, width + 0.62f), frame);
            AddBeam(g, name + "_FrameHeadL", new Vector3(fx, yTop + 0.05f, z - width * 0.5f - 0.14f), new Vector3(fx, apexY + 0.22f, z), 0.28f, 0.24f, frame);
            AddBeam(g, name + "_FrameHeadR", new Vector3(fx, yTop + 0.05f, z + width * 0.5f + 0.14f), new Vector3(fx, apexY + 0.22f, z), 0.28f, 0.24f, frame);
            Greybox.DecoBox(g, name + "_Mullion", new Vector3(side * 7.89f, yc, z), new Vector3(0.12f, height, 0.10f), frame);
            Greybox.DecoBox(g, name + "_Transom1", new Vector3(side * 7.89f, yBottom + height * 0.34f, z), new Vector3(0.12f, 0.10f, width), frame);
            Greybox.DecoBox(g, name + "_Transom2", new Vector3(side * 7.89f, yBottom + height * 0.68f, z), new Vector3(0.12f, 0.10f, width), frame);
        }

        /// <summary>正立面（朝 -z）上的尖拱窗：x 为中心、designZ 为墙面位置（墙南面 design z = 201.4）。</summary>
        static void AddFrontWindow(Transform g, string name, float az, float cx, float designZ, float yBottom, float height, float width, Material glass, Material frame)
        {
            float z = designZ - az;
            float yc = yBottom + height * 0.5f;
            float yTop = yBottom + height;
            float apexY = yTop + width * 0.62f;
            Greybox.DecoBox(g, name + "_Pane", new Vector3(cx, yc, z), new Vector3(width, height, 0.08f), glass);
            AddBeam(g, name + "_HeadL", new Vector3(cx - width * 0.5f, yTop, z), new Vector3(cx, apexY, z), 0.08f, 0.16f, glass);
            AddBeam(g, name + "_HeadR", new Vector3(cx + width * 0.5f, yTop, z), new Vector3(cx, apexY, z), 0.08f, 0.16f, glass);
            float fz = z - 0.12f;
            Greybox.DecoBox(g, name + "_JambL", new Vector3(cx - width * 0.5f - 0.12f, yc + 0.1f, fz), new Vector3(0.24f, height + 0.2f, 0.24f), frame);
            Greybox.DecoBox(g, name + "_JambR", new Vector3(cx + width * 0.5f + 0.12f, yc + 0.1f, fz), new Vector3(0.24f, height + 0.2f, 0.24f), frame);
            Greybox.DecoBox(g, name + "_Sill", new Vector3(cx, yBottom - 0.13f, fz - 0.04f), new Vector3(width + 0.66f, 0.24f, 0.38f), frame);
            AddBeam(g, name + "_FrameHeadL", new Vector3(cx - width * 0.5f - 0.15f, yTop + 0.05f, fz), new Vector3(cx, apexY + 0.24f, fz), 0.28f, 0.24f, frame);
            AddBeam(g, name + "_FrameHeadR", new Vector3(cx + width * 0.5f + 0.15f, yTop + 0.05f, fz), new Vector3(cx, apexY + 0.24f, fz), 0.28f, 0.24f, frame);
            Greybox.DecoBox(g, name + "_Mullion", new Vector3(cx, yc, fz - 0.04f), new Vector3(0.10f, height, 0.14f), frame);
            Greybox.DecoBox(g, name + "_Transom", new Vector3(cx, yBottom + height * 0.55f, fz - 0.04f), new Vector3(width, 0.10f, 0.14f), frame);
        }

        // =====================================================================
        // 1) 前厅 + 正立面（Cathedral_Front，设计 az=202，场景锚点 218）
        // =====================================================================

        static void BuildFront()
        {
            float az = 202f;
            GameObject root = Greybox.CreateRoot("Cathedral_Front");
            Transform e = root.transform;
            Material stone = MaterialLibrary.CathedralWarmStone;
            Material trim = MaterialLibrary.CathedralWarmTrim;
            Material inner = MaterialLibrary.CathedralInteriorStone;
            Material vault = MaterialLibrary.CathedralVaultPlaster;
            Material glass = MaterialLibrary.StainedCathedral;
            Material gold = MaterialLibrary.CathedralGold;
            Material wood = MaterialLibrary.CathedralWood;

            // ---------- 主体（沿用原体量：台阶 18m 宽、前厅 25×8.6m、墙高 12、正门开口 9m） ----------
            Greybox.Box(e, "Steps_1", P(0f, 0.06f, 201.2f, az), new Vector3(18f, 0.12f, 1.6f), trim);
            Greybox.Box(e, "Steps_2", P(0f, 0.16f, 201.5f, az), new Vector3(18f, 0.12f, 1.0f), trim);
            Greybox.Box(e, "Floor_Narthex", P(0f, -0.1f, 206f, az), new Vector3(25f, 0.2f, 8.6f), trim);
            Greybox.WallZ(e, "Narthex_Front_L", 201.7f - az, -8.25f, 7.5f, 12f, 0.6f, stone);
            Greybox.WallZ(e, "Narthex_Front_R", 201.7f - az, 8.25f, 7.5f, 12f, 0.6f, stone);
            Greybox.WallZ(e, "Narthex_Front_Lintel", 201.7f - az, 0f, 9f, 6f, 0.6f, stone, 6f);
            Greybox.WallX(e, "Narthex_Wall_E", 12.3f, 206f - az, 8.6f, 12f, 0.6f, stone);
            Greybox.WallX(e, "Narthex_Wall_W1", -12.3f, 203.5f - az, 3f, 12f, 0.6f, stone);
            Greybox.WallX(e, "Narthex_Wall_W2", -12.3f, 208.5f - az, 3f, 12f, 0.6f, stone);
            // 12-25 修复：西墙侧室门洞（设计 z 205..207，石门套高 4m）原来是 12m 通高缺口，门楣上方直通天空；
            // 补一段门楣以上的墙，把洞口收到 4m 门套高度（y 4..12，上接前厅天花 12.0）。
            Greybox.WallX(e, "Narthex_Wall_W_SideTop", -12.3f, 206f - az, 2f, 8f, 0.6f, stone, 4f);
            Greybox.Box(e, "Narthex_Ceiling", P(0f, 12.2f, 206f, az), new Vector3(25f, 0.4f, 8.6f), vault);

            // ---------- 前厅室内：地坪石带 + 壁柱 + 天花横梁 + 壁灯座 ----------
            Greybox.DecoBox(e, "Floor_Runner", P(0f, 0.02f, 206f, az), new Vector3(3.4f, 0.04f, 8.4f), stone);
            for (int i = 0; i < 3; i++)
            {
                float pz = 203.6f + i * 2.4f;
                Greybox.DecoBox(e, "CeilBeam_" + i, P(0f, 11.65f, pz, az), new Vector3(24.4f, 0.42f, 0.42f), trim);
                for (int s = -1; s <= 1; s += 2)
                {
                    // 12-25 修复：西侧中柱（i=1 → z 206）正好立在侧室门洞（z 205..207）正中，把 2m 门洞挡成两道 0.58m 缝；
                    // 西墙中段不立壁柱（让出侧室门洞），东墙仍 3 根、西墙保留 i=0 / i=2 两根。
                    if (s < 0 && i == 1) continue;
                    string side = s < 0 ? "W" : "E";
                    Greybox.DecoBox(e, "InPilaster_" + side + "_" + i, P(s * 11.92f, 5.6f, pz, az), new Vector3(0.42f, 10.6f, 0.85f), inner);
                    Greybox.DecoBox(e, "InPilasterCap_" + side + "_" + i, P(s * 11.86f, 11.0f, pz, az), new Vector3(0.56f, 0.36f, 1.02f), trim);
                    Greybox.DecoBox(e, "InPilasterBase_" + side + "_" + i, P(s * 11.86f, 0.35f, pz, az), new Vector3(0.58f, 0.70f, 1.04f), trim);
                }
            }
            // 侧室门洞石门套（西墙 z 205..207）
            Greybox.DecoBox(e, "SideDoor_Lintel", P(-12.05f, 4.0f, 206f, az), new Vector3(0.34f, 0.34f, 2.5f), trim);
            Greybox.DecoBox(e, "SideDoor_JambS", P(-12.05f, 2.0f, 204.92f, az), new Vector3(0.34f, 4.0f, 0.24f), trim);
            Greybox.DecoBox(e, "SideDoor_JambN", P(-12.05f, 2.0f, 207.08f, az), new Vector3(0.34f, 4.0f, 0.24f), trim);
            // 前厅内两扇小彩窗（东/西墙）
            for (int s = -1; s <= 1; s += 2)
            {
                float wx = s * 11.96f;
                string side = s < 0 ? "W" : "E";
                Greybox.DecoBox(e, "NarthexWin_" + side, P(wx, 6.4f, 202.6f, az), new Vector3(0.08f, 4.4f, 1.3f), glass);
                Greybox.DecoBox(e, "NarthexWinFrameT_" + side, P(wx - s * 0.05f, 8.75f, 202.6f, az), new Vector3(0.26f, 0.22f, 1.72f), trim);
                Greybox.DecoBox(e, "NarthexWinFrameB_" + side, P(wx - s * 0.05f, 4.05f, 202.6f, az), new Vector3(0.30f, 0.22f, 1.76f), trim);
                Greybox.DecoBox(e, "NarthexWinFrameL_" + side, P(wx - s * 0.05f, 6.4f, 202.6f - 0.74f, az), new Vector3(0.26f, 4.6f, 0.20f), trim);
                Greybox.DecoBox(e, "NarthexWinFrameR_" + side, P(wx - s * 0.05f, 6.4f, 202.6f + 0.74f, az), new Vector3(0.26f, 4.6f, 0.20f), trim);
            }

            // ---------- 正立面（南面，墙面在 design z = 201.4；装饰层 z ≈ 201.05..201.35） ----------
            // 基座（门洞两侧断开）
            Greybox.DecoBox(e, "Facade_Plinth_L", P(-9.0f, 0.5f, 201.14f, az), new Vector3(8.2f, 1.0f, 0.52f), trim);
            Greybox.DecoBox(e, "Facade_Plinth_R", P(9.0f, 0.5f, 201.14f, az), new Vector3(8.2f, 1.0f, 0.52f), trim);
            Greybox.DecoBox(e, "Facade_PlinthBand_L", P(-9.0f, 1.05f, 201.12f, az), new Vector3(8.4f, 0.16f, 0.60f), trim);
            Greybox.DecoBox(e, "Facade_PlinthBand_R", P(9.0f, 1.05f, 201.12f, az), new Vector3(8.4f, 0.16f, 0.60f), trim);

            // 巨柱式壁柱（每侧 2 根：x ±8.4 / ±11.3）
            float[] pilX = { -11.3f, -8.4f, 8.4f, 11.3f };
            for (int i = 0; i < pilX.Length; i++)
            {
                float px = pilX[i];
                float baseY = (Mathf.Abs(px) < 9f) ? 0.22f : 0.0f;
                Greybox.DecoBox(e, "Pilaster_" + i, P(px, (baseY + 11.4f) * 0.5f, 201.10f, az), new Vector3(0.96f, 11.4f - baseY, 0.52f), trim);
                Greybox.DecoBox(e, "PilasterBase_" + i, P(px, baseY + 0.42f, 201.06f, az), new Vector3(1.18f, 0.84f, 0.64f), trim);
                Greybox.DecoBox(e, "PilasterCap_" + i, P(px, 11.08f, 201.04f, az), new Vector3(1.20f, 0.50f, 0.68f), trim);
                Greybox.DecoBox(e, "PilasterFlute_" + i, P(px, 5.9f, 201.02f, az), new Vector3(0.26f, 8.6f, 0.36f), stone);
            }

            // 主檐部（横贯立面）+ 齿饰 + 主山花（三角山花）+ 顶部十字
            Greybox.DecoBox(e, "Entablature", P(0f, 11.90f, 201.02f, az), new Vector3(26.4f, 1.00f, 0.78f), trim);
            Greybox.DecoBox(e, "EntablatureFrieze", P(0f, 11.62f, 200.98f, az), new Vector3(26.0f, 0.34f, 0.62f), stone);
            Greybox.DecoBox(e, "Cornice_Main", P(0f, 12.55f, 200.94f, az), new Vector3(27.2f, 0.32f, 1.04f), trim);
            Greybox.DecoBox(e, "Cornice_Main2", P(0f, 12.78f, 201.06f, az), new Vector3(26.8f, 0.18f, 0.82f), trim);
            // 主三角山花（三棱柱，山墙面朝 -z：绕 Y 90°，scale = (厚度, 高, 宽)）
            MortalHouseBuilder.AddGableVolume(e, "Pediment_Main", P(0f, 12.86f, 201.20f, az), new Vector3(1.0f, 3.1f, 13.6f), Quaternion.Euler(0f, 90f, 0f), trim);
            AddBeam(e, "PedimentRake_L", P(-6.8f, 12.86f, 200.70f, az), P(0f, 15.96f, 200.70f, az), 0.30f, 0.42f, trim);
            AddBeam(e, "PedimentRake_R", P(6.8f, 12.86f, 200.70f, az), P(0f, 15.96f, 200.70f, az), 0.30f, 0.42f, trim);
            Greybox.DecoBox(e, "Pediment_Tympanum", P(0f, 13.7f, 200.82f, az), new Vector3(5.6f, 1.1f, 0.10f), stone);
            // 山花内金徽
            GameObject medMain = Greybox.DecoCyl(e, "Pediment_Medallion", P(0f, 13.95f, 200.76f, az), 1.25f, 0.10f, gold);
            medMain.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            // 山花顶饰与十字架
            Greybox.DecoBox(e, "Pediment_Plinth", P(0f, 16.10f, 201.0f, az), new Vector3(1.2f, 0.36f, 1.0f), trim);
            Greybox.DecoBox(e, "Cross_V", P(0f, 17.25f, 201.0f, az), new Vector3(0.16f, 2.0f, 0.16f), gold);
            Greybox.DecoBox(e, "Cross_H", P(0f, 17.55f, 201.0f, az), new Vector3(0.92f, 0.16f, 0.16f), gold);
            Greybox.DecoBox(e, "Cross_Orb", P(0f, 16.42f, 201.0f, az), new Vector3(0.46f, 0.42f, 0.46f), gold);

            // 拱形大门：四根圆柱 + 柱础柱帽 + 门楣檐口 + 弧形山花 + 金徽 + 拱券石
            float[] colX = { -6.55f, -5.25f, 5.25f, 6.55f };
            for (int i = 0; i < colX.Length; i++)
            {
                float cx = colX[i];
                Greybox.DecoBox(e, "PortalPedestal_" + i, P(cx, 0.62f, 201.02f, az), new Vector3(0.86f, 0.84f, 0.86f), trim);
                Greybox.DecoCyl(e, "PortalCol_" + i, P(cx, 4.72f, 201.02f, az), 0.64f, 7.40f, trim);
                Greybox.DecoCyl(e, "PortalColBase_" + i, P(cx, 1.14f, 201.02f, az), 0.82f, 0.20f, trim);
                Greybox.DecoBox(e, "PortalColCap_" + i, P(cx, 8.58f, 201.02f, az), new Vector3(0.88f, 0.42f, 0.88f), trim);
            }
            Greybox.DecoBox(e, "PortalEntablature", P(0f, 9.30f, 200.98f, az), new Vector3(13.6f, 0.96f, 0.82f), trim);
            Greybox.DecoBox(e, "PortalFrieze", P(0f, 9.30f, 200.92f, az), new Vector3(12.9f, 0.34f, 0.66f), stone);
            Greybox.DecoBox(e, "PortalCornice", P(0f, 9.88f, 200.90f, az), new Vector3(14.2f, 0.28f, 1.02f), trim);
            // 弧形山花（半圆弧拱券石：半径 2.35，圆心 (0, 9.98)，位于主檐部下方）
            for (int i = 0; i < 9; i++)
            {
                float ang = 14f + i * 19f;
                float rad = ang * Mathf.Deg2Rad;
                float vx = Mathf.Cos(rad) * 2.35f;
                float vy = 9.98f + Mathf.Sin(rad) * 2.35f;
                Greybox.DecoBoxRot(e, "PortalArc_" + i, P(vx, vy, 200.96f, az), new Vector3(0.62f, 0.86f, 0.40f), new Vector3(0f, 0f, ang), trim);
            }
            GameObject medPortal = Greybox.DecoCyl(e, "PortalMedallion", P(0f, 10.05f, 200.98f, az), 1.55f, 0.14f, gold);
            medPortal.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            GameObject medPortalRim = Greybox.DecoCyl(e, "PortalMedallionRim", P(0f, 10.05f, 201.02f, az), 1.85f, 0.12f, trim);
            medPortalRim.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            // 拱券石（半圆拱沿，半径 4.95，圆心 (0, 6.0)，贴在门楣墙面上）
            for (int i = 0; i < 9; i++)
            {
                float ang = 15f + i * 18.75f;
                float rad = ang * Mathf.Deg2Rad;
                float vx = Mathf.Cos(rad) * 4.95f;
                float vy = 6.0f + Mathf.Sin(rad) * 4.95f;
                bool key = (i == 4);
                Greybox.DecoBoxRot(e, "Voussoir_" + i, P(vx, vy, 201.16f, az),
                    key ? new Vector3(0.92f, 1.16f, 0.44f) : new Vector3(0.76f, 1.02f, 0.40f),
                    new Vector3(0f, 0f, ang), trim);
            }
            // 门洞两侧壁柱与门套
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "L" : "R";
                Greybox.DecoBox(e, "DoorJamb_" + side, P(s * 4.72f, 3.0f, 201.16f, az), new Vector3(0.42f, 6.0f, 0.46f), trim);
                Greybox.DecoBox(e, "DoorJambBase_" + side, P(s * 4.72f, 0.42f, 201.10f, az), new Vector3(0.62f, 0.84f, 0.58f), trim);
            }
            // 两扇内开木门（贴在门洞内侧，视觉上像敞开的门扇）
            Greybox.DecoBoxRot(e, "DoorLeaf_L", P(-3.9f, 2.7f, 201.55f, az), new Vector3(1.5f, 5.4f, 0.16f), new Vector3(0f, 68f, 0f), wood);
            Greybox.DecoBoxRot(e, "DoorLeaf_R", P(3.9f, 2.7f, 201.55f, az), new Vector3(1.5f, 5.4f, 0.16f), new Vector3(0f, -68f, 0f), wood);
            Greybox.DecoBoxRot(e, "DoorLeafBand_L", P(-3.8f, 3.8f, 201.52f, az), new Vector3(1.52f, 0.14f, 0.20f), new Vector3(0f, 68f, 0f), gold);
            Greybox.DecoBoxRot(e, "DoorLeafBand_R", P(3.8f, 3.8f, 201.52f, az), new Vector3(1.52f, 0.14f, 0.20f), new Vector3(0f, -68f, 0f), gold);

            // 立面侧窗（壁柱之间 x ±9.85）
            AddFrontWindow(e, "FrontWin_L", az, -9.85f, 201.32f, 4.2f, 4.6f, 1.7f, glass, trim);
            AddFrontWindow(e, "FrontWin_R", az, 9.85f, 201.32f, 4.2f, 4.6f, 1.7f, glass, trim);

            // 两侧墙外檐口与壁柱
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "W" : "E";
                Greybox.DecoBox(e, "SideCornice_" + side, P(s * 12.68f, 12.55f, 206f, az), new Vector3(0.80f, 0.34f, 8.96f), trim);
                Greybox.DecoBox(e, "SideFrieze_" + side, P(s * 12.64f, 11.95f, 206f, az), new Vector3(0.66f, 0.90f, 8.72f), trim);
                for (int i = 0; i < 3; i++)
                {
                    float pz = 203.2f + i * 2.8f;
                    Greybox.DecoBox(e, "SidePilaster_" + side + "_" + i, P(s * 12.58f, 5.9f, pz, az), new Vector3(0.44f, 11.2f, 0.9f), trim);
                    Greybox.DecoBox(e, "SidePilasterCap_" + side + "_" + i, P(s * 12.56f, 11.25f, pz, az), new Vector3(0.56f, 0.42f, 1.08f), trim);
                }
            }

            Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
            Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_Front");
        }

        // =====================================================================
        // 2) 侧室（圣物柜/库房，Cathedral_SideRoom，设计 az=202，锚点 218）
        // =====================================================================

        static void BuildSideRoom()
        {
            float az = 202f;
            GameObject root = Greybox.CreateRoot("Cathedral_SideRoom");
            Transform e = root.transform;
            Material stone = MaterialLibrary.CathedralInteriorStone;
            Material trim = MaterialLibrary.CathedralWarmTrim;
            Material vault = MaterialLibrary.CathedralVaultPlaster;
            Material wood = MaterialLibrary.CathedralWood;
            Material gold = MaterialLibrary.CathedralGold;

            Greybox.Box(e, "Floor", P(-14f, -0.1f, 206f, az), new Vector3(4.6f, 0.2f, 8.6f), trim);
            Greybox.WallX(e, "Wall_W", -16.3f, 206f - az, 8f, 6f, 0.6f, stone);
            Greybox.WallZ(e, "Wall_S", 201.7f - az, -14f, 4.6f, 6f, 0.6f, stone);
            Greybox.WallZ(e, "Wall_N", 210.3f - az, -14f, 4.6f, 6f, 0.6f, stone);
            // 12-25 修复：天花板东缘原到 x=-11.7，穿过前厅西墙（x -12.6..-12.0）并在前厅内侧挑出 0.3m 一条横梁；
            // 收到与前厅西墙外侧（x=-12.6）齐平，保持 x -16.3..-12.6。
            Greybox.Box(e, "Ceiling", P(-14.45f, 6.2f, 206f, az), new Vector3(3.7f, 0.4f, 8.6f), vault);
            // 圣物柜：橡木柜体 + 金色线脚 + 顶檐
            Greybox.Box(e, "RelicCabinet", P(-15.7f, 1.5f, 206f, az), new Vector3(0.7f, 3.0f, 4.0f), wood);
            Greybox.DecoBox(e, "RelicCabinetCornice", P(-15.6f, 3.08f, 206f, az), new Vector3(0.86f, 0.18f, 4.2f), trim);
            Greybox.DecoBox(e, "RelicCabinetBand", P(-15.33f, 2.1f, 206f, az), new Vector3(0.06f, 0.12f, 3.7f), gold);
            Greybox.DecoBox(e, "RelicCabinetBase", P(-15.55f, 0.18f, 206f, az), new Vector3(0.82f, 0.36f, 4.1f), trim);
            // 室内石壁柱 + 顶梁
            Greybox.DecoBox(e, "Pilaster_N", P(-14f, 3.0f, 210.0f - az, az), new Vector3(3.8f, 6.0f, 0.3f), trim);
            Greybox.DecoBox(e, "CeilBeam_1", P(-14f, 5.78f, 204.4f - az, az), new Vector3(4.4f, 0.36f, 0.34f), trim);
            Greybox.DecoBox(e, "CeilBeam_2", P(-14f, 5.78f, 207.6f - az, az), new Vector3(4.4f, 0.36f, 0.34f), trim);

            Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
            Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_SideRoom");
        }

        // =====================================================================
        // 3) 中殿（Boss 房 + 哥特室内，Cathedral_Nave，设计 az=210，锚点 226）
        // =====================================================================

        static void BuildNave()
        {
            float az = 210f;
            GameObject root = Greybox.CreateRoot("Cathedral_Nave");
            Transform e = root.transform;
            Material stone = MaterialLibrary.CathedralInteriorStone;
            Material trim = MaterialLibrary.CathedralWarmTrim;
            Material vault = MaterialLibrary.CathedralVaultPlaster;
            Material glass = MaterialLibrary.StainedCathedral;
            Material glassWhite = MaterialLibrary.StainedWhite;
            Material gold = MaterialLibrary.CathedralGold;
            Material flag = MaterialLibrary.FlagWhite;
            Material fire = MaterialLibrary.FireEmissive;

            // ---------- 主体（沿用原体量与碰撞：16.6×40.6m，墙高 20，前墙开口 x ±4 y 0..8） ----------
            Greybox.Box(e, "Floor_Nave", P(0f, -0.1f, 230f, az), new Vector3(16.6f, 0.2f, 40.6f), trim);
            Greybox.WallZ(e, "Nave_Front_L", 210f - az, -6f, 4f, 20f, 0.6f, stone);
            Greybox.WallZ(e, "Nave_Front_R", 210f - az, 6f, 4f, 20f, 0.6f, stone);
            Greybox.WallZ(e, "Nave_Front_Lintel", 210f - az, 0f, 8f, 12f, 0.6f, stone, 8f);
            Greybox.WallX(e, "Nave_Wall_W", -8.3f, 230f - az, 40f, 20f, 0.6f, stone);
            Greybox.WallX(e, "Nave_Wall_E", 8.3f, 230f - az, 40f, 20f, 0.6f, stone);
            Greybox.WallZ(e, "Nave_North_Wall", 250.3f - az, 0f, 16.6f, 20f, 0.6f, stone);
            Greybox.Box(e, "Nave_Ceiling", P(0f, 20.2f, 230f, az), new Vector3(16.6f, 0.4f, 40.6f), vault);

            // 中殿地坪中央石带（深一档暖石）+ 圣坛前台阶
            Greybox.DecoBox(e, "Floor_AisleBand_C", P(0f, 0.02f, 230.1f, az), new Vector3(2.4f, 0.04f, 39.0f), stone);

            // ---------- 束柱（Column_Cathedral 嵌套；设计 z 215/222/229/236/243，x ±5.5） ----------
            float[] colZ = { 215f, 222f, 229f, 236f, 243f };
            for (int i = 0; i < colZ.Length; i++)
            {
                Greybox.Instantiate("Column_Cathedral", AssetPaths.CatNewCathedral, e, P(-5.5f, 0f, colZ[i], az));
                Greybox.Instantiate("Column_Cathedral", AssetPaths.CatNewCathedral, e, P(5.5f, 0f, colZ[i], az));
            }
            // 前墙 / 北墙上的起拱壁柱（承接拱顶）
            for (int s = -1; s <= 1; s += 2)
            {
                Greybox.DecoBox(e, "Respond_Front_" + s, P(s * 5.5f, 5.5f, 210.42f, az), new Vector3(1.05f, 11.0f, 0.42f), trim);
                Greybox.DecoBox(e, "Respond_FrontCap_" + s, P(s * 5.5f, 11.05f, 210.55f, az), new Vector3(1.3f, 0.34f, 0.62f), trim);
                Greybox.DecoBox(e, "Respond_North_" + s, P(s * 5.5f, 5.5f, 250.02f, az), new Vector3(1.05f, 11.0f, 0.42f), trim);
                Greybox.DecoBox(e, "Respond_NorthCap_" + s, P(s * 5.5f, 11.05f, 249.9f, az), new Vector3(1.3f, 0.34f, 0.62f), trim);
            }

            // ---------- 横向尖拱（每对束柱处，跨中殿；x ±5.5 → 顶点 y 17.7） ----------
            for (int i = 0; i < colZ.Length; i++)
            {
                AddArchAcross(e, "TransverseArch_" + i, az, colZ[i], 11.05f, 17.7f, 5.5f, 0.56f, 0.44f, trim);
            }
            AddArchAcross(e, "TransverseArch_Sanct", az, 248.4f, 11.05f, 17.7f, 5.5f, 0.56f, 0.44f, trim);

            // ---------- 纵向拱廊尖拱（两列束柱之间，x ±5.5） ----------
            float[] arcZ0 = { 210.5f, 215f, 222f, 229f, 236f, 243f };
            float[] arcZ1 = { 215f, 222f, 229f, 236f, 243f, 248.4f };
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < arcZ0.Length; i++)
                {
                    AddArchAlong(e, "Arcade_" + (s < 0 ? "W" : "E") + "_" + i, s * 5.5f, az, arcZ0[i], arcZ1[i], 11.05f, 14.25f, 0.50f, 0.42f, trim);
                }
            }

            // ---------- 肋架拱顶：每开间 4 条对角肋汇于拱顶石 + 脊肋 + 拱顶石 ----------
            float[] bayZ0 = { 210.6f, 215f, 222f, 229f, 236f, 243f };
            float[] bayZ1 = { 215f, 222f, 229f, 236f, 243f, 248.4f };
            for (int i = 0; i < bayZ0.Length; i++)
            {
                float zc = (bayZ0[i] + bayZ1[i]) * 0.5f;
                Vector3 boss = new Vector3(0f, 18.95f, zc - az);
                float z0 = bayZ0[i] - az, z1 = bayZ1[i] - az;
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    AddBeam(e, "Rib_" + i + "_" + sx + "_0", new Vector3(sx * 5.5f, 11.05f, z0), boss, 0.26f, 0.24f, trim);
                    AddBeam(e, "Rib_" + i + "_" + sx + "_1", new Vector3(sx * 5.5f, 11.05f, z1), boss, 0.26f, 0.24f, trim);
                }
                Greybox.DecoSphere(e, "Boss_" + i, boss, new Vector3(0.62f, 0.62f, 0.62f), trim);
                // 侧廊横向肋（束柱柱头 → 外墙）
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    if (i < bayZ0.Length - 1)
                    {
                        AddBeam(e, "AisleRib_" + i + "_" + sx, new Vector3(sx * 5.5f, 11.05f, z0), new Vector3(sx * 7.85f, 11.95f, z0), 0.28f, 0.28f, trim);
                    }
                }
            }
            // 脊肋 + 纵向连系梁
            Greybox.DecoBox(e, "RidgeRib", P(0f, 19.55f, 229.5f, az), new Vector3(0.30f, 0.26f, 39.4f), trim);
            Greybox.DecoBox(e, "ArcadeString_W", P(-7.86f, 11.46f, 230.1f, az), new Vector3(0.30f, 0.32f, 39.8f), trim);
            Greybox.DecoBox(e, "ArcadeString_E", P(7.86f, 11.46f, 230.1f, az), new Vector3(0.30f, 0.32f, 39.8f), trim);

            // ---------- 侧墙壁柱（束柱对应的壁面附柱）+ 柱帽 + 柱础 ----------
            float[] respZ = { 215f, 222f, 229f, 236f, 243f, 248.4f };
            for (int i = 0; i < respZ.Length; i++)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    string side = s < 0 ? "W" : "E";
                    Greybox.DecoBox(e, "WallRespond_" + side + "_" + i, P(s * 7.82f, 5.6f, respZ[i], az), new Vector3(0.42f, 11.0f, 0.92f), trim);
                    Greybox.DecoBox(e, "WallRespondCap_" + side + "_" + i, P(s * 7.80f, 11.1f, respZ[i], az), new Vector3(0.58f, 0.40f, 1.12f), trim);
                    Greybox.DecoBox(e, "WallRespondBase_" + side + "_" + i, P(s * 7.78f, 0.34f, respZ[i], az), new Vector3(0.60f, 0.68f, 1.14f), trim);
                }
            }

            // ---------- 高侧尖拱彩窗（y 12.2..17.4 + 尖顶）与侧廊窗（y 4.8..8.4） ----------
            float[] winZ = { 218.5f, 225.5f, 232.5f, 239.5f, 246.4f };
            for (int i = 0; i < winZ.Length; i++)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    string side = s < 0 ? "W" : "E";
                    AddLancetWindow(e, "Clerestory_" + side + "_" + i, s, az, winZ[i], 12.2f, 5.2f, 1.5f, glass, trim);
                    AddLancetWindow(e, "AisleWin_" + side + "_" + i, s, az, winZ[i], 4.8f, 3.6f, 1.4f, glass, trim);
                }
            }

            // ---------- 白色挂旗（束柱内侧，设计 z 215..243） ----------
            for (int i = 0; i < colZ.Length; i++)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    string side = s < 0 ? "W" : "E";
                    Greybox.DecoBox(e, "WhiteFlag_" + side + "_" + i, P(s * 4.78f, 8.45f, colZ[i], az), new Vector3(0.06f, 2.6f, 0.86f), flag);
                    Greybox.DecoBox(e, "WhiteFlagRod_" + side + "_" + i, P(s * 4.76f, 9.82f, colZ[i], az), new Vector3(0.10f, 0.10f, 1.02f), gold);
                }
            }

            // ---------- 长椅（Pew_Cathedral 嵌套；设计 z 214..226.5，x ±2.8） ----------
            for (int i = 0; i < 6; i++)
            {
                float lz = 214f + i * 2.5f;
                Greybox.Instantiate("Pew_Cathedral", AssetPaths.CatNewCathedral, e, P(-2.8f, 0f, lz, az));
                Greybox.Instantiate("Pew_Cathedral", AssetPaths.CatNewCathedral, e, P(2.8f, 0f, lz, az));
            }

            // ---------- 圣坛区（设计 z 243.6..248.4）：台阶 + 祭坛 + 金饰 + 烛台 ----------
            Greybox.DecoBox(e, "AltarStep", P(0f, 0.075f, 243.6f, az), new Vector3(10f, 0.15f, 0.8f), trim);
            Greybox.Box(e, "Altar_Platform", P(0f, 0.15f, 246f, az), new Vector3(8f, 0.3f, 4f), trim);
            Greybox.Box(e, "Altar", P(0f, 0.90f, 246.5f, az), new Vector3(5f, 1.2f, 1.8f), trim);
            Greybox.DecoBox(e, "Altar_Top", P(0f, 1.57f, 246.5f, az), new Vector3(5.4f, 0.14f, 2.1f), trim);
            Greybox.DecoBox(e, "Altar_Antependium", P(0f, 0.88f, 245.57f, az), new Vector3(4.2f, 0.92f, 0.08f), gold);
            Greybox.DecoBox(e, "Altar_CrossV", P(0f, 2.05f, 246.6f, az), new Vector3(0.10f, 0.95f, 0.10f), gold);
            Greybox.DecoBox(e, "Altar_CrossH", P(0f, 2.18f, 246.6f, az), new Vector3(0.50f, 0.10f, 0.10f), gold);
            float[] candleX = { -1.95f, -1.30f, -0.65f, 0.65f, 1.30f, 1.95f };
            for (int i = 0; i < candleX.Length; i++)
            {
                Greybox.DecoCyl(e, "Candlestick_" + i, P(candleX[i], 1.98f, 246.65f, az), 0.09f, 0.72f, gold);
                Greybox.DecoCyl(e, "CandleCup_" + i, P(candleX[i], 2.36f, 246.65f, az), 0.20f, 0.08f, gold);
                Greybox.DecoSphere(e, "CandleFlame_" + i, P(candleX[i], 2.50f, 246.65f, az), new Vector3(0.09f, 0.18f, 0.09f), fire);
            }

            // ---------- 玫瑰窗（北墙 y 12..17）+ 金框 + 尖拱山花 + 两侧金色祭坛屏（让开中间双印门 x ±3） ----------
            Greybox.DecoBox(e, "RoseWindow", P(0f, 14.5f, 249.86f, az), new Vector3(5f, 5f, 0.08f), glassWhite);
            Greybox.DecoBox(e, "RoseFrame_T", P(0f, 17.18f, 249.78f, az), new Vector3(5.9f, 0.30f, 0.30f), gold);
            Greybox.DecoBox(e, "RoseFrame_B", P(0f, 11.82f, 249.78f, az), new Vector3(5.9f, 0.30f, 0.30f), gold);
            Greybox.DecoBox(e, "RoseFrame_L", P(-2.80f, 14.5f, 249.78f, az), new Vector3(0.30f, 5.66f, 0.30f), gold);
            Greybox.DecoBox(e, "RoseFrame_R", P(2.80f, 14.5f, 249.78f, az), new Vector3(0.30f, 5.66f, 0.30f), gold);
            Greybox.DecoBox(e, "RoseMullionV", P(0f, 14.5f, 249.80f, az), new Vector3(0.16f, 5f, 0.12f), trim);
            Greybox.DecoBox(e, "RoseMullionH", P(0f, 14.5f, 249.80f, az), new Vector3(5f, 0.16f, 0.12f), trim);
            MortalHouseBuilder.AddGableVolume(e, "RoseGable", P(0f, 17.42f, 249.80f, az), new Vector3(0.6f, 2.3f, 6.6f), Quaternion.Euler(0f, 90f, 0f), trim);
            MortalSceneryBuilder.AddPyramid(e, "RosePinnacle_L", P(-3.3f, 17.4f, 249.8f, az), new Vector3(0.55f, 2.2f, 0.55f), 0f, trim);
            MortalSceneryBuilder.AddPyramid(e, "RosePinnacle_R", P(3.3f, 17.4f, 249.8f, az), new Vector3(0.55f, 2.2f, 0.55f), 0f, trim);
            for (int s = -1; s <= 1; s += 2)
            {
                string side = s < 0 ? "W" : "E";
                float cx = s * 5.6f;
                Greybox.DecoBox(e, "Reredos_" + side, P(cx, 2.4f, 249.25f, az), new Vector3(3.8f, 4.8f, 0.6f), trim);
                Greybox.DecoBox(e, "ReredosPanel_" + side, P(cx, 2.5f, 249.56f, az), new Vector3(3.0f, 3.3f, 0.08f), gold);
                Greybox.DecoBox(e, "ReredosBand_" + side, P(cx, 4.05f, 249.58f, az), new Vector3(3.2f, 0.16f, 0.12f), trim);
                float[] px = { cx - 1.2f, cx, cx + 1.2f };
                for (int k = 0; k < px.Length; k++)
                {
                    MortalSceneryBuilder.AddPyramid(e, "ReredosPinnacle_" + side + "_" + k, P(px[k], 4.8f, 249.35f, az), new Vector3(0.62f, k == 1 ? 2.3f : 1.8f, 0.62f), 0f, trim);
                }
            }

            Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
            Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_Nave");
        }

        // =====================================================================
        // 4) 三穹顶钟楼（Cathedral_Tower，锚点 221 上的纯装饰上部结构，从前厅屋顶 y=12.4 起）
        //    中央塔 local (0, +2.0) 高约 36.5m；两侧塔 local (±9.6, 0) 高约 30.6m。
        // =====================================================================

        static void BuildTowers()
        {
            GameObject root = Greybox.CreateRoot("Cathedral_Tower");
            Transform t = root.transform;
            Material stone = MaterialLibrary.CathedralWarmStone;
            Material trim = MaterialLibrary.CathedralWarmTrim;
            Material dome = MaterialLibrary.CathedralDome;
            Material gold = MaterialLibrary.CathedralGold;
            Material dark = MaterialLibrary.WindowHellDark;

            // 中央塔顶约 40.4m；两侧塔顶约 34.2m（从 y=12.4 前厅屋顶起算）
            BuildOneTower(t, "Central", new Vector3(0f, 12.4f, 2.0f), 6.0f, 8.6f, 4.8f, 5.0f, 5.3f, 4.8f, 5.4f, 2.6f, 2.3f, 40.4f, stone, trim, dome, gold, dark, true);
            BuildOneTower(t, "West", new Vector3(-9.6f, 12.4f, 0f), 4.6f, 6.2f, 3.8f, 3.8f, 4.2f, 3.8f, 4.3f, 2.0f, 1.8f, 34.2f, stone, trim, dome, gold, dark, false);
            BuildOneTower(t, "East", new Vector3(9.6f, 12.4f, 0f), 4.6f, 6.2f, 3.8f, 3.8f, 4.2f, 3.8f, 4.3f, 2.0f, 1.8f, 34.2f, stone, trim, dome, gold, dark, false);

            Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
            Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_Tower");
        }

        static void BuildOneTower(Transform t, string name, Vector3 basePos, float shaftW, float shaftH, float belfryW, float belfryH,
            float drumDia, float domeH, float domeDia, float lanternH, float lanternDia, float topY, Material stone, Material trim, Material dome, Material gold, Material dark, bool central)
        {
            float y0 = basePos.y;
            float cx = basePos.x, cz = basePos.z;

            // 塔身（方柱 + 四角壁柱 + 腰线 + 檐口）
            float shaftTop = y0 + shaftH;
            Greybox.DecoBox(t, name + "_Shaft", new Vector3(cx, y0 + shaftH * 0.5f, cz), new Vector3(shaftW, shaftH, shaftW), stone);
            Greybox.DecoBox(t, name + "_ShaftBase", new Vector3(cx, y0 + 0.28f, cz), new Vector3(shaftW + 0.5f, 0.56f, shaftW + 0.5f), trim);
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Greybox.DecoBox(t, name + "_Corner_" + sx + "_" + sz, new Vector3(cx + sx * (shaftW * 0.5f - 0.18f), y0 + shaftH * 0.5f, cz + sz * (shaftW * 0.5f - 0.18f)),
                        new Vector3(shaftW * 0.22f, shaftH, shaftW * 0.22f), trim);
                }
            }
            Greybox.DecoBox(t, name + "_ShaftBand", new Vector3(cx, y0 + shaftH * 0.55f, cz), new Vector3(shaftW + 0.24f, 0.32f, shaftW + 0.24f), trim);
            // 塔身竖向壁柱（每面 2 根）
            for (int f = 0; f < 4; f++)
            {
                float off = shaftW * 0.5f + 0.08f;
                for (int k = -1; k <= 1; k += 2)
                {
                    Vector3 pp = FacePoint(cx, cz, f, off, y0 + shaftH * 0.5f, k * shaftW * 0.24f);
                    Greybox.DecoBox(t, name + "_Pil_" + f + "_" + k, pp, FaceSize(f, 0.52f, shaftH, 0.44f), trim);
                }
            }
            Greybox.DecoBox(t, name + "_ShaftCornice", new Vector3(cx, shaftTop + 0.26f, cz), new Vector3(shaftW + 0.7f, 0.52f, shaftW + 0.7f), trim);

            // 钟室（四面拱形钟窗 + 窗框小柱 + 钟）
            float belfryBottom = shaftTop + 0.52f;
            float belfryMid = belfryBottom + belfryH * 0.5f;
            float belfryTop = belfryBottom + belfryH;
            Greybox.DecoBox(t, name + "_Belfry", new Vector3(cx, belfryMid, cz), new Vector3(belfryW, belfryH, belfryW), stone);
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Greybox.DecoBox(t, name + "_BelfryCorner_" + sx + "_" + sz, new Vector3(cx + sx * (belfryW * 0.5f - 0.12f), belfryMid, cz + sz * (belfryW * 0.5f - 0.12f)),
                        new Vector3(0.48f, belfryH, 0.48f), trim);
                }
            }
            float openW = belfryW * 0.34f;
            float openH = belfryH * 0.56f;
            float openCy = belfryBottom + belfryH * 0.46f;
            for (int f = 0; f < 4; f++)
            {
                float off = belfryW * 0.5f + 0.05f;
                // 拱形钟窗：矩形窗洞 + 顶部半圆
                Greybox.DecoBox(t, name + "_BelfryOpen_" + f, FacePoint(cx, cz, f, off, openCy, 0f), FaceSize(f, openW, openH, 0.14f), dark);
                GameObject arch = Greybox.DecoCyl(t, name + "_BelfryArch_" + f, FacePoint(cx, cz, f, off, openCy + openH * 0.5f, 0f), openW, 0.14f, dark);
                arch.transform.rotation = FaceCylinderRot(f);
                // 窗框：两侧小柱 + 窗台 + 拱顶石
                for (int k = -1; k <= 1; k += 2)
                {
                    Vector3 cp = FacePoint(cx, cz, f, off + 0.03f, openCy, k * (openW * 0.5f + 0.16f));
                    Greybox.DecoCyl(t, name + "_BelfryCol_" + f + "_" + k, cp, 0.24f, openH + 0.1f, trim);
                }
                Greybox.DecoBox(t, name + "_BelfrySill_" + f, FacePoint(cx, cz, f, off + 0.04f, openCy - openH * 0.5f - 0.12f, 0f), FaceSize(f, openW + 0.7f, 0.22f, 0.3f), trim);
                Greybox.DecoBox(t, name + "_BelfryKey_" + f, FacePoint(cx, cz, f, off + 0.05f, openCy + openH * 0.5f + openW * 0.5f + 0.16f, 0f), FaceSize(f, 0.34f, 0.5f, 0.26f), trim);
                // 钟（深色小钟形：圆柱 + 球）
                if (central)
                {
                    Greybox.DecoCyl(t, name + "_Bell_" + f, FacePoint(cx, cz, f, off - 0.22f, openCy + 0.15f, 0f), openW * 0.62f, openH * 0.55f, gold);
                }
            }

            // 钟室檐部 + 鼓座 + 穹顶 + 采光亭 + 顶球 + 十字架
            float entY = belfryTop + 0.28f;
            Greybox.DecoBox(t, name + "_Entablature", new Vector3(cx, entY, cz), new Vector3(belfryW + 0.7f, 0.56f, belfryW + 0.7f), trim);
            Greybox.DecoBox(t, name + "_Cornice", new Vector3(cx, entY + 0.44f, cz), new Vector3(belfryW + 1.2f, 0.32f, belfryW + 1.2f), trim);

            float drumBottom = entY + 0.60f;
            float drumH = central ? 1.5f : 1.2f;
            Greybox.DecoCyl(t, name + "_Drum", new Vector3(cx, drumBottom + drumH * 0.5f, cz), drumDia, drumH, stone);
            Greybox.DecoCyl(t, name + "_DrumBand", new Vector3(cx, drumBottom + drumH - 0.08f, cz), drumDia + 0.18f, 0.16f, gold);

            float domeBase = drumBottom + drumH;
            float domeCenterY = domeBase + domeH * 0.5f;
            Greybox.DecoSphere(t, name + "_Dome", new Vector3(cx, domeCenterY, cz), new Vector3(domeDia, domeH, domeDia), dome);
            // 穹顶底部收边环
            Greybox.DecoCyl(t, name + "_DomeBaseRing", new Vector3(cx, domeBase + 0.08f, cz), domeDia + 0.1f, 0.22f, trim);

            float domeTop = domeBase + domeH * 0.5f + domeH * 0.5f;   // 球顶 ≈ domeBase + domeH
            float lanternBottom = domeBase + domeH * 0.86f;
            if (domeTop < lanternBottom) lanternBottom = domeTop - 0.35f;
            Greybox.DecoCyl(t, name + "_Lantern", new Vector3(cx, lanternBottom + lanternH * 0.5f, cz), lanternDia, lanternH, trim);
            // 采光亭小窗（深色竖条）
            for (int f = 0; f < 4; f++)
            {
                Greybox.DecoBox(t, name + "_LanternWin_" + f, FacePoint(cx, cz, f, lanternDia * 0.5f + 0.02f, lanternBottom + lanternH * 0.55f, 0f), FaceSize(f, lanternDia * 0.34f, lanternH * 0.5f, 0.08f), dark);
            }
            float cupolaBase = lanternBottom + lanternH;
            float cupolaH = central ? 1.9f : 1.5f;
            Greybox.DecoSphere(t, name + "_Cupola", new Vector3(cx, cupolaBase + cupolaH * 0.42f, cz), new Vector3(lanternDia * 1.15f, cupolaH, lanternDia * 1.15f), dome);
            float finialY = cupolaBase + cupolaH * 0.82f;
            Greybox.DecoSphere(t, name + "_FinialOrb", new Vector3(cx, finialY + 0.22f, cz), Vector3.one * (central ? 0.46f : 0.38f), gold);
            float crossBase = finialY + 0.48f;
            float crossH = topY - crossBase;
            Greybox.DecoBox(t, name + "_CrossV", new Vector3(cx, crossBase + crossH * 0.5f, cz), new Vector3(0.13f, crossH, 0.13f), gold);
            Greybox.DecoBox(t, name + "_CrossH", new Vector3(cx, crossBase + crossH * 0.68f, cz), new Vector3(central ? 0.86f : 0.68f, 0.13f, 0.13f), gold);
        }

        /// <summary>四棱台面方向：f=0 南(-z)、1 北(+z)、2 东(+x)、3 西(-x)；offset 为沿法线外移量，side 为沿面切向偏移。</summary>
        static Vector3 FacePoint(float cx, float cz, int f, float offset, float y, float side)
        {
            if (f == 0) return new Vector3(cx + side, y, cz - offset);
            if (f == 1) return new Vector3(cx + side, y, cz + offset);
            if (f == 2) return new Vector3(cx + offset, y, cz + side);
            return new Vector3(cx - offset, y, cz + side);
        }

        static Vector3 FaceSize(int f, float width, float height, float depth)
        {
            return (f == 0 || f == 1) ? new Vector3(width, height, depth) : new Vector3(depth, height, width);
        }

        static Quaternion FaceCylinderRot(int f)
        {
            return (f == 0 || f == 1) ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.Euler(0f, 0f, 90f);
        }

        // =====================================================================
        // 5) 双印门（Cathedral_SealDoor，设计 az=250，锚点 266）
        // =====================================================================

        static void BuildSealDoor()
        {
            float az = 250f;
            GameObject root = Greybox.CreateRoot("Cathedral_SealDoor");
            Transform e = root.transform;
            Material trim = MaterialLibrary.CathedralWarmTrim;
            Material gold = MaterialLibrary.CathedralGold;
            Material wood = MaterialLibrary.CathedralWood;

            Greybox.DecoBox(e, "SealDoor", P(0f, 5f, 249.85f, az), new Vector3(6f, 10f, 0.35f), wood);
            Greybox.DecoBox(e, "Frame_L", P(-3.4f, 5.25f, 249.7f, az), new Vector3(0.8f, 10.5f, 0.8f), trim);
            Greybox.DecoBox(e, "Frame_R", P(3.4f, 5.25f, 249.7f, az), new Vector3(0.8f, 10.5f, 0.8f), trim);
            Greybox.DecoBox(e, "Frame_T", P(0f, 10.45f, 249.7f, az), new Vector3(7.6f, 0.7f, 0.8f), trim);
            // 门面金饰：中缝 + 上下横带 + 门钉
            Greybox.DecoBox(e, "DoorSeam", P(0f, 5f, 249.65f, az), new Vector3(0.12f, 9.8f, 0.08f), gold);
            Greybox.DecoBox(e, "DoorBand_T", P(0f, 8.9f, 249.65f, az), new Vector3(5.8f, 0.16f, 0.08f), gold);
            Greybox.DecoBox(e, "DoorBand_B", P(0f, 1.2f, 249.65f, az), new Vector3(5.8f, 0.16f, 0.08f), gold);
            GameObject socketL = Greybox.DecoCyl(e, "SealSocket_Hell", P(-0.9f, 4.2f, 249.6f, az), 0.9f, 0.2f, MaterialLibrary.SealDark);
            socketL.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            GameObject socketR = Greybox.DecoCyl(e, "SealSocket_Heaven", P(0.9f, 4.2f, 249.6f, az), 0.9f, 0.2f, MaterialLibrary.SealLight);
            socketR.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            // 门两侧金色尖塔饰
            MortalSceneryBuilder.AddPyramid(e, "DoorPinnacle_L", P(-3.95f, 10.8f, 249.72f, az), new Vector3(0.7f, 2.6f, 0.7f), 0f, gold);
            MortalSceneryBuilder.AddPyramid(e, "DoorPinnacle_R", P(3.95f, 10.8f, 249.72f, az), new Vector3(0.7f, 2.6f, 0.7f), 0f, gold);
            Greybox.Marker(e, "Marker_双印门_两枚印槽", P(0f, 4.2f, 249.5f, az));

            Greybox.DisableSmallShadows(root, Greybox.MortalShadowMinSize);
            Greybox.SavePrefab(root, AssetPaths.CatNewCathedral, "Cathedral_SealDoor");
        }
    }
}
