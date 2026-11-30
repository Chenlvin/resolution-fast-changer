using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Collections.Generic;

// 主窗口：管理显示器、常用配置、桌面右键菜单和托盘入口。
class MainWindow : Form
{
    ComboBox screens = new ComboBox(),
    modes = new ComboBox();
    NumericUpDown width = new NumericUpDown(),
    height = new NumericUpDown(),
    hz = new NumericUpDown();
    ListBox presets = new ListBox();
    Label current = new Label();
    NotifyIcon tray;

    // 构建界面、绑定交互事件，并读取用户已保存的常用配置。
    public MainWindow()
    {
        Icon = AppArtwork.Icon;
        Text = Language.T("分辨率快速切换");
        ClientSize = new Size(690, 715);
        MinimumSize = Size;
        MaximumSize = Size;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Microsoft YaHei UI", 10);
        BackColor = Color.FromArgb(245, 247, 251);
        AutoScaleMode = AutoScaleMode.Dpi;
        Label title = TextAt(Language.T("分辨率快速切换"), 24, 20, 430);
        title.Font = new Font(Font.FontFamily, 17, FontStyle.Bold);
        title.Height = 45;
        title.ForeColor = Theme.Ink;
        TextAt(Language.T("选择显示器，切换模式，或保存你的常用配置。"), 26, 70, 630);
        TextAt(Language.T("显示器"), 26, 117, 90);
        SetupCombo(screens, 135, 113, 520);
        foreach (Screen s in Screen.AllScreens)
        {
            screens.Items.Add(new DisplayItem(s.DeviceName));
        }
        TextAt(Language.T("可用模式"), 26, 163, 90);
        SetupCombo(modes, 135, 159, 520);
        current = TextAt("", 135, 200, 520);
        current.ForeColor = Color.FromArgb(40, 100, 180);
        TextAt(Language.T("宽度（像素）"), 26, 243, 180);
        TextAt(Language.T("高度（像素）"), 242, 243, 180);
        TextAt(Language.T("刷新率（Hz）"), 458, 243, 180);
        SetupNumber(width, 26, 274, 1920);
        SetupNumber(height, 242, 274, 1080);
        SetupNumber(hz, 458, 274, 60);
        AddButton(Language.T("应用并确认"), 26, 320, 200, delegate
        {
            Apply(new Profile((int)width.Value,(int)height.Value,(int)hz.Value));
        });
        AddButton(Language.T("保存为常用配置"), 242, 320, 200, delegate
        {
            string name = NextPresetName();
            using (var dialog = new PresetNameWindow(name, candidate => NameExists(candidate, null)))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                var profile = new Profile((int)width.Value, (int)height.Value, (int)hz.Value, dialog.PresetName);
                presets.Items.Add(profile);
                presets.SelectedItem = profile;
                Save();
            }
        });
        TextAt(Language.T("常用配置 · 双击即可切换"), 26, 370, 600);
        // 固定展示区域；超过可见行数后由 ListBox 提供垂直滚动及滚轮浏览。
        presets.IntegralHeight = false;
        presets.AutoSize = false;
        presets.MultiColumn = false;
        presets.ScrollAlwaysVisible = false;
        presets.HorizontalScrollbar = false;
        presets.SetBounds(26, 402, 416, 124);
        presets.BorderStyle = BorderStyle.None;
        presets.ItemHeight = 32;
        presets.DrawMode = DrawMode.OwnerDrawFixed;
        presets.DrawItem += delegate(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using (var brush = new SolidBrush(selected ? Color.FromArgb(219, 234, 254) : Color.White))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }
            TextRenderer.DrawText(e.Graphics, presets.Items[e.Index].ToString(), Font, new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width -24, e.Bounds.Height), selected ? Theme.Accent : Theme.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        };
        Controls.Add(presets);
        AddButton(Language.T("切换选中配置"), 458, 402, 197, delegate
        {
            if (presets.SelectedItem != null)
            {
                Apply((Profile) presets.SelectedItem);
            }
        });
        AddButton(Language.T("删除配置"), 458, 448, 197, delegate
        {
            if (presets.SelectedIndex >= 0)
            {
                var profile = (Profile)presets.SelectedItem;
                var answer = MessageBox.Show(this,
                    string.Format(Language.T("确定删除配置：{0}？"), profile.Name),
                    Language.T("删除配置"), MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return;
                presets.Items.RemoveAt(presets.SelectedIndex);
                Save();
            }
        });
        AddButton(Language.T("重命名配置"), 458, 494, 197, delegate
        {
            var profile = presets.SelectedItem as Profile;
            if (profile == null) return;
            using (var dialog = new PresetNameWindow(profile.Name, candidate => NameExists(candidate, profile)))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                profile.Name = dialog.PresetName;
                presets.Refresh();
                Save();
            }
        });
        AddButton(Language.T("同步到右键菜单"), 26, 548, 200, delegate
        {
            if (presets.Items.Count == 0)
            {
                MessageBox.Show(this, Language.T("请先保存至少一个常用配置。")); return;
            }
            SyncMenu(); MessageBox.Show(this, Language.T("已同步。桌面右键 → 显示更多选项 → 切换分辨率 → 选择配置。目标显示器：") + screens.SelectedItem);
        });
        AddButton(Language.T("移除右键菜单"), 242, 548, 200, delegate
        {
            DesktopMenuService.Remove(); MessageBox.Show(this, Language.T("右键菜单已移除。"));
        });
        AddButton(Language.T("隐藏到托盘"), 458, 548, 197, delegate
        {
            Hide(); tray.Visible = true;
        });
        screens.SelectedIndexChanged += delegate
        {
            LoadModes();
        };
        modes.SelectedIndexChanged += delegate
        {
            var p = modes.SelectedItem as Profile;
            if (p != null)
            {
                width.Value = p.W;
                height.Value = p.H;
                hz.Value = p.Hz;
            }
        };
        presets.DoubleClick += delegate
        {
            if (presets.SelectedItem != null)
            {
                Apply((Profile) presets.SelectedItem);
            }
        };
        foreach (Profile profile in ProfileStore.Load())
        {
            presets.Items.Add(profile);
        }
        tray = new NotifyIcon
        {
            Icon = AppArtwork.Icon,
            Text = Language.T("分辨率快速切换")
        };
        tray.DoubleClick += delegate
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        };
        var menu = new ContextMenuStrip();
        menu.Items.Add(Language.T("打开"), null, delegate
        {
            Show();
            Activate();
        });
        menu.Items.Add(Language.T("退出"), null, delegate
        {
            Close();
        });
        tray.ContextMenuStrip = menu;
        FormClosed += delegate
        {
            tray.Dispose();
        };
        // 切换语言后即时刷新文案，保存选择供下次启动及右键菜单进程使用。
        var languageLabel = TextAt("Language", 470, 28, 82);
        languageLabel.TextAlign = ContentAlignment.MiddleRight;
        languageLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        var languageSelector = new ComboBox();
        // 右上角使用紧凑语言选择框，宽度容纳 English 和下拉箭头。
        SetupCombo(languageSelector, 557, 28, 98);
        languageSelector.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        languageSelector.Items.AddRange(new object[] { "中文", "English" });
        languageSelector.SelectedIndex = Language.Code == "zh" ? 0 : 1;
        languageSelector.SelectedIndexChanged += delegate
        {
            string previous = Language.Code;
            try
            {
                AppSettings.SetLanguage(languageSelector.SelectedIndex == 0 ? "zh" : "en");
                RefreshLanguage(this);
                screens.Refresh();
                LoadModes();
                tray.Text = Language.T("分辨率快速切换");
                foreach (ToolStripItem item in tray.ContextMenuStrip.Items)
                    item.Text = Language.TranslateExisting(item.Text);
                if (DesktopMenuService.IsInstalled) SyncMenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Language.T("操作失败"));
                if (Language.Code == previous) languageSelector.SelectedIndex = previous == "zh" ? 0 : 1;
            }
        };
        // 开关与右键菜单进程共用配置，保存失败时恢复原状态。
        var confirmSwitch = new CheckBox
        {
            Text = Language.T("切换后需要二次确认"),
            Checked = AppSettings.Read().ConfirmAfterSwitch,
            AutoSize = true,
            Location = new Point(26, 665),
            ForeColor = Theme.Ink
        };
        bool updatingConfirmation = false;
        confirmSwitch.CheckedChanged += delegate
        {
            if (updatingConfirmation) return;
            try
            {
                AppSettings.SetConfirmAfterSwitch(confirmSwitch.Checked);
            }
            catch (Exception ex)
            {
                updatingConfirmation = true;
                confirmSwitch.Checked = !confirmSwitch.Checked;
                updatingConfirmation = false;
                MessageBox.Show(this, ex.Message, Language.T("操作失败"));
            }
        };
        Controls.Add(confirmSwitch);
        // 底部右对齐显示版本，使用统一的程序集版本号。
        var versionLabel = TextAt(AppVersion.Display, 510, 665, 145);
        versionLabel.TextAlign = ContentAlignment.MiddleRight;
        versionLabel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        if (screens.Items.Count > 0)
        {
            screens.SelectedIndex = 0;
        }
    }

    // 仅翻译固定文案，数值状态由 LoadModes 重新生成。
    void RefreshLanguage(Control parent)
    {
        parent.Text = Language.TranslateExisting(parent.Text);
        foreach (Control child in parent.Controls)
        {
            if (child is Label || child is Button || child is CheckBox) RefreshLanguage(child);
        }
    }

    // 创建统一风格的说明文字。
    Label TextAt(string t, int x, int y, int w)
    {
        var l = new Label
        {
            Text = t
        };
        l.SetBounds(x, y, w, 30);
        l.ForeColor = Theme.Muted;
        Controls.Add(l);
        return l;
    }

    // 初始化只允许选择的下拉框。
    void SetupCombo(ComboBox c, int x, int y, int w)
    {
        c.SetBounds(x, y, w, 30);
        c.DropDownStyle = ComboBoxStyle.DropDownList;
        Controls.Add(c);
    }

    // 初始化分辨率和刷新率数值输入框。
    void SetupNumber(NumericUpDown n, int x, int y, int v)
    {
        n.SetBounds(x, y, 197, 32);
        n.Minimum = 1;
        n.Maximum = 20000;
        n.Value = v;
        Controls.Add(n);
    }

    // 创建按钮并统一捕获点击操作异常，避免错误导致程序直接退出。
    void AddButton(string t, int x, int y, int w, EventHandler action)
    {
        var b = new Button
        {
            Text = t,
            BackColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        Theme.Button(b, t == Language.T("应用并确认"));
        b.SetBounds(x, y, w, 36);
        b.Click += delegate(object sender, EventArgs e)
        {
            try
            {
                action(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Language.T("操作失败"));
            }
        };
        Controls.Add(b);
    }

    // 默认名称使用未占用的最小编号；自定义名称不随界面语言改变。
    string NextPresetName()
    {
        int number = 1;
        while (NameExists("配置" + number, null)) number++;
        return "配置" + number;
    }

    bool NameExists(string name, Profile excluded)
    {
        return presets.Items.Cast<Profile>().Any(p => p != excluded &&
            string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    // 保存常用配置；如果已经安装桌面菜单，则同时更新菜单内容。
    void Save()
    {
        ProfileStore.Save(presets.Items.Cast<Profile>());
        if (DesktopMenuService.IsInstalled)
        {
            SyncMenu();
        }
    }

    // 将当前界面选择交给菜单服务。
    void SyncMenu()
    {
        DesktopMenuService.Sync(((DisplayItem)screens.SelectedItem).DeviceName, presets.Items.Cast<Profile>().ToArray());
    }

    // 处理右键菜单传入的参数，直接切换配置，不显示主窗口。
    public void ApplyArguments(string[] args)
    {
        int w;

        int h;

        int r;
        if (args.Length != 5 || !int.TryParse(args[2], out w) || !int.TryParse(args[3], out h) || !int.TryParse(args[4], out r) || w <= 0 || h <= 0 || r <= 0)
        {
            throw new Exception(Language.T("无效的分辨率参数。"));
        }
        int index = -1;
        for (int i = 0; i < screens.Items.Count; i++)
        {
            if (string.Equals(((DisplayItem)screens.Items[i]).DeviceName, args[1], StringComparison.OrdinalIgnoreCase))
            {
                index = i;
                break;
            }
        }
        if (index < 0)
        {
            throw new Exception(Language.T("配置对应的显示器未连接：") + DisplayItem.FriendlyName(args[1]));
        }
        screens.SelectedIndex = index;
        Apply(new Profile(w, h, r));
    }

    // 仅列出与目标显示器当前刷新率一致的模式，去重后选中当前配置。
    void LoadModes()
    {
        modes.Items.Clear();
        string d = screens.SelectedItem == null ? null : ((DisplayItem)screens.SelectedItem).DeviceName;
        var now = DisplayApi.Read(d, -1);
        var seen = new HashSet<string>();
        for (int i = 0; i < 10000; i++)
        {
            DisplayApi.Mode m;
            try
            {
                m = DisplayApi.Read(d, i);
            }
            catch
            {
                break;
            }
            // 平滑切换要求刷新率保持一致，隐藏其他刷新率的模式。
            if (m.hz != now.hz)
            {
                continue;
            }
            var p = new Profile((int)m.width, (int)m.height, (int)m.hz);
            if (seen.Add(p.Serialize()))
            {
                modes.Items.Add(p);
            }
        }
        // 优先按总像素数降序排列；像素数相同时再比较宽度和高度。
        var sortedModes = modes.Items.Cast<Profile>()
            .OrderByDescending(mode => (long)mode.W * mode.H)
            .ThenByDescending(mode => mode.W)
            .ThenByDescending(mode => mode.H)
            .ToArray();
        modes.Items.Clear();
        modes.Items.AddRange(sortedModes);
        current.Text = Language.T("当前：") + now.width + " × " + now.height + " / " + now.hz + " Hz";
        for (int i = 0; i < modes.Items.Count; i++)
        {
            var p = (Profile) modes.Items[i];
            if (p.W == now.width && p.H == now.height && p.Hz == now.hz)
            {
                modes.SelectedIndex = i;
                break;
            }
        }
    }

    // 执行平滑切换：先留存快照，确认后保留，否则在 finally 中还原。
    void Apply(Profile p)
    {
        string device = screens.SelectedItem == null ? null : ((DisplayItem)screens.SelectedItem).DeviceName;
        if (device == null)
        {
            return;
        }
        var old = DisplayApi.Read(device, -1);
        if (old.width == (uint)p.W && old.height == (uint)p.H)
        {
            return;
        }
        bool confirmAfterSwitch = AppSettings.Read().ConfirmAfterSwitch;
        var snapshot = DesktopConfig.Capture();
        bool applied = false,
        keep = false;
        int result;
        try
        {
            if (old.hz != (uint)p.Hz)
            {
                MessageBox.Show(this, Language.T("平滑切换模式需要保持当前刷新率（") + old.hz + Language.T(" Hz）。请将配置的刷新率设为此值。"), Language.T("刷新率不同"));
                return;
            }
            result = DesktopConfig.TryApply(snapshot, device, p.W, p.H);
            if (result != 0)
            {
                MessageBox.Show(this, Language.T("驱动无法在保留当前输出信号的情况下应用此配置（代码 ") + result + Language.T("）。未使用可能造成黑屏的旧切换方式。"), Language.T("无法平滑切换"));
                return;
            }
            applied = true;
            // 关闭确认时立即保留结果，finally 不再执行超时还原。
            if (!confirmAfterSwitch)
            {
                keep = true;
                return;
            }
            using (var dialog = new ConfirmWindow(p.ToString()))
            {
                dialog.ShowDialog();
                keep = dialog.Keep;
            }
        }
        finally
        {
            if (applied && !keep)
            {
                int restore = snapshot.Restore();
                if (restore != 0)
                {
                    MessageBox.Show(this, Language.T("还原失败，代码：") + restore);
                }
            }
            LoadModes();
        }
    }

}











