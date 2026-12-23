using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Application.World.Surviving;

/// <summary>What players lose stays behind in a bag. Bags are still there after a restart.</summary>
public sealed class Bags(
    GameWorld world, WorldStage stage, InventoryKeeper keeper, Truce truce, IWorldEventQueue queue, IBagRepository repository, IEventBus events)
    : IEventHandler<WorldStarted>, IEventHandler<ContentsChanged>, IEventHandler<EntityRemoved>, IEventHandler<PlaceVacated>,
        IEventHandler<BagUnlocked>, IEventHandler<BagExpired>
{
    /// <summary>For how long only the owner can open it, where players cannot fight each other.</summary>
    private static readonly TimeSpan Reservation = TimeSpan.FromMinutes(30);

    /// <summary>How long it stays when nobody empties it. A guess.</summary>
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(2);

    private static readonly Vector3 Hip = new(0, 0.5f, 0);

    private readonly HashSet<EntityId> _stored = [];

    /// <summary>Takes away what the player carries. What the player wears always stays.</summary>
    /// <param name="session">Who loses it.</param>
    /// <param name="withBelt">Whether what is on the belt goes as well.</param>
    public void Drop(PlayerSession session, bool withBelt)
    {
        PlayerEntity player = session.Player;
        IReadOnlyList<Item> items = player.Inventory.Unpack(withBelt);
        if (items.Count == 0)
        {
            return;
        }

        keeper.Commit(session);
        BagEntity bag = Place(new StoredBag(player.Character.Uid, player.Position + Hip, items));
        if (truce.ProtectsPlayersAt(bag.Position))
        {
            bag.IsReserved = true;
            queue.EnqueueAfter(Reservation, new BagUnlocked(bag));
        }

        Save();
    }

    public void Handle(WorldStarted @event)
    {
        foreach (StoredBag bag in repository.Load())
        {
            Place(bag);
        }
    }

    public void Handle(ContentsChanged @event)
    {
        if (@event.Container is BagEntity)
        {
            Save();
        }
    }

    public void Handle(EntityRemoved @event)
    {
        if (_stored.Remove(@event.Entity))
        {
            Save();
        }
    }

    public void Handle(PlaceVacated @event)
    {
        if (@event.Place is BagEntity { Contents.IsEmpty: true } bag)
        {
            stage.Remove(bag);
        }
    }

    public void Handle(BagUnlocked @event) => @event.Bag.IsReserved = false;

    public void Handle(BagExpired @event)
    {
        if (!stage.Contains(@event.Bag))
        {
            return;
        }

        if (@event.Bag.User is null)
        {
            stage.Remove(@event.Bag);
        }
        else
        {
            queue.EnqueueAfter(Lifetime, @event);
        }
    }

    private BagEntity Place(StoredBag stored)
    {
        BagEntity bag = stage.Add(id => new BagEntity(id, stored.Owner, new Inventory(BagEntity.Grid, stored.Contents), stored.Position));
        _stored.Add(bag.Id);
        events.Publish(new CameLoose(bag.Id, bag.Body, BodyMotion.Still(bag.Position, bag.Rotation)));
        queue.EnqueueAfter(Lifetime, new BagExpired(bag));
        return bag;
    }

    private void Save() => repository.Save(
        world.Entities.OfType<BagEntity>().Select(bag => new StoredBag(bag.Owner, bag.Position, bag.Contents.Items)));
}
