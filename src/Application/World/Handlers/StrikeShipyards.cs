using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The lightning from below damages the shipyards on the island.</summary>
public sealed class StrikeShipyards(GameWorld world, DamageControl damage) : IEventHandler<IslandStruck>
{
    /// <summary>In points of health. A guess: without repairs, a shipyard survives nine of them.</summary>
    private const int Damage = 100;

    public void Handle(IslandStruck @event)
    {
        foreach (ShipyardEntity shipyard in world.Entities.OfType<ShipyardEntity>().ToArray())
        {
            if (world.NearestIsland(shipyard.Position) == @event.Island)
            {
                damage.Harm(shipyard, Damage);
            }
        }
    }
}
