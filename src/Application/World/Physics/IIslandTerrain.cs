using System.Numerics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Physics;

public interface IIslandTerrain
{
    /// <summary>Returns the surface of an island, as three corners for every triangle, seen from the island. Seen from the outside, the corners go clockwise.</summary>
    IReadOnlyList<Vector3> TrianglesOf(Prefab island);
}
