using Yaba.Application.Dtos;
using Yaba.Application.Ports.Inbound;
using Yaba.Application.Ports.Outbound;

namespace Yaba.Application.Services;

public sealed class SettingsService(ISettingsStore settingsStore) : ISettingsService
{
    private readonly ISettingsStore _settingsStore = settingsStore;

    public AppSettings Current { get; private set; } = new();
    public event Action<AppSettings>? Changed;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        AppSettings loaded = await _settingsStore.LoadAsync(cancellationToken);
        Current = loaded;
        Changed?.Invoke(Current);
    }

    public async Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        await _settingsStore.SaveAsync(settings, cancellationToken);
        Current = settings;
        Changed?.Invoke(Current);
    }
}
