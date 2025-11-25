using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RgbwColor = WledOrchestrator.Core.Models.RgbwColor;
using WledOrchestrator.Core.Services;

namespace WledOrchestrator.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IRoomControlService _roomControlService;

    public InstancesViewModel Instances { get; }
    public RoomsViewModel Rooms { get; }
    public TimelineEditorViewModel Timeline { get; }

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private byte _roomBrightness = 128;

    public MainViewModel(InstancesViewModel instances, RoomsViewModel rooms, TimelineEditorViewModel timeline, IRoomControlService roomControlService)
    {
        Instances = instances;
        Rooms = rooms;
        Timeline = timeline;
        _roomControlService = roomControlService;

        Rooms.SelectedRoomChanged += (_, room) => Timeline.SetRoom(room);
        Timeline.SetRoom(Rooms.SelectedRoom);
    }

    [RelayCommand]
    private async Task TurnRoomOnAsync()
    {
        if (Rooms.SelectedRoom is null)
        {
            return;
        }

        try
        {
            await _roomControlService.SetRoomPowerAsync(Rooms.SelectedRoom, true);
            StatusMessage = $"Turned {Rooms.SelectedRoom.Name} on";
        }
        catch (Exception ex)
        {
            ShowApiError($"turn on {Rooms.SelectedRoom.Name}", ex);
        }
    }

    [RelayCommand]
    private async Task TurnRoomOffAsync()
    {
        if (Rooms.SelectedRoom is null)
        {
            return;
        }

        try
        {
            await _roomControlService.SetRoomPowerAsync(Rooms.SelectedRoom, false);
            StatusMessage = $"Turned {Rooms.SelectedRoom.Name} off";
        }
        catch (Exception ex)
        {
            ShowApiError($"turn off {Rooms.SelectedRoom.Name}", ex);
        }
    }

    [RelayCommand]
    private async Task ApplyRoomColorAsync()
    {
        if (Rooms.SelectedRoom is null)
        {
            return;
        }

        var color = new RgbwColor(255, 100, 40, 0);
        try
        {
            await _roomControlService.SetRoomColorAsync(Rooms.SelectedRoom, color);
            StatusMessage = $"Applied room color to {Rooms.SelectedRoom.Name}";
        }
        catch (Exception ex)
        {
            ShowApiError($"apply color to {Rooms.SelectedRoom.Name}", ex);
        }
    }

    private void ShowApiError(string action, Exception ex)
    {
        MessageBox.Show(
            $"Unable to {action}.\n\n{ex.Message}",
            "WLED API Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        StatusMessage = $"Failed to {action}";
    }
}
