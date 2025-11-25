using WledOrchestrator.Core.Models.Rooms;
using WledOrchestrator.Core.Models.Timeline;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Persistence;

public sealed class AppConfiguration
{
    public List<WledInstance> WledInstances { get; set; } = new();
    public List<Room> Rooms { get; set; } = new();
    public List<Timeline> Timelines { get; set; } = new();
    public double PollingIntervalSeconds { get; set; } = 2;
}
