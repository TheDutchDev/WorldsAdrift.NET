using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Flying;

/// <summary>Lets ships go and makes them stay where they are.</summary>
public sealed class Harbour(
    GameWorld world, WorldStage stage, IPhysicsEngine physics, Shipwright shipwright, IShipProtocol protocol, IEventBus events)
{
    /// <summary>The shipyard to which a ship without a pilot goes by itself.</summary>
    public ShipyardEntity? FindFreeShipyard(ShipEntity ship) =>
        world.Entities.OfType<ShipyardEntity>().FirstOrDefault(shipyard => shipyard.DockedShip is null && shipyard.Reaches(ship.Position));

    /// <summary>Lets a ship fly. A docked ship that is too heavy for its cores stays where it is.</summary>
    public void Release(ShipEntity ship)
    {
        if (physics.MotionOf(ship.Id) is not null || (ship.Dock is not null && !ship.CanFly))
        {
            return;
        }

        if (ship.Dock is not null)
        {
            shipwright.Undock(ship);
        }

        events.Publish(new CameLoose(ship.Id, ship.Body, BodyMotion.Still(ship.Position, ship.Rotation)));
        events.Publish(new ShipsChanged());
    }

    /// <summary>Keeps a ship where it is until someone steers it again.</summary>
    public void Rest(ShipEntity ship)
    {
        events.Publish(new ObstacleChanged(ship, ship.Body));
        events.Publish(new ShipsChanged());
    }

    public void Moor(ShipEntity ship, ShipyardEntity shipyard)
    {
        ship.MoveTo(shipyard.BerthOf(ship.Frame.Hull, ship.Heading), ship.Heading, TimeSpan.Zero);
        shipwright.Dock(ship, shipyard);
        stage.Update(ship, protocol.Describe(ship));
        Rest(ship);
    }
}
