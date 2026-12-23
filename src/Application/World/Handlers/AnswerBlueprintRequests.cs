using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class AnswerBlueprintRequests(WorldSessions sessions, WorldStage stage, DraftingOffice office, IBlueprintProtocol protocol)
    : PlayerRequestHandler(PlayerComponents.BlueprintRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        string? problem = null;
        foreach (BlueprintRequest request in protocol.Read(update))
        {
            problem = request(office, session) ?? problem;
        }

        stage.Update(session.Player, protocol.Answer(office.NamesFor(session.Player.Character.Uid), problem));
    }
}
