using System.ComponentModel;
using System.Runtime.CompilerServices;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Models.Rooms;

public sealed class Room
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "Room";
    public ObservableCollection<Wall> Walls { get; } = new();
    public ObservableCollection<RoomSegmentPlacement> SegmentPlacements { get; } = new();

    public Room()
    {
        if (Walls.Count == 0)
        {
            Walls.Add(new Wall { Name = "North" });
            Walls.Add(new Wall { Name = "East" });
            Walls.Add(new Wall { Name = "South" });
            Walls.Add(new Wall { Name = "West" });
        }
    }
}

public sealed class Wall
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "Wall";
    public double WidthCm { get; set; } = 400;
    public double HeightCm { get; set; } = 250;

    public double AspectRatio => WidthCm <= 0 || HeightCm <= 0 ? 1 : WidthCm / HeightCm;
}

public sealed class RoomSegmentPlacement : INotifyPropertyChanged
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid WallId { get; set; }
    public Guid WledInstanceId { get; set; }
    public int SegmentId { get; set; }

    private double _startX;
    public double StartX
    {
        get => _startX;
        set => SetProperty(ref _startX, value);
    }

    private double _startY;
    public double StartY
    {
        get => _startY;
        set => SetProperty(ref _startY, value);
    }

    private double _endX;
    public double EndX
    {
        get => _endX;
        set => SetProperty(ref _endX, value);
    }

    private double _endY;
    public double EndY
    {
        get => _endY;
        set => SetProperty(ref _endY, value);
    }

    private double _displayLengthCm;
    public double DisplayLengthCm
    {
        get => _displayLengthCm;
        set => SetProperty(ref _displayLengthCm, value);
    }

    private double _rotationDegrees;
    public double RotationDegrees
    {
        get => _rotationDegrees;
        set => SetProperty(ref _rotationDegrees, value);
    }

    public bool LockToWallEdges { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!EqualityComparer<T>.Default.Equals(field, value))
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
