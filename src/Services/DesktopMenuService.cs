using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Collections.Generic;

// 桌面右键菜单服务，独立于窗口控件。
static class DesktopMenuService
{
    const string MenuKey = @"Software\Classes\DesktopBackground\Shell\ResolutionFastChange";
    public static void Remove() { Registry.CurrentUser.DeleteSubKeyTree(MenuKey, false); }
    public static bool IsInstalled { get { using (var key = Registry.CurrentUser.OpenSubKey(MenuKey)) { return key != null; } } }
    // 仅写入当前用户注册表，无需管理员权限；每个菜单项携带显示器和配置参数。
    public static void Sync(string device, Profile[] profiles)
    {
        if (device == null)
        {
            throw new Exception(Language.T("请选择目标显示器。"));
        }
        Registry.CurrentUser.DeleteSubKeyTree(MenuKey, false);
        if (profiles.Length == 0)
        {
            return;
        }
        using (var root = Registry.CurrentUser.CreateSubKey(MenuKey))
        {
            root.SetValue("MUIVerb", Language.T("切换分辨率"));
            root.SetValue("SubCommands", "");
            root.SetValue("Icon", "\"" + Application.ExecutablePath + "\",0");
            int index = 0;
            foreach (Profile p in profiles)
            {
                using (var item = root.CreateSubKey("shell\\p" +(index++).ToString("D4")))
                {
                    item.SetValue("Icon", "\"" + Application.ExecutablePath + "\",0");
                    item.SetValue("MUIVerb", (p.Name + " | " + p.W + " × " + p.H + " - " + p.Hz + " Hz | " + DisplayItem.FriendlyName(device)).Replace("&", "&&"));
                    using (var command = item.CreateSubKey("command"))
                    {
                        command.SetValue("", "\"" + Application.ExecutablePath + "\" --apply \"" + device + "\" " + p.W + " " + p.H + " " + p.Hz);
                    }
                }
            }
        }
    }

}



