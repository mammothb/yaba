using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Logging;
using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Yaba.Application;
using Yaba.Application.Dtos;
using Yaba.Application.Ports.Outbound;
using Yaba.Desktop.Logging;
using Yaba.Desktop.ViewModels;
using Yaba.Desktop.Views;
using Yaba.Infrastructure;
using Yaba.Infrastructure.Logging;

namespace Yaba.Desktop;

sealed class Program
{
    private static ILoggerFactory? s_loggerFactory;

    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things
    // aren't initialized yet and stuff might break.
    [STAThread]
    public static async Task<int> Main(string[] args)
    {
        AppPaths paths = new(
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "yaba"
            )
        );
        IHost? host = null;
        ILogger? startupLogger = null;

        try
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
            builder.Logging.AddFileLogging(paths);
            builder.Services.AddSingleton(paths);
            builder.Services.AddInfrastructure(paths);
            builder.Services.AddApplication();
            builder.Services.AddUiServices();

            host = builder.Build();

            s_loggerFactory = host.Services.GetRequiredService<ILoggerFactory>();
            startupLogger = s_loggerFactory.CreateLogger("Startup");

            RegisterExceptionHandlers(s_loggerFactory.CreateLogger("ProcessExceptions"));

            // Create Avalonia Application and classic desktop lifetime
            BuildAvaloniaApp().SetupWithClassicDesktopLifetime(args);
            ClassicDesktopStyleApplicationLifetime lifetime =
                Avalonia.Application.Current?.ApplicationLifetime
                    as ClassicDesktopStyleApplicationLifetime
                ?? throw new InvalidOperationException(
                    "Only classic desktop lifetime is supported"
                );

            await host.StartAsync();

            RunDbMigration(host.Services);
            lifetime.MainWindow = new MainWindow
            {
                DataContext = host.Services.GetRequiredService<MainViewModel>(),
            };

            // Start Avalonia message loop
            int exitCode = lifetime.Start(args);
            return exitCode;
        }
        catch (Exception ex)
        {
            if (startupLogger is null)
            {
                Console.Error.WriteLine($"Fatal startup error: {ex}");
            }
            else
            {
                startupLogger.LogCritical(ex, "Application terminated unexpectedly during startup");
            }
            throw;
        }
        finally
        {
            if (host is not null)
            {
                try
                {
                    await host.StopAsync();
                }
                finally
                {
                    host.Dispose();
                }
            }
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder
            .Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToLoggerFactory(() => s_loggerFactory, LogEventLevel.Warning);

    private static void RegisterExceptionHandlers(ILogger logger)
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            logger.LogCritical(e.ExceptionObject as Exception, "Unhandled exception in AppDomain");

        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            logger.LogError(e.Exception, "Unobserved task exception");
            e.SetObserved();
        };
    }

    private static void RunDbMigration(IServiceProvider provider)
    {
        using IServiceScope scope = provider.CreateScope();
        IMigrationRunner runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
        runner.MigrateUp();
    }
}
