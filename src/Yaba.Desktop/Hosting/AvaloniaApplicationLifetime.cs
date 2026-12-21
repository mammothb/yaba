using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Yaba.Desktop.Hosting;

public sealed class AvaloniaApplicationLifetime(
    IHostApplicationLifetime lifetime,
    Avalonia.Application application,
    ILogger<AvaloniaApplicationLifetime> logger
) : IHostLifetime
{
    private readonly TaskCompletionSource<object?> _applicationExited = new();
    private readonly IHostApplicationLifetime _lifetime = lifetime;
    private readonly Avalonia.Application _application = application;
    private readonly ILogger _logger = logger;

    public async Task WaitForStartAsync(CancellationToken cancellationToken)
    {
        TaskCompletionSource<object?> ready = new();
        using CancellationTokenRegistration registration = cancellationToken.Register(() =>
            ready.TrySetCanceled(cancellationToken)
        );

        if (_application.ApplicationLifetime is IControlledApplicationLifetime lifetime)
        {
            lifetime.Startup += (_, _) => ready.TrySetResult(null);
            lifetime.Exit += (_, _) =>
            {
                _applicationExited.TrySetResult(null);
                _lifetime.StopApplication();
            };
        }
        else
        {
            ready.TrySetException(
                new InvalidOperationException("Generic host support classic desktop only!")
            );
        }
        await ready.Task;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        if (!_applicationExited.Task.IsCompleted)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _logger.LogInformation("Shutting down Avalonia UI thread...");
            Dispatcher.UIThread.BeginInvokeShutdown(DispatcherPriority.Normal);
        }
        return _applicationExited.Task;
    }
}
