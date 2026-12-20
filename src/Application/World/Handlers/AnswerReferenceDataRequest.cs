using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The client only loads its inventory after it received this answer.</summary>
public sealed class AnswerReferenceDataRequest(WorldSessions sessions, IReferenceData referenceData, IClientGateway gateway)
    : PlayerRequestHandler(PlayerComponents.ReferenceDataRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update) =>
        gateway.UpdateComponent(session.Client, session.Player.Id, referenceData.Answer);
}
