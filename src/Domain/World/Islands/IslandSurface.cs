using System.Numerics;

namespace WorldsAdrift.Domain.World.Islands;

/// <summary>The shape of an island. Everything is seen from the island.</summary>
/// <param name="Corners">Three corners for every triangle of the ground. From the outside, they go clockwise.</param>
/// <param name="Props">Where rocks, ruins and bushes stand.</param>
public sealed record IslandSurface(IReadOnlyList<Vector3> Corners, IReadOnlyList<Vector3> Props);
