using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts what a hit yields into the inventory. Nothing is lost when that is full.</summary>
public sealed class GatherResource(InventoryKeeper keeper, WorldStage stage, IWorldEventQueue queue, ResourceOptions options)
    : IEventHandler<EntityShot>
{
    public void Handle(EntityShot @event)
    {
        if (@event.Target is not ISalvageable { Yield: { } yield } salvageable || !@event.Session.Player.Inventory.Add(yield))
        {
            return;
        }

        keeper.Commit(@event.Session);
        if (salvageable.Salvage())
        {
            return;
        }

        stage.Remove(@event.Target);
        if (salvageable is IRegrowing { Spot: var spot })
        {
            queue.EnqueueAfter(options.DepositRegrowth, new RegrowthDue(spot));
        }
    }
}
