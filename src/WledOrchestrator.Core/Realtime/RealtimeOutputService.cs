using Microsoft.Extensions.Logging;
using WledOrchestrator.Core.Models.Wled;
using WledOrchestrator.Core.Services;

namespace WledOrchestrator.Core.Realtime;

public interface IRealtimeOutputService
{
    Task PushFrameAsync(RoomLedFrame frame, CancellationToken cancellationToken = default);
}

public sealed class RealtimeOutputService : IRealtimeOutputService, IAsyncDisposable
{
    private readonly IReadOnlyDictionary<string, IWledRealtimeProtocol> _protocols;
    private readonly IAppConfigurationService _configurationService;
    private readonly ILogger<RealtimeOutputService>? _logger;

    public RealtimeOutputService(IEnumerable<IWledRealtimeProtocol> protocols, IAppConfigurationService configurationService, ILogger<RealtimeOutputService>? logger = null)
    {
        _protocols = protocols.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);
        _configurationService = configurationService;
        _logger = logger;
    }

    public async Task PushFrameAsync(RoomLedFrame frame, CancellationToken cancellationToken = default)
    {
        var instances = _configurationService.GetInstances().ToDictionary(i => i.Id);
        foreach (var instanceFrame in frame.Instances)
        {
            if (!instances.TryGetValue(instanceFrame.InstanceId, out var instance))
            {
                continue;
            }

            var protocol = ResolveProtocol(instanceFrame.Protocol);
            await protocol.SendAsync(instance, instanceFrame.Segments, cancellationToken);
        }
    }

    private IWledRealtimeProtocol ResolveProtocol(string requestedName)
    {
        if (!string.IsNullOrWhiteSpace(requestedName) && _protocols.TryGetValue(requestedName, out var protocol))
        {
            return protocol;
        }

        return _protocols[RealtimeProtocolNames.Ddp];
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var protocol in _protocols.Values)
        {
            await protocol.DisposeAsync();
        }
    }
}
