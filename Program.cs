using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Collections.Generic;

// 应用入口：初始化界面环境，处理命令行参数与启动异常。
static class Program
{
    // 程序入口必须运行在单线程单元，供 WinForms 和系统界面组件使用。
    [STAThread]
    static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        try
        {
            AppSettings.Initialize();
            if (args.Contains("--preview-confirm"))
            {
                Application.Run(new ConfirmWindow("1920 × 1080 / 60 Hz"));
                return;
            }
            if (args.Contains("--check"))
            {
                var snapshot = DesktopConfig.Capture();
                if (Marshal.SizeOf(typeof(DesktopConfig.Path)) != 72 || Marshal.SizeOf(typeof(DesktopConfig.Mode)) != 64)
                {
                    throw new Exception("CCD structure size mismatch");
                }
                if (Marshal.SizeOf(typeof(DisplayApi.Mode)) != 220)
                {
                    throw new Exception("DEVMODE size mismatch");
                }
                foreach (Screen s in Screen.AllScreens)
                {
                    var m = DisplayApi.Read(s.DeviceName, -1);
                    Console.WriteLine(s.DeviceName + " " + m.width + "x" + m.height + "@" + m.hz);
                }
                using (var f = new MainWindow())
                {
                    f.Show();
                    Application.DoEvents();
                    f.Close();
                }
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "check-result.txt"), "PASS: display enumeration and UI creation");
                return;
            }
            if (args.Length > 0 && args[0] == "--apply")
            {
                using (var f = new MainWindow())
                {
                    f.ApplyArguments(args);
                }
                return;
            }
            Application.Run(new MainWindow());
        }
        catch (Exception e)
        {
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "ResolutionFastChange-error.txt"), e.ToString());
            MessageBox.Show(e.Message, Language.T("启动失败"));
        }
    }
}

