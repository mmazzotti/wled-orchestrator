using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Realtime;

public interface IWledRealtimeProtocol : IAsyncDisposable
{
    string Name { get; }
    Task SendAsync(WledInstance instance, IReadOnlyList<SegmentFrame> segments, CancellationToken cancellationToken = default);
}
