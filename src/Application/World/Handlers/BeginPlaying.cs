using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>
/// The client builds its screens as soon as the player is active. When that happens before the client has put the player
/// together, those screens stay broken.
/// </summary>
public sealed class BeginPlaying(WorldSessions sessions, ILoadingProtocol protocol, WorldStage stage)
    : PlayerRequestHandler(PlayerComponents.LoadingResponse, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        if (!session.Player.IsActive && protocol.ReadIsLoaded(update))
        {
            session.Player.IsActive = true;
            stage.Update(session.Player, protocol.Begin());
        }
    }
}
