namespace WledOrchestrator.Core.Models.Wled;

public sealed class WledSegmentDefinition
{
    public int SegmentId { get; init; }
    public string Name { get; set; } = $"Segment";
    public int Start { get; set; }
    public int Length { get; set; }
    public bool IsRgbw { get; set; }
    public double PixelsPerMeter { get; set; } = 60;
    public string Effect { get; set; } = string.Empty;
    public string Palette { get; set; } = string.Empty;
    public RgbwColor[] Colors { get; set; } = Array.Empty<RgbwColor>();
    public byte Brightness { get; set; } = 255;
}
