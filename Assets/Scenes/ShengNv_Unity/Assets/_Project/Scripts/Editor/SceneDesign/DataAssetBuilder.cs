using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using ShengNv.Data;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 数据资产生成器：AtmosphereDef / LevelDef / InteractableDef。
    /// 幂等：资产不存在则创建，存在则刷新字段，保证「代码里的目录表」是唯一数据源。
    /// </summary>
    public static class DataAssetBuilder
    {
        static T Ensure<T>(string path, Action<T> init) where T : ScriptableObject
        {
            string dir = Path.GetDirectoryName(path).Replace('\\', '/');
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
                AssetDatabase.Refresh();
            }
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            init(asset);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        public static void BuildAll()
        {
            BuildAtmospheres();
            BuildLevels();
            BuildInteractables();
            AssetDatabase.SaveAssets();
        }

        static void BuildAtmospheres()
        {
            Ensure<AtmosphereDef>(AssetPaths.AtmosphereDef("Boot"), a =>
            {
                a.ambientColor = new Color(0.10f, 0.08f, 0.08f);
                a.fogColor = new Color(0.05f, 0.04f, 0.04f);
                a.fogDensity = 0.01f;
                a.cameraBackground = new Color(0.05f, 0.04f, 0.04f);
            });
            Ensure<AtmosphereDef>(AssetPaths.AtmosphereDef("Hell"), a =>
            {
                // 参照「赤红天幕 + 熔岩地裂 + 哥特剪影」参考图重做的地狱关氛围
                // 12-24 视觉调参：压暗并加浓红雾；11:1x 用户反馈"太暗看不清路" → 环境光提亮、雾减淡并提亮雾色
                a.ambientColor = new Color(0.44f, 0.215f, 0.17f);
                a.fogColor = new Color(0.26f, 0.085f, 0.052f);
                a.fogDensity = 0.011f;
                a.cameraBackground = new Color(0.05f, 0.02f, 0.014f);
                a.skybox = MaterialLibrary.HellSkybox;
            });
            Ensure<AtmosphereDef>(AssetPaths.AtmosphereDef("Mortal"), a =>
            {
                // 12-24 首版蓝灰暮色 → 14:5x 白天 → 15:5x 破败阴霾 → 16:0x 用户「光线不要太暗，要能看清场景」：
                // 保留灰冷阴天基调，但环境光/雾色提亮、雾密度降低，保证中远景可读
                a.ambientColor = new Color(0.54f, 0.57f, 0.62f);
                a.fogColor = new Color(0.64f, 0.68f, 0.72f);
                a.fogDensity = 0.0038f;
                a.cameraBackground = new Color(0.58f, 0.62f, 0.66f);
                a.skybox = MaterialLibrary.MortalSkybox;
            });
            Ensure<AtmosphereDef>(AssetPaths.AtmosphereDef("Celestial"), a =>
            {
                a.ambientColor = new Color(0.40f, 0.43f, 0.50f);
                a.fogColor = new Color(0.72f, 0.77f, 0.88f);
                a.fogDensity = 0.007f;
                a.cameraBackground = new Color(0.70f, 0.76f, 0.90f);
            });
        }

        static void BuildLevels()
        {
            Ensure<LevelDef>(AssetPaths.LevelDef("Boot"), l =>
            {
                l.sceneName = "Boot";
                l.displayTitle = "";
                l.displaySubtitle = "";
                l.atmosphere = AssetDatabase.LoadAssetAtPath<AtmosphereDef>(AssetPaths.AtmosphereDef("Boot"));
                l.spawnPosition = new Vector3(0f, 0.1f, 0f);
                l.spawnYaw = 0f;
            });
            Ensure<LevelDef>(AssetPaths.LevelDef("01_Hell"), l =>
            {
                l.sceneName = "01_Hell";
                l.displayTitle = "地狱 · 火刑场 → 居住区 → 旧教堂";
                l.displaySubtitle = "01_Hell ｜ 灰盒：E 交互 / R 回检查点 / Esc 释放鼠标";
                l.atmosphere = AssetDatabase.LoadAssetAtPath<AtmosphereDef>(AssetPaths.AtmosphereDef("Hell"));
                l.spawnPosition = new Vector3(0f, 0.1f, -13f);
                l.spawnYaw = 0f;
            });
            Ensure<LevelDef>(AssetPaths.LevelDef("02_Mortal"), l =>
            {
                l.sceneName = "02_Mortal";
                l.displayTitle = "人间 · 旧教堂废墟 → 居住区 → 火刑场 → 孤儿院 → 新大教堂";
                l.displaySubtitle = "02_Mortal ｜ 灰盒：E 交互 / R 回检查点 / Esc 释放鼠标";
                l.atmosphere = AssetDatabase.LoadAssetAtPath<AtmosphereDef>(AssetPaths.AtmosphereDef("Mortal"));
                l.spawnPosition = new Vector3(0f, 0.1f, 8f);
                l.spawnYaw = 0f;
            });
            Ensure<LevelDef>(AssetPaths.LevelDef("03_Celestial"), l =>
            {
                l.sceneName = "03_Celestial";
                l.displayTitle = "天界 · 入口阶梯 → 审判回廊 → 审判庭/空王座 → 通往主的门";
                l.displaySubtitle = "03_Celestial ｜ 灰盒：E 交互 / R 回检查点 / Esc 释放鼠标";
                l.atmosphere = AssetDatabase.LoadAssetAtPath<AtmosphereDef>(AssetPaths.AtmosphereDef("Celestial"));
                l.spawnPosition = new Vector3(0f, 0.1f, 3f);
                l.spawnYaw = 0f;
            });
        }

        static void BuildInteractables()
        {
            List<InteractableSpec> specs = InteractableCatalog.All();
            for (int i = 0; i < specs.Count; i++)
            {
                InteractableSpec s = specs[i];
                Ensure<InteractableDef>(AssetPaths.InteractableDef(s.id), d =>
                {
                    d.id = s.id;
                    d.displayName = s.displayName;
                    d.kind = s.kind;
                    d.lines = s.lines;
                    d.requiredFlag = s.requiredFlag ?? "";
                    d.setFlagOnInteract = s.setFlag ?? "";
                    d.interactRadius = s.radius;
                });
            }
        }

        public static LevelDef LoadLevel(string levelName)
        {
            return AssetDatabase.LoadAssetAtPath<LevelDef>(AssetPaths.LevelDef(levelName));
        }

        public static InteractableDef LoadInteractable(string id)
        {
            return AssetDatabase.LoadAssetAtPath<InteractableDef>(AssetPaths.InteractableDef(id));
        }
    }
}
