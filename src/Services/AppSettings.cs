using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

// 只分发 EXE 即可；首次启动在 EXE 目录创建唯一的用户配置文件。
static class AppSettings
{
    public static readonly string DirectoryPath = AppDomain.CurrentDomain.BaseDirectory;
    public static readonly string SettingsPath = Path.Combine(DirectoryPath, "settings.json");

    public static string DetectLanguage(CultureInfo culture)
    {
        return culture.TwoLetterISOLanguageName == "zh" ? "zh" : "en";
    }

    public static void Initialize()
    {
        SettingsData settings;
        if (File.Exists(SettingsPath))
        {
            settings = Read();
        }
        else
        {
            settings = new SettingsData
            {
                Language = DetectLanguage(CultureInfo.CurrentUICulture),
                Presets = new List<PresetData>()
            };
            Write(settings);
        }
        Language.Code = settings.Language;
    }

    // 每次修改前重读文件，避免右键启动的进程覆盖另一进程保存的设置。
    public static SettingsData Read()
    {
        SettingsData settings = new JavaScriptSerializer().Deserialize<SettingsData>(File.ReadAllText(SettingsPath));
        if (settings == null || (settings.Language != "zh" && settings.Language != "en"))
            throw new InvalidDataException("settings.json: invalid language setting.");
        if (settings.Presets == null) settings.Presets = new List<PresetData>();
        foreach (PresetData preset in settings.Presets)
        {
            if (preset == null || preset.Width <= 0 || preset.Height <= 0 || preset.RefreshRate <= 0)
                throw new InvalidDataException("settings.json: invalid display preset.");
        }
        return settings;
    }

    public static void SetLanguage(string code)
    {
        SettingsData settings = Read();
        settings.Language = code;
        Write(settings);
        Language.Code = code;
    }

    public static void SetConfirmAfterSwitch(bool enabled)
    {
        SettingsData settings = Read();
        settings.ConfirmAfterSwitch = enabled;
        Write(settings);
    }

    // 先写临时文件再原子替换，避免写入中断破坏已有配置。
    public static void Write(SettingsData settings)
    {
        string temporary = SettingsPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            string json = SerializeIndented(settings);
            File.WriteAllText(temporary, json, new UTF8Encoding(false));
            if (File.Exists(SettingsPath)) File.Replace(temporary, SettingsPath, null);
            else File.Move(temporary, SettingsPath);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    // 使用四空格缩进，每个配置字段独占一行，便于用户直接查看和编辑。
    public static string SerializeIndented(SettingsData settings)
    {
        var json = new StringBuilder();
        json.AppendLine("{");
        json.Append("    \"Language\": ");
        json.Append(new JavaScriptSerializer().Serialize(settings.Language));
        json.AppendLine(",");
        json.AppendLine("    \"ConfirmAfterSwitch\": " + (settings.ConfirmAfterSwitch ? "true" : "false") + ",");
        if (settings.Presets == null || settings.Presets.Count == 0)
        {
            json.AppendLine("    \"Presets\": []");
        }
        else
        {
            json.AppendLine("    \"Presets\": [");
            for (int i = 0; i < settings.Presets.Count; i++)
            {
                PresetData preset = settings.Presets[i];
                json.AppendLine("        {");
                json.Append("            \"Name\": ");
                json.Append(new JavaScriptSerializer().Serialize(preset.Name));
                json.AppendLine(",");
                json.AppendLine("            \"Width\": " + preset.Width.ToString(CultureInfo.InvariantCulture) + ",");
                json.AppendLine("            \"Height\": " + preset.Height.ToString(CultureInfo.InvariantCulture) + ",");
                json.AppendLine("            \"RefreshRate\": " + preset.RefreshRate.ToString(CultureInfo.InvariantCulture));
                json.Append("        }");
                json.AppendLine(i < settings.Presets.Count - 1 ? "," : "");
            }
            json.AppendLine("    ]");
        }
        json.AppendLine("}");
        return json.ToString();
    }
}


