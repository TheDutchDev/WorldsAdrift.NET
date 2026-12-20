using System.Numerics;

namespace WorldsAdrift.Domain.Ships;

/// <summary>One of the ribs of a hull. Each side has four points, from the bottom to the top.</summary>
public sealed record HullSection(IReadOnlyList<Vector3> Left, IReadOnlyList<Vector3> Right)
{
    public const int PointsPerSide = 4;

    public const int Bottom = 0;

    public const int Top = PointsPerSide - 1;
}
