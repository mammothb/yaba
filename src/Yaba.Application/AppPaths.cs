namespace Yaba.Application;

public sealed record AppPaths(string RootDirectory)
{
    public string LogsDirectory => Path.Combine(RootDirectory, "logs");
    public string SettingsPath => Path.Combine(RootDirectory, "settings.json");
}
