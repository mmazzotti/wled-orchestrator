using Microsoft.Extensions.Logging;
using WledOrchestrator.Core.Models.Rooms;
using WledOrchestrator.Core.Models.Timeline;

namespace WledOrchestrator.Core.Timeline;

public interface ITimelineRenderer
{
    Task<TimelineFrame> RenderFrameAsync(Room room, Models.Timeline.Timeline timeline, double timeSeconds, CancellationToken cancellationToken = default);
}

public sealed class TimelineRenderer : ITimelineRenderer
{
    private readonly ILogger<TimelineRenderer>? _logger;

    public TimelineRenderer(ILogger<TimelineRenderer>? logger = null)
    {
        _logger = logger;
    }

    public Task<TimelineFrame> RenderFrameAsync(Room room, Models.Timeline.Timeline timeline, double timeSeconds, CancellationToken cancellationToken = default)
    {
        var width = room.Walls.MaxBy(w => w.WidthCm)?.WidthCm ?? 400;
        var height = room.Walls.MaxBy(w => w.HeightCm)?.HeightCm ?? 250;
        var samplesX = 64;
        var samplesY = 32;
        var pixels = new List<CanvasPixel>(samplesX * samplesY);

        for (var yIndex = 0; yIndex < samplesY; yIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var y = height * yIndex / Math.Max(1, samplesY - 1);
            for (var xIndex = 0; xIndex < samplesX; xIndex++)
            {
                var x = width * xIndex / Math.Max(1, samplesX - 1);
                var color = EvaluateColor(timeline, timeSeconds, x / width, y / height);
                pixels.Add(new CanvasPixel(x, y, color));
            }
        }

        return Task.FromResult(new TimelineFrame
        {
            TimestampSeconds = timeSeconds,
            Pixels = pixels
        });
    }

    private static RgbwColor EvaluateColor(Models.Timeline.Timeline timeline, double timeSeconds, double normalizedX, double normalizedY)
    {
        var color = RgbwColor.Black;
        foreach (var track in timeline.Tracks)
        {
            var clip = track.Clips.FirstOrDefault(c => timeSeconds >= c.StartSeconds && timeSeconds <= c.EndSeconds);
            if (clip is null)
            {
                continue;
            }

            var clipColor = clip switch
            {
                EffectClip effectClip => EvaluateEffectClip(effectClip, timeSeconds, normalizedX, normalizedY),
                VideoClip videoClip => EvaluateVideoClip(videoClip, normalizedX, normalizedY),
                _ => RgbwColor.Black
            };

            color = RgbwColor.Blend(color, clipColor, track.Opacity);
        }

        return color;
    }

    private static RgbwColor EvaluateEffectClip(EffectClip clip, double timeSeconds, double x, double y)
    {
        switch (clip.EffectType.ToLowerInvariant())
        {
            case "color":
                return clip.PrimaryColor;
            case "gradient":
                return RgbwColor.Blend(clip.PrimaryColor, clip.SecondaryColor, x);
            case "wave":
                var speed = clip.Parameters.TryGetValue("speed", out var speedRaw) && double.TryParse(speedRaw, out var s) ? s : 1.0;
                var wave = (Math.Sin(2 * Math.PI * (x + timeSeconds * speed)) + 1) / 2;
                return RgbwColor.Blend(clip.PrimaryColor, clip.SecondaryColor, wave);
            case "noise":
                var noise = (Math.Sin((x + y) * 12 + timeSeconds * 4) + 1) / 2;
                return RgbwColor.Blend(clip.PrimaryColor, clip.SecondaryColor, noise);
            default:
                return clip.PrimaryColor;
        }
    }

    private static RgbwColor EvaluateVideoClip(VideoClip clip, double x, double y)
    {
        // Placeholder until actual video decoding is wired up.
        var checker = ((int)Math.Floor(x * 10) + (int)Math.Floor(y * 10)) % 2 == 0;
        return checker ? new RgbwColor(20, 20, 20) : new RgbwColor(0, 0, 0);
    }
}
