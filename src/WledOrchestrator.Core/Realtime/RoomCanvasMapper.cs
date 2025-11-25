using WledOrchestrator.Core.Models.Rooms;
using WledOrchestrator.Core.Models.Timeline;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Realtime;

public interface IRoomCanvasMapper
{
    RoomLedFrame MapFrame(Room room, TimelineFrame frame, IReadOnlyList<WledInstance> instances);
}

public sealed class RoomCanvasMapper : IRoomCanvasMapper
{
    public RoomLedFrame MapFrame(Room room, TimelineFrame frame, IReadOnlyList<WledInstance> instances)
    {
        var instanceLookup = instances.ToDictionary(i => i.Id);
        var placements = room.SegmentPlacements.ToList();
        var instanceFrames = new List<InstanceFrame>();

        foreach (var group in placements.GroupBy(p => p.WledInstanceId))
        {
            if (!instanceLookup.TryGetValue(group.Key, out var instance))
            {
                continue;
            }

            var segments = new List<SegmentFrame>();
            foreach (var placement in group)
            {
                var segmentDef = instance.Segments.FirstOrDefault(s => s.SegmentId == placement.SegmentId);
                if (segmentDef is null)
                {
                    continue;
                }

                var pixels = SamplePixelsForPlacement(placement, segmentDef, frame);
                segments.Add(new SegmentFrame
                {
                    PlacementId = placement.Id,
                    SegmentId = segmentDef.SegmentId,
                    Pixels = pixels
                });
            }

            if (segments.Count == 0)
            {
                continue;
            }

            instanceFrames.Add(new InstanceFrame
            {
                InstanceId = instance.Id,
                Protocol = instance.PreferredRealtimeProtocol,
                Segments = segments
            });
        }

        return new RoomLedFrame
        {
            RoomId = room.Id,
            Instances = instanceFrames
        };
    }

    private static RgbwColor[] SamplePixelsForPlacement(RoomSegmentPlacement placement, WledSegmentDefinition segment, TimelineFrame frame)
    {
        var ledCount = segment.Length;
        var pixels = new RgbwColor[ledCount];
        var dx = placement.EndX - placement.StartX;
        var dy = placement.EndY - placement.StartY;
        var length = Math.Sqrt(dx * dx + dy * dy);
        if (length <= double.Epsilon)
        {
            var radians = placement.RotationDegrees * Math.PI / 180;
            var physicalLength = placement.DisplayLengthCm > 0 ? placement.DisplayLengthCm : segment.Length;
            dx = Math.Cos(radians) * physicalLength;
            dy = Math.Sin(radians) * physicalLength;
            length = Math.Sqrt(dx * dx + dy * dy);
        }

        var stepX = dx / Math.Max(1, ledCount - 1);
        var stepY = dy / Math.Max(1, ledCount - 1);
        for (var i = 0; i < ledCount; i++)
        {
            var x = placement.StartX + stepX * i;
            var y = placement.StartY + stepY * i;
            pixels[i] = SampleColorAt(frame.Pixels, x, y);
        }

        return pixels;
    }

    private static RgbwColor SampleColorAt(IReadOnlyList<CanvasPixel> pixels, double x, double y)
    {
        if (pixels.Count == 0)
        {
            return RgbwColor.Black;
        }

        CanvasPixel bestPixel = pixels[0];
        double bestDistance = double.MaxValue;
        foreach (var pixel in pixels)
        {
            var dx = pixel.X - x;
            var dy = pixel.Y - y;
            var dist = dx * dx + dy * dy;
            if (dist < bestDistance)
            {
                bestDistance = dist;
                bestPixel = pixel;
            }
        }

        return bestPixel.Color;
    }
}
