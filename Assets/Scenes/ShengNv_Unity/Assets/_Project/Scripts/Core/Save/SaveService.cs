using System;
using System.IO;
using UnityEngine;

namespace ShengNv
{
    /// <summary>
    /// 轻量 JSON 存档读写。路径与文件名保持不变，替换存储后端时只需改这一处。
    /// </summary>
    public static class SaveService
    {
        private const string FileName = "sheng_nv_save_v1.json";

        public static string SavePath =>
            Path.Combine(Application.persistentDataPath, FileName);

        public static bool HasSave => File.Exists(SavePath);

        public static SaveData Load()
        {
            if (!File.Exists(SavePath))
                return null;

            try
            {
                string json = File.ReadAllText(SavePath);
                if (string.IsNullOrWhiteSpace(json))
                    return null;

                SaveData data = JsonUtility.FromJson<SaveData>(json);
                if (data == null)
                    return null;

                // v1 存档没有 selectedEnding，缺失字段会得到 null；在读取时归一化。
                if (data.flags == null) data.flags = new System.Collections.Generic.List<string>();
                if (data.collectedIds == null) data.collectedIds = new System.Collections.Generic.List<string>();
                if (data.selectedEnding == null) data.selectedEnding = "";
                return data;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[SaveService] 读取存档失败，按无存档处理：" + ex.Message);
                return null;
            }
        }

        public static void Save(SaveData data)
        {
            if (data == null) return;

            string json = JsonUtility.ToJson(data, true);
            string directory = Path.GetDirectoryName(SavePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
            File.WriteAllText(SavePath, json);
        }

        public static void Delete()
        {
            if (File.Exists(SavePath))
                File.Delete(SavePath);
        }
    }
}
