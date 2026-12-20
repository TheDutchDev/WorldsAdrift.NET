using System.Numerics;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.Physics;

/// <summary>A horizontal square at height 0, wound the way the game does it: clockwise when seen from above.</summary>
internal sealed class FlatTerrain : IIslandTerrain
{
    private const float Size = 100;

    public IReadOnlyList<Vector3> TrianglesOf(Prefab island) =>
    [
        new(-Size, 0, -Size), new(-Size, 0, Size), new(Size, 0, Size),
        new(-Size, 0, -Size), new(Size, 0, Size), new(Size, 0, -Size),
    ];
}
