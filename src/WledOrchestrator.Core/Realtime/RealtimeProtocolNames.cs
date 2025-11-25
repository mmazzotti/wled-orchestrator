namespace WledOrchestrator.Core.Realtime;

public static class RealtimeProtocolNames
{
    public const string Udp = "UDP";
    public const string Ddp = "DDP";
    public const string E131 = "E1.31";

    public static IReadOnlyList<string> All { get; } = new[] { Udp, Ddp, E131 };
}
