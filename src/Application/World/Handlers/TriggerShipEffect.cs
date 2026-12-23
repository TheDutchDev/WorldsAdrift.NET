using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets a ship do something special for a while. The one who asks for it pays with an item.</summary>
public abstract class TriggerShipEffect(InventoryKeeper keeper, WorldStage stage, IWorldEventQueue queue, TimeProvider clock)
    : IEventHandler<EntityUsed>, IEventHandler<ShipEffectEnded>
{
    /// <summary>The id of the item that is used up.</summary>
    protected abstract string Price { get; }

    protected abstract bool IsTrigger(ShipPartEntity part, Purpose purpose);

    protected abstract ShipEffect EffectOn(ShipEntity ship);

    protected abstract IReadOnlyList<ComponentPayload> Describe(ShipEntity ship);

    public void Handle(EntityUsed @event)
    {
        Inventory inventory = @event.Session.Player.Inventory;
        if (@event.Target is not ShipPartEntity { Condition.IsWorking: true, Attachment.Ship: { } ship } part
            || !IsTrigger(part, @event.Purpose)
            || inventory.Items.FirstOrDefault(item => item.Stack.Type.Id == Price) is not { } payment
            || !EffectOn(ship).Begin(clock.GetUtcNow()))
        {
            return;
        }

        inventory.Take(payment.Id, 1);
        keeper.Commit(@event.Session);
        stage.Update(ship, Describe(ship));
        queue.EnqueueAfter(EffectOn(ship).Duration, new ShipEffectEnded(ship, EffectOn(ship)));
    }

    public void Handle(ShipEffectEnded @event)
    {
        if (@event.Effect != EffectOn(@event.Ship))
        {
            return;
        }

        @event.Effect.End();
        if (stage.Contains(@event.Ship))
        {
            stage.Update(@event.Ship, Describe(@event.Ship));
        }
    }
}
