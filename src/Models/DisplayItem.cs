using System;

// 显示名称与系统设备标识分离，避免将友好名称传入 Windows 显示接口。
class DisplayItem
{
    public string DeviceName { get; private set; }

    public DisplayItem(string deviceName)
    {
        DeviceName = deviceName;
    }

    public static string FriendlyName(string deviceName)
    {
        const string prefix = @"\\.\DISPLAY";
        if (deviceName != null && deviceName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return "DISPLAY" + deviceName.Substring(prefix.Length);
        }
        return "DISPLAY";
    }

    public override string ToString()
    {
        return FriendlyName(DeviceName);
    }
}

