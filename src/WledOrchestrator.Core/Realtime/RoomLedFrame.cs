using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Realtime;

public sealed class RoomLedFrame
{
    public Guid RoomId { get; init; }
    public IReadOnlyList<InstanceFrame> Instances { get; init; } = Array.Empty<InstanceFrame>();
}

public sealed class InstanceFrame
{
    public Guid InstanceId { get; init; }
    public string Protocol { get; init; } = RealtimeProtocolNames.Ddp;
    public IReadOnlyList<SegmentFrame> Segments { get; init; } = Array.Empty<SegmentFrame>();
}

public sealed class SegmentFrame
{
    public Guid PlacementId { get; init; }
    public int SegmentId { get; init; }
    public RgbwColor[] Pixels { get; init; } = Array.Empty<RgbwColor>();
}
