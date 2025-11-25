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

public sealed class RoomSegmentPlacement
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid WallId { get; set; }
    public Guid WledInstanceId { get; set; }
    public int SegmentId { get; set; }
    public double StartX { get; set; }
    public double StartY { get; set; }
    public double EndX { get; set; }
    public double EndY { get; set; }
    public bool LockToWallEdges { get; set; }

    public double DisplayLengthCm { get; set; }
}
