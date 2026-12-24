using System.IO;
using UnityEditor;
using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 导出给队员使用的交付物：
    /// 1) UnityPackage：Assets/_Project 全量（场景、Prefab、数据资产、脚本、材质）
    /// 2) Windows 可执行包由 SceneDesignBuilder.BuildWindowsPlayer 生成后压缩
    /// </summary>
    public static class ExportTool
    {
        public const string ExportDir = "Build/Export";
        public const string PackagePath = ExportDir + "/ShengNvGreybox_UnityPackage.unitypackage";

        [MenuItem("SceneDesign/Export Unity Package (Assets 全量)")]
        public static void ExportUnityPackage()
        {
            Directory.CreateDirectory(ExportDir);
            AssetDatabase.Refresh();
            AssetDatabase.ExportPackage(
                new[] { "Assets/_Project" },
                PackagePath,
                ExportPackageOptions.Recurse | ExportPackageOptions.IncludeDependencies);
            FileInfo fi = new FileInfo(PackagePath);
            Debug.Log("[Export] UnityPackage 导出完成: " + PackagePath + " size=" + fi.Length);
        }

        /// <summary>命令行一键导出：重建数据/Prefab/场景 → 打包 Windows → 导出 UnityPackage。</summary>
        public static void ExportAll()
        {
            SceneDesignBuilder.BuildAll();
            SceneDesignBuilder.BuildWindowsPlayer();
            ExportUnityPackage();
            Debug.Log("[Export] ExportAll 完成");
        }
    }
}
