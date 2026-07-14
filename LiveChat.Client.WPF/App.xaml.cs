using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace LiveChat.Client.WPF;
/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    /// <inheritdoc/>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        MainWindow window = Program.AppHost.Services.GetRequiredService<MainWindow>();
        window.Show();
    }
}

