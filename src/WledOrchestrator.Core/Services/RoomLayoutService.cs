using WledOrchestrator.Core.Models.Rooms;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Services;

public interface IRoomLayoutService
{
    void RefreshPlacementLengths(Room room, IReadOnlyList<WledInstance> instances);
    double ConvertPixelsToCentimeters(WledSegmentDefinition segment);
}

public sealed class RoomLayoutService : IRoomLayoutService
{
    public void RefreshPlacementLengths(Room room, IReadOnlyList<WledInstance> instances)
    {
        var lookup = instances.ToDictionary(i => i.Id);
        foreach (var placement in room.SegmentPlacements)
        {
            if (!lookup.TryGetValue(placement.WledInstanceId, out var instance))
            {
                continue;
            }

            var segment = instance.Segments.FirstOrDefault(s => s.SegmentId == placement.SegmentId);
            if (segment is null)
            {
                continue;
            }

            placement.DisplayLengthCm = ConvertPixelsToCentimeters(segment);
        }
    }

    public double ConvertPixelsToCentimeters(WledSegmentDefinition segment)
    {
        if (segment.PixelsPerMeter <= 0)
        {
            return segment.Length;
        }

        var meters = segment.Length / segment.PixelsPerMeter;
        return meters * 100;
    }
}
