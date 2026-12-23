using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts fuel from the player's inventory in a generator until it is full.</summary>
public sealed class RefuelGenerator(
    InventoryKeeper keeper, WorldStage stage, IShipProtocol ships, IFlightProtocol flight, IEventBus events)
    : IEventHandler<EntityUsed>
{
    public void Handle(EntityUsed @event)
    {
        Inventory inventory = @event.Session.Player.Inventory;
        if (@event is not { Purpose: Purpose.Operate, Target: GeneratorEntity generator } || !Fill(generator, inventory))
        {
            return;
        }

        keeper.Commit(@event.Session);
        events.Publish(new ShipsChanged());
        if (generator.Attachment is { Ship: { } ship })
        {
            stage.Update(ship, ships.Describe(ship));
            foreach (ShipPartEntity part in ship.Parts)
            {
                stage.Update(part, flight.DescribeWork(part));
            }
        }
    }

    private static bool Fill(GeneratorEntity generator, Inventory inventory)
    {
        bool isFilled = false;
        foreach (Item item in inventory.Items.Where(item => item.Stack.Type.Category == ItemType.Fuel).ToArray())
        {
            int amount = Math.Min(item.Stack.Amount, generator.Room);
            if (amount > 0 && inventory.Take(item.Id, amount) is { } taken)
            {
                generator.Fuel += taken.Amount;
                isFilled = true;
            }
        }

        return isFilled;
    }
}
