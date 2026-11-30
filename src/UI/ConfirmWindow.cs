using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Collections.Generic;

// 切换确认窗口：默认不保存；关闭窗口、取消或超时都会回到原配置。
class ConfirmWindow : Form
{
    public bool Keep;
    readonly Timer timer = new Timer
    {
        Interval = 100
    };
    readonly System.Diagnostics.Stopwatch elapsed = new System.Diagnostics.Stopwatch();
    Button restore = new Button();
    ProgressBar progress = new ProgressBar();

    // 创建确认界面；倒计时使用实际经过时间，避免按计时器次数累计误差。
    public ConfirmWindow(string mode)
    {
        Icon = AppArtwork.Icon;
        Text = Language.T("确认显示配置");
        ClientSize = new Size(540, 290);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;
        Font = new Font("Microsoft YaHei UI", 10);
        BackColor = Color.White;
        ForeColor = Theme.Ink;
        AutoScaleMode = AutoScaleMode.Dpi;
        var title = new Label
        {
            Text = Language.T("显示效果是否正常？"),
            Font = new Font(Font.FontFamily, 19, FontStyle.Bold)
        };
        title.SetBounds(28, 26, 480, 40);
        var detail = new Label
        {
            Text = Language.T("当前配置   ") + mode,
            ForeColor = Theme.Accent
        };
        detail.SetBounds(30, 80, 480, 28);
        var hint = new Label
        {
            Text = Language.T("请确认画面清晰可见，未保存将在 10 秒后自动还原。"),
            ForeColor = Theme.Muted
        };
        hint.SetBounds(30, 118, 480, 40);
        progress.SetBounds(30, 170, 480, 5);
        progress.Maximum = 10000;
        progress.Value = 10000;
        var save = new Button
        {
            Text = Language.T("保存当前配置")
        };
        save.SetBounds(30, 210, 232, 44);
        Theme.Button(save, true);
        restore.Text = Language.T("还原配置 (10s)");
        restore.SetBounds(278, 210, 232, 44);
        Theme.Button(restore, false);
        restore.DialogResult = DialogResult.Cancel;
        save.Click += delegate
        {
            Keep = true;
            Close();
        };
        restore.Click += delegate
        {
            Close();
        };
        Controls.AddRange(new Control[]
        {
            title, detail, hint, progress, save, restore
        });
        CancelButton = restore;
        Shown += delegate
        {
            restore.Focus();
            elapsed.Start();
            timer.Start();
        };
        timer.Tick += delegate
        {
            int remaining = Math.Max(0, 10000 -(int)elapsed.ElapsedMilliseconds);
            restore.Text = Language.T("还原配置 (") +((remaining + 999) / 1000) + "s)";
            progress.Value = remaining;
            if (remaining == 0)
            {
                Close();
            }
        };
        FormClosed += delegate
        {
            timer.Stop();
        };
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            timer.Dispose();
        }
        base.Dispose(disposing);
    }
}
