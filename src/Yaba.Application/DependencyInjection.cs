using Microsoft.Extensions.DependencyInjection;
using Yaba.Application.Ports.Inbound;
using Yaba.Application.Services;

namespace Yaba.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        // Settings
        collection.AddSingleton<ISettingsService, SettingsService>();

        return collection;
    }
}
