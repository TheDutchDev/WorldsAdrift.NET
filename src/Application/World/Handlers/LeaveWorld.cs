using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class LeaveWorld(WorldSessions sessions, WorldStage stage, PlayerInventories inventories, ILogger<LeaveWorld> logger)
    : IEventHandler<ClientDisconnected>
{
    public void Handle(ClientDisconnected @event)
    {
        if (!sessions.TryClose(@event.Client, out WorldSession? session))
        {
            return;
        }

        if (session is not PlayerSession { Player: var player })
        {
            logger.LogWarning("The physics program is gone. Nothing falls or flies until it is back.");
            return;
        }

        player.Workbench.Abandon();
        inventories.Save(player);
        if (player.Held is { } held)
        {
            stage.Remove(held);
        }

        stage.Remove(player);
        logger.LogInformation("{Name} left the world.", player.Character.Name);
    }
}
