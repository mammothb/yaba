using Avalonia.Logging;
using Microsoft.Extensions.Logging;

namespace Yaba.Desktop.Logging;

public sealed class AvaloniaLogSink(
    Func<ILoggerFactory?> loggerFactoryFactory,
    LogEventLevel minimumLevel,
    params string[] areas
) : ILogSink
{
    private readonly Func<ILoggerFactory?> _loggerFactoryFactory = loggerFactoryFactory;
    private readonly LogEventLevel _minimumLevel = minimumLevel;
    private readonly HashSet<string>? _areas =
        areas.Length > 0 ? new(areas, StringComparer.Ordinal) : null;

    public bool IsEnabled(LogEventLevel level, string area)
    {
        if (level < _minimumLevel)
        {
            return false;
        }

        if (_areas is not null && !_areas.Contains(area))
        {
            return false;
        }

        ILoggerFactory? factory = _loggerFactoryFactory();
        if (factory is null)
        {
            return false;
        }

        ILogger logger = factory.CreateLogger($"Avalonia.{area}");
        return logger.IsEnabled(MapLevel(level));
    }

    public void Log(LogEventLevel level, string area, object? source, string messageTemplate)
    {
        ILoggerFactory? factory = _loggerFactoryFactory();
        if (factory is null || !IsEnabled(level, area))
        {
            return;
        }

        ILogger logger = factory.CreateLogger($"Avalonia.{area}");
        logger.Log(MapLevel(level), "{MessageTemplate}", messageTemplate);
    }

    public void Log(
        LogEventLevel level,
        string area,
        object? source,
        string messageTemplate,
        params object?[] propertyValues
    )
    {
        ILoggerFactory? factory = _loggerFactoryFactory();
        if (factory is null || !IsEnabled(level, area))
        {
            return;
        }

        ILogger logger = factory.CreateLogger($"Avalonia.{area}");
        logger.Log(MapLevel(level), messageTemplate, propertyValues);
    }

    private static LogLevel MapLevel(LogEventLevel level) =>
        level switch
        {
            LogEventLevel.Verbose => LogLevel.Trace,
            LogEventLevel.Debug => LogLevel.Debug,
            LogEventLevel.Information => LogLevel.Information,
            LogEventLevel.Warning => LogLevel.Warning,
            LogEventLevel.Error => LogLevel.Error,
            LogEventLevel.Fatal => LogLevel.Critical,
            _ => LogLevel.None,
        };
}
