using UnityEngine;
using ShengNv.Core;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 地狱关「曲折主街」模块（Street_Hell，锚点 = 火刑场北走廊出口 z=35）。
    /// 路线不再是直线，而是带四次折转的 S 形：入口小院 → 东向石坡上行(+3.0) → 东侧高台广场
    /// → 北向石坡下行(0.8) → 西向横街（上坡 2.8 再下坡 0.8）→ 西侧转角 → 北向石坡上行(2.6)
    /// → 东向长坡下行(0) → 圣门前小院 → 旧教堂前院。
    /// 模块只含静态几何、嵌套民居与视觉外圈地面；灯光 / 检查点 / 火盆 / 粒子由 HellLevelBuilder 负责。
    /// 坐标约定：本文件内全部按「世界坐标 z」书写，写入 Prefab 时统一减去 AZ（35）转为局部坐标。
    /// </summary>
    public static class HellRouteBuilder
    {
        public const float AZ = 35f;

        static Vector3 V(float x, float y, float z)
        {
            return new Vector3(x, y, z - AZ);
        }

        // =====================================================================
        // 基础几何工具
        // =====================================================================

        /// <summary>实心台地/平台：从 bottom 到 top 的方块（顶面为可行走表面）。</summary>
        static void Pad(Transform p, string name, float x0, float x1, float z0, float z1, float top, Material mat, float bottom = -0.6f)
        {
            Vector3 c = new Vector3((x0 + x1) * 0.5f, (top + bottom) * 0.5f, (z0 + z1) * 0.5f - AZ);
            Vector3 s = new Vector3(x1 - x0, top - bottom, z1 - z0);
            Greybox.Box(p, name, c, s, mat);
        }

        /// <summary>斜坡：顶面从 from 线性过渡到 to（均为表面中心点），水平宽度 width 沿局部 X。带碰撞。</summary>
        static void Slope(Transform p, string name, Vector3 from, Vector3 to, float width, float thickness, Material mat)
        {
            Vector3 dir = to - from;
            float len = dir.magnitude;
            Quaternion rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            Vector3 mid = (from + to) * 0.5f;
            Vector3 center = mid - rot * Vector3.up * (thickness * 0.5f);
            GameObject go = Greybox.Box(p, name, center, new Vector3(width, thickness, len), mat);
            go.transform.rotation = rot;
        }

        // ---------- 边界墙（从 y=-0.5 起，顶高 top；带压顶石） ----------

        static void WallZDir(Transform p, string name, float x, float z0, float z1, float top, Material wall, Material trim, float ext = 0.3f)
        {
            float lz0 = z0 - ext - AZ, lz1 = z1 + ext - AZ;
            float len = lz1 - lz0;
            float baseY = -0.5f;
            Greybox.WallX(p, name, x, (lz0 + lz1) * 0.5f, len, top - baseY, 0.7f, wall, baseY);
            Greybox.DecoBox(p, name + "_Cap", new Vector3(x, top + 0.14f, (lz0 + lz1) * 0.5f), new Vector3(0.95f, 0.28f, len + 0.3f), trim);
        }

        static void WallXDir(Transform p, string name, float z, float x0, float x1, float top, Material wall, Material trim, float ext = 0.3f)
        {
            float lx0 = x0 - ext, lx1 = x1 + ext;
            float len = lx1 - lx0;
            float lz = z - AZ;
            float baseY = -0.5f;
            Greybox.WallZ(p, name, lz, (lx0 + lx1) * 0.5f, len, top - baseY, 0.7f, wall, baseY);
            Greybox.DecoBox(p, name + "_Cap", new Vector3((lx0 + lx1) * 0.5f, top + 0.14f, lz), new Vector3(len + 0.3f, 0.28f, 0.95f), trim);
        }

        /// <summary>民居实例：yaw 0 = 正面朝 ±x（A/B 朝 +x，C/D 朝 -x）；yaw 90 = A/B 朝 -z（南），C/D 朝 +z（北）。</summary>
        static void House(Transform p, string name, string prefab, float x, float y, float z, float yaw)
        {
            var house = Greybox.Instantiate(prefab, AssetPaths.CatResidential, p, V(x, y, z), Quaternion.Euler(0f, yaw, 0f), name);
            if (!house) return;
            Vector3 position = house.transform.position;
            position.y = SillElevation(p, house.transform, position.y);
            house.transform.position = position;
        }

        // Use the uphill edge of the 2.42 m stone sill. Work in the road boxes'
        // local frames so the result is independent of the physics update order.
        static float SillElevation(Transform street, Transform house, float fallback)
        {
            Transform door = house.Find("Geometry_Door");
            if (!door) return fallback;
            float face = Mathf.Sign(door.localPosition.x);
            Vector3 centre = house.TransformPoint(new Vector3(face * 5.05f, 0, door.localPosition.z));
            float height = float.NegativeInfinity;
            foreach (Transform road in street)
            {
                if (!road.name.StartsWith("Pad_") && !road.name.StartsWith("Ramp_")) continue;
                Vector3 normal = road.up;
                if (normal.y < .5f) continue;
                Vector3 surface = road.TransformPoint(Vector3.up * .5f);
                for (int i = -1; i <= 1; i++)
                {
                    Vector3 sample = centre + house.forward * (1.22f * i);
                    sample.y += Vector3.Dot(surface - sample, normal) / normal.y;
                    Vector3 local = road.InverseTransformPoint(sample);
                    if (Mathf.Abs(local.x) <= .5001f && Mathf.Abs(local.z) <= .5001f)
                        height = Mathf.Max(height, sample.y);
                }
            }
            // Background houses behind closed perimeter walls have no road below them.
            return float.IsNegativeInfinity(height) ? fallback : Mathf.Round(height * 1000f) * .001f;
        }

        // =====================================================================
        // 主入口
        // =====================================================================

        public static void Build()
        {
            GameObject root = Greybox.CreateRoot("Street_Hell");
            Transform g = root.transform;

            Material ground = MaterialLibrary.GroundHell;
            Material stone = MaterialLibrary.ChurchStoneHell;
            Material wall = MaterialLibrary.WallHellDark;
            Material trim = MaterialLibrary.HellGateTrim;

            // ---------- 视觉外圈地面（无碰撞，防止越过墙头时看到红天空洞） ----------
            Greybox.DecoBox(g, "Outer_Ground_Visual", new Vector3(0f, -0.05f, 82f - AZ), new Vector3(150f, 0.06f, 140f), ground);

            // ---------- 地面 / 坡道 ----------
            // 入口小院（火刑场走廊 → 东向坡底）
            Pad(g, "Pad_CourtA", -8f, 8f, 35f, 48f, 0f, ground);   // 与火刑场北走廊地面在 z=35 相接，不重叠避免闪面
            // 东向石坡：x 6→24 上行 0→3.0
            Slope(g, "Ramp_EastUp", V(6f, 0f, 41f), V(24f, 3.0f, 41f), 10f, 1.6f, ground);
            // 东侧高台（广场）：x 24..58, z 16..60，顶面 3.0（战斗空间：34×44）
            Pad(g, "Pad_PlazaEast", 24f, 58f, 16f, 60f, 3.0f, stone);
            // 北向石坡：z 60→80 下行 3.0→0.8
            Slope(g, "Ramp_EastDown", V(33f, 3.0f, 60f), V(33f, 0.8f, 80f), 10f, 1.6f, ground);
            // 东侧转角平台：x 28..38, z 80..98，y=0.8
            Pad(g, "Pad_CornerEast", 28f, 38f, 80f, 98f, 0.8f, ground);
            // 西向横街上坡 0.8→2.8（x 28→12）
            Slope(g, "Ramp_CrossUp", V(28f, 0.8f, 93f), V(12f, 2.8f, 93f), 10f, 1.4f, ground);
            // 中段平台（战斗空间）：x -12..12, z 84..102, y=2.8（24×18）
            Pad(g, "Pad_CrossMid", -12f, 12f, 84f, 102f, 2.8f, ground);
            // 西段下坡 2.8→0.8（x -12→-28）
            Slope(g, "Ramp_CrossDown", V(-12f, 2.8f, 93f), V(-28f, 0.8f, 93f), 10f, 1.4f, ground);
            // 西侧转角平台：x -38..-28, z 88..98, y=0.8
            Pad(g, "Pad_CornerWest", -38f, -28f, 88f, 98f, 0.8f, ground);
            // 北向石坡（西侧）：z 98→114 上行 0.8→2.6
            Slope(g, "Ramp_WestUp", V(-33f, 0.8f, 98f), V(-33f, 2.6f, 114f), 10f, 1.4f, ground);
            // 西北转角平台：x -38..-28, z 114..129, y=2.6
            Pad(g, "Pad_CornerNW", -38f, -28f, 114f, 129f, 2.6f, ground);
            // 东向长坡下行 2.6→0（x -28→-8）
            Slope(g, "Ramp_FinalDown", V(-28f, 2.6f, 124f), V(-8f, 0f, 124f), 10f, 1.4f, ground);
            // 终点平段：x -8..8, z 119..129
            Pad(g, "Pad_FinalFlat", -8f, 8f, 119f, 129f, 0f, ground);
            // 圣门前小院：x -8..8, z 129..136（北接旧教堂前院）
            Pad(g, "Pad_CourtD", -8f, 8f, 129f, 135f, 0f, ground); // 与旧教堂前院地面在 z=135 相接，不重叠

            // ---------- 边界墙 ----------
            // 入口小院
            WallZDir(g, "W_CourtA_W", -8f, 35f, 48f, 4.0f, wall, trim);
            WallXDir(g, "W_CourtA_N", 48f, -8f, 8f, 4.0f, wall, trim);
            WallXDir(g, "W_CourtA_S_L", 35f, -8f, -5f, 4.0f, wall, trim);
            WallXDir(g, "W_CourtA_S_R", 35f, 5f, 8f, 4.0f, wall, trim);
            WallZDir(g, "W_CourtA_E_S", 8f, 35f, 36f, 4.0f, wall, trim);
            WallZDir(g, "W_CourtA_E_N", 8f, 46f, 48f, 4.0f, wall, trim);

            // 东向石坡两侧
            WallXDir(g, "W_RampEast_S", 36f, 8f, 24f, 5.4f, wall, trim);
            WallXDir(g, "W_RampEast_N", 46f, 8f, 24f, 5.4f, wall, trim);

            // 东侧高台（广场 24..58 × 16..60）四边
            WallZDir(g, "W_Plaza_W_S", 24f, 16f, 36f, 6.0f, wall, trim);
            WallZDir(g, "W_Plaza_W_N", 24f, 46f, 60f, 6.0f, wall, trim);
            WallXDir(g, "W_Plaza_S", 16f, 24f, 58f, 6.0f, wall, trim);
            WallZDir(g, "W_Plaza_E", 58f, 16f, 60f, 6.0f, wall, trim);
            WallXDir(g, "W_Plaza_N_L", 60f, 24f, 28f, 6.0f, wall, trim);
            WallXDir(g, "W_Plaza_N_R", 60f, 38f, 58f, 6.0f, wall, trim);

            // 东向街道（下行坡 + 东转角）
            WallZDir(g, "W_EastRoad_W", 28f, 60f, 88f, 6.0f, wall, trim);
            WallZDir(g, "W_EastRoad_E", 38f, 60f, 98f, 6.0f, wall, trim);
            WallXDir(g, "W_CornerEast_N", 98f, 28f, 38f, 6.0f, wall, trim);

            // 西向横街（两侧长墙）+ 中段战斗平台（x -12..12, z 84..102）
            WallXDir(g, "W_Cross_S_W", 88f, -38f, -12f, 6.0f, wall, trim);
            WallXDir(g, "W_Cross_S_E", 88f, 12f, 28f, 6.0f, wall, trim);
            WallXDir(g, "W_Cross_N_W", 98f, -28f, -12f, 6.0f, wall, trim);
            WallXDir(g, "W_Cross_N_E", 98f, 12f, 28f, 6.0f, wall, trim);
            WallZDir(g, "W_CrossPlaza_W_S", -12f, 84f, 88f, 6.0f, wall, trim);
            WallZDir(g, "W_CrossPlaza_W_N", -12f, 98f, 102f, 6.0f, wall, trim);
            WallZDir(g, "W_CrossPlaza_E_S", 12f, 84f, 88f, 6.0f, wall, trim);
            WallZDir(g, "W_CrossPlaza_E_N", 12f, 98f, 102f, 6.0f, wall, trim);
            WallXDir(g, "W_CrossPlaza_S", 84f, -12f, 12f, 6.0f, wall, trim);
            WallXDir(g, "W_CrossPlaza_N", 102f, -12f, 12f, 6.0f, wall, trim);
            WallZDir(g, "W_CornerWest_W", -38f, 88f, 98f, 6.0f, wall, trim);

            // 西侧上行坡
            WallZDir(g, "W_WestRoad_W", -38f, 98f, 114f, 5.8f, wall, trim);
            WallZDir(g, "W_WestRoad_E", -28f, 98f, 114f, 5.8f, wall, trim);

            // 西北转角平台（南侧 z=114 与西侧上行坡顶直接相接，不放墙）
            WallZDir(g, "W_CornerNW_W", -38f, 114f, 129f, 5.8f, wall, trim);
            WallXDir(g, "W_CornerNW_N", 129f, -38f, -28f, 5.8f, wall, trim);
            WallZDir(g, "W_CornerNW_E", -28f, 114f, 119f, 5.8f, wall, trim);

            // 终点长坡 + 圣门前小院
            WallXDir(g, "W_Final_S", 119f, -28f, 8f, 5.8f, wall, trim);
            WallXDir(g, "W_Final_N", 129f, -28f, -8f, 5.8f, wall, trim);
            WallZDir(g, "W_CourtD_W", -8f, 129f, 135f, 3.4f, wall, trim);
            WallZDir(g, "W_Final_E", 8f, 119f, 135f, 3.4f, wall, trim);

            // ---------- 民居（嵌套 Prefab，正面贴墙） ----------
            // 入口小院
            House(g, "H_CourtA_N", "House_Hell_A", 0f, 0f, 52f, 90f);
            House(g, "H_CourtA_W", "House_Hell_B", -12f, 0f, 41f, 0f);
            // 东向石坡两侧
            House(g, "H_RampEast_S", "House_Hell_C", 13f, 0f, 32f, 90f);
            House(g, "H_RampEast_N", "House_Hell_B", 11f, 0f, 50f, 90f);
            // 东侧高台广场（台上 y=3.0）：南排 3 栋（z 18..26）+ 东排 2 栋（x 50..58），中部留 26×34 战斗区
            House(g, "H_Plaza_S1", "House_Hell_C", 31.5f, 3.0f, 22f, 90f);
            House(g, "H_Plaza_S2", "House_Hell_D", 42.5f, 3.0f, 22f, 90f);
            House(g, "H_Plaza_S3", "House_Hell_C", 53f, 3.0f, 22f, 90f);
            House(g, "H_Plaza_E1", "House_Hell_C", 54f, 3.0f, 37f, 0f);
            House(g, "H_Plaza_E2", "House_Hell_D", 54f, 3.0f, 48f, 0f);
            // 广场西墙外（地面层）
            House(g, "H_Plaza_W", "House_Hell_A", 20f, 0f, 53f, 0f);
            // 西向横街 南侧（面向北；中段战斗区 x -12..12 的民居退到 z=80，两侧避开平台）
            House(g, "H_Cross_S1", "House_Hell_C", -25f, 0f, 84f, 90f);
            House(g, "H_Cross_S2", "House_Hell_D", -17f, 0f, 84f, 90f);
            House(g, "H_Cross_S3", "House_Hell_C", -5f, 0f, 80f, 90f);
            House(g, "H_Cross_S4", "House_Hell_D", 5f, 0f, 80f, 90f);
            House(g, "H_Cross_S5", "House_Hell_C", 23f, 0f, 84f, 90f);
            // 西向横街 北侧（面向南；中段战斗区民居退到 z=106）
            House(g, "H_Cross_N1", "House_Hell_A", -17f, 0f, 102f, 90f);
            House(g, "H_Cross_N2", "House_Hell_B", -5f, 0f, 106f, 90f);
            House(g, "H_Cross_N3", "House_Hell_A", 5f, 0f, 106f, 90f);
            House(g, "H_Cross_N4", "House_Hell_B", 17.5f, 0f, 102f, 90f);
            House(g, "H_Cross_N5", "House_Hell_A", 27f, 0f, 102f, 90f);
            // 西侧上行坡两侧
            House(g, "H_WestRd_W1", "House_Hell_A", -42f, 0f, 104f, 0f);
            House(g, "H_WestRd_W2", "House_Hell_B", -42f, 0f, 113f, 0f);
            House(g, "H_WestRd_E1", "House_Hell_C", -24f, 0f, 104f, 0f);
            House(g, "H_WestRd_E2", "House_Hell_D", -24f, 0f, 113f, 0f);
            // 终点长坡 南侧（面向北）
            House(g, "H_Final_S1", "House_Hell_C", -12f, 0f, 115f, 90f);
            House(g, "H_Final_S2", "House_Hell_D", 0f, 0f, 115f, 90f);
            House(g, "H_Final_S3", "House_Hell_C", 12f, 0f, 115f, 90f);
            // 终点长坡 北侧（面向南；避开旧教堂前院 x -13..13）
            House(g, "H_Final_N_W", "House_Hell_A", -22f, 0f, 133f, 90f);
            House(g, "H_Final_N_E", "House_Hell_B", 19f, 0f, 133f, 90f);

            // ---------- 广场残破圣女像（放在广场东北角，中央留给精英战斗） ----------
            Greybox.Instantiate("Prop_Statue_BrokenSaint", AssetPaths.CatResidential, g, V(45.5f, 3.0f, 56f), null, "Prop_PlazaStatue");

            // ---------- 路标 ----------
            Greybox.Marker(g, "Marker_东向石坡_上行", V(15f, 0.6f, 41f));
            Greybox.Marker(g, "Marker_东侧高台广场", V(37f, 3.0f, 42f));
            Greybox.Marker(g, "Marker_广场精英战场", V(37f, 3.0f, 43f));
            Greybox.Marker(g, "Marker_北向石坡_下行", V(33f, 1.9f, 70f));
            Greybox.Marker(g, "Marker_西向横街_上坡", V(18f, 2.05f, 93f));
            Greybox.Marker(g, "Marker_西向横街_高点", V(0f, 2.8f, 93f));
            Greybox.Marker(g, "Marker_横街精英战场", V(0f, 2.8f, 93f));
            Greybox.Marker(g, "Marker_西向横街_下坡", V(-18f, 2.05f, 93f));
            Greybox.Marker(g, "Marker_西侧上行坡", V(-33f, 1.7f, 106f));
            Greybox.Marker(g, "Marker_终点长坡_下行", V(-18f, 1.3f, 124f));
            Greybox.Marker(g, "Marker_圣门前小院", V(0f, 0f, 132f));

            Greybox.SavePrefab(root, AssetPaths.CatResidential, "Street_Hell");
        }
    }
}
