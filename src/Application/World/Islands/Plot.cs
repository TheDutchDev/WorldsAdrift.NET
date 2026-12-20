using System.Numerics;

namespace WorldsAdrift.Application.World.Islands;

/// <summary>A few square metres of ground under the open sky.</summary>
/// <param name="Position">Its middle, seen from the island.</param>
/// <param name="Normal">What is up there.</param>
/// <param name="Clearance">The distance to the nearest rock, ruin or bush.</param>
internal sealed record Plot(Vector3 Position, Vector3 Normal, float Clearance)
{
    private const float FlatEnough = 0.88f;
    private const float Steepest = 0.2f;

    public bool IsFlat => Normal.Y > FlatEnough;

    public bool CanBeReached => Normal.Y > Steepest;
}
