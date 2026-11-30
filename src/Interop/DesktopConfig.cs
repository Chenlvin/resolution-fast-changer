using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Collections.Generic;

// 显示路径管理：捕获完整配置、只修改桌面源尺寸，并支持恢复原配置。
static class DesktopConfig
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Luid
    {
        public uint Low;
        public int High;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct Source
    {
        public Luid adapter;
        public uint id;

        public uint mode;

        public uint status;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct Rational
    {
        public uint numerator;

        public uint denominator;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct Target
    {
        public Luid adapter;
        public uint id;

        public uint mode;

        public uint technology;

        public uint rotation;

        public uint scaling;
        public Rational refresh;
        public uint scan;
        public int available;
        public uint status;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct Path
    {
        public Source source;
        public Target target;
        public uint flags;
    }
    [StructLayout(LayoutKind.Explicit, Size = 64)]
    public struct Mode
    {
        [FieldOffset(0)]
        public uint type;
        [FieldOffset(4)]
        public uint id;
        [FieldOffset(8)]
        public Luid adapter;
        [FieldOffset(16)]
        public uint width;
        [FieldOffset(20)]
        public uint height;

        // 原生结构包含联合体：完整保留目标信号与桌面位置数据，不可随意改变字段偏移或大小。
        [FieldOffset(24)]
        public ulong a;
        [FieldOffset(32)]
        public ulong b;
        [FieldOffset(40)]
        public ulong c;
        [FieldOffset(48)]
        public ulong d;
        [FieldOffset(56)]
        public ulong e;
    }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct Name
    {
        public uint type;

        public uint size;
        public Luid adapter;
        public uint id;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string name;
    }
    [DllImport("user32.dll")]
    static extern int GetDisplayConfigBufferSizes(uint flags, out uint paths, out uint modes);
    [DllImport("user32.dll")]
    static extern int QueryDisplayConfig(uint flags, ref uint count,[Out] Path[] paths, ref uint modes,[Out] Mode[] data, IntPtr topology);
    [DllImport("user32.dll")]
    static extern int SetDisplayConfig(uint count,[In] Path[] paths, uint modes,[In] Mode[] data, uint flags);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int DisplayConfigGetDeviceInfo(ref Name name);

    // 切换前的完整快照，包含所有活动显示器；用于超时或取消后的准确还原。
    public sealed class Snapshot
    {
        public Path[]
        Paths;
        public Mode[]
        Modes;
        public uint PathCount;

        public uint ModeCount;
        public int Restore()
        {
            return SetDisplayConfig(PathCount, Paths, ModeCount, Modes, 0x20 | 0x80);
        }
    }

    // 查询缓冲区大小后读取活动路径；若查询期间配置变化，则重新尝试。
    public static Snapshot Capture()
    {
        for (int retry = 0; retry < 4; retry++)
        {
            uint pc;

            uint mc;
            int error = GetDisplayConfigBufferSizes(2, out pc, out mc);
            if (error != 0)
            {
                throw new Exception(Language.T("读取显示配置失败：") + error);
            }
            var s = new Snapshot
            {
                Paths = new Path[pc],
                Modes = new Mode[mc],
                PathCount = pc,
                ModeCount = mc
            };
            error = QueryDisplayConfig(2, ref s.PathCount, s.Paths, ref s.ModeCount, s.Modes, IntPtr.Zero);
            if (error == 122)
            {
                continue;
            }
            if (error != 0)
            {
                throw new Exception(Language.T("读取显示路径失败：") + error);
            }
            return s;
        }
        throw new Exception(Language.T("显示配置正在变化，请重试。"));
    }

    // 按 Windows 设备名称定位显示路径，复制快照后修改，避免污染还原数据。
    public static int TryApply(Snapshot saved, string device, int width, int height)
    {
        var paths = (Path[])saved.Paths.Clone();
        var modes = (Mode[])saved.Modes.Clone();
        bool found = false;
        for (int i = 0; i < saved.PathCount; i++)
        {
            var n = new Name
            {
                type = 1,
                size = (uint)Marshal.SizeOf(typeof(Name)),
                adapter = paths[i]
                .source.adapter,
                id = paths[i]
                .source.id
            };
            if (DisplayConfigGetDeviceInfo(ref n) != 0 || !string.Equals(n.name, device, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            uint idx = paths[i]
            .source.mode;
            if (idx >= saved.ModeCount || modes[idx].type != 1)
            {
                return 87;
            }
            modes[idx]
            .width = (uint)width;
            modes[idx]
            .height = (uint)height;
            found = true;
        }
        if (!found)
        {
            return 1168;
        }

        // 先严格验证，再应用；不允许驱动自行修改时序，也不强制重置显示链路。
        int result = SetDisplayConfig(saved.PathCount, paths, saved.ModeCount, modes, 0x20 | 0x40);
        if (result != 0)
        {
            return result;
        }
        return SetDisplayConfig(saved.PathCount, paths, saved.ModeCount, modes, 0x20 | 0x80);
    }
}
