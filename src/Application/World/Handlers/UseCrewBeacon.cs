using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Socialising;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Takes a player to the revival chamber nearest to the leader of the crew. Everything the player carries stays behind.</summary>
public sealed class UseCrewBeacon(
    WorldSessions sessions,
    WorldStage stage,
    ISocialProtocol protocol,
    CrewBeacon beacon,
    Occupancy occupancy,
    Arrivals arrivals,
    Ferry ferry,
    Bags bags,
    Revivers revivers,
    IClientGateway gateway)
    : IEventHandler<CommandReceived>
{
    public void Handle(CommandReceived @event)
    {
        if (sessions.Find(@event.Client) is not { } session || !protocol.IsBeaconRequest(@event.Command))
        {
            return;
        }

        gateway.AnswerCommand(@event.Client, @event.Request, protocol.ConfirmBeacon());
        PlayerEntity player = session.Player;
        if (!CanTravel(player)
            || LeaderOf(player) is not { } leader
            || leader == player
            || !CanTravel(leader)
            || !beacon.TryUse(player.Character.Uid))
        {
            return;
        }

        player.LastBeacon = beacon.LastUseBy(player.Character.Uid);
        stage.Update(player, protocol.DescribeBeacon(player));
        occupancy.End(session);
        bags.Drop(session, withBelt: true);
        revivers.Release(player.Character.Uid);
        ferry.Take(session, arrivals.Near(leader.Position, leader.HasLeftHaven));
    }

    private static bool CanTravel(PlayerEntity player) => player is { HasLeftHaven: true, Health.IsAlive: true, IsTravelling: false };

    private PlayerEntity? LeaderOf(PlayerEntity player) => sessions.All
        .Select(session => session.Player)
        .FirstOrDefault(other => player.Affiliation.SharesCrewWith(other.Affiliation) && other.Character.Uid.Value == player.Affiliation.CrewLeader);
}
