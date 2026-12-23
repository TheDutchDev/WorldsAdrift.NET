using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Mounted;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Loose things follow the grappling hooks of players, and lifters carry the weight of loose ship parts.</summary>
public sealed class PullLooseThings(GameWorld world, WorldSessions sessions, IHandlingProtocol protocol, IPhysicsEngine physics)
    : IEventHandler<PhysicsDue>
{
    private const float Gravity = 9.81f;

    private readonly HashSet<EntityId> _pulled = [];

    public void Handle(PhysicsDue @event)
    {
        Dictionary<EntityId, Push> pushes = [];
        foreach (RopePull rope in sessions.All.Select(session => protocol.RopeOf(session.Player)).OfType<RopePull>())
        {
            Pull(rope, pushes);
        }

        foreach (IGrouping<WorldEntity, LifterEntity> lifters in world.Entities.OfType<LifterEntity>().GroupBy(lifter => lifter.Mount.Parent))
        {
            Lift(lifters, pushes);
        }

        // What nobody pulls any more has to fall again.
        foreach (EntityId released in _pulled.Except(pushes.Keys))
        {
            physics.Push(released, default);
        }

        foreach ((EntityId load, Push push) in pushes)
        {
            physics.Push(load, push);
        }

        _pulled.Clear();
        _pulled.UnionWith(pushes.Keys);
    }

    private void Pull(RopePull rope, Dictionary<EntityId, Push> pushes)
    {
        if (world.Find(rope.Load) is IPhysicalBody load and not ShipEntity && physics.MotionOf(rope.Load) is { } motion)
        {
            Add(pushes, rope.Load, rope.On(load.Body, motion));
        }
    }

    /// <summary>However many there are, the part never gets lighter than air.</summary>
    private void Lift(IGrouping<WorldEntity, LifterEntity> lifters, Dictionary<EntityId, Push> pushes)
    {
        if (lifters.Key is ShipPartEntity part && physics.MotionOf(part.Id) is not null)
        {
            float lift = MathF.Min(lifters.Count() * LifterEntity.Lift, part.Body.Mass * Gravity);
            Add(pushes, part.Id, new Push(Vector3.UnitY * lift, Vector3.Zero));
        }
    }

    private static void Add(Dictionary<EntityId, Push> pushes, EntityId load, Push push)
    {
        Push present = pushes.GetValueOrDefault(load);
        pushes[load] = new Push(present.Force + push.Force, present.Torque + push.Torque);
    }
}
