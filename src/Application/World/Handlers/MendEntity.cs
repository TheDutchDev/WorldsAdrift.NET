using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Repairs something a little, with one piece of what its casing is made of. For a tower or a shipyard, any metal will do.</summary>
public sealed class MendEntity(DamageControl damage, InventoryKeeper keeper) : IEventHandler<EntityMended>
{
    /// <summary>How often a player has to do it for something that is almost destroyed. A guess.</summary>
    private const int Steps = 20;

    public void Handle(EntityMended @event)
    {
        string? material = @event.Target switch
        {
            ShipEntity ship => ship.Frame.Materials.FirstOrDefault()?.Type.Id,
            ShipPartEntity part => part.Part.Materials.FirstOrDefault()?.Type.Id,
            TowerEntity or ShipyardEntity => ItemType.Metal,
            _ => null,
        };
        if (@event.Target.Condition is not { Damage: > 0 } condition || material is null)
        {
            return;
        }

        Inventory inventory = @event.Session.Player.Inventory;
        if (inventory.Items.FirstOrDefault(item => item.Stack.Type.CountsAs(material)) is { } supply)
        {
            inventory.Take(supply.Id, 1);
            keeper.Commit(@event.Session);
            damage.Mend(@event.Target, Math.Max(1, condition.Most / Steps));
        }
    }
}
