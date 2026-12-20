using System.Numerics;

namespace WorldsAdrift.Domain.World;

public abstract class WorldEntity(EntityId id, Prefab prefab, WorldPosition position, Quaternion? rotation = null)
{
    private WorldPosition _position = position;
    private Quaternion _rotation = rotation ?? Quaternion.Identity;

    public EntityId Id { get; } = id;

    public Prefab Prefab { get; } = prefab;

    /// <summary>Where it is. The client of a player knows better where that player is.</summary>
    public virtual WorldPosition Position => _position;

    public virtual Quaternion Rotation => _rotation;

    /// <summary>How long it has been moving in total.</summary>
    public double SecondsMoved { get; private set; }

    /// <summary>A player's own character looks different to that player than to others.</summary>
    public virtual Prefab PrefabSeenBy(PlayerEntity viewer) => Prefab;

    /// <summary>Whether the player's client runs the parts of this entity that the game leaves to clients.</summary>
    public virtual bool IsControlledBy(PlayerEntity player) => false;

    public void MoveTo(WorldPosition position, Quaternion rotation, TimeSpan elapsed)
    {
        _position = position;
        _rotation = rotation;
        SecondsMoved += elapsed.TotalSeconds;
    }
}
