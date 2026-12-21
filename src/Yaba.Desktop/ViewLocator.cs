using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Yaba.Desktop.ViewModels;
using Yaba.Desktop.Views;

namespace Yaba.Desktop;

/// <summary>
/// Given a view model, returns the corresponding view if possible.
/// </summary>
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param) =>
        param switch
        {
            MainViewModel vm => new MainWindow { DataContext = vm },
            _ => new TextBlock { Text = $"No view for {param?.GetType().Name}" },
        };

    public bool Match(object? data) => data is ViewModelBase;
}
