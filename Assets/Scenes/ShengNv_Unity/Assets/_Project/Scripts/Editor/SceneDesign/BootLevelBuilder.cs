using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShengNv.Data;
using ShengNv.UI;

namespace ShengNv.EditorTools
{
    /// <summary>Boot 场景装配：相机 + 主菜单（起始关卡来自 LevelDef）。</summary>
    public static class BootLevelBuilder
    {
        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            LevelDef level = DataAssetBuilder.LoadLevel("Boot");
            LevelDef startLevel = DataAssetBuilder.LoadLevel("01_Hell");
            LevelLayout.ApplyLevelPreview(level);

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = level != null && level.atmosphere != null ? level.atmosphere.cameraBackground : Color.black;
            camGo.AddComponent<AudioListener>();

            GameObject menuGo = new GameObject("BootMenu");
            BootMenu menu = menuGo.AddComponent<BootMenu>();
            menu.startLevel = startLevel;

            GameObject ctxGo = new GameObject("Level");
            ShengNv.Level.LevelContext ctx = ctxGo.AddComponent<ShengNv.Level.LevelContext>();
            ctx.level = level;

            EditorSceneManager.SaveScene(scene, AssetPaths.Scene("Boot"));
        }
    }
}
