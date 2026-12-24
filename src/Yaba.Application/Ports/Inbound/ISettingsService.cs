using Yaba.Application.Dtos;

namespace Yaba.Application.Ports.Inbound;

public interface ISettingsService
{
    AppSettings Current { get; }
    event Action<AppSettings>? Changed;

    Task LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default);
}
