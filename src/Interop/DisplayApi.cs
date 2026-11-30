using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Collections.Generic;

// 传统显示接口：仅用于读取当前模式和枚举驱动支持的分辨率。
public static class DisplayApi
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct Mode
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string device;
        public ushort spec;

        public ushort driver;

        public ushort size;

        public ushort extra;
        public uint fields;
        public int x;

        public int y;
        public uint orientation;

        public uint fixedOutput;
        public short color;

        public short duplex;

        public short yRes;

        public short tt;

        public short collate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string form;
        public ushort logPixels;
        public uint bits;

        public uint width;

        public uint height;

        public uint flags;

        public uint hz;

        public uint icmMethod;

        public uint icmIntent;

        public uint media;

        public uint dither;

        public uint reserved1;

        public uint reserved2;

        public uint panWidth;

        public uint panHeight;
    }
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern bool EnumDisplaySettings(string device, int index, ref Mode mode);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int ChangeDisplaySettingsEx(string device, ref Mode mode, IntPtr hwnd, uint flags, IntPtr param);
    public static Mode Read(string device, int index)
    {
        Mode m = new Mode();
        m.size = (ushort)Marshal.SizeOf(m);
        if (!EnumDisplaySettings(device, index, ref m))
        {
            throw new Exception(Language.T("无法读取显示模式"));
        }
        return m;
    }

    // 旧模式构造辅助函数，保留供参考；平滑切换流程不调用此函数。
    public static Mode Target(string device, int w, int h, int hz)
    {
        Mode current = Read(device, -1),
        target = current;
        for (int i = 0; i < 10000; i++)
        {
            Mode candidate;
            try
            {
                candidate = Read(device, i);
            }
            catch
            {
                break;
            }
            if (candidate.width == (uint)w && candidate.height == (uint)h && candidate.hz == (uint)hz && candidate.bits == current.bits)
            {
                target = candidate;
                break;
            }
        }
        target.width = (uint)w;
        target.height = (uint)h;
        target.fields = 0x180000;
        if (current.hz != (uint)hz)
        {
            target.hz = (uint)hz;
            target.fields |= 0x400000;
        }
        return target;
    }
}

// 使用 CCD 接口调整桌面尺寸，同时保留显示器输出信号时序，避免切换时重新同步信号。
