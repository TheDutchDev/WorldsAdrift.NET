using WorldsAdrift.Domain.World.Projectiles;

namespace WorldsAdrift.Domain.World.Mounted;

/// <summary>
/// Explodes a while after it was put down. Its reach and the time it takes are the game's own. How much damage it does to
/// things is a guess.
/// </summary>
public sealed class BombEntity(EntityId id, Prefab prefab, Mount mount, PlayerEntity owner) : MountedEntity(id, prefab, mount), IExplosive
{
    public static readonly TimeSpan Fuse = TimeSpan.FromSeconds(4);

    public Blast Blast { get; } = new(owner, DamageToPlayers: 50, DamageToOthers: 400, ReachToPlayers: 5, ReachToOthers: 1.5f);

    public bool IsSpent { get; private set; }

    public void Explode() => IsSpent = true;
}
