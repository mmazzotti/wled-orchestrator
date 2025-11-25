namespace WledOrchestrator.Core.Models;

/// <summary>
/// Simple immutable color type that supports RGB and optional white channel.
/// </summary>
public readonly record struct RgbwColor(byte R, byte G, byte B, byte W = 0)
{
    public static readonly RgbwColor Black = new(0, 0, 0, 0);

    public static RgbwColor FromRgb(byte r, byte g, byte b) => new(r, g, b);

    public static RgbwColor Blend(RgbwColor a, RgbwColor b, double alpha)
    {
        alpha = Math.Clamp(alpha, 0, 1);
        var inv = 1 - alpha;
        return new RgbwColor(
            (byte)(a.R * inv + b.R * alpha),
            (byte)(a.G * inv + b.G * alpha),
            (byte)(a.B * inv + b.B * alpha),
            (byte)(a.W * inv + b.W * alpha));
    }

    public (byte R, byte G, byte B, byte W) ToTuple() => (R, G, B, W);
}
