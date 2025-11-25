using WledOrchestrator.Core.Models.Rooms;

namespace WledOrchestrator.Core.Models.Timeline;

public sealed class Timeline
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid RoomId { get; set; }
    public string Name { get; set; } = "Timeline";
    public double DurationSeconds { get; set; } = 60;
    public double FrameRate { get; set; } = 30;
    public ObservableCollection<TimelineTrack> Tracks { get; } = new();
}

public sealed class TimelineTrack
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "Track";
    public TimelineTrackType TrackType { get; set; } = TimelineTrackType.Effect;
    public double Opacity { get; set; } = 1.0;
    public ObservableCollection<TimelineClip> Clips { get; } = new();
}

public enum TimelineTrackType
{
    Effect,
    Video,
    Mask
}

public abstract class TimelineClip
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "Clip";
    public double StartSeconds { get; set; }
    public double EndSeconds { get; set; } = 5;
    public bool Loop { get; set; }

    public double Duration => Math.Max(0, EndSeconds - StartSeconds);
    public double DisplayStart => StartSeconds * 60;
    public double DisplayWidth => Duration * 60;
}

public sealed class EffectClip : TimelineClip
{
    public string EffectType { get; set; } = "Color";
    public Dictionary<string, string> Parameters { get; set; } = new();

    public RgbwColor PrimaryColor { get; set; } = new(255, 255, 255);
    public RgbwColor SecondaryColor { get; set; } = new(0, 0, 255);
}

public sealed class VideoClip : TimelineClip
{
    public string SourcePath { get; set; } = string.Empty;
    public VideoMappingMode MappingMode { get; set; } = VideoMappingMode.Fit;
}

public enum VideoMappingMode
{
    Fit,
    Stretch,
    Crop
}
