using System.Numerics;

namespace WorldsAdrift.Domain.World;

public abstract class WorldEntity(EntityId id, Prefab prefab, WorldPosition position, Quaternion? rotation = null)
{
    public EntityId Id { get; } = id;

    public Prefab Prefab { get; } = prefab;

    /// <summary>Where the entity appeared.</summary>
    public WorldPosition Position { get; } = position;

    public Quaternion Rotation { get; } = rotation ?? Quaternion.Identity;

    /// <summary>Whether it can fall, roll or fly, so that its position has to be calculated all the time.</summary>
    public virtual bool IsMovedByPhysics => false;

    /// <summary>A player's own character looks different to that player than to others.</summary>
    public virtual Prefab PrefabSeenBy(PlayerEntity viewer) => Prefab;

    /// <summary>Whether the player's client runs the parts of this entity that the game leaves to clients.</summary>
    public virtual bool IsControlledBy(PlayerEntity player) => false;
}
