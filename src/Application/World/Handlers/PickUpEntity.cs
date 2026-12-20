using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class PickUpEntity(InventoryKeeper keeper, WorldStage stage) : IEventHandler<EntityUsed>
{
    public void Handle(EntityUsed @event)
    {
        if (@event.Target is IPickUp pickUp && @event.Session.Player.Inventory.Add(pickUp.Contents))
        {
            keeper.Commit(@event.Session);
            stage.Remove(@event.Target);
        }
    }
}
