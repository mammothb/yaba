using Microsoft.Extensions.DependencyInjection;
using Yaba.Desktop.ViewModels;

namespace Yaba.Desktop;

public static class DependencyInjection
{
    public static IServiceCollection AddUiServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainViewModel>();
        return collection;
    }
}
