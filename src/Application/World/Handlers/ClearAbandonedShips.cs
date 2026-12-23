using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Removes ships that belong to nobody and that nobody uses. Only time in which someone plays counts.</summary>
public sealed class ClearAbandonedShips(GameWorld world, WorldSessions sessions, Shipwright shipwright) : IEventHandler<SecondPassed>
{
    private static readonly TimeSpan LongestNeglect = TimeSpan.FromHours(48);

    public void Handle(SecondPassed @event)
    {
        if (sessions.All.Count == 0)
        {
            return;
        }

        foreach (ShipEntity ship in world.Entities.OfType<ShipEntity>().ToArray())
        {
            bool isWanted = ship.IsOwned || ship.Dock is not null || sessions.All.Any(session => ship.Carries(session.Player.Position));
            ship.Neglect = isWanted ? TimeSpan.Zero : ship.Neglect + @event.Elapsed;
            if (ship.Neglect > LongestNeglect)
            {
                shipwright.Dismantle(ship);
            }
        }
    }
}
