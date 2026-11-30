using System;
using System.Collections.Generic;

// 界面文案集中管理，中文为资源键；未收录的文本保持原样。
static class Language
{
    public static string Code = "zh";
    static readonly Dictionary<string, string> English = new Dictionary<string, string>
    {
        { "切换后需要二次确认", "Confirm after switching" },
        { "确定删除配置：{0}？", "Delete preset: {0}?" },
        { "配置名称", "Preset name" },
        { "重命名配置", "Rename preset" },
        { "确定", "OK" },
        { "取消", "Cancel" },
        { "请输入配置名称。", "Enter a preset name." },
        { "配置名称已存在，请使用其他名称。", "This name is already in use. Choose another name." },
        { "分辨率快速切换", "Resolution Fast Changer" },
        { "切换分辨率", "Switch resolution" },
        { "选择显示器，切换模式，或保存你的常用配置。", "Choose a display, switch modes, or save a preset." },
        { "显示器", "Display" },
        { "可用模式", "Modes" },
        { "宽度（像素）", "Width (px)" },
        { "高度（像素）", "Height (px)" },
        { "刷新率（Hz）", "Refresh rate (Hz)" },
        { "应用并确认", "Apply mode" },
        { "保存为常用配置", "Save preset" },
        { "常用配置 · 双击即可切换", "Presets · Double-click to apply" },
        { "切换选中配置", "Apply selected" },
        { "删除配置", "Delete preset" },
        { "同步到右键菜单", "Sync desktop menu" },
        { "移除右键菜单", "Remove desktop menu" },
        { "隐藏到托盘", "Minimize to tray" },
        { "请先保存至少一个常用配置。", "Save at least one preset first." },
        { "已同步。桌面右键 → 显示更多选项 → 切换分辨率 → 选择配置。目标显示器：", "Synced: Desktop > Show more options > Switch resolution > preset. Display: " },
        { "右键菜单已移除。", "Desktop menu removed." },
        { "打开", "Open" },
        { "退出", "Exit" },
        { "操作失败", "Operation failed" },
        { "请选择目标显示器。", "Select a display." },
        { "无效的分辨率参数。", "Invalid resolution arguments." },
        { "配置对应的显示器未连接：", "The preset display is disconnected: " },
        { "当前：", "Current: " },
        { "平滑切换模式需要保持当前刷新率（", "Smooth switching requires the current refresh rate (" },
        { " Hz）。请将配置的刷新率设为此值。", " Hz). Set the preset to this refresh rate." },
        { "刷新率不同", "Refresh rate mismatch" },
        { "驱动无法在保留当前输出信号的情况下应用此配置（代码 ", "The driver cannot apply this mode while preserving signal timing (code " },
        { "）。未使用可能造成黑屏的旧切换方式。", "). The legacy switching method was not used." },
        { "无法平滑切换", "Smooth switching unavailable" },
        { "还原失败，代码：", "Restore failed. Code: " },
        { "确认显示配置", "Confirm display settings" },
        { "显示效果是否正常？", "Does the display look right?" },
        { "当前配置   ", "Current mode   " },
        { "请确认画面清晰可见，未保存将在 10 秒后自动还原。", "Check that the screen is readable. Settings revert in 10 seconds." },
        { "保存当前配置", "Keep current settings" },
        { "还原配置 (10s)", "Revert settings (10s)" },
        { "还原配置 (", "Revert settings (" },
        { "屏幕", "Display " },
        { "无法读取显示模式", "Unable to read display mode" },
        { "读取显示配置失败：", "Unable to read display configuration: " },
        { "读取显示路径失败：", "Unable to read display paths: " },
        { "显示配置正在变化，请重试。", "Display configuration is changing. Try again." },
        { "启动失败", "Startup failed" },
    };
    public static string T(string text)
    {
        string value;
        return Code == "en" && English.TryGetValue(text, out value) ? value : text;
    }
    public static string TranslateExisting(string text)
    {
        foreach (var pair in English)
        {
            if (text == pair.Key || text == pair.Value) return T(pair.Key);
        }
        return text;
    }
}



