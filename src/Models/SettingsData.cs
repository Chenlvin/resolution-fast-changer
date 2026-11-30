using System;
using System.Collections.Generic;

// settings.json 的数据结构，与界面模型分离，便于后续扩展。
public sealed class SettingsData
{
    // 旧配置未包含该字段时也默认开启确认。
    public SettingsData()
    {
        ConfirmAfterSwitch = true;
    }

    public bool ConfirmAfterSwitch { get; set; }
    public string Language { get; set; }
    public List<PresetData> Presets { get; set; }
}

public sealed class PresetData
{
    public string Name { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int RefreshRate { get; set; }
}


