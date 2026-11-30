using System.Reflection;

// 版本统一维护于程序集元数据，界面直接读取，避免显示与文件版本不一致。
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]

static class AppVersion
{
    public static string Display
    {
        get
        {
            var version = typeof(AppVersion).Assembly.GetName().Version;
            return "V." + version.Major + "." + version.Minor + "." + version.Build;
        }
    }
}
