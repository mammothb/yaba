using System.Diagnostics;
using Avalonia;
using Serilog;

namespace Yaba.Desktop;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things
    // aren't initialized yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        ConfigureLogging();

        try
        {
            Log.Information(
                "Starting yaba (AOT={IsAot})",
                !System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeCompiled
            );
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly during startup");
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder
            .Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();

    private static void ConfigureLogging()
    {
        try
        {
            string logDir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logDir);
            string logPath = Path.Combine(logDir, "yaba-.log");

            LoggerConfiguration logConfig = new LoggerConfiguration()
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
                );

            Log.Logger = logConfig.CreateLogger();
            Trace.Listeners.Add(new SerilogTraceListener.SerilogTraceListener());

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                Log.Fatal(e.ExceptionObject as Exception, "Unhandled exception in AppDomain");

            TaskScheduler.UnobservedTaskException += (_, e) =>
            {
                Log.Error(e.Exception, "Unobserved task exception");
                e.SetObserved();
            };
        }
        catch
        {
            // Fail silently if logging setup fails
        }
    }
}
