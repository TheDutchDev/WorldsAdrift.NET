using System.Numerics;

namespace WorldsAdrift.Unit.Physics;

/// <summary>A horizontal square at height 0, wound the way the game does it: clockwise when seen from above.</summary>
internal static class Plain
{
    private const float Size = 100;

    public static IReadOnlyList<Vector3> Corners { get; } =
    [
        new(-Size, 0, -Size), new(-Size, 0, Size), new(Size, 0, Size),
        new(-Size, 0, -Size), new(Size, 0, Size), new(Size, 0, -Size),
    ];
}
