using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 灰盒构建管线总入口（菜单 SceneDesign/* 或命令行 -executeMethod）。
    /// 顺序：材质 → 数据资产 → 元素 Prefab → 区域模块 Prefab → 关卡场景 → Build Settings → Player。
    /// 每一步都是幂等的：可单独重跑，也可一键全量重建。
    /// </summary>
    public static class SceneDesignBuilder
    {
        [MenuItem("SceneDesign/Build All (Materials + Data + Prefabs + Scenes)")]
        public static void BuildAll()
        {
            MaterialLibrary.Reset();

            // 0. 程序化贴图（写实画风）：必须在材质与 Prefab 之前生成并导入
            ProceduralTextureBuilder.BuildAll();

            // 1. 数据资产（SO）：氛围 / 关卡 / 交互内容
            DataAssetBuilder.BuildAll();
            AssetDatabase.SaveAssets();

            // 2. 元素 Prefab + 区域模块 Prefab（需要有一个活动场景承载临时对象）
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ElementPrefabBuilder.BuildAll();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            AreaPrefabBuilder.BuildAll();
            HellSceneryBuilder.BuildAll();
            MortalSceneryBuilder.BuildAll();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // 3. 关卡场景装配
            BuildScenes();

            Debug.Log("[SceneDesign] BuildAll 完成：Data / Prefabs / 4 Scenes 已重建。");
        }

        [MenuItem("SceneDesign/Build Data Assets Only")]
        public static void BuildDataOnly()
        {
            MaterialLibrary.Reset();
            DataAssetBuilder.BuildAll();
            AssetDatabase.SaveAssets();
            Debug.Log("[SceneDesign] Data 资产已重建。");
        }

        [MenuItem("SceneDesign/Build Prefabs Only")]
        public static void BuildPrefabsOnly()
        {
            MaterialLibrary.Reset();
            ProceduralTextureBuilder.BuildAll();
            DataAssetBuilder.BuildAll();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ElementPrefabBuilder.BuildAll();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            AreaPrefabBuilder.BuildAll();
            HellSceneryBuilder.BuildAll();
            MortalSceneryBuilder.BuildAll();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SceneDesign] Prefabs 已重建。");
        }

        [MenuItem("SceneDesign/Build Scenes Only")]
        public static void BuildScenes()
        {
            MaterialLibrary.Reset();
            BootLevelBuilder.Build();
            HellLevelBuilder.Build();
            MortalLevelBuilder.Build();
            CelestialLevelBuilder.Build();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(AssetPaths.Scene("Boot"), true),
                new EditorBuildSettingsScene(AssetPaths.Scene("01_Hell"), true),
                new EditorBuildSettingsScene(AssetPaths.Scene("02_Mortal"), true),
                new EditorBuildSettingsScene(AssetPaths.Scene("03_Celestial"), true),
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [MenuItem("SceneDesign/Build Windows Player (Greybox)")]
        public static void BuildWindowsPlayer()
        {
            string outDir = "Build/Windows";
            Directory.CreateDirectory(outDir);
            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new[]
                {
                    AssetPaths.Scene("Boot"),
                    AssetPaths.Scene("01_Hell"),
                    AssetPaths.Scene("02_Mortal"),
                    AssetPaths.Scene("03_Celestial"),
                },
                locationPathName = outDir + "/ShengNvGreybox.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };
            UnityEditor.Build.Reporting.BuildReport report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[SceneDesign] Player build result: " + report.summary.result + " size=" + report.summary.totalSize);
        }
    }
}
