using Avalonia;
using Avalonia.Logging;
using Microsoft.Extensions.Logging;

namespace Yaba.Desktop.Logging;

public static class AvaloniaLoggingExtensions
{
    public static AppBuilder LogToLoggerFactory(
        this AppBuilder builder,
        Func<ILoggerFactory?> getLoggerFactory,
        LogEventLevel level = LogEventLevel.Warning,
        params string[] areas
    )
    {
        Logger.Sink = new AvaloniaLogSink(getLoggerFactory, level, areas);
        return builder;
    }
}
