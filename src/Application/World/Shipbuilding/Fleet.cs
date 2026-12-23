using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>
/// The ships and loose ship parts. They are still there after a restart. A ship with owners is only in the world while one of
/// them is, or while it is docked.
/// </summary>
public sealed class Fleet(GameWorld world, Shipwright shipwright, IShipRepository repository)
    : IEventHandler<WorldStarted>, IEventHandler<ShipsChanged>, IEventHandler<EntityRemoved>, IEventHandler<ContentsChanged>
{
    private const float LargestBerthOffset = 1;

    private readonly HashSet<EntityId> _stored = [];
    private readonly List<StoredShip> _away = [];
    private bool _isBusy;

    public void Handle(WorldStarted @event)
    {
        _isBusy = true;
        StoredShips stored = repository.Load();
        foreach (StoredShip ship in stored.Ships)
        {
            Restore(ship);
        }

        foreach (StoredPart part in stored.LooseParts)
        {
            shipwright.Deliver(part.Part, part.Position, part.Rotation);
        }

        foreach (ShipEntity ship in world.Entities.OfType<ShipEntity>().Where(ship => ship is { IsOwned: true, Dock: null }).ToArray())
        {
            Remove(ship);
        }

        _isBusy = false;
        Remember();
    }

    /// <summary>Takes a ship out of the world until one of its owners is back.</summary>
    public void SendAway(ShipEntity ship)
    {
        _isBusy = true;
        Remove(ship);
        _isBusy = false;
        Save();
    }

    /// <summary>Brings back what a player owns.</summary>
    public void Recall(CharacterUid owner)
    {
        foreach (StoredShip ship in _away.FindAll(ship => ship.Parts.Any(part => part.Part.Owner?.Character == owner)))
        {
            _away.Remove(ship);
            Restore(ship);
        }
    }

    public void Handle(ShipsChanged @event) => Save();

    public void Handle(EntityRemoved @event)
    {
        if (_stored.Contains(@event.Entity))
        {
            Save();
        }
    }

    public void Handle(ContentsChanged @event)
    {
        if (@event.Container is ShipPartEntity)
        {
            Save();
        }
    }

    private void Remove(ShipEntity ship)
    {
        _away.Add(ship.ToStoredShip());
        shipwright.Dismantle(ship);
    }

    private void Restore(StoredShip stored)
    {
        ShipEntity ship = shipwright.Launch(stored.Frame, stored.Position, stored.Rotation);
        ship.Neglect = stored.Neglect;
        if (world.Entities.OfType<ShipyardEntity>().FirstOrDefault(shipyard => IsBerthOf(shipyard, ship)) is { } shipyard)
        {
            shipwright.Dock(ship, shipyard);
        }

        shipwright.Furnish(ship, stored.Parts);
    }

    private static bool IsBerthOf(ShipyardEntity shipyard, ShipEntity ship) =>
        (shipyard.BerthOf(ship.Frame.Hull, ship.Heading) - ship.Position).Length() < LargestBerthOffset;

    private void Remember()
    {
        _stored.Clear();
        _stored.UnionWith(world.Entities.Where(entity => entity is ShipEntity or ShipPartEntity).Select(entity => entity.Id));
    }

    private void Save()
    {
        if (!_isBusy)
        {
            Remember();
            repository.Save(new StoredShips(
                [.. world.Entities.OfType<ShipEntity>().Select(ship => ship.ToStoredShip()), .. _away],
                [.. world.Entities.OfType<ShipPartEntity>().Where(part => part.Attachment is null)
                    .Select(part => new StoredPart(part.Part, part.Position, part.Rotation))]));
        }
    }
}
