namespace Yaba.Application;

public sealed record AppPaths(string RootDirectory)
{
    public string LogsDirectory => Path.Combine(RootDirectory, "logs");
}
