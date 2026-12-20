using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Carries out what a player does at the workbench. Like the inventory, it stays locked until the client gets an answer.</summary>
public sealed class ChangeWorkbench(
    WorldSessions sessions, InventoryKeeper keeper, ICraftingProtocol crafting, WorldStage stage, IWorldEventQueue events)
    : PlayerRequestHandler(PlayerComponents.CraftingRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        PlayerEntity player = session.Player;
        foreach (WorkbenchChange change in crafting.Read(player.Id, update))
        {
            CarryOut(change, session);
            stage.Update(player, crafting.Describe(player.Workbench));
            keeper.Commit(session);
        }
    }

    private void CarryOut(WorkbenchChange change, PlayerSession session)
    {
        Workbench workbench = session.Player.Workbench;
        bool wasCrafting = workbench.IsCrafting;
        change(workbench);
        if (!wasCrafting && workbench is { IsCrafting: true, Schematic: { } schematic })
        {
            stage.Update(session.Player, crafting.Started(schematic));
            events.EnqueueAfter(schematic.TimeToCraft, new CraftingDue(session.Client, session.Player.Id));
        }
    }
}
