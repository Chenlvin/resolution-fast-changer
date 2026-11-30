using System.Collections.Generic;
using System.Linq;

// 常用配置与语言共同存储在 settings.json；保存配置时保留语言字段。
static class ProfileStore
{
    public static List<Profile> Load()
    {
        var stored = AppSettings.Read().Presets;
        var usedNames = new HashSet<string>(stored.Where(p => !string.IsNullOrWhiteSpace(p.Name))
            .Select(p => p.Name), System.StringComparer.OrdinalIgnoreCase);
        var result = new List<Profile>();
        foreach (PresetData preset in stored)
        {
            string name = preset.Name;
            if (string.IsNullOrWhiteSpace(name))
            {
                int number = 1;
                while (usedNames.Contains("配置" + number)) number++;
                name = "配置" + number;
                usedNames.Add(name);
            }
            result.Add(new Profile(preset.Width, preset.Height, preset.RefreshRate, name));
        }
        return result;
    }
    public static void Save(IEnumerable<Profile> profiles)
    {
        SettingsData settings = AppSettings.Read();
        settings.Presets = profiles.Select(p => new PresetData
        {
            Name = p.Name,
            Width = p.W,
            Height = p.H,
            RefreshRate = p.Hz
        }).ToList();
        AppSettings.Write(settings);
    }
}


