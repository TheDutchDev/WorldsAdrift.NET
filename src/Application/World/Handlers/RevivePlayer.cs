using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class RevivePlayer(WorldSessions sessions, IHealthProtocol protocol, Infirmary infirmary)
    : PlayerRequestHandler(PlayerComponents.Revival, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (RevivalRequest request in protocol.ReadRevival(update))
        {
            if (request == RevivalRequest.Revive)
            {
                infirmary.Revive(session);
            }
            else
            {
                infirmary.Welcome(session);
            }
        }
    }
}
