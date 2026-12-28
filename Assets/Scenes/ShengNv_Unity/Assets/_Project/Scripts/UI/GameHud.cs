using UnityEngine;
using ShengNv.Core;
using ShengNv.Level;

namespace ShengNv.UI
{
    /// <summary>
    /// 灰盒阶段的极简 HUD：区域标题（来自 LevelDef）、收集计数、交互提示、拾取提示、对话/结局横幅。
    /// </summary>
    public class GameHud : MonoBehaviour
    {
        public string areaTitle = "";
        public string areaSubtitle = "";

        GUIStyle titleStyle, subStyle, promptStyle, bannerStyle, smallStyle, toastStyle;

        void Start()
        {
            LevelContext ctx = FindObjectOfType<LevelContext>();
            if (ctx != null && ctx.level != null)
            {
                areaTitle = ctx.level.displayTitle;
                areaSubtitle = ctx.level.displaySubtitle;
            }
        }

        void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperLeft };
            titleStyle.normal.textColor = new Color(0.98f, 0.9f, 0.78f);
            subStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, alignment = TextAnchor.UpperLeft };
            subStyle.normal.textColor = new Color(0.85f, 0.82f, 0.76f);
            smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleLeft };
            smallStyle.normal.textColor = new Color(0.9f, 0.88f, 0.82f);
            promptStyle = new GUIStyle(GUI.skin.label) { fontSize = 19, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            promptStyle.normal.textColor = new Color(1f, 0.95f, 0.82f);
            toastStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            toastStyle.normal.textColor = new Color(1f, 0.93f, 0.72f);
            bannerStyle = new GUIStyle(GUI.skin.label) { fontSize = 21, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            bannerStyle.normal.textColor = new Color(0.98f, 0.94f, 0.86f);
        }

        static void DrawPanel(Rect r, Color c)
        {
            Color old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        void OnGUI()
        {
            EnsureStyles();

            DrawPanel(new Rect(16, 16, 400, 76), new Color(0f, 0f, 0f, 0.55f));
            GUI.Label(new Rect(28, 20, 380, 34), areaTitle, titleStyle);
            GUI.Label(new Rect(28, 56, 380, 24), areaSubtitle, subStyle);

            DrawPanel(new Rect(16, 100, 250, 30), new Color(0f, 0f, 0f, 0.45f));
            GUI.Label(new Rect(28, 103, 240, 24), "已收集碎片：" + GameSession.Collected.Count, smallStyle);

            string promptText = Hud.CurrentPrompt;
            if (!string.IsNullOrEmpty(promptText))
            {
                Rect r = new Rect(Screen.width * 0.5f - 300f, Screen.height - 110f, 600f, 44f);
                DrawPanel(r, new Color(0f, 0f, 0f, 0.68f));
                GUI.Label(r, promptText, promptStyle);
            }

            string toastText = Hud.CurrentToast;
            if (!string.IsNullOrEmpty(toastText))
            {
                Rect r = new Rect(Screen.width * 0.5f - 220f, 24f, 440f, 42f);
                DrawPanel(r, new Color(0.12f, 0.09f, 0.05f, 0.82f));
                GUI.Label(r, toastText, toastStyle);
            }

            string bannerText = Hud.CurrentBanner;
            if (!string.IsNullOrEmpty(bannerText))
            {
                Rect r = new Rect(Screen.width * 0.5f - 440f, Screen.height - 230f, 880f, 104f);
                DrawPanel(r, new Color(0f, 0f, 0f, 0.82f));
                GUI.Label(r, bannerText, bannerStyle);
            }
        }
    }
}
