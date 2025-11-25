namespace WledOrchestrator.Core.Models.Wled;

public sealed class WledState
{
    [JsonPropertyName("on")]
    public bool On { get; set; }

    [JsonPropertyName("bri")]
    public int Brightness { get; set; }

    [JsonPropertyName("seg")]
    public IReadOnlyList<WledSegmentState> Segments { get; set; } = Array.Empty<WledSegmentState>();
}

public sealed class WledStateUpdate
{
    [JsonPropertyName("on")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? On { get; set; }

    [JsonPropertyName("bri")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Brightness { get; set; }

    [JsonPropertyName("seg")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WledSegmentUpdate>? Segments { get; set; }
}

public sealed class WledSegmentState
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("start")]
    public int Start { get; set; }

    [JsonPropertyName("len")]
    public int Length { get; set; }

    [JsonPropertyName("fx")]
    public int EffectId { get; set; }

    [JsonPropertyName("pal")]
    public int PaletteId { get; set; }

    [JsonPropertyName("col")]
    public IReadOnlyList<IReadOnlyList<int>> Colors { get; set; } = Array.Empty<IReadOnlyList<int>>();

    [JsonPropertyName("bri")]
    public int Brightness { get; set; }

    [JsonPropertyName("options")]
    public Dictionary<string, JsonElement>? Options { get; set; }
}
