using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

// CSV 解析（Editor 导入器使用；运行时只读 SO，不调用这里）。
// 规则：UTF-8（带/不带 BOM 均可）；支持双引号字段与 "" 转义；首行为表头，按表头名映射到字段名。

public static class ConfigCsvParser
{
    /// <summary>把 CSV 文本切成行/列（跳过完全空白的行）。</summary>
    public static List<List<string>> Parse(string text)
    {
        var rows = new List<List<string>>();
        if (string.IsNullOrEmpty(text)) return rows;
        if (text[0] == '\uFEFF') text = text.Substring(1);

        var row = new List<string>();
        var cell = new StringBuilder();
        bool quoted = false;
        bool rowHasContent = false;
        int len = text.Length;

        for (int i = 0; i < len; i++)
        {
            char c = text[i];
            if (quoted)
            {
                if (c == '"')
                {
                    if (i + 1 < len && text[i + 1] == '"') { cell.Append('"'); i++; }
                    else quoted = false;
                }
                else if (c == '\r') { /* 引号内忽略 CR，保留 LF */ }
                else if (c == '\n') { cell.Append('\n'); }
                else cell.Append(c);
            }
            else
            {
                if (c == '"') { quoted = true; rowHasContent = true; }
                else if (c == ',') { row.Add(cell.ToString()); cell.Clear(); rowHasContent = true; }
                else if (c == '\r') { /* 忽略 CR */ }
                else if (c == '\n')
                {
                    if (rowHasContent || cell.Length > 0 || row.Count > 0)
                    {
                        row.Add(cell.ToString());
                        cell.Clear();
                        if (!(row.Count == 1 && row[0].Length == 0)) rows.Add(row);
                        row = new List<string>();
                        rowHasContent = false;
                    }
                }
                else
                {
                    cell.Append(c);
                    if (!char.IsWhiteSpace(c)) rowHasContent = true;
                }
            }
        }

        if (rowHasContent || cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            if (!(row.Count == 1 && row[0].Length == 0)) rows.Add(row);
        }
        return rows;
    }

    /// <summary>读取一个 CSV 文件并按字段名映射成 List&lt;T&gt;；错误追加到 errors（不抛异常）。</summary>
    public static List<T> ReadFile<T>(string filePath, List<string> errors) where T : new()
    {
        var list = new List<T>();
        if (!File.Exists(filePath)) { errors.Add("找不到 CSV：" + filePath); return list; }

        string tableName = Path.GetFileNameWithoutExtension(filePath);
        var rows = Parse(File.ReadAllText(filePath, Encoding.UTF8));
        if (rows.Count < 2) { errors.Add("[" + tableName + "] 没有数据行"); return list; }

        var header = rows[0];
        var col = new Dictionary<string, int>();
        for (int i = 0; i < header.Count; i++) col[header[i].Trim()] = i;

        var fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance);
        var map = new int[fields.Length];
        bool headerOk = true;
        for (int f = 0; f < fields.Length; f++)
        {
            int idx;
            if (col.TryGetValue(fields[f].Name, out idx)) { map[f] = idx; }
            else
            {
                errors.Add("[" + tableName + "] CSV 缺少列：" + fields[f].Name);
                headerOk = false;
            }
        }
        if (!headerOk) return list;

        for (int r = 1; r < rows.Count; r++)
        {
            var row = rows[r];
            int line = r + 1;   // CSV 文件里的真实行号（表头是第 1 行）
            if (row.Count != header.Count)
            {
                errors.Add("[" + tableName + "] 第 " + line + " 行列数为 " + row.Count + "，与表头 " + header.Count + " 不一致");
                continue;
            }

            var item = new T();
            bool rowOk = true;
            for (int f = 0; f < fields.Length; f++)
            {
                var fi = fields[f];
                string raw = row[map[f]];
                string s = raw.Trim();
                Type type = fi.FieldType;
                object val = null;

                if (type == typeof(string)) { val = raw; }
                else if (type.IsEnum)
                {
                    object parsed;
                    if (Enum.TryParse(type, s, true, out parsed) && Enum.IsDefined(type, parsed)) { val = parsed; }
                    else { errors.Add("[" + tableName + "] 第 " + line + " 行 " + fi.Name + " = \"" + raw + "\" 不是合法枚举值"); rowOk = false; continue; }
                }
                else if (type == typeof(int))
                {
                    int iv;
                    if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) { val = iv; }
                    else { errors.Add("[" + tableName + "] 第 " + line + " 行 " + fi.Name + " = \"" + raw + "\" 不是整数"); rowOk = false; continue; }
                }
                else if (type == typeof(float))
                {
                    float fv;
                    if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out fv)) { val = fv; }
                    else { errors.Add("[" + tableName + "] 第 " + line + " 行 " + fi.Name + " = \"" + raw + "\" 不是数字"); rowOk = false; continue; }
                }
                else if (type == typeof(bool))
                {
                    bool bv;
                    if (bool.TryParse(s, out bv)) { val = bv; }
                    else { errors.Add("[" + tableName + "] 第 " + line + " 行 " + fi.Name + " = \"" + raw + "\" 不是布尔值"); rowOk = false; continue; }
                }
                else
                {
                    errors.Add("[" + tableName + "] 不支持的字段类型 " + type.Name + "（" + fi.Name + "）");
                    rowOk = false;
                    continue;
                }
                fi.SetValue(item, val);
            }
            if (rowOk) list.Add(item);
        }
        return list;
    }
}
