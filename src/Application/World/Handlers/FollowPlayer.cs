using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The client decides where its player is.</summary>
public sealed class FollowPlayer(WorldSessions sessions, IMovementProtocol protocol)
    : PlayerRequestHandler(PlayerComponents.Movement, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        PlayerEntity player = session.Player;
        if (!player.IsComingBack)
        {
            Movement movement = protocol.ReadMovement(update);
            player.MoveTo(movement.Position ?? player.Position, movement.Rotation ?? player.Rotation, TimeSpan.Zero);
        }
    }
}
