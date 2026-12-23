using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class HurtPlayer(WorldSessions sessions, IHealthProtocol protocol, Infirmary infirmary)
    : PlayerRequestHandler(PlayerComponents.Impact, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update) =>
        infirmary.Harm(session, protocol.ReadDamage(update));
}
