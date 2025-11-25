using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Realtime;

public sealed class DdpRealtimeProtocol : IWledRealtimeProtocol
{
    private readonly UdpClient _client = new();
    private readonly ILogger<DdpRealtimeProtocol>? _logger;

    public string Name => RealtimeProtocolNames.Ddp;

    public DdpRealtimeProtocol(ILogger<DdpRealtimeProtocol>? logger = null)
    {
        _logger = logger;
    }

    public async Task SendAsync(WledInstance instance, IReadOnlyList<SegmentFrame> segments, CancellationToken cancellationToken = default)
    {
        var payload = BuildPayload(segments);
        try
        {
            await _client.SendAsync(payload, payload.Length, instance.HostnameOrIp, instance.RealtimePort);
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Failed to send DDP realtime frame to {Name}", instance.Name);
        }
    }

    private static byte[] BuildPayload(IReadOnlyList<SegmentFrame> segments)
    {
        // DDP header is 10 bytes. We'll send the first segment only for now.
        var buffer = new List<byte>(10);
        buffer.Add(0x41); // flags: VER0 + PUSH
        buffer.Add(0x01); // sequence
        buffer.Add(0x00); // data type
        buffer.Add(0x01); // keep-alive
        buffer.AddRange(new byte[6]); // starting offset and reserved

        foreach (var segment in segments)
        {
            foreach (var pixel in segment.Pixels)
            {
                buffer.Add(pixel.R);
                buffer.Add(pixel.G);
                buffer.Add(pixel.B);
                if (pixel.W > 0)
                {
                    buffer.Add(pixel.W);
                }
            }
            // For now we only send the first segment per packet.
            break;
        }

        return buffer.ToArray();
    }

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return ValueTask.CompletedTask;
    }
}
