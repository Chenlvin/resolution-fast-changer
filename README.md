<div align="center">

<img src="assets/app-icon.png" width="96" alt="Resolution Fast Changer 图标">

# Resolution Fast Changer

**Windows 上的分辨率快速切换软件**

无需反复打开系统显示设置，从桌面右键菜单一键切换常用分辨率。

</div>

## 软件界面

![分辨率快速切换软件界面](assets/screenshot.png)

## 功能

- **快速切换**：选择显示器及分辨率，或双击常用配置直接应用。
- **桌面右键菜单**：将常用配置同步到“切换分辨率”子菜单，使用时无需打开主窗口。
- **自定义配置名称**：新建时默认命名为“配置1”“配置2”……，支持重命名，删除前需确认。
- **可选切换确认**：默认提供 10 秒确认倒计时，超时自动还原；也可关闭确认，直接保留结果。
- **固定列表与滚动浏览**：常用配置较多时可滚动查看；可用模式按分辨率从高到低排列。
- **双语界面**：首次启动按系统界面语言选择中文或 English，支持手动切换并记住选择。
- **便携配置**：语言、常用配置及确认开关统一保存在 EXE 同目录的 `settings.json`。
- **系统托盘**：可隐藏到托盘，双击托盘图标重新打开。

## 运行环境

- Windows 11 x64。
- .NET Framework 4.x；运行无需安装 .NET SDK。
- 显卡驱动和显示器支持目标分辨率。

程序通过 Windows CCD 显示配置接口调整桌面分辨率，并保留当前输出信号时序，以减少切换时的黑屏。具体效果取决于显卡驱动和显示设备。

**当前版本的平滑切换要求刷新率与当前值一致。**“可用模式”仅展示相同刷新率的选项。虽然可手动输入刷新率，但与当前刷新率不同时会提示无法切换；程序不创建显卡自定义时序。

## 快速开始

1. 将编译后的 `ResolutionFastChange.exe` 放到固定且可写的目录，双击运行。
2. 选择目标显示器，例如 `DISPLAY1`。
3. 在“可用模式”中选择分辨率，点击“应用并确认”。
4. 点击“保存为常用配置”，输入名称，保存常用的显示模式。

首次启动会自动在exe所在目录生成 `settings.json`。

### 桌面右键切换

保存常用配置后，点击“同步到右键菜单”。在桌面右键打开：

```text
显示更多选项 → 切换分辨率 → 选择配置
```

新增、重命名或删除配置时，已安装的菜单会同步更新。更换目标显示器后，请重新同步。移动 EXE 后也需要重新同步，以更新菜单中的程序路径。

点击“移除右键菜单”可卸载菜单。菜单写入当前用户注册表。

### 保存与还原

“切换后需要二次确认”默认开启：

- 点击“保存当前配置”，保留此次切换结果。
- 点击“还原配置 (10s)”，立即恢复；按钮倒计时逐秒更新。
- 10 秒内未保存，自动恢复切换前配置。

关闭该开关后，主窗口和右键菜单切换都会直接保留结果，不弹出确认框，也不执行倒计时还原。确认期间请勿强制结束程序，以免中断自动还原。

## 配置文件

首次启动时，配置格式如下。`Language` 由系统界面语言决定：中文系统使用 `zh`，其他语言使用 `en`。

```json
{
    "Language": "zh",
    "ConfirmAfterSwitch": true,
    "Presets": []
}
```

保存常用配置后，`Presets` 中包含：

```json
{
    "Name": "默认",
    "Width": 2560,
    "Height": 1440,
    "RefreshRate": 144
}
```

建议通过软件修改设置。如需手动编辑 JSON，请先退出程序。迁移软件时一起复制 EXE 和 `settings.json` 即可保留配置。切换结果不会写入 Windows 永久显示默认配置。

## 从源码编译

在 Windows 的**命令提示符（cmd）**中进入仓库根目录，运行以下命令。使用系统 .NET Framework 编译器，无需额外 NuGet 包；EXE 输出到仓库的上一级目录。

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe ^
  /nologo /target:winexe /platform:x64 ^
  /win32icon:assets\app.ico /resource:assets\app.ico,app.ico ^
  /out:..\ResolutionFastChange.exe ^
  /reference:System.Windows.Forms.dll ^
  /reference:System.Drawing.dll ^
  /reference:System.Core.dll ^
  /reference:System.Web.Extensions.dll ^
  Program.cs src\Interop\*.cs src\Models\*.cs src\Services\*.cs src\UI\*.cs
```

## 项目结构

```text
.
├── Program.cs              # 程序入口与命令行处理
├── assets/                 # 图标资源与绘制脚本
└── src/
    ├── Interop/            # Windows 显示模式及 CCD 接口
    ├── Models/             # 显示器、常用配置和 JSON 数据模型
    ├── Services/           # 配置存储、语言、版本及右键菜单
    └── UI/                 # 主窗口、弹窗、主题与图标加载
```
