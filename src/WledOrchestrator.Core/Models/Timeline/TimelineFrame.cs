namespace WledOrchestrator.Core.Models.Timeline;

public sealed class TimelineFrame
{
    public double TimestampSeconds { get; init; }
    public IReadOnlyList<CanvasPixel> Pixels { get; init; } = Array.Empty<CanvasPixel>();
}

public readonly record struct CanvasPixel(double X, double Y, RgbwColor Color);
