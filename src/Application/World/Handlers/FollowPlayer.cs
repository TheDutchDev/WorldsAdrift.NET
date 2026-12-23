using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The client decides where its player is, except when a ship carries that player along.</summary>
public sealed class FollowPlayer(WorldSessions sessions, IMovementProtocol protocol)
    : PlayerRequestHandler(PlayerComponents.Movement, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        PlayerEntity player = session.Player;
        if (player.IsTravelling)
        {
            return;
        }

        Movement movement = protocol.ReadMovement(update);
        if (movement.IsOnItsOwn && player is { Footing: not null, Using: null })
        {
            player.LetGo();
        }

        if (player.Footing is null)
        {
            player.MoveTo(movement.Position ?? player.Position, movement.Rotation ?? player.Rotation, TimeSpan.Zero);
        }
    }
}
