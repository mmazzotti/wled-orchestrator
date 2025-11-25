using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Realtime;

public sealed class UdpRealtimeProtocol : IWledRealtimeProtocol
{
    private readonly UdpClient _client = new();
    private readonly ILogger<UdpRealtimeProtocol>? _logger;

    public string Name => RealtimeProtocolNames.Udp;

    public UdpRealtimeProtocol(ILogger<UdpRealtimeProtocol>? logger = null)
    {
        _logger = logger;
    }

    public async Task SendAsync(WledInstance instance, IReadOnlyList<SegmentFrame> segments, CancellationToken cancellationToken = default)
    {
        foreach (var segment in segments)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var payload = BuildPayload(segment);
            try
            {
                await _client.SendAsync(payload, payload.Length, instance.HostnameOrIp, instance.RealtimePort);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Failed to send UDP realtime frame to {Name}", instance.Name);
            }
        }
    }

    private static byte[] BuildPayload(SegmentFrame segment)
    {
        // Simple WARLS-style payload: [0x02, 0x00, startHigh, startLow, ...pixel data...]
        var start = 0;
        var header = new byte[] { 0x02, 0x00, (byte)(start >> 8), (byte)(start & 0xFF) };
        var pixelBytes = segment.Pixels.SelectMany(pixel =>
        {
            if (pixel.W > 0)
            {
                return new[] { pixel.R, pixel.G, pixel.B, pixel.W };
            }
            return new[] { pixel.R, pixel.G, pixel.B };
        }).ToArray();

        return header.Concat(pixelBytes).ToArray();
    }

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return ValueTask.CompletedTask;
    }
}
