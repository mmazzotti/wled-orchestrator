using Microsoft.Extensions.Logging;
using WledOrchestrator.Core.Models.Rooms;
using WledOrchestrator.Core.Models.Timeline;
using WledOrchestrator.Core.Realtime;
using WledOrchestrator.Core.Services;

namespace WledOrchestrator.Core.Timeline;

public interface ITimelinePlaybackService
{
    event EventHandler<TimelinePlaybackState>? PlaybackStateChanged;
    TimelinePlaybackState CurrentState { get; }
    Task PlayAsync(Room room, Models.Timeline.Timeline timeline, CancellationToken cancellationToken = default);
    Task StopAsync();
}

public sealed class TimelinePlaybackService : ITimelinePlaybackService, IAsyncDisposable
{
    private readonly ITimelineRenderer _renderer;
    private readonly IRoomCanvasMapper _mapper;
    private readonly IRealtimeOutputService _realtimeOutput;
    private readonly IAppConfigurationService _configurationService;
    private readonly ILogger<TimelinePlaybackService>? _logger;
    private CancellationTokenSource? _cts;
    private Task? _playbackTask;

    public event EventHandler<TimelinePlaybackState>? PlaybackStateChanged;

    public TimelinePlaybackState CurrentState { get; private set; } = TimelinePlaybackState.Stopped;

    public TimelinePlaybackService(
        ITimelineRenderer renderer,
        IRoomCanvasMapper mapper,
        IRealtimeOutputService realtimeOutput,
        IAppConfigurationService configurationService,
        ILogger<TimelinePlaybackService>? logger = null)
    {
        _renderer = renderer;
        _mapper = mapper;
        _realtimeOutput = realtimeOutput;
        _configurationService = configurationService;
        _logger = logger;
    }

    public Task PlayAsync(Room room, Models.Timeline.Timeline timeline, CancellationToken cancellationToken = default)
    {
        _cts?.Cancel();
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _playbackTask = Task.Run(() => RunPlaybackAsync(room, timeline, _cts.Token), CancellationToken.None);
        SetState(TimelinePlaybackState.Playing);
        return Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        if (_cts is null)
        {
            return;
        }

        _cts.Cancel();
        if (_playbackTask is not null)
        {
            try
            {
                await _playbackTask;
            }
            catch (OperationCanceledException)
            {
                // expected
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Timeline playback failed");
            }
        }
        SetState(TimelinePlaybackState.Stopped);
    }

    private async Task RunPlaybackAsync(Room room, Models.Timeline.Timeline timeline, CancellationToken cancellationToken)
    {
        var frameInterval = TimeSpan.FromSeconds(1.0 / Math.Max(1, timeline.FrameRate));
        var stopwatch = Stopwatch.StartNew();

        while (!cancellationToken.IsCancellationRequested)
        {
            var elapsed = stopwatch.Elapsed.TotalSeconds;
            if (elapsed > timeline.DurationSeconds)
            {
                break;
            }

            try
            {
                var frame = await _renderer.RenderFrameAsync(room, timeline, elapsed, cancellationToken);
                var instances = _configurationService.GetInstances();
                var ledFrame = _mapper.MapFrame(room, frame, instances);
                await _realtimeOutput.PushFrameAsync(ledFrame, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Timeline playback iteration failed");
                break;
            }

            try
            {
                await Task.Delay(frameInterval, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        SetState(TimelinePlaybackState.Stopped);
    }

    private void SetState(TimelinePlaybackState state)
    {
        CurrentState = state;
        PlaybackStateChanged?.Invoke(this, state);
    }

    public async ValueTask DisposeAsync()
    {
        if (_cts is not null)
        {
            _cts.Cancel();
            _cts.Dispose();
        }
        if (_playbackTask is not null)
        {
            try
            {
                await _playbackTask;
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}

public enum TimelinePlaybackState
{
    Stopped,
    Playing
}
