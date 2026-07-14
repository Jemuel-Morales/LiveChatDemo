using LiveChat.Client.WPF.Services;
using LiveChat.Client.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LiveChat.Client.WPF;

public static class Program
{
    public static IHost AppHost { get; } =
        Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                // Register services and view models here
                // services.AddSingleton<MainWindowViewModel>();
                // services.AddSingleton<ChatService>();

                services.AddSingleton<MainWindow>();
                services.AddSingleton<MainWindowViewModel>();
                services.AddSingleton<ChatService>();
                services.AddHttpClient();
            })
            .Build();
}
