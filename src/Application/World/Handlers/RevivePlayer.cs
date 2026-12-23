using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class RevivePlayer(
    WorldSessions sessions,
    WorldStage stage,
    IHealthProtocol protocol,
    Resurrection resurrection,
    Ferry ferry,
    Revivers revivers,
    IReviverProtocol reviverProtocol)
    : PlayerRequestHandler(PlayerComponents.Revival, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (RevivalRequest request in protocol.ReadRevival(update))
        {
            Handle(session, request);
        }
    }

    private void Handle(PlayerSession session, RevivalRequest request)
    {
        switch (request)
        {
            case RevivalRequest.ReviveNearby:
                resurrection.ReviveNearby(session);
                break;
            case RevivalRequest.ReviveElsewhere:
                resurrection.ReviveElsewhere(session);
                break;
            case RevivalRequest.ReviveAboard:
                resurrection.ReviveAboard(session);
                break;
            case RevivalRequest.AskForReviver:
                stage.Update(session.Player, reviverProtocol.Answer(session.Player, revivers.Of(session.Player.Character.Uid)));
                break;
            case RevivalRequest.Arrive:
                ferry.Arrive(session);
                break;
        }
    }
}
