using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class FinishCrafting(
    WorldSessions sessions,
    InventoryKeeper keeper,
    ICraftingProtocol crafting,
    WorldStage stage,
    IEventBus events,
    ILogger<FinishCrafting> logger)
    : IEventHandler<CraftingDue>
{
    public void Handle(CraftingDue @event)
    {
        Workbench workbench = @event.Workbench;
        if (sessions.Find(@event.Client) is not { } session || workbench is not { IsCrafting: true, Schematic: { } schematic })
        {
            return;
        }

        IReadOnlyList<ItemStack>? used = workbench.Finish();
        if (used is null)
        {
            logger.LogWarning("{Name} has no space left for {Schematic}.", session.Player.Character.Name, schematic.Title);
        }

        stage.Update(@event.Place, crafting.Describe(workbench), crafting.Finished(schematic));
        if (@event.Place is ShipStationEntity)
        {
            stage.Update(@event.Place, crafting.Emptied());
        }

        keeper.Commit(session);
        if (used is not null && schematic.Product is BulkyProduct product)
        {
            events.Publish(new ProductBuilt(@event.Place, product, schematic.Design, used));
        }
    }
}
