using System.Numerics;

namespace WorldsAdrift.Domain.World.Physics;

/// <summary>What the grappling hook of a player does to the thing it is stuck in. The numbers are the game's own.</summary>
/// <param name="Load">What it is stuck in.</param>
/// <param name="Hook">Where, seen from the load.</param>
/// <param name="Towards">Where the rope leads to.</param>
/// <param name="Tension">In newton.</param>
public sealed record RopePull(EntityId Load, Vector3 Hook, WorldPosition Towards, float Tension)
{
    private const float StrongestPerKilogram = 4;
    private const float Weakest = 1;
    private const float Strongest = 400;

    /// <summary>How the rope moves and turns the load.</summary>
    public Push On(BodyModel body, BodyMotion motion)
    {
        Vector3 way = Towards - (motion.Position + Vector3.Transform(Hook, motion.Rotation));
        if (way == Vector3.Zero || !float.IsFinite(way.LengthSquared()) || !float.IsFinite(Tension))
        {
            return default;
        }

        float limit = Math.Clamp(body.Mass * StrongestPerKilogram, Weakest, Strongest);
        Vector3 force = Vector3.Normalize(way) * Math.Clamp(Tension, 0, limit);
        return new Push(force, Vector3.Cross(Vector3.Transform(Hook - body.Centre, motion.Rotation), force));
    }
}
