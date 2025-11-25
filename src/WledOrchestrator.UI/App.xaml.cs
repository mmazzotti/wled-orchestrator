using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WledOrchestrator.Core;
using WledOrchestrator.Core.Services;
using WledOrchestrator.UI.ViewModels;
using WledOrchestrator.UI.Views;

namespace WledOrchestrator.UI;

public partial class App : Application
{
    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration(builder =>
            {
                builder.AddJsonFile("appsettings.json", optional: true);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddWledOrchestratorCore();
                services.AddSingleton<MainViewModel>();
                services.AddSingleton<InstancesViewModel>();
                services.AddSingleton<RoomsViewModel>();
                services.AddSingleton<TimelineEditorViewModel>();

                services.AddSingleton<MainWindow>();
            })
            .ConfigureLogging(logging =>
            {
                logging.AddDebug();
            })
            .Build();

        _host.Start();

        var configurationService = _host.Services.GetRequiredService<IAppConfigurationService>();
        configurationService.InitializeAsync().GetAwaiter().GetResult();

        var window = _host.Services.GetRequiredService<MainWindow>();
        window.DataContext = _host.Services.GetRequiredService<MainViewModel>();
        window.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
        base.OnExit(e);
    }
}
