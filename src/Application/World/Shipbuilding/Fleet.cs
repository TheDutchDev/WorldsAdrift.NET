using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>The ships and loose ship parts of the island. They are still there after a restart.</summary>
public sealed class Fleet(GameWorld world, Shipwright shipwright, IShipRepository repository)
    : IEventHandler<WorldStarted>, IEventHandler<ShipsChanged>, IEventHandler<EntityRemoved>, IEventHandler<ContentsChanged>
{
    private const float LargestBerthOffset = 1;

    private readonly HashSet<EntityId> _stored = [];
    private bool _isLoading;

    public void Handle(WorldStarted @event)
    {
        _isLoading = true;
        StoredShips stored = repository.Load(world.Island.Prefab);
        foreach (StoredShip ship in stored.Ships)
        {
            Restore(ship);
        }

        foreach (StoredPart part in stored.LooseParts)
        {
            shipwright.Deliver(part.Part, part.Position, part.Rotation);
        }

        _isLoading = false;
        Remember();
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

    private void Restore(StoredShip stored)
    {
        ShipEntity ship = shipwright.Launch(stored.Frame, stored.Position, stored.Rotation);
        if (world.Entities.OfType<ShipyardEntity>().FirstOrDefault(shipyard => IsBerthOf(shipyard, ship)) is { } shipyard)
        {
            shipwright.Dock(ship, shipyard);
        }

        List<WorldEntity> parts = [];
        foreach (StoredAttachment part in stored.Parts)
        {
            WorldEntity parent = part.Parent is { } index ? parts[index] : ship;
            parts.Add(shipwright.Install(ship, part.Part, parent, part.OnParent, part.OnShip));
        }

        shipwright.Show(ship);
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
        if (!_isLoading)
        {
            Remember();
            repository.Save(world.Island.Prefab, new StoredShips(
                [.. world.Entities.OfType<ShipEntity>().Select(Store)],
                [.. world.Entities.OfType<ShipPartEntity>().Where(part => part.Attachment is null)
                    .Select(part => new StoredPart(part.Part, part.Position, part.Rotation))]));
        }
    }

    private static StoredShip Store(ShipEntity ship)
    {
        List<ShipPartEntity> parts = ParentsFirst(ship, ship);
        return new StoredShip(ship.Frame, ship.Position, ship.Rotation, [.. parts.Select(part => Store(part, parts))]);
    }

    private static StoredAttachment Store(ShipPartEntity part, List<ShipPartEntity> parts)
    {
        Attachment attachment = part.Attachment!;
        int parent = parts.FindIndex(other => other == attachment.Parent);
        return new StoredAttachment(part.Part, parent < 0 ? null : parent, attachment.OnParent, attachment.OnShip);
    }

    private static List<ShipPartEntity> ParentsFirst(ShipEntity ship, WorldEntity parent) =>
        [.. ship.PartsOn(parent).SelectMany(part => ParentsFirst(ship, part).Prepend(part))];
}
