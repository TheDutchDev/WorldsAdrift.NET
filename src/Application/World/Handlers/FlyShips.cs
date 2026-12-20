using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Application.World.Weather;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Moves the ships that are not docked. A ship without a pilot goes to a shipyard near it.</summary>
public sealed class FlyShips(GameWorld world, WorldSessions sessions, IPhysicsEngine physics, IWeather weather, Harbour harbour)
    : IEventHandler<PhysicsDue>
{
    /// <summary>Within this distance in metres, a ship is in its berth.</summary>
    private const float BerthSize = 0.2f;

    public void Handle(PhysicsDue @event)
    {
        bool isDeserted = !sessions.All.Any();
        foreach (ShipEntity ship in world.Entities.OfType<ShipEntity>().ToArray())
        {
            if (physics.MotionOf(ship.Id) is not { } motion)
            {
                continue;
            }

            // Otherwise a ship could fly away for ever while nobody is there.
            if (isDeserted)
            {
                harbour.Rest(ship);
            }
            else
            {
                Fly(ship, motion, (float)@event.Elapsed.TotalSeconds);
            }
        }
    }

    private void Fly(ShipEntity ship, BodyMotion motion, float seconds)
    {
        if (ship.IsLeftAlone && harbour.FindFreeShipyard(ship) is { } shipyard)
        {
            Approach(ship, motion, shipyard);
        }
        else if (ship.IsLeftAlone && motion.IsStill)
        {
            harbour.Rest(ship);
        }
        else
        {
            physics.Push(ship.Id, ship.Fly(motion, weather.WindAt(ship.Position), seconds));
        }
    }

    private void Approach(ShipEntity ship, BodyMotion motion, ShipyardEntity shipyard)
    {
        WorldPosition berth = shipyard.BerthOf(ship.Frame.Hull, ship.Heading);
        if ((berth - motion.Position).Length() < BerthSize)
        {
            harbour.Moor(ship, shipyard);
        }
        else
        {
            physics.Push(ship.Id, ship.Glide(motion, berth));
        }
    }
}
