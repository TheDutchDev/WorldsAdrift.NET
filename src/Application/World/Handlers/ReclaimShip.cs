using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets a bare frame dissolve and returns what it is made of. Meanwhile nothing can be put on it or taken off.</summary>
public sealed class ReclaimShip(
    Shipwright shipwright, InventoryKeeper keeper, GameWorld world, WorldStage stage, IShipProtocol protocol, WorldSessions sessions, IWorldEventQueue queue)
    : IEventHandler<ShipReclaimed>, IEventHandler<FrameDissolved>
{
    public void Handle(ShipReclaimed @event)
    {
        if (@event.Shipyard is ShipyardEntity { DockedShip: { IsBare: true, IsDissolving: false } ship } shipyard && shipyard.IsMember(@event.Session.Player))
        {
            Change(ship, isDissolving: true);
            queue.EnqueueAfter(ShipEntity.TimeToDissolve, new FrameDissolved(@event.Session, ship));
        }
    }

    public void Handle(FrameDissolved @event)
    {
        ShipEntity ship = @event.Ship;
        if (world.Find(ship.Id) != ship)
        {
            return;
        }

        if (ship.Dock is null || !sessions.All.Contains(@event.Session))
        {
            Change(ship, isDissolving: false);
            return;
        }

        foreach (ItemStack material in ship.Frame.Materials.Concat(ship.Parts.SelectMany(part => part.Part.Materials)))
        {
            @event.Session.Player.Inventory.Add(Dye.Strip(material));
        }

        shipwright.Dismantle(ship);
        keeper.Commit(@event.Session);
    }

    private void Change(ShipEntity ship, bool isDissolving)
    {
        ship.IsDissolving = isDissolving;
        stage.Update(ship, protocol.DescribeDissolving(ship));
    }
}
