using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts what a hit yields into the inventory. Nothing is lost when that is full.</summary>
public sealed class GatherResource(
    InventoryKeeper keeper,
    IItemCatalog items,
    WorldStage stage,
    ILodgingProtocol lodging,
    IEventBus events,
    IslandRenewal renewal)
    : IEventHandler<EntityShot>
{
    public void Handle(EntityShot @event)
    {
        if (@event.Target is not ISalvageable { Yield: { } yield } salvageable || !@event.Session.Player.Inventory.Add(yield))
        {
            return;
        }

        foreach (ByProduct extra in salvageable.ByProducts)
        {
            if (items.Find(extra.Item) is { } type)
            {
                @event.Session.Player.Inventory.Add(new ItemStack(type, extra.Amount));
            }
        }

        keeper.Commit(@event.Session);
        bool wasLodged = salvageable is ILodged { IsLodged: true };
        if (!salvageable.Salvage())
        {
            Clear(@event);
        }
        else if (wasLodged && salvageable is ILodged { IsLodged: false } loose)
        {
            Release(@event.Target, loose);
        }
    }

    private void Release(WorldEntity entity, ILodged loose)
    {
        stage.Update(entity, lodging.Describe(loose));
        events.Publish(new CameLoose(entity.Id, loose.Body, BodyMotion.Still(entity.Position, entity.Rotation)));
    }

    private void Clear(EntityShot @event)
    {
        stage.Remove(@event.Target);
        if (@event.Target is IRegrowing regrowing)
        {
            renewal.Await(@event.Target.Position, new RegrowthDue(regrowing));
        }
    }
}
