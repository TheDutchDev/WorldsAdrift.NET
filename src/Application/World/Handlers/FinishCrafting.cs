using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class FinishCrafting(
    WorldSessions sessions, InventoryKeeper keeper, ICraftingProtocol crafting, WorldStage stage, ILogger<FinishCrafting> logger)
    : IEventHandler<CraftingDue>
{
    public void Handle(CraftingDue @event)
    {
        if (sessions.FindPlayer(@event.Client) is not { } session
            || session.Player.Id != @event.Player
            || session.Player.Workbench is not { IsCrafting: true, Schematic: { } schematic } workbench)
        {
            return;
        }

        PlayerEntity player = session.Player;
        if (!workbench.Finish())
        {
            logger.LogWarning("{Name} has no space left for {Schematic}.", player.Character.Name, schematic.Title);
        }

        stage.Update(player, crafting.Describe(workbench), crafting.Finished(schematic));
        keeper.Commit(session);
    }
}
