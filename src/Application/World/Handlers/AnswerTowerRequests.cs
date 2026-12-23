using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Conquering;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Everyone can look at a tower. Only the alliance that built it can do something with it.</summary>
public sealed class AnswerTowerRequests(
    WorldSessions sessions,
    WorldStage stage,
    ITowerProtocol protocol,
    IClientGateway gateway,
    Radar radar,
    LandRegistry land,
    Herald herald,
    PlacedItems placed)
    : IEventHandler<CommandReceived>
{
    private const int LongestBroadcast = 256;

    public void Handle(CommandReceived @event)
    {
        if (protocol.Read(@event.Command) is { } request
            && sessions.Find(@event.Client) is { } session
            && session.FindEntity(@event.Target) is TowerEntity tower)
        {
            gateway.AnswerCommand(@event.Client, @event.Request, AnswerTo(request, session.Player, tower));
        }
    }

    private ComponentPayload AnswerTo(TowerRequest request, PlayerEntity player, TowerEntity tower) => request.Kind switch
    {
        TowerRequestKind.Rank => protocol.AnswerRank(land.Rank()),
        TowerRequestKind.Scan => protocol.AnswerScan(tower.Obeys(player) ? radar.Scan(tower) : []),
        _ => protocol.Answer(request.Kind, tower.Obeys(player) ? Fulfil(request, player, tower) : "This tower does not belong to your alliance."),
    };

    /// <summary>Returns why it did not work, or null when it did.</summary>
    private string? Fulfil(TowerRequest request, PlayerEntity player, TowerEntity tower)
    {
        switch (request.Kind)
        {
            case TowerRequestKind.Broadcast when string.IsNullOrWhiteSpace(request.Text) || request.Text.Length > LongestBroadcast:
                return "This message cannot be broadcast.";
            case TowerRequestKind.Broadcast:
                herald.Broadcast(tower, player, request.Text);
                return null;
            case TowerRequestKind.Rename when !tower.Rename(request.Text):
                return "The tower cannot have this name.";
            case TowerRequestKind.Schedule when !tower.Schedule(request.Hour):
                return "The vulnerability period cannot be changed.";
            default:
                stage.Update(tower, protocol.Describe(tower));
                placed.Save();
                return null;
        }
    }
}
