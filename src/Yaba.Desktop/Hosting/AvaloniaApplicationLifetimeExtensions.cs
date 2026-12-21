using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Yaba.Desktop.Hosting;

public static class AvaloniaApplicationLifetimeExtensions
{
    public static IServiceCollection AddAppBuilder(
        this IServiceCollection collection,
        Func<AppBuilder> appBuilderFactory
    )
    {
        AppBuilder builder = appBuilderFactory();
        if (builder.Instance?.ApplicationLifetime is null)
        {
            ClassicDesktopStyleApplicationLifetime lifetime = new();
            builder = builder.SetupWithLifetime(lifetime);
        }

        if (builder.Instance is null)
        {
            throw new InvalidOperationException(
                "AppBuilder.Instance is null after SetupWithLifetime!"
            );
        }

        return collection
            .AddSingleton(builder.Instance)
            .AddSingleton(builder)
            .AddSingleton<IHostLifetime, AvaloniaApplicationLifetime>();
    }

    public static Task<int> RunAvaloniaAppAsync(
        this IHost host,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(host);

        AppBuilder builder = host.Services.GetRequiredService<AppBuilder>();
        if (builder.Instance?.ApplicationLifetime is null)
        {
            builder = builder.SetupWithLifetime(new ClassicDesktopStyleApplicationLifetime());
        }

        if (
            builder.Instance?.ApplicationLifetime is ClassicDesktopStyleApplicationLifetime lifetime
        )
        {
            return RunHostAsync(host, lifetime, cancellationToken);
        }
        throw new InvalidOperationException("Generic host supports classic desktop only!");
    }

    private static Task<int> RunHostAsync(
        IHost host,
        ClassicDesktopStyleApplicationLifetime lifetime,
        CancellationToken cancellationToken = default
    )
    {
        CancellationTokenSource cts = new();
        if (!cancellationToken.CanBeCanceled)
        {
            cancellationToken = cts.Token;
        }
        host.RunAsync(cancellationToken);
        return Task.FromResult(lifetime.Start(lifetime.Args ?? []));
    }
}
