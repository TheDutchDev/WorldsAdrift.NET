using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class RevivePlayer(WorldSessions sessions, IHealthProtocol protocol, Infirmary infirmary, Ferry ferry)
    : PlayerRequestHandler(PlayerComponents.Revival, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (RevivalRequest request in protocol.ReadRevival(update))
        {
            if (request == RevivalRequest.Arrive)
            {
                ferry.Arrive(session);
            }
            else
            {
                infirmary.Revive(session, isNearby: request == RevivalRequest.ReviveNearby);
            }
        }
    }
}
