using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Takes a bare frame apart and returns what it is made of.</summary>
public sealed class ReclaimShip(Shipwright shipwright, InventoryKeeper keeper) : IEventHandler<ShipReclaimed>
{
    public void Handle(ShipReclaimed @event)
    {
        if (@event.Shipyard is ShipyardEntity { DockedShip: { IsBare: true } ship } shipyard && shipyard.IsMember(@event.Session.Player))
        {
            foreach (ItemStack material in ship.Frame.Materials.Concat(ship.Parts.SelectMany(part => part.Part.Materials)))
            {
                @event.Session.Player.Inventory.Add(material);
            }

            shipwright.Dismantle(ship);
            keeper.Commit(@event.Session);
        }
    }
}
