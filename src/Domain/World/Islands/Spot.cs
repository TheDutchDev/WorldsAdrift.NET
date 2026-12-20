using System.Numerics;

namespace WorldsAdrift.Domain.World.Islands;

/// <summary>A place on an island where something belongs.</summary>
public record Spot(WorldPosition Position, Quaternion Rotation)
{
    public static Spot Origin { get; } = new(WorldPosition.Origin, Quaternion.Identity);
}
