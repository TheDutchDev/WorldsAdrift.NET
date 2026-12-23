using System.Numerics;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>What a player walks into rolls or slides away. A ship is too big for that.</summary>
public sealed class ShoveLooseThings(WorldSessions sessions, IHandlingProtocol protocol, IPhysicsEngine physics)
    : PlayerRequestHandler(PlayerComponents.Shoving, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (Shove shove in protocol.ReadShoves(update))
        {
            if (session.FindEntity(shove.Target) is IPhysicalBody load and not ShipEntity && physics.MotionOf(shove.Target) is { } motion)
            {
                Vector3 impulse = shove.On(load.Body, motion);
                physics.Kick(shove.Target, impulse, motion.Position + Vector3.Transform(shove.Contact, motion.Rotation));
            }
        }
    }
}
