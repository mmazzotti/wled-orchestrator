using Microsoft.Extensions.Logging;
using WledOrchestrator.Core.Models.Rooms;
using WledOrchestrator.Core.Models.Timeline;
using WledOrchestrator.Core.Models.Wled;
using WledOrchestrator.Core.Persistence;

namespace WledOrchestrator.Core.Services;

public interface IAppConfigurationService
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    IReadOnlyList<WledInstance> GetInstances();
    IReadOnlyList<Room> GetRooms();
    IReadOnlyList<Timeline> GetTimelines();
    Task AddOrUpdateInstanceAsync(WledInstance instance, CancellationToken cancellationToken = default);
    Task RemoveInstanceAsync(Guid instanceId, CancellationToken cancellationToken = default);
    Task AddOrUpdateRoomAsync(Room room, CancellationToken cancellationToken = default);
    Task RemoveRoomAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task AddOrUpdateTimelineAsync(Timeline timeline, CancellationToken cancellationToken = default);
    Task RemoveTimelineAsync(Guid timelineId, CancellationToken cancellationToken = default);
    double GetPollingIntervalSeconds();
    Task SetPollingIntervalSecondsAsync(double seconds, CancellationToken cancellationToken = default);
}

public sealed class AppConfigurationService : IAppConfigurationService
{
    private readonly IAppConfigurationStore _store;
    private readonly ILogger<AppConfigurationService>? _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private AppConfiguration _configuration = new();

    public AppConfigurationService(IAppConfigurationStore store, ILogger<AppConfigurationService>? logger = null)
    {
        _store = store;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            _configuration = await _store.LoadAsync(cancellationToken) ?? new AppConfiguration();
        }
        finally
        {
            _gate.Release();
        }
    }

    public IReadOnlyList<WledInstance> GetInstances() => _configuration.WledInstances.ToList();
    public IReadOnlyList<Room> GetRooms() => _configuration.Rooms.ToList();
    public IReadOnlyList<Timeline> GetTimelines() => _configuration.Timelines.ToList();

    public async Task AddOrUpdateInstanceAsync(WledInstance instance, CancellationToken cancellationToken = default)
    {
        await UpdateAsync(cfg =>
        {
            var index = cfg.WledInstances.FindIndex(i => i.Id == instance.Id);
            if (index >= 0)
            {
                cfg.WledInstances[index] = instance;
            }
            else
            {
                cfg.WledInstances.Add(instance);
            }
        }, cancellationToken);
    }

    public async Task RemoveInstanceAsync(Guid instanceId, CancellationToken cancellationToken = default)
    {
        await UpdateAsync(cfg =>
        {
            cfg.WledInstances.RemoveAll(i => i.Id == instanceId);
            foreach (var room in cfg.Rooms)
            {
                var toRemove = room.SegmentPlacements.Where(p => p.WledInstanceId == instanceId).ToList();
                foreach (var placement in toRemove)
                {
                    room.SegmentPlacements.Remove(placement);
                }
            }
        }, cancellationToken);
    }

    public Task AddOrUpdateRoomAsync(Room room, CancellationToken cancellationToken = default)
        => UpdateAsync(cfg =>
        {
            var existing = cfg.Rooms.FirstOrDefault(r => r.Id == room.Id);
            if (existing is not null)
            {
                var index = cfg.Rooms.IndexOf(existing);
                cfg.Rooms[index] = room;
            }
            else
            {
                cfg.Rooms.Add(room);
            }
        }, cancellationToken);

    public Task RemoveRoomAsync(Guid roomId, CancellationToken cancellationToken = default)
        => UpdateAsync(cfg =>
        {
            cfg.Rooms.RemoveAll(r => r.Id == roomId);
            cfg.Timelines.RemoveAll(t => t.RoomId == roomId);
        }, cancellationToken);

    public Task AddOrUpdateTimelineAsync(Timeline timeline, CancellationToken cancellationToken = default)
        => UpdateAsync(cfg =>
        {
            var existing = cfg.Timelines.FirstOrDefault(t => t.Id == timeline.Id);
            if (existing is not null)
            {
                var index = cfg.Timelines.IndexOf(existing);
                cfg.Timelines[index] = timeline;
            }
            else
            {
                cfg.Timelines.Add(timeline);
            }
        }, cancellationToken);

    public Task RemoveTimelineAsync(Guid timelineId, CancellationToken cancellationToken = default)
        => UpdateAsync(cfg => cfg.Timelines.RemoveAll(t => t.Id == timelineId), cancellationToken);

    public double GetPollingIntervalSeconds() => _configuration.PollingIntervalSeconds;

    public Task SetPollingIntervalSecondsAsync(double seconds, CancellationToken cancellationToken = default)
        => UpdateAsync(cfg => cfg.PollingIntervalSeconds = Math.Clamp(seconds, 0.25, 30), cancellationToken);

    private async Task UpdateAsync(Action<AppConfiguration> updater, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            updater(_configuration);
            await _store.SaveAsync(_configuration, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to update configuration");
            throw;
        }
        finally
        {
            _gate.Release();
        }
    }
}
