using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShengNv.Items
{
    /// <summary>
    /// 列表式背包面板（参考《天国：拯救2》）：全屏 OnGUI，粗糙草纸（旧手稿/账册）风格。
    /// 纸底 = 程序化无缝草纸纹理（斑驳 + 纤维 + 茶渍 + 折痕）+ 边缘老化；边框 = 墨线 + 厚皮革主边 + 黄铜线 + 内暗线，
    /// 外加四角黄铜包角与四边中点菱形钉；文字为墨字，标题/强调用朱砂，选中用茶渍赭色。
    /// 左侧：已装备 6 槽 + 左下角「角色总属性」；中间：分类页签 + 物品列表（可堆叠 ×N）；
    /// 右侧：详情 / 词条 / 与当前装备的差值 + 装备/卸下/丢弃。Tab 开关；Esc 也可关闭。
    /// 只负责画和点：数据与规则全部在子管理器（InventoryManager / EquipmentManager / CharacterManager）里，
    /// 本面板由 UIManager 创建并 Bind(GameManager)，不持有任何业务状态。
    /// 全部视觉（纸底、边框、按钮、光泽）都是运行时用代码生成的贴图；物品图标使用 Resources/ItemIcons 下的图片
    /// （武器 剑/斧/锤/弓/弩 + 防具 布兜帽/皮甲/皮靴，无图的防具与饰品自动回退到占位汉字）。
    /// </summary>
    public class InventoryPanel : MonoBehaviour
    {
        // 逻辑分辨率（按屏幕等比缩放居中）
        const float VW = 1600f, VH = 900f;

        GameManager _root;

        /// <summary>面板是否打开（角色控制器通过 GameManager.IsInventoryOpen 读它）。</summary>
        public bool IsOpen { get; private set; }

        bool _open;
        int _tab;                       // 0 全部 1 武器 2 防具 3 饰品
        ItemStack _selStack;            // 选中的背包堆
        EquipSlot? _selSlot;            // 选中的已装备槽（与 _selStack 二选一）
        Vector2 _listScroll;
        string _toast;
        float _toastUntil;

        // 表头排序状态：_sortKey 0 = 按种类（_topKind 置顶：0 武器 1 防具 2 饰品），1 = 重量，2 = 售价。
        // 重量/售价默认不参与排序；点第 1 次降序、第 2 次升序、第 3 次回到按种类。数量不参与排序。
        int _sortKey;
        bool _sortDesc = true;
        int _topKind;

        readonly List<ItemStack> _rows = new List<ItemStack>();
        readonly List<KeyValuePair<string, string>> _baseLines = new List<KeyValuePair<string, string>>();

        // 色板：草纸底（浅黄褐）+ 墨字 + 朱砂强调。纸面文字用 Gold/Cream/Muted，暗色背景上的页头用 Hdr* 一组。
        static readonly Color Gold = new Color(0.520f, 0.130f, 0.070f, 1f);    // 纸面强调 = 朱砂（标题/选中标签）
        static readonly Color GoldDim = new Color(0.470f, 0.325f, 0.150f, 1f);  // 纸面次强调 = 赭石（小装饰）
        static readonly Color Cream = new Color(0.085f, 0.055f, 0.030f, 1f);    // 纸面主文字 = 浓墨（加深增强对比）
        static readonly Color Muted = new Color(0.270f, 0.200f, 0.125f, 1f);    // 纸面次文字 = 次墨
        static readonly Color UpCol = new Color(0.720f, 0.110f, 0.070f, 1f);    // 变强 = 红（国内习惯）
        static readonly Color DownCol = new Color(0.085f, 0.360f, 0.140f, 1f);  // 变弱 = 绿
        static readonly Color WarnCol = new Color(0.730f, 0.300f, 0.085f, 1f);
        static readonly Color ShadowCol = new Color(0f, 0f, 0f, 0.80f);         // 暗底上的文字投影
        static readonly Color InkShadow = new Color(0.10f, 0.065f, 0.035f, 0.30f); // 纸面上的文字投影

        static readonly Color PaperBase = new Color(0.845f, 0.775f, 0.625f, 1f); // 草纸基色（略提亮，让墨字更跳）
        static readonly Color RuleCol = new Color(0.290f, 0.205f, 0.105f, 0.36f); // 纸面细分隔线
        static readonly Color RuleDia = new Color(0.430f, 0.290f, 0.115f, 0.85f); // 纸面分隔线中央菱形
        static readonly Color InkLine = new Color(0.075f, 0.052f, 0.032f, 1f);    // 墨线（边框最外层/内暗线）
        static readonly Color BrassHi = new Color(0.840f, 0.665f, 0.370f, 1f);   // 黄铜亮
        static readonly Color BrassLo = new Color(0.560f, 0.405f, 0.185f, 1f);   // 黄铜暗

        // 页头（暗背景上）的颜色
        static readonly Color HdrGold = new Color(0.93f, 0.80f, 0.52f, 1f);
        static readonly Color HdrText = new Color(0.88f, 0.82f, 0.70f, 1f);
        static readonly Color HdrMuted = new Color(0.66f, 0.60f, 0.50f, 1f);
        static readonly Color HdrWarn = new Color(0.95f, 0.62f, 0.29f, 1f);

        // 边框各层厚度（逻辑像素）：墨线 / 厚皮革主边 / 黄铜线 / 内暗线
        const float FrameInk = 2.6f;
        const float FrameMain = 8.6f;
        const float FrameBrass = 2.2f;
        const float FrameInner = 1.6f;
        const float FrameTotal = FrameInk + FrameMain + FrameBrass + FrameInner;   // ≈ 15
        const float CornerSize = 54f;

        // 运行时生成的贴图与样式
        Texture2D _texNoise, _texVignette, _texGlow, _texGloss;
        Texture2D _texPaper, _texCorner, _texEdgeT, _texEdgeB, _texEdgeL, _texEdgeR, _texTopLight, _texBotShade;
        GUIStyle _tmp;
        GUIStyle _btn, _btnOn, _rowSel, _rowHover, _slotBg;
        GUIStyle _iconWpn, _iconArmor, _iconAcc;
        GUIStyle _barBg, _barFill, _barFillWarn, _toastBox;

        // 物品图片图标（Resources/ItemIcons/<name>.png，Resources 资产不随面板销毁）：5 种武器 + 四部位×四甲类防具
        static readonly string[] ItemIconNames =
        {
            "icon_wpn_sword", "icon_wpn_axe", "icon_wpn_hammer", "icon_wpn_bow", "icon_wpn_crossbow",
            "icon_arm_head_cloth", "icon_arm_head_leather", "icon_arm_head_mail", "icon_arm_head_plate",
            "icon_arm_chest_cloth", "icon_arm_chest_leather", "icon_arm_chest_mail", "icon_arm_chest_plate",
            "icon_arm_legs_cloth", "icon_arm_legs_leather", "icon_arm_legs_mail", "icon_arm_legs_plate",
            "icon_arm_boots_cloth", "icon_arm_boots_leather", "icon_arm_boots_mail", "icon_arm_boots_plate"
        };
        readonly Dictionary<string, Texture2D> _itemIcons = new Dictionary<string, Texture2D>();

        float _ox, _oy, _scale = 1f;
        Vector2 _mouseV;

        // ───────────────────────── 生命周期 ─────────────────────────

        /// <summary>由 UIManager 调用：注入根管理器并监听切场景。</summary>
        public void Bind(GameManager root)
        {
            if (_root != null) SceneManager.sceneLoaded -= OnSceneLoaded;
            _root = root;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (_open) { _open = false; IsOpen = false; }
            DestroyTextures();
        }

        void DestroyTextures()
        {
            DestroyTex(_texNoise); DestroyTex(_texVignette); DestroyTex(_texGlow); DestroyTex(_texGloss);
            DestroyTex(_texPaper); DestroyTex(_texCorner); DestroyTex(_texEdgeT); DestroyTex(_texEdgeB);
            DestroyTex(_texEdgeL); DestroyTex(_texEdgeR); DestroyTex(_texTopLight); DestroyTex(_texBotShade);
        }

        static void DestroyTex(Texture2D t)
        {
            if (t != null) Destroy(t);
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // 切场景时强制收起（光标由新场景的角色控制器重新锁定）
            if (_open) { _open = false; IsOpen = false; }
            _selStack = null;
            _selSlot = null;
            _toast = null;
        }

        /// <summary>新游戏 / 读档后由 GameManager 调用：清空选中态与滚动位置。</summary>
        public void OnNewGame()
        {
            _selStack = null;
            _selSlot = null;
            _toast = null;
            _listScroll = Vector2.zero;
            _tab = 0;
            _sortKey = 0;
            _sortDesc = true;
            _topKind = 0;
        }

        void Update()
        {
            if (_root == null) return;
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (_open) Close();
                else if (SceneManager.GetActiveScene().name != "Boot") Open();
            }
            else if (_open && Input.GetKeyDown(KeyCode.Escape))
            {
                GameManager.SuppressEscapeFrame = Time.frameCount;
                Close();
            }

            if (_toast != null && Time.unscaledTime > _toastUntil) _toast = null;
        }

        public void Open()
        {
            if (_root == null || _root.Inventory == null || _root.Character == null) return;
            _open = true;
            IsOpen = true;
            _toast = null;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Close()
        {
            _open = false;
            IsOpen = false;
            _toast = null;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Toast(string msg)
        {
            _toast = msg;
            _toastUntil = Time.unscaledTime + 2.2f;
        }

        // ───────────────────────── 运行时贴图 ─────────────────────────

        Texture2D NewTex(int w, int h, TextureWrapMode wrap)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.wrapMode = wrap;
            t.filterMode = FilterMode.Bilinear;
            t.hideFlags = HideFlags.HideAndDontSave;
            return t;
        }

        /// <summary>1×64 竖向渐变（top 在画面上方，bottom 在下方）。</summary>
        Texture2D MakeVGradient(Color top, Color bottom)
        {
            const int H = 64;
            var t = NewTex(1, H, TextureWrapMode.Clamp);
            for (int y = 0; y < H; y++)
                t.SetPixel(0, y, Color.Lerp(bottom, top, y / (float)(H - 1)));
            t.Apply();
            return t;
        }

        /// <summary>圆角 9-slice 贴图：四角圆润、内部竖向渐变、可选描边；配合 GUIStyle.border 使用。</summary>
        Texture2D MakeRounded(int size, float radius, Color top, Color bottom, Color borderCol, float borderW)
        {
            var t = NewTex(size, size, TextureWrapMode.Clamp);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float cx = Mathf.Clamp(px, radius, size - radius);
                    float cy = Mathf.Clamp(py, radius, size - radius);
                    float d = Mathf.Sqrt((px - cx) * (px - cx) + (py - cy) * (py - cy));
                    float cov = Mathf.Clamp01(radius - d + 0.5f);
                    Color col = Color.Lerp(bottom, top, py / size);
                    if (borderW > 0f && d > radius - borderW) col = borderCol;
                    col.a *= cov;
                    t.SetPixel(x, y, col);
                }
            }
            t.Apply();
            return t;
        }

        /// <summary>水平渐变（left 在左）。DrawTexture 拉伸到矩形宽度使用。</summary>
        Texture2D MakeHGradient(Color left, Color right)
        {
            const int W = 64;
            var t = NewTex(W, 1, TextureWrapMode.Clamp);
            for (int x = 0; x < W; x++)
                t.SetPixel(x, 0, Color.Lerp(left, right, x / (float)(W - 1)));
            t.Apply();
            return t;
        }

        /// <summary>可无缝平铺的 value noise 采样（返回 [-1,1]）。u/v ∈ [0,1)。</summary>
        static float SampleNoise(float[] grid, int n, float u, float v)
        {
            float gx = u * n, gy = v * n;
            int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
            float tx = gx - x0, ty = gy - y0;
            tx = tx * tx * (3f - 2f * tx);
            ty = ty * ty * (3f - 2f * ty);
            int ix0 = ((x0 % n) + n) % n, iy0 = ((y0 % n) + n) % n;
            int ix1 = (ix0 + 1) % n, iy1 = (iy0 + 1) % n;
            float a = Mathf.Lerp(grid[iy0 * n + ix0], grid[iy0 * n + ix1], tx);
            float b = Mathf.Lerp(grid[iy1 * n + ix0], grid[iy1 * n + ix1], tx);
            return Mathf.Lerp(a, b, ty);
        }

        /// <summary>
        /// 无缝平铺的「粗草纸」贴图：草黄基色 + 两级低频斑驳（云状深浅）+ 细颗粒 + 深浅纤维短线 + 茶渍圆斑 + 淡折痕。
        /// 所有随机元素都按取模绕回，所以任意平铺无缝。
        /// </summary>
        Texture2D MakePaper(int size, int seed)
        {
            var t = NewTex(size, size, TextureWrapMode.Repeat);
            var rng = new System.Random(seed);
            var px = new Color[size * size];

            var n1 = new float[8 * 8];   for (int i = 0; i < n1.Length; i++) n1[i] = (float)rng.NextDouble() * 2f - 1f;
            var n2 = new float[24 * 24]; for (int i = 0; i < n2.Length; i++) n2[i] = (float)rng.NextDouble() * 2f - 1f;

            const float br = 0.850f, bg = 0.778f, bb = 0.622f;   // 草纸基色（暖黄褐）
            for (int y = 0; y < size; y++)
            {
                float fv = (y + 0.5f) / size;
                for (int x = 0; x < size; x++)
                {
                    float fu = (x + 0.5f) / size;
                    float low = SampleNoise(n1, 8, fu, fv) * 0.55f + SampleNoise(n2, 24, fu, fv) * 0.26f;
                    float grain = ((float)rng.NextDouble() - 0.5f) * 0.060f;
                    float l = low * 0.055f + grain;
                    float warm = low * 0.014f;                      // 暗的地方偏褐
                    px[y * size + x] = new Color(
                        Mathf.Clamp01(br + l - warm),
                        Mathf.Clamp01(bg + l - warm * 0.35f),
                        Mathf.Clamp01(bb + l + warm * 0.55f), 1f);
                }
            }

            // 纤维短线：多为近水平 / 近竖直的细线，深色为主、少量浅色（像草茎纤维）
            int fibers = size * 3;
            for (int i = 0; i < fibers; i++)
            {
                float fx = (float)rng.NextDouble() * size;
                float fy = (float)rng.NextDouble() * size;
                float ang;
                int kind = rng.Next(10);
                if (kind < 6) ang = ((float)rng.NextDouble() - 0.5f) * 0.7f;
                else if (kind < 9) ang = 1.5708f + ((float)rng.NextDouble() - 0.5f) * 0.7f;
                else ang = (float)rng.NextDouble() * 3.1416f;
                float len = 3f + (float)rng.NextDouble() * 15f;
                float dark = 0.055f + (float)rng.NextDouble() * 0.13f;
                bool lightFib = rng.Next(4) == 0;
                float k = lightFib ? 0.055f : -dark;
                float cs = Mathf.Cos(ang), sn = Mathf.Sin(ang);
                for (float d2 = 0f; d2 < len; d2 += 0.5f)
                {
                    int ix = (int)(fx + cs * d2) % size; if (ix < 0) ix += size;
                    int iy = (int)(fy + sn * d2) % size; if (iy < 0) iy += size;
                    Color c = px[iy * size + ix];
                    px[iy * size + ix] = new Color(
                        Mathf.Clamp01(c.r + k), Mathf.Clamp01(c.g + k * 0.95f), Mathf.Clamp01(c.b + k * 0.82f), 1f);
                }
            }

            // 茶渍 / 污斑（柔边圆，叠加变深变褐）
            int stains = 12;
            for (int i = 0; i < stains; i++)
            {
                float cx = (float)rng.NextDouble() * size, cy = (float)rng.NextDouble() * size;
                float rad = 10f + (float)rng.NextDouble() * 46f;
                float str = 0.030f + (float)rng.NextDouble() * 0.055f;
                int x0 = (int)cx - (int)rad - 1, x1 = (int)cx + (int)rad + 1;
                int y0 = (int)cy - (int)rad - 1, y1 = (int)cy + (int)rad + 1;
                for (int yy = y0; yy <= y1; yy++)
                {
                    for (int xx = x0; xx <= x1; xx++)
                    {
                        float dx = xx - cx, dy = yy - cy;
                        float dd = Mathf.Sqrt(dx * dx + dy * dy) / rad;
                        if (dd >= 1f) continue;
                        float a = (1f - dd); a = a * a * str;
                        int ix = ((xx % size) + size) % size, iy = ((yy % size) + size) % size;
                        Color c = px[iy * size + ix];
                        px[iy * size + ix] = new Color(
                            Mathf.Clamp01(c.r - a * 0.50f), Mathf.Clamp01(c.g - a * 0.66f), Mathf.Clamp01(c.b - a * 0.90f), 1f);
                    }
                }
            }

            // 淡折痕
            for (int i = 0; i < 6; i++)
            {
                bool vert = rng.Next(2) == 0;
                int pos = rng.Next(size);
                float k = rng.Next(2) == 0 ? 0.050f : -0.050f;
                for (int q = 0; q < size; q++)
                {
                    int ix = vert ? pos : q, iy = vert ? q : pos;
                    Color c = px[iy * size + ix];
                    px[iy * size + ix] = new Color(
                        Mathf.Clamp01(c.r + k), Mathf.Clamp01(c.g + k), Mathf.Clamp01(c.b + k), 1f);
                }
            }

            t.SetPixels(px);
            t.Apply();
            return t;
        }

        /// <summary>
        /// 面板角的黄铜包角（画左上角那一块）：斜切三角铜片 + 暗边 + 斜边高光 + 铆钉；其余三角用翻转矩阵绘制。
        /// </summary>
        Texture2D MakeCornerBracket(int size)
        {
            var t = NewTex(size, size, TextureWrapMode.Clamp);
            float diag = size * 0.88f;
            float cx0 = size * 0.27f, cy0 = size * 0.27f, r0 = size * 0.085f;
            var rng = new System.Random(31);
            for (int y = 0; y < size; y++)
            {
                float ly = size - 1 - y;                        // 距「上边」的像素距离
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f, py = ly + 0.5f;
                    float s = px + py;                           // 0 在角落，越大越靠斜边
                    float cov = Mathf.Clamp01(diag - s + 0.5f);
                    if (cov <= 0f) { t.SetPixel(x, y, new Color(0, 0, 0, 0)); continue; }

                    float u = Mathf.Clamp01(s / diag);
                    Color col = Color.Lerp(BrassHi, BrassLo, u * 0.9f);
                    col = Color.Lerp(col, new Color(0.30f, 0.21f, 0.10f, 1f), Mathf.Pow(u, 3f) * 0.55f);

                    // 斜边高光线（紧贴斜边内侧）与斜边暗线
                    if (s > diag - 4.4f && s <= diag - 2.2f) col = new Color(1f, 0.90f, 0.64f, 0.85f);
                    if (s > diag - 2.2f) col = InkLine;
                    // 外沿墨线（左/上两边）
                    if (x < 2.4f || ly < 2.4f) col = InkLine;
                    else if (x < 3.6f || ly < 3.6f) col = new Color(0.42f, 0.30f, 0.14f, 1f);

                    // 铆钉
                    float dx = px - cx0, dy = py - cy0;
                    float dr = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dr < r0 + 1.4f)
                    {
                        if (dr > r0) col = InkLine;
                        else
                        {
                            float q = dr / r0;
                            col = Color.Lerp(new Color(1f, 0.93f, 0.70f, 1f), new Color(0.52f, 0.37f, 0.16f, 1f), q);
                            if (q < 0.42f && dx < 0f && dy > 0f) col = new Color(1f, 0.98f, 0.86f, 1f);  // 左上高光点
                        }
                    }

                    // 细颗粒
                    float n = ((float)rng.NextDouble() - 0.5f) * 0.05f;
                    col.r = Mathf.Clamp01(col.r + n); col.g = Mathf.Clamp01(col.g + n); col.b = Mathf.Clamp01(col.b + n);
                    col.a = cov;
                    t.SetPixel(x, y, col);
                }
            }
            t.Apply();
            return t;
        }

        /// <summary>噪点平铺贴图（叠加做纸张颗粒感）。</summary>
        Texture2D MakeNoise(int size, int seed, float maxAlpha)
        {
            var t = NewTex(size, size, TextureWrapMode.Repeat);
            var rng = new System.Random(seed);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    t.SetPixel(x, y, new Color(1f, 0.94f, 0.82f, (float)rng.NextDouble() * maxAlpha));
            t.Apply();
            return t;
        }

        /// <summary>屏幕暗角：中心透明，四周压暗。</summary>
        Texture2D MakeVignette(int size, float strength)
        {
            var t = NewTex(size, size, TextureWrapMode.Clamp);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ny = (y + 0.5f) / size * 2f - 1f;
                    float d = Mathf.Sqrt(nx * nx + ny * ny) / 1.41421356f;
                    float a = Mathf.Clamp01((d - 0.28f) / 0.72f);
                    a = a * a * strength;
                    t.SetPixel(x, y, new Color(0f, 0f, 0f, a));
                }
            }
            t.Apply();
            return t;
        }

        /// <summary>暖色径向光晕：中心有点炉火般的暖光，向四周衰减。</summary>
        Texture2D MakeGlow(int size)
        {
            var t = NewTex(size, size, TextureWrapMode.Clamp);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ny = (y + 0.5f) / size * 2f - 1f;
                    float d = Mathf.Clamp01(Mathf.Sqrt(nx * nx + ny * ny) / 1.41421356f);
                    float a = (1f - d);
                    a = a * a * 0.34f;
                    t.SetPixel(x, y, new Color(0.85f, 0.62f, 0.34f, a));
                }
            }
            t.Apply();
            return t;
        }

        GUIStyle BoxStyle(Texture2D tex, int border)
        {
            var st = new GUIStyle();
            st.border = new RectOffset(border, border, border, border);
            st.normal.background = tex;
            st.hover.background = tex;
            st.active.background = tex;
            return st;
        }

        GUIStyle ButtonStyle(Texture2D normal, Texture2D hover, Texture2D active, int border, int fontSize, Color textCol)
        {
            var st = new GUIStyle { alignment = TextAnchor.MiddleCenter, fontSize = fontSize, fontStyle = FontStyle.Bold };
            st.border = new RectOffset(border, border, border, border);
            st.normal.background = normal; st.hover.background = hover; st.active.background = active;
            st.normal.textColor = textCol; st.hover.textColor = textCol; st.active.textColor = textCol;
            st.padding = new RectOffset(8, 8, 6, 6);
            return st;
        }

        void EnsureStyles()
        {
            if (_tmp != null) return;
            _tmp = new GUIStyle(GUI.skin.label);

            _texNoise = MakeNoise(96, 20261224, 0.07f);
            _texVignette = MakeVignette(128, 0.85f);
            _texGlow = MakeGlow(128);
            _texGloss = MakeVGradient(new Color(1f, 1f, 1f, 0.18f), new Color(1f, 1f, 1f, 0f));
            LoadItemIcons();

            // 草纸纹理 + 包角 + 边缘老化 + 上下明暗
            _texPaper = MakePaper(256, 20261224);
            _texCorner = MakeCornerBracket(64);
            _texEdgeT = MakeVGradient(new Color(0.24f, 0.16f, 0.07f, 0.34f), new Color(0.24f, 0.16f, 0.07f, 0f));
            _texEdgeB = MakeVGradient(new Color(0.24f, 0.16f, 0.07f, 0f), new Color(0.24f, 0.16f, 0.07f, 0.34f));
            _texEdgeL = MakeHGradient(new Color(0.24f, 0.16f, 0.07f, 0.34f), new Color(0.24f, 0.16f, 0.07f, 0f));
            _texEdgeR = MakeHGradient(new Color(0.24f, 0.16f, 0.07f, 0f), new Color(0.24f, 0.16f, 0.07f, 0.34f));
            _texTopLight = MakeVGradient(new Color(1f, 0.96f, 0.85f, 0.09f), new Color(1f, 0.96f, 0.85f, 0f));
            _texBotShade = MakeVGradient(new Color(0.10f, 0.06f, 0.02f, 0f), new Color(0.10f, 0.06f, 0.02f, 0.18f));

            // 按钮 / 页签：牛皮纸标签（细圆角 + 粗深墨描边 + 墨字）；选中态 = 朱砂印（米白字）
            _btn = ButtonStyle(
                MakeRounded(32, 7f, new Color(0.750f, 0.655f, 0.475f, 1f), new Color(0.610f, 0.515f, 0.350f, 1f), new Color(0.210f, 0.145f, 0.075f, 1f), 2.4f),
                MakeRounded(32, 7f, new Color(0.845f, 0.755f, 0.560f, 1f), new Color(0.705f, 0.605f, 0.420f, 1f), new Color(0.160f, 0.105f, 0.050f, 1f), 2.4f),
                MakeRounded(32, 7f, new Color(0.600f, 0.510f, 0.345f, 1f), new Color(0.470f, 0.385f, 0.245f, 1f), new Color(0.160f, 0.105f, 0.050f, 1f), 2.4f),
                10, 16, Cream);
            _btnOn = ButtonStyle(
                MakeRounded(32, 7f, new Color(0.690f, 0.255f, 0.150f, 1f), new Color(0.510f, 0.155f, 0.090f, 1f), new Color(0.200f, 0.065f, 0.035f, 1f), 2.6f),
                MakeRounded(32, 7f, new Color(0.780f, 0.310f, 0.185f, 1f), new Color(0.590f, 0.195f, 0.110f, 1f), new Color(0.230f, 0.080f, 0.040f, 1f), 2.6f),
                MakeRounded(32, 7f, new Color(0.780f, 0.310f, 0.185f, 1f), new Color(0.590f, 0.195f, 0.110f, 1f), new Color(0.230f, 0.080f, 0.040f, 1f), 2.6f),
                10, 16, new Color(1f, 0.955f, 0.84f, 1f));

            // 行：悬停 = 淡墨晕；选中 = 茶渍赭 + 深赭边
            _rowHover = BoxStyle(MakeRounded(32, 6f, new Color(0.32f, 0.22f, 0.09f, 0.11f), new Color(0.32f, 0.22f, 0.09f, 0.055f), new Color(0f, 0f, 0f, 0f), 0f), 10);
            _rowSel = BoxStyle(MakeRounded(32, 6f, new Color(0.640f, 0.430f, 0.140f, 0.36f), new Color(0.470f, 0.295f, 0.090f, 0.24f), new Color(0.330f, 0.205f, 0.070f, 0.85f), 1.8f), 10);
            _slotBg = BoxStyle(MakeRounded(32, 6f, new Color(0.715f, 0.625f, 0.465f, 0.95f), new Color(0.630f, 0.540f, 0.390f, 0.95f), new Color(0.360f, 0.270f, 0.150f, 0.85f), 1.8f), 10);

            // 图标底座：按类别三套染纸印色（武器暖赭 / 防具灰蓝 / 饰品暗金），深墨描边
            _iconWpn = BoxStyle(MakeRounded(32, 6f, new Color(0.780f, 0.625f, 0.410f, 1f), new Color(0.590f, 0.435f, 0.255f, 1f), new Color(0.210f, 0.135f, 0.060f, 0.95f), 2.2f), 10);
            _iconArmor = BoxStyle(MakeRounded(32, 6f, new Color(0.630f, 0.710f, 0.750f, 1f), new Color(0.440f, 0.530f, 0.600f, 1f), new Color(0.110f, 0.160f, 0.215f, 0.95f), 2.2f), 10);
            _iconAcc = BoxStyle(MakeRounded(32, 6f, new Color(0.810f, 0.710f, 0.440f, 1f), new Color(0.610f, 0.490f, 0.235f, 1f), new Color(0.255f, 0.180f, 0.055f, 0.95f), 2.2f), 10);

            // 暗底上的负重条（保持深色）
            _barBg = BoxStyle(MakeRounded(16, 5f, new Color(0.080f, 0.066f, 0.050f, 1f), new Color(0.044f, 0.035f, 0.026f, 1f), new Color(0.34f, 0.27f, 0.18f, 0.9f), 1.3f), 6);
            _barFill = BoxStyle(MakeRounded(16, 5f, new Color(0.96f, 0.79f, 0.43f, 1f), new Color(0.58f, 0.42f, 0.18f, 1f), new Color(0.41f, 0.30f, 0.14f, 0.9f), 1.1f), 6);
            _barFillWarn = BoxStyle(MakeRounded(16, 5f, new Color(0.98f, 0.63f, 0.30f, 1f), new Color(0.68f, 0.32f, 0.14f, 1f), new Color(0.43f, 0.23f, 0.10f, 0.9f), 1.1f), 6);

            // 暗底上的提示条
            _toastBox = BoxStyle(MakeRounded(32, 10f, new Color(0.34f, 0.26f, 0.14f, 0.98f), new Color(0.17f, 0.13f, 0.07f, 0.98f), new Color(0.98f, 0.82f, 0.50f, 0.95f), 1.6f), 10);
        }

        // ───────────────────────── 绘制小工具 ─────────────────────────

        static void Fill(Rect r, Color c)
        {
            Color old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        void DrawGrad(Rect r, Texture2D tex)
        {
            Color old = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(r, tex, ScaleMode.StretchToFill);
            GUI.color = old;
        }

        static void Frame(Rect r, Color c, float t = 1f)
        {
            Fill(new Rect(r.x, r.y, r.width, t), c);
            Fill(new Rect(r.x, r.yMax - t, r.width, t), c);
            Fill(new Rect(r.x, r.y, t, r.height), c);
            Fill(new Rect(r.xMax - t, r.y, t, r.height), c);
        }

        /// <summary>纸面上的文字：默认粗体（墨字在草纸上要够重才显眼）。wrap=true 时可换行。
        /// 所有样式状态（hover/active/focused…）都设成同一颜色 —— Label 只是文字，不能对鼠标悬停有反应。</summary>
        void Label(Rect r, string text, int size, Color col, TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = true, bool wrap = false)
        {
            _tmp.fontSize = size;
            _tmp.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            _tmp.alignment = anchor;
            _tmp.wordWrap = wrap;
            _tmp.normal.textColor = col;
            // GUI.skin.label 的 hover/active 等状态默认是白色，Label 在鼠标悬停时会切到 hover 态绘制 → 全部统一为 col
            _tmp.hover.textColor = col;
            _tmp.active.textColor = col;
            _tmp.focused.textColor = col;
            _tmp.onNormal.textColor = col;
            _tmp.onHover.textColor = col;
            _tmp.onActive.textColor = col;
            _tmp.onFocused.textColor = col;
            GUI.Label(r, text, _tmp);
        }

        /// <summary>纸面上的带投影文字（墨色柔影，提升可读性和立体感）。</summary>
        void LabelShadow(Rect r, string text, int size, Color col, TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = true, float off = 1.5f)
        {
            Label(new Rect(r.x + off, r.y + off, r.width, r.height), text, size, InkShadow, anchor, bold);
            Label(r, text, size, col, anchor, bold);
        }

        /// <summary>暗色背景上的带投影文字（黑色硬影）。</summary>
        void LabelShadowDark(Rect r, string text, int size, Color col, TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = true, float off = 1.5f)
        {
            Label(new Rect(r.x + off, r.y + off, r.width, r.height), text, size, ShadowCol, anchor, bold);
            Label(r, text, size, col, anchor, bold);
        }

        /// <summary>菱形小装饰。</summary>
        void Diamond(float cx, float cy, float half, Color c)
        {
            Matrix4x4 old = GUI.matrix;
            GUI.matrix = old * Matrix4x4.TRS(new Vector3(cx, cy, 0f), Quaternion.Euler(0f, 0f, 45f), Vector3.one);
            Fill(new Rect(-half, -half, half * 2f, half * 2f), c);
            GUI.matrix = old;
        }

        /// <summary>带中央菱形装饰的水平分隔线。</summary>
        void OrnamentLine(float x, float y, float width, Color lineCol, Color diamondCol)
        {
            Fill(new Rect(x, y, width, 1f), lineCol);
            float cx = x + width * 0.5f;
            Fill(new Rect(cx - 14f, y, 28f, 1f), diamondCol);
            Diamond(cx, y + 0.5f, 3.6f, diamondCol);
            Diamond(cx - 9f, y + 0.5f, 1.8f, lineCol);
            Diamond(cx + 9f, y + 0.5f, 1.8f, lineCol);
        }

        /// <summary>环形描边：inset 为距 r 外沿的距离，thick 为环厚。</summary>
        static void Ring(Rect r, float inset, float thick, Color c)
        {
            float x0 = r.x + inset, y0 = r.y + inset, x1 = r.xMax - inset, y1 = r.yMax - inset;
            Fill(new Rect(x0, y0, x1 - x0, thick), c);                             // 上
            Fill(new Rect(x0, y1 - thick, x1 - x0, thick), c);                     // 下
            Fill(new Rect(x0, y0 + thick, thick, y1 - y0 - thick * 2f), c);        // 左
            Fill(new Rect(x1 - thick, y0 + thick, thick, y1 - y0 - thick * 2f), c);// 右
        }

        /// <summary>在 r 内平铺贴图（每 tilePx 逻辑像素重复一次）。</summary>
        void TileRect(Rect r, Texture2D tex, float tilePx, Color tint)
        {
            Color old = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(r, tex, new Rect(0f, 0f, r.width / tilePx, r.height / tilePx));
            GUI.color = old;
        }

        /// <summary>黄铜菱形钉：投影 + 墨边 + 黄铜 + 高光。</summary>
        void Stud(float cx, float cy, float half = 5.0f)
        {
            Diamond(cx + 0.7f, cy + 1.1f, half, new Color(0f, 0f, 0f, 0.55f));
            Diamond(cx, cy, half, InkLine);
            Diamond(cx, cy, half - 1.6f, BrassHi);
            Diamond(cx, cy, half - 2.7f, new Color(0.58f, 0.42f, 0.19f, 1f));
            Diamond(cx - 0.8f, cy - 0.8f, 1.2f, new Color(1f, 0.94f, 0.72f, 0.9f));
        }

        /// <summary>画包角（左上角纹理，按需水平/垂直翻转）。</summary>
        void DrawCorner(Rect r, bool flipX, bool flipY)
        {
            Matrix4x4 old = GUI.matrix;
            Color oldc = GUI.color;
            GUI.color = Color.white;
            if (flipX || flipY)
            {
                Vector3 pivot = new Vector3(r.center.x, r.center.y, 0f);
                Vector3 sc = new Vector3(flipX ? -1f : 1f, flipY ? -1f : 1f, 1f);
                GUI.matrix = old * Matrix4x4.TRS(pivot, Quaternion.identity, sc) * Matrix4x4.Translate(-pivot);
            }
            GUI.DrawTexture(r, _texCorner, ScaleMode.StretchToFill, true);
            GUI.matrix = old;
            GUI.color = oldc;
        }

        /// <summary>
        /// 草纸面板：投影 → 草纸底（基色 + 平铺粗草纸纹理 + 上亮下暗 + 边缘老化）→ 粗装订框
        /// （墨线 2.6 / 皮革主边 8.6 / 黄铜线 2.2 / 内暗线 1.6）→ 框内细线 → 四角黄铜包角 → 四边菱形钉。
        /// </summary>
        void Panel(Rect r, bool deep = false)
        {
            // 1) 投影（两层硬影，略偏下）
            Fill(new Rect(r.x - 8f, r.y - 2f, r.width + 16f, r.height + 16f), new Color(0.02f, 0.014f, 0.008f, 0.30f));
            Fill(new Rect(r.x - 3f, r.y + 1f, r.width + 6f, r.height + 9f), new Color(0.02f, 0.014f, 0.008f, 0.45f));

            // 2) 草纸底：基色 + 平铺粗草纸纹理
            Fill(r, deep ? new Color(0.560f, 0.490f, 0.360f, 1f) : PaperBase);
            TileRect(r, _texPaper, 256f, Color.white);
            if (deep) Fill(r, new Color(0.14f, 0.10f, 0.05f, 0.16f));

            // 3) 上亮下暗 + 四边老化（靠边变暗变褐）
            Color old = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, 120f), _texTopLight, ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x, r.yMax - 170f, r.width, 170f), _texBotShade, ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, 30f), _texEdgeT, ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x, r.yMax - 30f, r.width, 30f), _texEdgeB, ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x, r.y, 30f, r.height), _texEdgeL, ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.xMax - 30f, r.y, 30f, r.height), _texEdgeR, ScaleMode.StretchToFill);
            GUI.color = old;

            // 4) 粗装订框（由外向内）
            float i1 = FrameInk;                  // 墨线之后
            float i2 = i1 + FrameMain;            // 皮革主边之后
            float i3 = i2 + FrameBrass;           // 黄铜线之后
            float i4 = i3 + FrameInner;           // 内暗线之后
            Ring(r, 0f, FrameInk, InkLine);
            // 主边：上亮、两侧中、下暗；再叠一层细噪点做磨损
            Fill(new Rect(r.x + i1, r.y + i1, r.width - i1 * 2f, FrameMain), new Color(0.290f, 0.208f, 0.128f, 1f));
            Fill(new Rect(r.x + i1, r.yMax - i2, r.width - i1 * 2f, FrameMain), new Color(0.176f, 0.124f, 0.075f, 1f));
            Fill(new Rect(r.x + i1, r.y + i2, FrameMain, r.height - i2 * 2f), new Color(0.235f, 0.168f, 0.102f, 1f));
            Fill(new Rect(r.xMax - i2, r.y + i2, FrameMain, r.height - i2 * 2f), new Color(0.235f, 0.168f, 0.102f, 1f));
            Color oc = GUI.color;
            GUI.color = new Color(1f, 0.93f, 0.80f, 0.55f);
            GUI.DrawTextureWithTexCoords(new Rect(r.x + i1, r.y + i1, r.width - i1 * 2f, FrameMain), _texNoise, new Rect(0f, 0f, (r.width - i1 * 2f) / 28f, 1.2f));
            GUI.DrawTextureWithTexCoords(new Rect(r.x + i1, r.yMax - i2, r.width - i1 * 2f, FrameMain), _texNoise, new Rect(0f, 0f, (r.width - i1 * 2f) / 28f, 1.2f));
            GUI.DrawTextureWithTexCoords(new Rect(r.x + i1, r.y + i2, FrameMain, r.height - i2 * 2f), _texNoise, new Rect(0f, 0f, 1.2f, (r.height - i2 * 2f) / 28f));
            GUI.DrawTextureWithTexCoords(new Rect(r.xMax - i2, r.y + i2, FrameMain, r.height - i2 * 2f), _texNoise, new Rect(0f, 0f, 1.2f, (r.height - i2 * 2f) / 28f));
            GUI.color = oc;
            // 主边靠外 1px 亮线、靠内 1px 暗线（立体感）
            Ring(r, i1 + 0.4f, 1.0f, new Color(1f, 0.90f, 0.72f, 0.20f));
            Ring(r, i2 - 1.2f, 1.0f, new Color(0f, 0f, 0f, 0.35f));
            // 黄铜线（内嵌高光）+ 内暗线
            Ring(r, i2, FrameBrass, new Color(0.760f, 0.595f, 0.335f, 1f));
            Ring(r, i2 + 0.65f, 0.85f, new Color(1f, 0.90f, 0.66f, 0.55f));
            Ring(r, i3, FrameInner, InkLine);
            // 纸面被框压住的亮边 / 暗边
            Fill(new Rect(r.x + i4, r.y + i4, r.width - i4 * 2f, 1.2f), new Color(1f, 0.96f, 0.84f, 0.22f));
            Fill(new Rect(r.x + i4, r.yMax - i4 - 1.2f, r.width - i4 * 2f, 1.2f), new Color(0.16f, 0.10f, 0.04f, 0.30f));

            // 5) 框内手绘细线（距外沿 26px 的一圈淡墨线）
            Ring(r, 26f, 1f, new Color(0.300f, 0.210f, 0.100f, 0.34f));

            // 6) 四角黄铜包角（盖住拐角，替掉粗框的直角）
            float cs = CornerSize;
            DrawCorner(new Rect(r.x, r.y, cs, cs), false, false);
            DrawCorner(new Rect(r.xMax - cs, r.y, cs, cs), true, false);
            DrawCorner(new Rect(r.x, r.yMax - cs, cs, cs), false, true);
            DrawCorner(new Rect(r.xMax - cs, r.yMax - cs, cs, cs), true, true);

            // 7) 四边中点菱形钉（落在主边带中央）
            float bc = FrameInk + FrameMain * 0.5f;
            Stud(r.x + r.width * 0.5f, r.y + bc);
            Stud(r.x + r.width * 0.5f, r.yMax - bc);
            Stud(r.x + bc, r.y + r.height * 0.5f);
            Stud(r.xMax - bc, r.y + r.height * 0.5f);
        }

        bool RealButton(Rect r, string text, bool on = false, int fontSize = 16)
        {
            var st = on ? _btnOn : _btn;
            st.fontSize = fontSize;
            Fill(new Rect(r.x + 1f, r.y + 4f, r.width, r.height), new Color(0.10f, 0.07f, 0.04f, 0.34f));   // 底部投影
            return GUI.Button(r, text, st);
        }

        void LoadItemIcons()
        {
            _itemIcons.Clear();
            for (int i = 0; i < ItemIconNames.Length; i++)
            {
                var tex = Resources.Load<Texture2D>("ItemIcons/" + ItemIconNames[i]);
                if (tex != null) _itemIcons[ItemIconNames[i]] = tex;
            }
        }

        void DrawIcon(Rect r, string defId, int fontSize)
        {
            // 有图片图标的物品（武器 / 已出图的防具）：直接画在纸面上（不画底座方框），仅加一点柔和投影让图标不飘。
            // 没有图的（其余防具 / 饰品）回退到「底座 + 占位汉字」。
            Texture2D icon = null;
            string iconName = ItemView.IconName(defId);
            if (iconName != null) _itemIcons.TryGetValue(iconName, out icon);
            if (icon != null)
            {
                Color old = GUI.color;
                float off = Mathf.Max(1f, r.width * 0.03f);
                GUI.color = new Color(0.08f, 0.05f, 0.03f, 0.30f);   // 柔和投影（只压暗轮廓，不画方框）
                GUI.DrawTexture(new Rect(r.x + off, r.y + off * 1.4f, r.width, r.height), icon, ScaleMode.ScaleToFit, true);
                GUI.color = Color.white;
                GUI.DrawTexture(r, icon, ScaleMode.ScaleToFit, true);
                GUI.color = old;
                return;
            }

            GUIStyle st = ItemView.IsWeapon(defId) ? _iconWpn
                : (ItemView.SlotOf(defId) == EquipSlot.Accessory ? _iconAcc : _iconArmor);
            Fill(new Rect(r.x + 1.5f, r.y + 2.5f, r.width, r.height), new Color(0.10f, 0.07f, 0.04f, 0.34f));   // 投影
            GUI.Box(r, GUIContent.none, st);
            // 上半部光泽
            DrawGrad(new Rect(r.x + 4f, r.y + 3f, r.width - 8f, r.height * 0.40f), _texGloss);

            // 占位字（防具/饰品，或武器图标缺失）：压印（下沿浅高光 + 墨字）
            string ch = ItemView.IconChar(defId);
            Label(new Rect(r.x, r.y + 1.2f, r.width, r.height), ch, fontSize, new Color(1f, 0.95f, 0.82f, 0.42f), TextAnchor.MiddleCenter, true);
            Label(r, ch, fontSize, new Color(0.125f, 0.085f, 0.050f, 1f), TextAnchor.MiddleCenter, true);
        }

        static string Num(float v)
        {
            if (Mathf.Abs(v - Mathf.Round(v)) < 0.05f) return Mathf.RoundToInt(v).ToString();
            return v.ToString("0.#");
        }

        static string Pct(float v)
        {
            return (v * 100f).ToString("0.#") + "%";
        }

        static string SignedNum(float delta)
        {
            if (Mathf.Abs(delta) < 0.05f) return "0";
            return (delta > 0 ? "+" : "−") + Mathf.Abs(delta).ToString("0.#");
        }

        static string SignedPct(float delta)
        {
            float p = delta * 100f;
            if (Mathf.Abs(p) < 0.05f) return "0%";
            return (p > 0 ? "+" : "−") + Mathf.Abs(p).ToString("0.#") + "%";
        }

        // ───────────────────────── 主绘制 ─────────────────────────

        void OnGUI()
        {
            if (!_open || _root == null) return;
            EnsureStyles();

            // 背景：暖黑底 + 中央暖光 + 噪点 + 暗角（盖住 HUD/场景）
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.052f, 0.043f, 0.034f, 0.978f));
            Color oldc = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _texGlow, ScaleMode.StretchToFill);
            GUI.color = new Color(1f, 1f, 1f, 0.38f);
            GUI.DrawTextureWithTexCoords(new Rect(0, 0, Screen.width, Screen.height), _texNoise,
                new Rect(0f, 0f, Screen.width / 160f, Screen.height / 160f));
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _texVignette, ScaleMode.StretchToFill);
            GUI.color = oldc;

            _scale = Mathf.Min(Screen.width / VW, Screen.height / VH);
            if (_scale <= 0f) _scale = 1f;
            _ox = (Screen.width - VW * _scale) * 0.5f;
            _oy = (Screen.height - VH * _scale) * 0.5f;
            _mouseV = new Vector2((Event.current.mousePosition.x - _ox) / _scale, (Event.current.mousePosition.y - _oy) / _scale);

            Matrix4x4 oldMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(_ox, _oy, 0f), Quaternion.identity, new Vector3(_scale, _scale, 1f));

            DrawHeader();
            DrawEquippedPanel();
            DrawStatsPanel();
            DrawListPanel();
            DrawDetailPanel();

            if (_toast != null)
            {
                Rect tr = new Rect(VW * 0.5f - 230f, VH - 86f, 460f, 46f);
                Fill(new Rect(tr.x + 2f, tr.y + 5f, tr.width, tr.height), new Color(0f, 0f, 0f, 0.45f));
                GUI.Box(tr, GUIContent.none, _toastBox);
                Label(tr, _toast, 19, new Color(1f, 0.95f, 0.80f), TextAnchor.MiddleCenter, true);
            }

            GUI.matrix = oldMatrix;
        }

        void DrawHeader()
        {
            // 标题
            Diamond(34f, 38f, 5.6f, HdrGold);
            LabelShadowDark(new Rect(46, 4, 270, 58), "背 包", 38, HdrGold, TextAnchor.MiddleLeft, true, 2.4f);
            Label(new Rect(206, 28, 830, 30), "Tab 关闭 · 点击物品查看详情 · 装备 = 从背包取 1 件戴上（原装备回背包合并）", 16, HdrMuted);

            // 右侧：负重胶囊条
            float total = _root.Inventory.TotalWeight + _root.Equipment.TotalWeight;
            float max = _root.Inventory.MaxWeight;
            bool warn = total > max * 0.8f;
            float x = VW - 28 - 360, y = 14;
            LabelShadowDark(new Rect(x, y - 3, 150, 30), "负重", 18, HdrMuted, TextAnchor.MiddleLeft, true, 1.2f);
            LabelShadowDark(new Rect(x, y - 4, 360, 30), total.ToString("0.#") + " / " + max.ToString("0"), 20, warn ? HdrWarn : HdrText, TextAnchor.MiddleRight, true, 1.2f);
            Rect bar = new Rect(x, y + 32, 360, 15);
            GUI.Box(bar, GUIContent.none, _barBg);
            float ratio = max > 0f ? Mathf.Clamp01(total / max) : 0f;
            if (ratio > 0.001f)
            {
                float fw = Mathf.Clamp((bar.width - 4f) * ratio, 16f, bar.width - 4f);
                GUI.Box(new Rect(bar.x + 2f, bar.y + 2f, fw, bar.height - 4f), GUIContent.none, warn ? _barFillWarn : _barFill);
            }
            // 底部装饰线（分隔标题与内容）
            OrnamentLine(28f, 74f, VW - 56f, new Color(0.56f, 0.45f, 0.28f, 0.5f), new Color(0.90f, 0.76f, 0.47f, 0.9f));
        }

        void DrawEquippedPanel()
        {
            var r = new Rect(22, 86, 316, 382);
            Panel(r);
            LabelShadow(new Rect(r.x + 24, r.y + 18, 220, 32), "已装备", 23, Gold, TextAnchor.MiddleLeft, true, 1.4f);
            Diamond(r.x + 102, r.y + 34, 2.8f, GoldDim);
            Fill(new Rect(r.x + 24, r.y + 53, r.width - 48, 1f), RuleCol);

            for (int i = 0; i < EquipmentSlots.SlotCount; i++)
            {
                EquipSlot slot = (EquipSlot)i;
                var row = new Rect(r.x + 20, r.y + 60 + i * 49, r.width - 40, 45);
                bool selected = _selSlot.HasValue && _selSlot.Value == slot;
                bool hover = row.Contains(_mouseV);
                if (selected) GUI.Box(row, GUIContent.none, _rowSel);
                else if (hover) GUI.Box(row, GUIContent.none, _rowHover);

                ItemInstance it = _root.Equipment.Get(slot);
                Label(new Rect(row.x + 8, row.y, 56, row.height), ItemView.SlotLabel(slot), 16, selected ? Gold : Muted, TextAnchor.MiddleLeft);
                Rect icon = new Rect(row.x + 60, row.y + 4, 37, 37);
                if (it != null)
                {
                    DrawIcon(icon, it.defId, 19);
                    LabelShadow(new Rect(row.x + 104, row.y, row.width - 108, row.height), ItemView.Name(it.defId), 17, Cream, TextAnchor.MiddleLeft, true, 1.2f);
                }
                else
                {
                    GUI.Box(icon, GUIContent.none, _slotBg);
                    Label(new Rect(row.x + 104, row.y, row.width - 108, row.height), "—", 17, new Color(0.42f, 0.34f, 0.24f, 0.90f));
                }

                if (GUI.Button(row, GUIContent.none, GUIStyle.none))
                {
                    _selSlot = slot;
                    _selStack = null;
                }
            }
        }

        void DrawStatsPanel()
        {
            var r = new Rect(22, 480, 316, 396);
            Panel(r);
            LabelShadow(new Rect(r.x + 24, r.y + 18, 240, 32), "角色总属性", 23, Gold, TextAnchor.MiddleLeft, true, 1.4f);
            Label(new Rect(r.x + 30, r.y + 52, 280, 22), "基础 + 已穿戴装备 + 词条", 14, Muted);
            Diamond(r.x + 153, r.y + 34, 2.6f, GoldDim);
            OrnamentLine(r.x + 26, r.y + 80, r.width - 52, RuleCol, RuleDia);

            TotalStats st = _root.Character != null ? _root.Character.Stats : null;
            if (st == null) return;
            string[] labels = { "生命上限", "攻击", "防御", "暴击率", "暴击伤害", "击杀回血" };
            string[] values =
            {
                Num(st.maxHp), Num(st.attack), Num(st.defense),
                Pct(st.critRate), Pct(st.critDmg),
                st.lifeSteal > 0.0005f ? Pct(st.lifeSteal) : "—"
            };
            for (int i = 0; i < labels.Length; i++)
            {
                float y = r.y + 94 + i * 47;
                Color rowBg = (i & 1) == 0 ? new Color(0.15f, 0.10f, 0.05f, 0.070f) : new Color(0.15f, 0.10f, 0.05f, 0.022f);
                var rb = new Rect(r.x + 28, y + 2, r.width - 56, 43);
                Fill(new Rect(rb.x + 4, rb.y + 1, rb.width - 8, rb.height), rowBg);
                Diamond(r.x + 41, y + 24, 2.4f, GoldDim);
                Label(new Rect(r.x + 52, y, 150, 48), labels[i], 16, Muted);
                LabelShadow(new Rect(r.x + 150, y, r.width - 180, 48), values[i], 24, (i == 5 && values[i] == "—") ? Muted : Cream, TextAnchor.MiddleRight, true, 1.2f);
            }
        }

        /// <summary>物品种类：0 武器，1 防具，2 饰品（默认排序 武器 → 防具 → 饰品）。</summary>
        static int KindRank(string defId)
        {
            if (ItemView.IsWeapon(defId)) return 0;
            return ItemView.SlotOf(defId) == EquipSlot.Accessory ? 2 : 1;
        }

        void BuildRows()
        {
            _rows.Clear();
            var stacks = _root.Inventory.Stacks;
            for (int i = 0; i < stacks.Count; i++)
            {
                var st = stacks[i];
                if (st == null || st.sample == null) continue;
                string defId = st.sample.defId;
                bool weapon = ItemView.IsWeapon(defId);
                EquipSlot slot = ItemView.SlotOf(defId);
                if (_tab == 1 && !weapon) continue;
                if (_tab == 2 && (weapon || slot == EquipSlot.Accessory)) continue;
                if (_tab == 3 && slot != EquipSlot.Accessory) continue;
                _rows.Add(st);
            }
            if (_rows.Count <= 1) return;

            if (_sortKey == 0)
            {
                // 按种类：置顶种类排最上，其余按 武器 → 防具 → 饰品；同种类内保持背包原顺序
                int top = _topKind;
                var ordered = new List<ItemStack>(_rows.Count);
                for (int i = 0; i < _rows.Count; i++)
                    if (KindRank(_rows[i].sample.defId) == top) ordered.Add(_rows[i]);
                for (int k = 0; k < 3; k++)
                {
                    if (k == top) continue;
                    for (int i = 0; i < _rows.Count; i++)
                        if (KindRank(_rows[i].sample.defId) == k) ordered.Add(_rows[i]);
                }
                _rows.Clear();
                _rows.AddRange(ordered);
                return;
            }

            // 重量 / 售价：稳定插入排序（同值保持背包原顺序）
            bool byWeight = _sortKey == 1;
            for (int i = 1; i < _rows.Count; i++)
            {
                ItemStack cur = _rows[i];
                float va = byWeight ? ItemView.Weight(cur.sample.defId) : (float)ItemView.SellPrice(cur.sample.defId);
                int j = i - 1;
                while (j >= 0)
                {
                    float vb = byWeight ? ItemView.Weight(_rows[j].sample.defId) : (float)ItemView.SellPrice(_rows[j].sample.defId);
                    bool move = _sortDesc ? (vb < va) : (vb > va);
                    if (!move) break;
                    _rows[j + 1] = _rows[j];
                    j--;
                }
                _rows[j + 1] = cur;
            }
        }

        int IndexOfSelectedStack()
        {
            if (_selStack == null) return -1;
            var stacks = _root.Inventory.Stacks;
            for (int i = 0; i < stacks.Count; i++)
                if (ReferenceEquals(stacks[i], _selStack)) return i;
            return -1;
        }

        void DrawListPanel()
        {
            // 列表列加宽（826）：左/右列相应收窄；行宽 = 面板宽 − 内边距 − 滚动条
            var r = new Rect(352, 86, 826, 790);
            Panel(r);

            // 页签
            string[] tabs = { "全部", "武器", "防具", "饰品" };
            for (int i = 0; i < tabs.Length; i++)
            {
                var tr = new Rect(r.x + 26 + i * 110, r.y + 22, 104, 38);
                if (RealButton(tr, tabs[i], _tab == i, 18)) _tab = i;
            }
            Label(new Rect(r.x + 480, r.y + 22, r.width - 506, 38), "共 " + _root.Inventory.ItemCount + " 件 / " + _root.Inventory.StackCount + " 行", 16, Muted, TextAnchor.MiddleRight);

            // 列表表头（可点击排序）：
            //   物品 = 切换置顶种类（武器 → 防具 → 饰品 循环；其余种类保持 武器→防具→饰品 的先后）
            //   数量 = 不参与排序；重量 / 售价 = 默认不排序，点 1 次降序、再点升序、再点回按种类
            float hy = r.y + 68;
            Fill(new Rect(r.x + 26, hy + 28, r.width - 52, 1f), RuleCol);

            // 物品：激活（按种类排序）时带 ▼ 标记，点击切换置顶种类
            bool byKind = _sortKey == 0;
            Rect hitKind = new Rect(r.x + 80, hy - 3, 116, 34);
            bool hoverKind = hitKind.Contains(_mouseV);
            Label(new Rect(r.x + 88, hy, 100, 28), byKind ? "物品 ▼" : "物品", 16, (byKind || hoverKind) ? Gold : Muted);
            if (GUI.Button(hitKind, GUIContent.none, GUIStyle.none))
            {
                _topKind = (_topKind + 1) % 3;
                _sortKey = 0;
            }

            // 数量：不参与排序（不可点）
            Label(new Rect(r.x + 440, hy, 90, 28), "数量", 16, Muted, TextAnchor.MiddleRight);

            // 重量：默认不参与；点 1 次降序 ▼、再点升序 ▲、再点回到按种类
            bool byW = _sortKey == 1;
            Rect hitW = new Rect(r.x + 536, hy - 3, 116, 34);
            bool hoverW = hitW.Contains(_mouseV);
            Label(new Rect(r.x + 544, hy, 100, 28), byW ? ((_sortDesc ? "▼ " : "▲ ") + "重量") : "重量", 16, (byW || hoverW) ? Gold : Muted, TextAnchor.MiddleRight);
            if (GUI.Button(hitW, GUIContent.none, GUIStyle.none))
            {
                if (_sortKey != 1) { _sortKey = 1; _sortDesc = true; }
                else if (_sortDesc) _sortDesc = false;
                else _sortKey = 0;
            }

            // 售价：同重量
            bool byS = _sortKey == 2;
            Rect hitS = new Rect(r.x + 652, hy - 3, 134, 34);
            bool hoverS = hitS.Contains(_mouseV);
            Label(new Rect(r.x + 660, hy, 120, 28), byS ? ((_sortDesc ? "▼ " : "▲ ") + "售价") : "售价", 16, (byS || hoverS) ? Gold : Muted, TextAnchor.MiddleRight);
            if (GUI.Button(hitS, GUIContent.none, GUIStyle.none))
            {
                if (_sortKey != 2) { _sortKey = 2; _sortDesc = true; }
                else if (_sortDesc) _sortDesc = false;
                else _sortKey = 0;
            }

            // 列表滚动区（左右内边距 18，滚动条 16）
            var view = new Rect(r.x + 18, r.y + 100, r.width - 36, r.height - 126);
            BuildRows();
            float rw = view.width - 22f;                      // 行宽
            float iconSize = Mathf.Round(rw * 0.057f);        // 图标跟行宽走（约 44）
            float rowH = iconSize + 12f;                      // 行高随图标（约 56）
            float contentH = Mathf.Max(view.height - 2f, _rows.Count * rowH + 10f);
            _listScroll = GUI.BeginScrollView(view, _listScroll, new Rect(0, 0, view.width - 18, contentH));

            for (int i = 0; i < _rows.Count; i++)
            {
                var st = _rows[i];
                var rr = new Rect(4, 4 + i * rowH, rw, rowH - 5);
                bool selected = ReferenceEquals(st, _selStack);
                bool hover = rr.Contains(_mouseV - new Vector2(view.x, view.y) + _listScroll);
                if (selected) GUI.Box(rr, GUIContent.none, _rowSel);
                else if (hover) GUI.Box(rr, GUIContent.none, _rowHover);
                if (selected) Fill(new Rect(rr.x + 2f, rr.y + 11f, 3f, rr.height - 22f), Gold);

                string defId = st.sample.defId;
                DrawIcon(new Rect(rr.x + 10, rr.y + (rr.height - iconSize) * 0.5f, iconSize, iconSize), defId, 18);
                float nameX = rr.x + 10 + iconSize + 12;
                float nameW = 224f;
                float affixX = nameX + nameW + 8;
                float sellX = rw - 10f - 122f;
                float wtX = sellX - 14f - 100f;
                float qtyX = wtX - 14f - 92f;
                Label(new Rect(nameX, rr.y, nameW, rr.height), ItemView.Name(defId), 20, selected ? new Color(0.050f, 0.030f, 0.015f, 1f) : Cream, TextAnchor.MiddleLeft, true);
                int affixN = st.sample.affixes != null ? st.sample.affixes.Count : 0;
                if (affixN > 0) Label(new Rect(affixX, rr.y, 96, rr.height), "词条 ×" + affixN, 16, Gold);
                Label(new Rect(qtyX, rr.y, 92, rr.height), "×" + st.count, 20, st.count > 1 ? new Color(0.52f, 0.22f, 0.075f, 1f) : Muted, TextAnchor.MiddleRight, true);
                Label(new Rect(wtX, rr.y, 100, rr.height), ItemView.Weight(defId).ToString("0.##"), 17, Muted, TextAnchor.MiddleRight);
                Label(new Rect(sellX, rr.y, 122, rr.height), ItemView.SellPrice(defId) + " 金", 17, Muted, TextAnchor.MiddleRight);

                if (!selected && !hover)
                    Fill(new Rect(rr.x + 10, rr.yMax, rr.width - 20, 1f), new Color(0.15f, 0.10f, 0.05f, 0.11f));

                if (GUI.Button(rr, GUIContent.none, GUIStyle.none))
                {
                    _selStack = st;
                    _selSlot = null;
                }
            }
            if (_rows.Count == 0)
            {
                Label(new Rect(0, 36, view.width, 40), "（这里还没有物品）", 18, Muted, TextAnchor.MiddleCenter);
            }
            GUI.EndScrollView();
        }

        void DrawDetailPanel()
        {
            // 右侧详情列收窄（386）给列表让位；内部左右边距 26~30 不变
            var r = new Rect(1192, 86, 386, 790);
            Panel(r);

            ItemInstance shown = null;
            bool equippedView = false;
            EquipSlot slot = EquipSlot.Weapon;
            bool hasTarget = false;

            int selIdx = IndexOfSelectedStack();
            if (selIdx >= 0)
            {
                _selStack = _root.Inventory.Stacks[selIdx];
                shown = _selStack.sample;
                slot = ItemView.SlotOf(shown.defId);
                equippedView = false;
                hasTarget = true;
            }
            else if (_selSlot.HasValue)
            {
                slot = _selSlot.Value;
                shown = _root.Equipment.Get(slot);
                equippedView = true;
                hasTarget = true;
            }

            if (!hasTarget)
            {
                Diamond(r.x + r.width * 0.5f, r.y + 200f, 5f, GoldDim);
                Label(new Rect(r.x + 28, r.y + 224, r.width - 56, 70), "在列表或「已装备」中选择一件物品", 19, Muted, TextAnchor.MiddleCenter, true, true);
                return;
            }

            if (shown == null)
            {
                LabelShadow(new Rect(r.x + 32, r.y + 30, r.width - 64, 40), "空槽位", 28, Gold, TextAnchor.MiddleLeft, true, 1.6f);
                Label(new Rect(r.x + 32, r.y + 78, r.width - 64, 30), ItemView.SlotLabel(slot) + " · 还没有装备", 18, Muted);
                OrnamentLine(r.x + 30, r.y + 116, r.width - 60, RuleCol, RuleDia);
                return;
            }

            string defId2 = shown.defId;
            // 头部：大图标 + 名称 + 品质/等级 + 部位
            DrawIcon(new Rect(r.x + 32, r.y + 30, 66, 66), defId2, 33);
            LabelShadow(new Rect(r.x + 112, r.y + 24, r.width - 140, 40), ItemView.Name(defId2), 27, Cream, TextAnchor.MiddleLeft, true, 1.6f);
            string line1 = ItemView.QualityName(defId2) + " · " + ItemView.GearLevel(defId2) + " 级 · " + ItemView.SlotLabel(slot);
            if (equippedView) line1 += "　·　已装备";
            Label(new Rect(r.x + 112, r.y + 66, r.width - 140, 26), line1, 17, Gold);

            float cur = r.y + 122;
            OrnamentLine(r.x + 30, cur, r.width - 60, RuleCol, RuleDia);
            cur += 12;

            // 基础数值
            ItemView.BaseLines(defId2, _baseLines);
            for (int i = 0; i < _baseLines.Count; i++)
            {
                Color rowBg = (i & 1) == 0 ? new Color(0.15f, 0.10f, 0.05f, 0.070f) : new Color(0.15f, 0.10f, 0.05f, 0.022f);
                Fill(new Rect(r.x + 30, cur - 1, r.width - 60, 27), rowBg);
                Label(new Rect(r.x + 38, cur, 150, 28), _baseLines[i].Key, 16, Muted);
                LabelShadow(new Rect(r.x + 180, cur, r.width - 216, 28), _baseLines[i].Value, 18, Cream, TextAnchor.MiddleRight, true, 1.2f);
                cur += 28;
            }

            cur += 8;
            OrnamentLine(r.x + 30, cur, r.width - 60, RuleCol, RuleDia);
            cur += 12;

            // 词条
            int n = shown.affixes != null ? shown.affixes.Count : 0;
            LabelShadow(new Rect(r.x + 34, cur, 300, 28), "词条（" + n + "）", 17, Gold, TextAnchor.MiddleLeft, true, 1.2f);
            cur += 28;
            if (n == 0)
            {
                Label(new Rect(r.x + 36, cur, r.width - 70, 26), "无词条", 16, new Color(0.42f, 0.35f, 0.265f, 1f));
                cur += 26;
            }
            else
            {
                for (int i = 0; i < n; i++)
                {
                    Diamond(r.x + 40, cur + 13, 2.6f, GoldDim);
                    Label(new Rect(r.x + 52, cur, r.width - 86, 28), ItemView.AffixText(shown.affixes[i]), 17, Cream);
                    cur += 28;
                }
            }

            // 对比当前装备（仅背包物品）
            if (!equippedView)
            {
                cur += 8;
                OrnamentLine(r.x + 30, cur, r.width - 60, RuleCol, RuleDia);
                cur += 12;
                LabelShadow(new Rect(r.x + 34, cur, 300, 28), "对比当前装备", 17, Gold, TextAnchor.MiddleLeft, true, 1.2f);
                cur += 28;

                List<StatDiff> diffs = _root.Character != null ? _root.Character.PreviewEquipDiff(slot, shown) : new List<StatDiff>();
                if (diffs.Count == 0)
                {
                    Label(new Rect(r.x + 36, cur, r.width - 70, 26), "数值无变化", 16, new Color(0.42f, 0.35f, 0.265f, 1f));
                }
                else
                {
                    for (int i = 0; i < diffs.Count; i++)
                    {
                        var d = diffs[i];
                        bool up = d.delta > 0f;
                        Color c = up ? UpCol : DownCol;
                        Label(new Rect(r.x + 36, cur, 160, 26), d.label, 16, Muted);
                        LabelShadow(new Rect(r.x + 162, cur, r.width - 198, 26), (up ? "▲ " : "▼ ") + (d.percent ? SignedPct(d.delta) : SignedNum(d.delta)), 18, c, TextAnchor.MiddleRight, true, 1.2f);
                        cur += 26;
                    }
                }
            }

            // 底部按钮
            float by = r.y + r.height - 72;
            OrnamentLine(r.x + 30, by - 16, r.width - 60, RuleCol, RuleDia);
            if (!equippedView)
            {
                if (RealButton(new Rect(r.x + 26, by, 158, 44), "装 备", false, 19))
                {
                    if (_root.Equipment.EquipFromStack(selIdx)) { _selStack = null; _selSlot = slot; }
                    else Toast("负重不足：穿不上，先丢一些东西");
                }
                if (RealButton(new Rect(r.x + 198, by, 158, 44), "丢 弃", false, 19))
                {
                    int idx = IndexOfSelectedStack();
                    if (idx >= 0 && _root.Inventory.Discard(idx)) _selStack = null;
                }
            }
            else
            {
                if (RealButton(new Rect(r.x + 26, by, 158, 44), "卸 下", false, 19))
                {
                    if (_root.Equipment.Unequip(slot)) { _selSlot = null; _selStack = null; }
                    else Toast("负重不足：卸不下，先丢一些东西");
                }
            }
        }
    }
}
