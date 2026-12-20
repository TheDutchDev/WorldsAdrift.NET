using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Tells clients where flying ships are going. They draw the path in between themselves.</summary>
public sealed class ShowFlight(GameWorld world, WorldStage stage, IPhysicsEngine physics, IFlightProtocol protocol)
    : IEventHandler<PhysicsDue>
{
    /// <summary>The client ignores positions that follow each other faster than this.</summary>
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(240);

    private readonly HashSet<EntityId> _flying = [];
    private TimeSpan _elapsed;

    public void Handle(PhysicsDue @event)
    {
        _elapsed += @event.Elapsed;
        if (_elapsed < Interval)
        {
            return;
        }

        _elapsed = TimeSpan.Zero;
        foreach (ShipEntity ship in world.Entities.OfType<ShipEntity>())
        {
            if (physics.MotionOf(ship.Id) is { } motion)
            {
                _flying.Add(ship.Id);
                Show(ship, motion, @event.Moment);
            }
            else if (_flying.Remove(ship.Id))
            {
                Show(ship, BodyMotion.Still(ship.Position, ship.Rotation), @event.Moment);
            }
        }
    }

    private void Show(ShipEntity ship, BodyMotion motion, DateTimeOffset moment)
    {
        stage.Update(ship, protocol.DescribeMotion(ship, motion, moment));
        foreach (ShipPartEntity part in ship.Parts)
        {
            stage.Update(part, protocol.DescribeWork(part));
        }
    }
}
