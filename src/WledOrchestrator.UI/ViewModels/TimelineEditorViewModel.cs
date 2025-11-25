using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WledOrchestrator.Core.Models.Rooms;
using WledOrchestrator.Core.Models.Timeline;
using WledOrchestrator.Core.Services;
using WledOrchestrator.Core.Timeline;

namespace WledOrchestrator.UI.ViewModels;

public partial class TimelineEditorViewModel : ViewModelBase
{
    private readonly IAppConfigurationService _configurationService;
    private readonly ITimelinePlaybackService _playbackService;

    private Room? _room;

    public ObservableCollection<Timeline> Timelines { get; } = new();

    [ObservableProperty]
    private Timeline? _selectedTimeline;

    [ObservableProperty]
    private TimelineTrack? _selectedTrack;

    [ObservableProperty]
    private TimelinePlaybackState _playbackState;

    [ObservableProperty]
    private double _frameRate = 30;

    public TimelineEditorViewModel(IAppConfigurationService configurationService, ITimelinePlaybackService playbackService)
    {
        _configurationService = configurationService;
        _playbackService = playbackService;
        _playbackService.PlaybackStateChanged += (_, state) => PlaybackState = state;
    }

    public void SetRoom(Room? room)
    {
        _room = room;
        LoadTimelines();
    }

    [RelayCommand]
    private async Task AddTimelineAsync()
    {
        if (_room is null)
        {
            return;
        }

        var timeline = new Timeline
        {
            Name = $"{_room.Name} Timeline {Timelines.Count + 1}",
            RoomId = _room.Id,
            FrameRate = FrameRate
        };
        timeline.Tracks.Add(new TimelineTrack { Name = "Base", TrackType = TimelineTrackType.Effect });

        Timelines.Add(timeline);
        await _configurationService.AddOrUpdateTimelineAsync(timeline);
        SelectedTimeline = timeline;
    }

    [RelayCommand]
    private async Task SaveTimelineAsync()
    {
        if (SelectedTimeline is null)
        {
            return;
        }

        await _configurationService.AddOrUpdateTimelineAsync(SelectedTimeline);
    }

    [RelayCommand]
    private void AddTrack()
    {
        if (SelectedTimeline is null)
        {
            return;
        }

        var track = new TimelineTrack { Name = $"Track {SelectedTimeline.Tracks.Count + 1}" };
        SelectedTimeline.Tracks.Add(track);
        SelectedTrack = track;
    }

    [RelayCommand]
    private void AddEffectClip()
    {
        if (SelectedTrack is null)
        {
            return;
        }

        var clip = new EffectClip
        {
            Name = $"Effect {SelectedTrack.Clips.Count + 1}",
            StartSeconds = 0,
            EndSeconds = 5,
            EffectType = "Color"
        };

        SelectedTrack.Clips.Add(clip);
    }

    [RelayCommand]
    private async Task PlayAsync()
    {
        if (_room is null || SelectedTimeline is null)
        {
            return;
        }

        await _playbackService.PlayAsync(_room, SelectedTimeline);
    }

    [RelayCommand]
    private Task StopAsync() => _playbackService.StopAsync();

    private void LoadTimelines()
    {
        Timelines.Clear();
        if (_room is null)
        {
            return;
        }

        foreach (var timeline in _configurationService.GetTimelines().Where(t => t.RoomId == _room.Id))
        {
            Timelines.Add(timeline);
        }

        SelectedTimeline = Timelines.FirstOrDefault();
        SelectedTrack = SelectedTimeline?.Tracks.FirstOrDefault();
    }
}
