using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World;

/// <summary>A chest of the Marauders. The compass that led to it turns into it.</summary>
public sealed class TreasureEntity(EntityId id, Prefab prefab, Spot spot, Inventory contents)
    : WorldEntity(id, prefab, spot.Position, spot.Rotation), IContainer
{
    /// <summary>How long it stays when nobody empties it. A guess.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    public Inventory Contents { get; } = contents;

    public PlayerEntity? User { get; set; }

    public bool IsFreeFor(PlayerEntity player) => User is null;
}
