using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 菜单：SceneDesign → 打开关卡场景 → 4 个场景。
    /// 无需到 Project 窗口里翻目录；Play 模式下禁止切换，避免丢失运行状态。
    /// </summary>
    public static class SceneMenu
    {
        private const string Root = "SceneDesign/打开关卡场景/";
        private const string SceneDir = "Assets/_Project/Scenes";

        [MenuItem(Root + "Boot（主菜单）", false, 100)]
        public static void OpenBoot() { Open("Boot"); }

        [MenuItem(Root + "01_Hell（地狱）", false, 101)]
        public static void OpenHell() { Open("01_Hell"); }

        [MenuItem(Root + "02_Mortal（人间）", false, 102)]
        public static void OpenMortal() { Open("02_Mortal"); }

        [MenuItem(Root + "03_Celestial（天界）", false, 103)]
        public static void OpenCelestial() { Open("03_Celestial"); }

        private static void Open(string sceneName)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("打开关卡场景", "请先退出 Play 模式，再切换场景。", "确定");
                return;
            }

            string path = SceneDir + "/" + sceneName + ".unity";
            if (!File.Exists(path))
            {
                Debug.LogError("[SceneMenu] 场景不存在: " + path + "（先执行 SceneDesign → Build All 生成）");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            Debug.Log("[SceneMenu] 已打开场景: " + path);
        }
    }
}
