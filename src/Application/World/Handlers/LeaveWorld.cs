using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class LeaveWorld(
    WorldSessions sessions,
    WorldStage stage,
    GameWorld world,
    Occupancy occupancy,
    LiftTool liftTool,
    IShipyardProtocol shipyards,
    PlayerInventories inventories,
    IWhereaboutsRepository whereabouts,
    ILogger<LeaveWorld> logger)
    : IEventHandler<ClientDisconnected>
{
    public void Handle(ClientDisconnected @event)
    {
        if (!sessions.TryClose(@event.Client, out PlayerSession? session))
        {
            return;
        }

        PlayerEntity player = session.Player;
        occupancy.End(session);
        liftTool.Release(player);
        foreach (StationEntity station in world.Entities.OfType<StationEntity>().Where(station => station.Crafter == player))
        {
            station.Workbench?.Abandon();
        }

        foreach (ShipyardEntity shipyard in world.Entities.OfType<ShipyardEntity>())
        {
            shipyard.Dismiss(player);
            stage.Update(shipyard, shipyards.Describe(shipyard));
        }

        player.Workbench.Abandon();
        inventories.Save(player);
        whereabouts.Save(player.Character.Uid, player.Whereabouts);
        if (player.Held is { } held)
        {
            stage.Remove(held);
        }

        stage.Remove(player);
        logger.LogInformation("{Name} left the world.", player.Character.Name);
    }
}
