using Microsoft.Extensions.Logging;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Realtime;

/// <summary>
/// Minimal E1.31 (sACN) packet builder. This implementation focuses on API completeness,
/// not on full DMX universes management.
/// </summary>
public sealed class E131RealtimeProtocol : IWledRealtimeProtocol
{
    private readonly ILogger<E131RealtimeProtocol>? _logger;

    public string Name => RealtimeProtocolNames.E131;

    public E131RealtimeProtocol(ILogger<E131RealtimeProtocol>? logger = null)
    {
        _logger = logger;
    }

    public Task SendAsync(WledInstance instance, IReadOnlyList<SegmentFrame> segments, CancellationToken cancellationToken = default)
    {
        // Full E1.31 support requires DMX universes and sequence numbers.
        // We leave a stub here so the UI can select E1.31 and the service can be extended later.
        _logger?.LogInformation("E1.31 streaming for {Name} not yet implemented, skipping frame.", instance.Name);
        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
