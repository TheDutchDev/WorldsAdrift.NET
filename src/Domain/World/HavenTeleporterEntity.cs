using System.Numerics;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World;

/// <summary>Takes players who have learned enough from Haven to the rest of the world. The client closes it off until then.</summary>
public sealed class HavenTeleporterEntity(EntityId id, Spot spot)
    : WorldEntity(id, new Prefab("HavenAncientRespawner"), spot.Position, spot.Rotation)
{
    /// <summary>How long it takes to warm up. The client's animation does.</summary>
    public static readonly TimeSpan WarmUp = TimeSpan.FromSeconds(11);

    private const float PadRadius = 4;
    private const float PadHeight = 4;

    /// <summary>How long it still takes, or null when it is off.</summary>
    public TimeSpan? Countdown { get; set; }

    public bool Carries(PlayerEntity player)
    {
        Vector3 distance = player.Position - Position;
        return player.Health.IsAlive
            && distance.Y is > -1 and < PadHeight
            && new Vector2(distance.X, distance.Z).Length() < PadRadius;
    }
}
