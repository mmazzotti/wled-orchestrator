using WledOrchestrator.Core.Models.Rooms;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Services;

public interface IRoomControlService
{
    Task SetRoomPowerAsync(Room room, bool on, CancellationToken cancellationToken = default);
    Task SetRoomColorAsync(Room room, RgbwColor primary, RgbwColor? secondary = null, CancellationToken cancellationToken = default);
    Task SetRoomEffectAsync(Room room, int effectId, int paletteId, byte speed = 128, byte intensity = 128, CancellationToken cancellationToken = default);
}

public sealed class RoomControlService : IRoomControlService
{
    private readonly IWledApiClient _apiClient;
    private readonly IAppConfigurationService _configurationService;

    public RoomControlService(IWledApiClient apiClient, IAppConfigurationService configurationService)
    {
        _apiClient = apiClient;
        _configurationService = configurationService;
    }

    public async Task SetRoomPowerAsync(Room room, bool on, CancellationToken cancellationToken = default)
    {
        var instanceGroups = GroupPlacementsByInstance(room);
        foreach (var (instance, placements) in instanceGroups)
        {
            var update = new WledStateUpdate { On = on };
            await _apiClient.SetStateAsync(instance, update, cancellationToken);
        }
    }

    public async Task SetRoomColorAsync(Room room, RgbwColor primary, RgbwColor? secondary = null, CancellationToken cancellationToken = default)
    {
        var instanceGroups = GroupPlacementsByInstance(room);
        foreach (var (instance, placements) in instanceGroups)
        {
            var segments = new List<WledSegmentUpdate>();
            foreach (var placement in placements)
            {
                segments.Add(new WledSegmentUpdate
                {
                    Id = placement.SegmentId,
                    Colors = BuildColorArray(primary, secondary)
                });
            }

            var update = new WledStateUpdate { Segments = segments };
            await _apiClient.SetStateAsync(instance, update, cancellationToken);
        }
    }

    public async Task SetRoomEffectAsync(Room room, int effectId, int paletteId, byte speed = 128, byte intensity = 128, CancellationToken cancellationToken = default)
    {
        var instanceGroups = GroupPlacementsByInstance(room);
        foreach (var (instance, placements) in instanceGroups)
        {
            var segments = new List<WledSegmentUpdate>();
            foreach (var placement in placements)
            {
                segments.Add(new WledSegmentUpdate
                {
                    Id = placement.SegmentId,
                    EffectId = effectId,
                    PaletteId = paletteId,
                    Speed = speed,
                    Intensity = intensity
                });
            }

            var update = new WledStateUpdate { Segments = segments };
            await _apiClient.SetStateAsync(instance, update, cancellationToken);
        }
    }

    private IReadOnlyList<(WledInstance Instance, IReadOnlyList<RoomSegmentPlacement> Placements)> GroupPlacementsByInstance(Room room)
    {
        var instances = _configurationService.GetInstances().ToDictionary(i => i.Id);
        var result = new List<(WledInstance, IReadOnlyList<RoomSegmentPlacement>)>();
        foreach (var grouping in room.SegmentPlacements.GroupBy(p => p.WledInstanceId))
        {
            if (!instances.TryGetValue(grouping.Key, out var instance))
            {
                continue;
            }
            result.Add((instance, grouping.ToList()));
        }
        return result;
    }

    private static List<List<int>> BuildColorArray(RgbwColor primary, RgbwColor? secondary)
    {
        var colors = new List<List<int>>
        {
            (primary.W > 0
                ? new[] { primary.R, primary.G, primary.B, primary.W }
                : new[] { primary.R, primary.G, primary.B }).Select(v => (int)v).ToList()
        };

        if (secondary.HasValue)
        {
            var value = secondary.Value;
            colors.Add((value.W > 0
                ? new[] { value.R, value.G, value.B, value.W }
                : new[] { value.R, value.G, value.B }).Select(v => (int)v).ToList());
        }

        return colors;
    }
}
