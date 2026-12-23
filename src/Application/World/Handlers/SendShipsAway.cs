using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>A ship leaves the world together with the last of its owners, unless it is docked.</summary>
public sealed class SendShipsAway(WorldSessions sessions, WorldStage stage, Revivers revivers, Fleet fleet, IWorldEventQueue queue)
    : IEventHandler<ClientDisconnected>, IEventHandler<ShipDepartureDue>
{
    private static readonly TimeSpan Delay = TimeSpan.FromMinutes(3);

    public void Handle(ClientDisconnected @event)
    {
        if (sessions.Find(@event.Client) is { } session && revivers.ShipOf(session.Player.Character.Uid) is { } ship)
        {
            queue.EnqueueAfter(Delay, new ShipDepartureDue(ship));
        }
    }

    public void Handle(ShipDepartureDue @event)
    {
        ShipEntity ship = @event.Ship;
        if (!stage.Contains(ship) || ship.Dock is not null || sessions.All.Any(session => ship.IsOwnedBy(session.Player.Character.Uid)))
        {
            return;
        }

        if (sessions.All.Any(session => ship.Carries(session.Player.Position)))
        {
            queue.EnqueueAfter(Delay, @event);
        }
        else
        {
            fleet.SendAway(ship);
        }
    }
}
