namespace WledOrchestrator.Core.Models.Wled;

public sealed class WledInfo
{
    [JsonPropertyName("ver")]
    public string? Version { get; set; }

    [JsonPropertyName("brand")]
    public string? Brand { get; set; }

    [JsonPropertyName("leds")]
    public WledLedInfo? Leds { get; set; }

    [JsonPropertyName("effects")]
    public IReadOnlyList<string> Effects { get; set; } = Array.Empty<string>();

    [JsonPropertyName("palettes")]
    public IReadOnlyList<string> Palettes { get; set; } = Array.Empty<string>();

    [JsonPropertyName("name")]
    public string? DeviceName { get; set; }

    [JsonPropertyName("strips")]
    public IReadOnlyList<WledSegmentState> Segments { get; set; } = Array.Empty<WledSegmentState>();
}

public sealed class WledLedInfo
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("rgbw")]
    public bool IsRgbw { get; set; }
}
