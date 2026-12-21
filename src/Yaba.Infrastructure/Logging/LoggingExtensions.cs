using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using Yaba.Application;

namespace Yaba.Infrastructure.Logging;

public static class LoggingExtensions
{
    public static ILoggingBuilder AddFileLogging(this ILoggingBuilder builder, AppPaths paths)
    {
        Directory.CreateDirectory(paths.LogsDirectory);
        string logPath = Path.Combine(paths.LogsDirectory, "yaba-.log");

        Logger logger = new LoggerConfiguration()
#if DEBUG
            .MinimumLevel.Debug()
#else
            .MinimumLevel.Information()
#endif
            .WriteTo.File(
                path: logPath,
                buffered: false,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(5),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7
            )
            .CreateLogger();
        builder.ClearProviders();
        builder.AddSerilog(logger, dispose: true);
        return builder;
    }
}
