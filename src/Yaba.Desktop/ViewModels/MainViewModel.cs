using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Yaba.Application.Ports.Inbound;

namespace Yaba.Desktop.ViewModels;

public partial class MainViewModel(ISettingsService settingsService) : ViewModelBase
{
    private readonly ISettingsService _settingsService = settingsService;

    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [RelayCommand]
    private async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _settingsService.LoadAsync(cancellationToken);
        await _settingsService.SaveAsync(_settingsService.Current, cancellationToken);
    }
}
