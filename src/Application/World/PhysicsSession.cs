using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>The connection of the program that calculates how things move and collide.</summary>
public sealed class PhysicsSession(ClientId client) : WorldSession(client)
{
    public override Prefab PrefabOf(WorldEntity entity) => entity.Prefab;

    public override ComponentOwner? RoleFor(WorldEntity entity) => ComponentOwner.Physics;
}
