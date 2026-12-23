using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Treasures;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Mounted;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Placing;

/// <summary>What players stick to other things. It is gone when the thing it is stuck to is gone, and after a restart.</summary>
public sealed class Mounts(GameWorld world, WorldStage stage, BuriedTreasures treasures, IWorldEventQueue queue) : IEventHandler<EntityRemoved>
{
    /// <summary>Takes one of the item out of the player's inventory, if it can be stuck there.</summary>
    public void Add(PlayerEntity player, Item item, PlaceRequest request)
    {
        Placement placement = item.Stack.Type.Placement!;
        Mount mount = MountFor(request);
        if (!CanHold(mount.Parent, placement.Kind) || player.Inventory.Take(item.Id, amount: 1) is not { } stack)
        {
            return;
        }

        switch (placement.Kind)
        {
            case PlacementKind.Lifter:
                stage.Add(id => new LifterEntity(id, new Prefab(placement.Prefab), mount, stack));
                break;
            case PlacementKind.Compass:
                treasures.PutDown(stack, mount);
                break;
            default:
                Light(new Prefab(placement.Prefab), mount, player);
                break;
        }
    }

    /// <summary>A bomb can destroy what it is stuck to. Clients need it a little longer to show the explosion.</summary>
    public void Handle(EntityRemoved @event)
    {
        foreach (MountedEntity mounted in world.Entities.OfType<MountedEntity>()
            .Where(mounted => mounted.Mount.Parent.Id == @event.Entity && mounted is not IExplosive { IsSpent: true }).ToArray())
        {
            stage.Remove(mounted);
        }
    }

    private void Light(Prefab prefab, Mount mount, PlayerEntity player)
    {
        BombEntity bomb = stage.Add(id => new BombEntity(id, prefab, mount, player));
        queue.EnqueueAfter(BombEntity.Fuse, new FuseSpent(bomb));
    }

    private Mount MountFor(PlaceRequest request)
    {
        if (request.Parent is { } id && world.Find(id) is { } parent and not IslandEntity)
        {
            return new Mount(parent, request.OnParent);
        }

        IslandEntity island = world.NearestIsland(request.Position);
        Quaternion toIsland = Quaternion.Inverse(island.Rotation);
        return new Mount(island, new LocalPlace(Vector3.Transform(request.Position - island.Position, toIsland), toIsland * request.Rotation));
    }

    private static bool CanHold(WorldEntity parent, PlacementKind kind) => kind == PlacementKind.Lifter
        ? parent is ShipPartEntity
        : parent is not (PlayerEntity or CreatureEntity or MountedEntity);
}
