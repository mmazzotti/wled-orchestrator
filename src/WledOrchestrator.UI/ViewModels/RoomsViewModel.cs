using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WledOrchestrator.Core.Models.Rooms;
using WledOrchestrator.Core.Models.Wled;
using WledOrchestrator.Core.Services;

namespace WledOrchestrator.UI.ViewModels;

public partial class RoomsViewModel : ViewModelBase
{
    private readonly IAppConfigurationService _configurationService;
    private readonly IRoomLayoutService _layoutService;
    private readonly InstancesViewModel _instancesViewModel;

    public ObservableCollection<Room> Rooms { get; } = new();
    public ObservableCollection<WledInstance> Instances => _instancesViewModel.Instances;

    [ObservableProperty]
    private Room? _selectedRoom;

    [ObservableProperty]
    private RoomSegmentPlacement? _selectedPlacement;

    [ObservableProperty]
    private WledInstance? _placementInstance;

    [ObservableProperty]
    private WledSegmentDefinition? _placementSegment;

    public event EventHandler<Room?>? SelectedRoomChanged;

    public RoomsViewModel(IAppConfigurationService configurationService, IRoomLayoutService layoutService, InstancesViewModel instancesViewModel)
    {
        _configurationService = configurationService;
        _layoutService = layoutService;
        _instancesViewModel = instancesViewModel;

        LoadFromConfiguration();
        SelectedRoom = Rooms.FirstOrDefault();
    }

    partial void OnSelectedRoomChanged(Room? value)
    {
        SelectedRoomChanged?.Invoke(this, value);
    }

    [RelayCommand]
    private async Task AddRoomAsync()
    {
        var room = new Room
        {
            Name = $"Room {Rooms.Count + 1}"
        };
        Rooms.Add(room);
        await _configurationService.AddOrUpdateRoomAsync(room);
        SelectedRoom = room;
    }

    [RelayCommand]
    private async Task RemoveRoomAsync()
    {
        if (SelectedRoom is null)
        {
            return;
        }

        var roomId = SelectedRoom.Id;
        Rooms.Remove(SelectedRoom);
        SelectedRoom = Rooms.FirstOrDefault();
        await _configurationService.RemoveRoomAsync(roomId);
    }

    [RelayCommand]
    private async Task SaveRoomAsync()
    {
        if (SelectedRoom is null)
        {
            return;
        }

        _layoutService.RefreshPlacementLengths(SelectedRoom, _configurationService.GetInstances());
        await _configurationService.AddOrUpdateRoomAsync(SelectedRoom);
    }

    [RelayCommand]
    private void AddPlacement()
    {
        if (SelectedRoom is null || PlacementInstance is null || PlacementSegment is null)
        {
            return;
        }

        var placement = new RoomSegmentPlacement
        {
            WallId = SelectedRoom.Walls.First().Id,
            WledInstanceId = PlacementInstance.Id,
            SegmentId = PlacementSegment.SegmentId,
            StartX = 10,
            StartY = 10,
            DisplayLengthCm = _layoutService.ConvertPixelsToCentimeters(PlacementSegment)
        };
        placement.EndX = placement.StartX + placement.DisplayLengthCm;
        placement.EndY = placement.StartY;

        SelectedRoom.SegmentPlacements.Add(placement);
        SelectedPlacement = placement;
    }

    [RelayCommand]
    private void RemovePlacement()
    {
        if (SelectedRoom is null || SelectedPlacement is null)
        {
            return;
        }

        SelectedRoom.SegmentPlacements.Remove(SelectedPlacement);
        SelectedPlacement = null;
    }

    private void LoadFromConfiguration()
    {
        Rooms.Clear();
        foreach (var room in _configurationService.GetRooms())
        {
            Rooms.Add(room);
        }

    }
}
