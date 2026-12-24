using Avalonia.Markup.Xaml;

namespace Yaba.Desktop;

public partial class App : Avalonia.Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
}
