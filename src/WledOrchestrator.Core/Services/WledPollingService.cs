using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Services;

public interface IWledPollingService : IHostedService
{
    event EventHandler<WledInstance>? InstanceUpdated;
}

public sealed class WledPollingService : IWledPollingService, IAsyncDisposable
{
    private readonly IWledApiClient _apiClient;
    private readonly IAppConfigurationService _configurationService;
    private readonly ILogger<WledPollingService>? _logger;
    private CancellationTokenSource? _cts;
    private Task? _pollingTask;

    public event EventHandler<WledInstance>? InstanceUpdated;

    public WledPollingService(
        IWledApiClient apiClient,
        IAppConfigurationService configurationService,
        ILogger<WledPollingService>? logger = null)
    {
        _apiClient = apiClient;
        _configurationService = configurationService;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (_pollingTask is not null)
        {
            return Task.CompletedTask;
        }

        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _pollingTask = Task.Run(() => PollLoopAsync(_cts.Token), CancellationToken.None);
        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_cts is null)
        {
            return;
        }

        _cts.Cancel();
        if (_pollingTask is not null)
        {
            try
            {
                await _pollingTask;
            }
            catch (OperationCanceledException)
            {
                // expected
            }
        }
        _pollingTask = null;
    }

    private async Task PollLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await PollOnceAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error while polling WLED instances");
            }

            var interval = TimeSpan.FromSeconds(_configurationService.GetPollingIntervalSeconds().Clamp(0.25, 15));
            try
            {
                await Task.Delay(interval, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task PollOnceAsync(CancellationToken cancellationToken)
    {
        var instances = _configurationService.GetInstances();
        foreach (var instance in instances)
        {
            try
            {
                var info = await _apiClient.GetInfoAsync(instance, cancellationToken);
                var state = await _apiClient.GetStateAsync(instance, cancellationToken);
                if (info is null || state is null)
                {
                    continue;
                }

                var updatedSegments = BuildSegmentsFrom(info, state, instance);
                instance.Segments = updatedSegments;
                instance.Effects = info.Effects;
                instance.Palettes = info.Palettes;
                instance.IsRgbw = info.Leds?.IsRgbw ?? instance.IsRgbw;
                instance.LastUpdatedUtc = DateTimeOffset.UtcNow;
                instance.IsOnline = true;

                await _configurationService.AddOrUpdateInstanceAsync(instance, cancellationToken);
                InstanceUpdated?.Invoke(this, instance);
            }
            catch (Exception ex)
            {
                instance.IsOnline = false;
                _logger?.LogWarning(ex, "Unable to poll WLED {Name}", instance.Name);
            }
        }
    }

    private static IReadOnlyList<WledSegmentDefinition> BuildSegmentsFrom(WledInfo info, WledState state, WledInstance instance)
    {
        var map = new Dictionary<int, WledSegmentDefinition>();

        void ApplySegment(WledSegmentState segState)
        {
            if (!map.TryGetValue(segState.Id, out var existing))
            {
                existing = new WledSegmentDefinition
                {
                    SegmentId = segState.Id,
                    Name = segState.Name ?? $"Segment {segState.Id}",
                    Start = segState.Start,
                    Length = segState.Length,
                    IsRgbw = instance.IsRgbw
                };
                map[segState.Id] = existing;
            }

            existing.Effect = segState.EffectId.ToString();
            existing.Palette = segState.PaletteId.ToString();
            existing.Brightness = (byte)Math.Clamp(segState.Brightness, 0, 255);
        }

        if (info.Segments is not null)
        {
            foreach (var seg in info.Segments)
            {
                ApplySegment(seg);
            }
        }

        if (state.Segments is not null)
        {
            foreach (var seg in state.Segments)
            {
                ApplySegment(seg);
            }
        }

        return map.Values.OrderBy(s => s.SegmentId).ToList();
    }

    public async ValueTask DisposeAsync()
    {
        if (_cts is not null)
        {
            _cts.Cancel();
            _cts.Dispose();
        }
        if (_pollingTask is not null)
        {
            try
            {
                await _pollingTask;
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}

file static class NumericExtensions
{
    public static double Clamp(this double value, double min, double max) => Math.Clamp(value, min, max);
}
