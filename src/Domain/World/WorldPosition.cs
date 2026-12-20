namespace WorldsAdrift.Domain.World;

/// <summary>A position in metres.</summary>
public readonly record struct WorldPosition(double X, double Y, double Z)
{
    public static WorldPosition Origin => default;
}
