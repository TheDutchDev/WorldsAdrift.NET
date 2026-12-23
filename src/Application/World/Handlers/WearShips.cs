using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Sand wears down everything on a ship. In a wind rift, only open sails suffer.</summary>
public sealed class WearShips(GameWorld world, Sky sky, DamageControl damage) : IEventHandler<SecondPassed>
{
    /// <summary>In points of health every second. Both are guesses.</summary>
    private const float SandDamage = 3;
    private const float WindDamage = 6;

    public void Handle(SecondPassed @event)
    {
        foreach (ShipEntity ship in world.Entities.OfType<ShipEntity>().Where(ship => ship.Dock is null).ToArray())
        {
            if (sky.SquallAt(ship.Position) is { } squall)
            {
                Wear(ship, squall);
            }
        }
    }

    private void Wear(ShipEntity ship, Squall squall)
    {
        (IEnumerable<WorldEntity> exposed, float strength) = squall.Wall.Kind switch
        {
            WallKind.SandStorm => (ship.Parts.Append<WorldEntity>(ship), SandDamage),
            WallKind.WindRift => (ship.Parts.Where(part => part is SailEntity { IsUnfurled: true }), WindDamage),
            _ => ([], 0),
        };
        int harm = (int)MathF.Round(strength * squall.Intensity);
        foreach (WorldEntity entity in exposed.ToArray())
        {
            damage.Harm(entity, harm);
        }
    }
}
