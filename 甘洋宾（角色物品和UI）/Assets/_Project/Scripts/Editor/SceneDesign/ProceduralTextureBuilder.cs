using System.IO;
using UnityEditor;
using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 程序化 PBR 风格贴图生成器：为写实画风生成可平铺（seamless）的 PNG 贴图，
    /// 输出到 Assets/_Project/Art/Textures/Generated/，配合 ShengNv/LitTriplanar 世界空间三向投影材质使用。
    /// 全部使用确定性噪声（value noise / fbm / worley），不依赖外部素材，可重复构建。
    /// </summary>
    public static class ProceduralTextureBuilder
    {
        const int Size = 512;

        public static void BuildAll()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "_Project/Art/Textures/Generated"));
            AssetDatabase.Refresh();

            BuildBasaltGround();
            BuildStoneWall();
            BuildChurchStone();
            BuildRock();
            BuildCharredWood();
            BuildSlateRoof();
            BuildAsh();
            BuildGateStone();
            BuildSoftParticle();

            AssetDatabase.Refresh();
        }

        // =====================================================================
        // 噪声工具（带周期回绕，保证贴图可无缝平铺）
        // =====================================================================

        static int Mod(int a, int m)
        {
            int r = a % m;
            return r < 0 ? r + m : r;
        }

        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393) + (uint)(y * 668265263) + (uint)(seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        static float VNoise(float u, float v, int period, int seed)
        {
            float x = u * period, y = v * period;
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            int xa = Mod(x0, period), xb = Mod(x0 + 1, period);
            int ya = Mod(y0, period), yb = Mod(y0 + 1, period);
            float a = Hash(xa, ya, seed), b = Hash(xb, ya, seed);
            float c = Hash(xa, yb, seed), d = Hash(xb, yb, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        static float Fbm(float u, float v, int period, int octaves, int seed)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            int p = period;
            for (int o = 0; o < octaves; o++)
            {
                sum += amp * VNoise(u, v, p, seed + o * 17);
                norm += amp;
                amp *= 0.5f;
                p *= 2;
            }
            return sum / norm;
        }

        static float Ridged(float u, float v, int period, int octaves, int seed)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            int p = period;
            for (int o = 0; o < octaves; o++)
            {
                float n = VNoise(u, v, p, seed + o * 31);
                sum += amp * (1f - Mathf.Abs(n * 2f - 1f));
                norm += amp;
                amp *= 0.5f;
                p *= 2;
            }
            return sum / norm;
        }

        static void Worley(float u, float v, int period, int seed, out float f1, out float f2)
        {
            float x = u * period, y = v * period;
            int cx = Mathf.FloorToInt(x), cy = Mathf.FloorToInt(y);
            f1 = 9f; f2 = 9f;
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int gx = cx + dx, gy = cy + dy;
                    int wx = Mod(gx, period), wy = Mod(gy, period);
                    float px = gx + 0.15f + 0.7f * Hash(wx, wy, seed);
                    float py = gy + 0.15f + 0.7f * Hash(wx, wy, seed + 101);
                    float d = (px - x) * (px - x) + (py - y) * (py - y);
                    if (d < f1) { f2 = f1; f1 = d; }
                    else if (d < f2) { f2 = d; }
                }
            }
            f1 = Mathf.Sqrt(f1);
            f2 = Mathf.Sqrt(f2);
        }

        static float Smooth(float x, float a, float b)
        {
            if (Mathf.Approximately(a, b)) return x >= b ? 1f : 0f;
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        static Color C(float r, float g, float b)
        {
            return new Color(r, g, b, 1f);
        }

        static Color Mul(Color c, float k)
        {
            return new Color(c.r * k, c.g * k, c.b * k, 1f);
        }

        static Color Mix(Color a, Color b, float t)
        {
            t = Mathf.Clamp01(t);
            return new Color(Mathf.Lerp(a.r, b.r, t), Mathf.Lerp(a.g, b.g, t), Mathf.Lerp(a.b, b.b, t), 1f);
        }

        // =====================================================================
        // 砖石排布：返回灰缝遮罩与砖块编号（可无缝）
        // =====================================================================

        static void Bricks(float u, float v, int rows, int cols, float mortar, int seed,
            out float mask, out float edgeDist, out int rowOut, out int colOut)
        {
            float y = v * rows;
            int row = Mathf.FloorToInt(y);
            float fy = y - row;
            int rowMod = Mod(row, rows);
            float off = (rowMod % 2 == 0) ? 0f : 0.5f;
            float x = u * cols + off;
            int col = Mathf.FloorToInt(x);
            float fx = x - col;
            int colMod = Mod(col, cols);

            float du = Mathf.Min(fx, 1f - fx) / cols;
            float dv = Mathf.Min(fy, 1f - fy) / rows;
            float d = Mathf.Min(du, dv);

            // 边缘缺口，避免砖块过于规整
            float chip = (VNoise(u, v, 64, seed + 7) - 0.5f) * 0.010f;
            edgeDist = d + chip;
            mask = Smooth(edgeDist, mortar * 0.35f, mortar * 1.1f);
            rowOut = rowMod;
            colOut = colMod;
        }

        // =====================================================================
        // 保存与导入设置
        // =====================================================================

        static void Save(string name, Color[] pixels)
        {
            Texture2D tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            tex.SetPixels(pixels);
            tex.Apply();
            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);

            string path = AssetPaths.Texture("Generated", name);
            File.WriteAllBytes(path, png);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Default;
                imp.sRGBTexture = true;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.filterMode = FilterMode.Trilinear;
                imp.anisoLevel = 4;
                imp.mipmapEnabled = true;
                imp.maxTextureSize = 512;
                imp.textureCompression = TextureImporterCompression.CompressedHQ;
                imp.SaveAndReimport();
            }
            Debug.Log("[SceneDesign] 生成贴图: " + path);
        }

        // =====================================================================
        // 1) 玄武岩地面：暗色火山岩 + 裂纹网络 + 碎石
        // =====================================================================

        static void BuildBasaltGround()
        {
            Color[] px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size;
                    float n1 = Fbm(u, v, 3, 5, 11);
                    float n2 = Fbm(u, v, 12, 4, 23);
                    float n3 = Fbm(u, v, 40, 3, 37);

                    Worley(u, v, 6, 41, out float f1, out float f2);
                    float crack = 1f - Smooth(f2 - f1, 0.0f, 0.085f);
                    Worley(u, v, 16, 53, out float g1, out float g2);
                    float pebble = 1f - Smooth(g1, 0.12f, 0.42f);

                    Color a = C(0.155f, 0.145f, 0.14f);
                    Color b = C(0.235f, 0.185f, 0.15f);
                    Color c = C(0.07f, 0.065f, 0.065f);
                    float m = Mathf.Clamp01(n1 * 1.3f + n2 * 0.55f - 0.42f);
                    Color col = Mix(a, b, m * 0.75f);
                    col = Mix(col, c, crack * 0.86f);
                    col = Mix(col, Mul(b, 1.15f), pebble * 0.30f * (1f - crack));

                    // 12-24 视觉调参：加深颗粒明暗反差，地面更硬朗
                    float grain = 0.76f + 0.44f * n2 + 0.18f * n3;
                    col = Mul(col, grain);

                    // 零星灰白灰烬颗粒
                    float speck = Hash(x, y, 7);
                    if (speck > 0.992f) col = Mix(col, C(0.5f, 0.47f, 0.44f), 0.45f);

                    px[y * Size + x] = col;
                }
            }
            Save("tex_basalt_ground", px);
        }

        // =====================================================================
        // 2) 条石墙：大块方石 + 灰缝 + 烟熏污渍
        // =====================================================================

        static void BuildStoneWall()
        {
            Color[] px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size;
                    Bricks(u, v, 8, 4, 0.016f, 61, out float mask, out float edge, out int row, out int brickCol);

                    float tone = Hash(brickCol, row, 67);
                    float grunge = Fbm(u, v, 5, 4, 71);
                    float fine = Fbm(u, v, 24, 3, 73);
                    float streak = Fbm(u, v * 0.35f, 10, 3, 79);
                    float pit = VNoise(u, v, 96, 83);

                    Color stone = C(0.40f, 0.37f, 0.34f);
                    Color stoneDark = C(0.25f, 0.23f, 0.21f);
                    Color mortar = C(0.075f, 0.070f, 0.066f);

                    // 12-24 视觉调参：拉大块间明暗差 + 强化倒角高光，石墙更硬朗
                    float k = 0.60f + 0.66f * tone;
                    k *= 0.74f + 0.38f * grunge;
                    k *= 0.84f + 0.30f * fine;
                    Color col = Mul(Mix(stoneDark, stone, 0.35f + 0.65f * grunge), k);

                    // 竖向烟熏 / 水渍
                    float stain = Smooth(streak, 0.55f, 0.85f);
                    col = Mix(col, C(0.11f, 0.10f, 0.095f), stain * 0.58f);

                    // 麻点
                    if (pit < 0.06f) col = Mul(col, 0.55f);

                    // 灰缝：更暗、带一点凹槽阴影
                    col = Mix(mortar, col, mask);
                    // 砖边缘受光高光（轻微倒角感）
                    float bevel = Smooth(edge, 0.006f, 0.018f) * (1f - Smooth(edge, 0.022f, 0.05f));
                    col = Mul(col, 1f + bevel * 0.16f);

                    px[y * Size + x] = col;
                }
            }
            Save("tex_stone_wall", px);
        }

        // =====================================================================
        // 3) 教堂石材：更大块、更风化、更暗
        // =====================================================================

        static void BuildChurchStone()
        {
            Color[] px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size;
                    Bricks(u, v, 4, 2, 0.014f, 91, out float mask, out float edge, out int row, out int brickCol);

                    float tone = Hash(brickCol, row, 97);
                    float grunge = Fbm(u, v, 4, 5, 101);
                    float fine = Fbm(u, v, 20, 3, 103);
                    float drip = Fbm(u * 0.6f, v, 8, 4, 107);
                    Worley(u, v, 7, 109, out float f1, out float f2);
                    float crack = (1f - Smooth(f2 - f1, 0.0f, 0.03f)) * Smooth(Fbm(u, v, 6, 3, 111), 0.45f, 0.7f);

                    Color stone = C(0.35f, 0.33f, 0.31f);
                    Color stoneDark = C(0.20f, 0.19f, 0.18f);
                    Color mortar = C(0.075f, 0.07f, 0.068f);

                    float k = 0.60f + 0.66f * tone;
                    k *= 0.72f + 0.40f * grunge;
                    k *= 0.85f + 0.28f * fine;
                    Color col = Mul(Mix(stoneDark, stone, 0.3f + 0.7f * grunge), k);

                    col = Mix(col, C(0.085f, 0.08f, 0.078f), Smooth(drip, 0.58f, 0.9f) * 0.55f);
                    col = Mul(col, 1f - crack * 0.62f);

                    col = Mix(mortar, col, mask);
                    float bevel = Smooth(edge, 0.005f, 0.016f) * (1f - Smooth(edge, 0.02f, 0.045f));
                    col = Mul(col, 1f + bevel * 0.14f);

                    px[y * Size + x] = col;
                }
            }
            Save("tex_church_stone", px);
        }

        // =====================================================================
        // 4) 岩石：断裂面 + 层理
        // =====================================================================

        static void BuildRock()
        {
            Color[] px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size;
                    float ridge = Ridged(u, v, 4, 5, 131);
                    float n1 = Fbm(u, v, 6, 4, 137);
                    float n2 = Fbm(u, v, 28, 3, 139);
                    Worley(u, v, 5, 149, out float f1, out float f2);
                    float crevice = 1f - Smooth(f2 - f1, 0.0f, 0.07f);
                    float strata = 0.5f + 0.5f * Mathf.Sin((v * 14f + n1 * 2.6f) * Mathf.PI * 2f);

                    Color dark = C(0.085f, 0.078f, 0.072f);
                    Color mid = C(0.21f, 0.185f, 0.165f);
                    Color warm = C(0.28f, 0.21f, 0.165f);

                    Color col = Mix(dark, mid, Mathf.Clamp01(ridge * 1.1f + n1 * 0.35f - 0.25f));
                    col = Mix(col, warm, Mathf.Clamp01((n1 - 0.5f) * 1.2f) * 0.45f);
                    col = Mix(col, dark, crevice * 0.75f);
                    col = Mul(col, 0.80f + 0.25f * strata + 0.2f * n2);

                    px[y * Size + x] = col;
                }
            }
            Save("tex_rock", px);
        }

        // =====================================================================
        // 5) 炭化木：竖向木板 + 焦黑木纹
        // =====================================================================

        static void BuildCharredWood()
        {
            Color[] px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size;
                    int planks = 4;
                    float px_ = u * planks;
                    int plank = Mathf.FloorToInt(px_);
                    float fx = px_ - plank;
                    float gap = Mathf.Min(fx, 1f - fx);

                    float warp = Fbm(u, v, 6, 3, 157);
                    float grain = Fbm((u + warp * 0.02f), v * 0.22f, 22, 4, 163);
                    float fineGrain = Fbm(u, v * 0.12f, 64, 2, 167);
                    float crackN = Ridged(u * 1.0f, v * 0.18f, 8, 3, 173);
                    float crack = Smooth(crackN, 0.78f, 0.95f);

                    Color charBlack = C(0.055f, 0.048f, 0.042f);
                    Color charBrown = C(0.16f, 0.115f, 0.085f);
                    Color ashGrey = C(0.24f, 0.225f, 0.21f);

                    Color col = Mix(charBlack, charBrown, Mathf.Clamp01(grain * 1.25f - 0.15f));
                    col = Mul(col, 0.75f + 0.4f * fineGrain);
                    col = Mix(col, charBlack, crack * 0.8f);
                    // 板缝
                    float seam = 1f - Smooth(gap, 0.0f, 0.035f);
                    col = Mix(col, C(0.02f, 0.018f, 0.016f), seam * 0.85f);
                    // 板间色差 + 顶部灰化
                    col = Mul(col, 0.82f + 0.36f * Hash(plank, 0, 179));
                    col = Mix(col, ashGrey, Smooth(Fbm(u, v, 4, 3, 181), 0.62f, 0.9f) * 0.28f);

                    px[y * Size + x] = col;
                }
            }
            Save("tex_wood_charred", px);
        }

        // =====================================================================
        // 6) 石板瓦屋顶
        // =====================================================================

        static void BuildSlateRoof()
        {
            Color[] px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size;
                    Bricks(u, v, 10, 6, 0.02f, 191, out float mask, out float edge, out int row, out int brickCol);

                    float tone = Hash(brickCol, row, 193);
                    float n = Fbm(u, v, 8, 3, 197);
                    Color slate = C(0.155f, 0.15f, 0.16f);
                    Color slateLight = C(0.24f, 0.23f, 0.24f);
                    Color gap = C(0.045f, 0.042f, 0.045f);

                    Color c = Mix(slate, slateLight, tone * 0.75f);
                    c = Mul(c, 0.82f + 0.34f * n);
                    // 下缘更暗（叠压阴影）
                    float fy = (v * 10f) % 1f;
                    c = Mul(c, 0.78f + 0.3f * fy);
                    c = Mix(gap, c, mask);
                    px[y * Size + x] = c;
                }
            }
            Save("tex_roof_slate", px);
        }

        // =====================================================================
        // 7) 灰烬
        // =====================================================================

        static void BuildAsh()
        {
            Color[] px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size;
                    float n1 = Fbm(u, v, 4, 4, 211);
                    float n2 = Fbm(u, v, 22, 3, 223);
                    float n3 = VNoise(u, v, 110, 227);

                    Color dark = C(0.17f, 0.16f, 0.15f);
                    Color light = C(0.40f, 0.375f, 0.35f);
                    Color col = Mix(dark, light, Mathf.Clamp01(n1 * 0.9f + n2 * 0.5f - 0.2f));
                    col = Mul(col, 0.82f + 0.32f * n3);
                    if (Hash(x, y, 229) > 0.99f) col = Mix(col, C(0.62f, 0.60f, 0.57f), 0.5f);
                    px[y * Size + x] = col;
                }
            }
            Save("tex_ash", px);
        }

        // =====================================================================
        // 8) 巨门石：大块凿石 + 雕凿痕
        // =====================================================================

        // =====================================================================
        // 9) 粒子柔边贴图（RGB 预乘衰减 + Alpha），避免默认方块粒子
        // =====================================================================

        static void BuildSoftParticle()
        {
            Color[] px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size * 2f - 1f, v = (y + 0.5f) / Size * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.Clamp01(1f - r);
                    a = a * a * (3f - 2f * a);
                    a = Mathf.Pow(a, 1.6f);
                    // 轻微中心亮斑
                    float core = Mathf.Clamp01(1f - r * 1.7f);
                    float v2 = Mathf.Clamp01(a + core * 0.35f);
                    px[y * Size + x] = new Color(v2, v2, v2, v2);
                }
            }
            Save("tex_fx_soft", px);
        }

        static void BuildGateStone()
        {
            Color[] px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size;
                    Bricks(u, v, 4, 2, 0.012f, 239, out float mask, out float edge, out int row, out int brickCol);

                    float tone = Hash(brickCol, row, 241);
                    float grunge = Fbm(u, v, 5, 4, 251);
                    float chisel = Fbm(u, v * 2.2f, 40, 3, 257);
                    float soot = Fbm(u, v, 3, 3, 263);

                    Color stone = C(0.37f, 0.335f, 0.295f);
                    Color stoneDark = C(0.21f, 0.19f, 0.17f);
                    Color mortar = C(0.065f, 0.06f, 0.055f);

                    Color c = Mix(stoneDark, stone, 0.35f + 0.65f * grunge);
                    c = Mul(c, 0.72f + 0.5f * tone);
                    c = Mul(c, 0.86f + 0.24f * chisel);
                    c = Mix(c, C(0.09f, 0.082f, 0.075f), Smooth(soot, 0.55f, 0.85f) * 0.45f);
                    c = Mix(mortar, c, mask);
                    float bevel = Smooth(edge, 0.005f, 0.018f) * (1f - Smooth(edge, 0.022f, 0.05f));
                    c = Mul(c, 1f + bevel * 0.09f);

                    px[y * Size + x] = c;
                }
            }
            Save("tex_gate_stone", px);
        }
    }
}
