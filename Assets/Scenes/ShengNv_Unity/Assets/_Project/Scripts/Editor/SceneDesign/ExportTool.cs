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
        public const string IntegratedPackagePath = ExportDir + "/ShengNv_GroupIntegrated_UnityPackage.unitypackage";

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

        /// <summary>小组整合包：三部分资源全量（场景 _Project + 角色物品/配置表 Items/Configs/Resources）。</summary>
        [MenuItem("SceneDesign/Export Integrated Unity Package (小组整合全量)")]
        public static void ExportIntegratedPackage()
        {
            Directory.CreateDirectory(ExportDir);
            AssetDatabase.Refresh();
            AssetDatabase.ExportPackage(
                new[] { "Assets/_Project", "Assets/Items", "Assets/Configs", "Assets/Resources" },
                IntegratedPackagePath,
                ExportPackageOptions.Recurse | ExportPackageOptions.IncludeDependencies);
            FileInfo fi = new FileInfo(IntegratedPackagePath);
            Debug.Log("[Export] 小组整合 UnityPackage 导出完成: " + IntegratedPackagePath + " size=" + fi.Length);
        }

        /// <summary>命令行入口：只导出小组整合包。</summary>
        public static void ExportIntegrated()
        {
            ExportIntegratedPackage();
            Debug.Log("[Export] ExportIntegrated 完成");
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
