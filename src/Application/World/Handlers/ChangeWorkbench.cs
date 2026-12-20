using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Carries out what a player does at a workbench. Like the inventory, it stays locked until the client gets an answer.</summary>
public sealed class ChangeWorkbench(
    WorldSessions sessions, InventoryKeeper keeper, ICraftingProtocol crafting, WorldStage stage, IWorldEventQueue events)
    : PlayerRequestHandler(PlayerComponents.CraftingRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        PlayerEntity player = session.Player;
        player.CraftingPlace = crafting.ReadPlace(update) ?? player.CraftingPlace;
        foreach (WorkbenchRequest request in crafting.Read(player, update))
        {
            WorldEntity place = PlaceOf(player, request);
            if (place is IWorkplace { Workbench: { } workbench })
            {
                CarryOut(request.Change, workbench, place, session);
                stage.Update(place, crafting.Describe(workbench));
                keeper.Commit(session);
            }
        }
    }

    /// <summary>Anything but the station in use means the crafting function of the gauntlet.</summary>
    private static WorldEntity PlaceOf(PlayerEntity player, WorkbenchRequest request) =>
        player.Using is { } station && station.Id == (request.Place ?? player.CraftingPlace) ? station : player;

    private void CarryOut(WorkbenchChange change, Workbench workbench, WorldEntity place, PlayerSession session)
    {
        bool wasCrafting = workbench.IsCrafting;
        change(workbench);
        if (!wasCrafting && workbench is { IsCrafting: true, Schematic: { } schematic })
        {
            stage.Update(place, crafting.Started(schematic));
            events.EnqueueAfter(schematic.TimeToCraft, new CraftingDue(session.Client, place, workbench));
        }
    }
}
