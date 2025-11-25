using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WledOrchestrator.Core.Models.Wled;
using WledOrchestrator.Core.Services;

namespace WledOrchestrator.UI.ViewModels;

public partial class InstancesViewModel : ViewModelBase
{
    private readonly IAppConfigurationService _configurationService;
    private readonly IWledApiClient _apiClient;

    public ObservableCollection<WledInstance> Instances { get; } = new();

    [ObservableProperty]
    private WledInstance? _selectedInstance;

    [ObservableProperty]
    private string _newInstanceName = "WLED";

    [ObservableProperty]
    private string _newInstanceHost = "192.168.1.50";

    [ObservableProperty]
    private int _newInstanceHttpPort = 80;

    [ObservableProperty]
    private int _newInstanceRealtimePort = 21324;

    public InstancesViewModel(IAppConfigurationService configurationService, IWledApiClient apiClient)
    {
        _configurationService = configurationService;
        _apiClient = apiClient;

        LoadFromConfiguration();
    }

    [RelayCommand]
    private async Task AddInstanceAsync()
    {
        var instance = new WledInstance
        {
            Name = NewInstanceName,
            HostnameOrIp = NewInstanceHost,
            HttpPort = NewInstanceHttpPort,
            RealtimePort = NewInstanceRealtimePort
        };

        Instances.Add(instance);
        await _configurationService.AddOrUpdateInstanceAsync(instance);
    }

    [RelayCommand]
    private async Task RemoveInstanceAsync()
    {
        if (SelectedInstance is null)
        {
            return;
        }

        Instances.Remove(SelectedInstance);
        await _configurationService.RemoveInstanceAsync(SelectedInstance.Id);
    }

    [RelayCommand]
    private async Task RefreshInstanceAsync()
    {
        if (SelectedInstance is null)
        {
            return;
        }

        var info = await _apiClient.GetInfoAsync(SelectedInstance);
        if (info is not null)
        {
            SelectedInstance.Effects = info.Effects;
            SelectedInstance.Palettes = info.Palettes;
            SelectedInstance.IsRgbw = info.Leds?.IsRgbw ?? SelectedInstance.IsRgbw;
            await _configurationService.AddOrUpdateInstanceAsync(SelectedInstance);
        }
    }

    private void LoadFromConfiguration()
    {
        Instances.Clear();
        foreach (var instance in _configurationService.GetInstances())
        {
            Instances.Add(instance);
        }
        SelectedInstance = Instances.FirstOrDefault();
    }
}
