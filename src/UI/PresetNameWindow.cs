using System;
using System.Drawing;
using System.Windows.Forms;

// 新建和重命名共用的名称编辑窗口，输入约束集中在此处。
class PresetNameWindow : Form
{
    readonly TextBox input = new TextBox();
    public string PresetName { get { return input.Text.Trim(); } }

    public PresetNameWindow(string initialName, Func<string, bool> isDuplicate)
    {
        Text = Language.T("配置名称");
        Icon = AppArtwork.Icon;
        Font = new Font("Microsoft YaHei UI", 10);
        BackColor = Color.White;
        ClientSize = new Size(440, 190);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;

        var label = new Label { Text = Language.T("配置名称"), ForeColor = Theme.Ink };
        label.SetBounds(24, 20, 390, 26);
        input.SetBounds(24, 55, 392, 32);
        input.MaxLength = 64;
        input.Text = initialName;
        var save = new Button { Text = Language.T("确定") };
        save.SetBounds(24, 120, 188, 40);
        Theme.Button(save, true);
        var cancel = new Button { Text = Language.T("取消"), DialogResult = DialogResult.Cancel };
        cancel.SetBounds(228, 120, 188, 40);
        Theme.Button(cancel, false);
        save.Click += delegate
        {
            if (string.IsNullOrWhiteSpace(PresetName))
            {
                MessageBox.Show(this, Language.T("请输入配置名称。"));
                return;
            }
            if (isDuplicate(PresetName))
            {
                MessageBox.Show(this, Language.T("配置名称已存在，请使用其他名称。"));
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.AddRange(new Control[] { label, input, save, cancel });
        AcceptButton = save;
        CancelButton = cancel;
        Shown += delegate { input.Focus(); input.SelectAll(); };
    }
}
