using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Collections.Generic;

// 集中定义界面配色和按钮样式。
static class Theme
{
    public static Color Ink = Color.FromArgb(30, 41, 59),
    Muted = Color.FromArgb(100, 116, 139),
    Accent = Color.FromArgb(37, 99, 235);
    public static void Button(Button b, bool primary)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = primary ? 0 : 1;
        b.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 238);
        b.BackColor = primary ? Accent : Color.White;
        b.ForeColor = primary ? Color.White : Ink;
        b.Cursor = Cursors.Hand;
        b.Font = new Font("Microsoft YaHei UI", 10, FontStyle.Bold);
        b.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(29, 78, 216) : Color.FromArgb(239, 246, 255);
    }
}
