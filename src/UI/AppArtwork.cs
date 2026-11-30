using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Collections.Generic;

// 从 EXE 内嵌资源加载图标，窗口和托盘共用，无需额外分发图标文件。
static class AppArtwork
{
    public static readonly Icon Icon = Load();
    static Icon Load()
    {
        using (var stream = typeof(AppArtwork).Assembly.GetManifestResourceStream("app.ico"))
        {
            return new Icon(stream);
        }
    }
}
