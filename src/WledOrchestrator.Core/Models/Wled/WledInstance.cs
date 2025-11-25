using WledOrchestrator.Core.Realtime;

namespace WledOrchestrator.Core.Models.Wled;

public sealed class WledInstance
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "WLED";
    public string HostnameOrIp { get; set; } = "127.0.0.1";
    public int HttpPort { get; set; } = 80;
    public int RealtimePort { get; set; } = 21324; // default WLED UDP realtime port
    public bool IsRgbw { get; set; }
    public IReadOnlyList<WledSegmentDefinition> Segments { get; set; } = Array.Empty<WledSegmentDefinition>();
    public IReadOnlyList<string> Effects { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Palettes { get; set; } = Array.Empty<string>();
    public DateTimeOffset LastUpdatedUtc { get; set; } = DateTimeOffset.MinValue;
    public bool IsOnline { get; set; }
    public string PreferredRealtimeProtocol { get; set; } = RealtimeProtocolNames.Ddp;
}
