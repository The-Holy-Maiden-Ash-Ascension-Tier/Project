using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Core;
using ShengNv.Data;

namespace ShengNv.UI
{
    /// <summary>
    /// Boot 场景的极简主菜单（OnGUI）：开始游戏 / 退出。
    /// 起始关卡由 startLevel（LevelDef）注入，不硬编码场景名。
    /// </summary>
    public class BootMenu : MonoBehaviour
    {
        public LevelDef startLevel;

        GUIStyle titleStyle, subStyle, buttonStyle, tipStyle;

        void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 46, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            titleStyle.normal.textColor = new Color(0.96f, 0.86f, 0.68f);
            subStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter };
            subStyle.normal.textColor = new Color(0.78f, 0.72f, 0.64f);
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 20 };
            tipStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            tipStyle.normal.textColor = new Color(0.62f, 0.58f, 0.52f);
        }

        void OnGUI()
        {
            EnsureStyles();

            Color old = GUI.color;
            GUI.color = new Color(0.06f, 0.05f, 0.05f, 1f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = old;

            GUI.Label(new Rect(0, Screen.height * 0.20f, Screen.width, 70), "圣女：灰烬天阶", titleStyle);
            GUI.Label(new Rect(0, Screen.height * 0.20f + 78f, Screen.width, 30), "场景设计灰盒 · Scene Blockout", subStyle);

            float bw = 320f, bh = 54f;
            float bx = Screen.width * 0.5f - bw * 0.5f;
            float by = Screen.height * 0.48f;

            if (GUI.Button(new Rect(bx, by, bw, bh), "开始游戏", buttonStyle))
            {
                GameSession.ResetForNewGame();
                // 角色/物品系统：新游戏重置背包、装备与面板（由根管理器统一下发给各子管理器）
                if (ShengNv.Items.GameManager.Instance != null) ShengNv.Items.GameManager.Instance.NewGame();
                if (startLevel != null)
                {
                    GameSession.SetSpawn(startLevel.spawnPosition, startLevel.spawnYaw);
                    SceneManager.LoadScene(startLevel.sceneName);
                }
            }

            if (GUI.Button(new Rect(bx, by + bh + 16f, bw, bh), "退出", buttonStyle))
            {
                Application.Quit();
            }

            GUI.Label(new Rect(Screen.width * 0.5f - 360f, Screen.height - 90f, 720f, 60f),
                "灰盒说明：WASD 移动 / 鼠标视角 / Shift 奔跑 / 空格跳跃 / E 交互 / R 回检查点 / Esc 释放鼠标\n路线：地狱（火刑场→居住区→旧教堂）→ 人间（旧教堂废墟→居住区→火刑场→孤儿院→新大教堂）→ 天界",
                tipStyle);
        }
    }
}
