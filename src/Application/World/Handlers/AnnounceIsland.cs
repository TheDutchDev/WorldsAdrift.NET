using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Islands;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Tells players who already saw an island from afar what turned out to be on it.</summary>
public sealed class AnnounceIsland(WorldStage stage, WorldSessions sessions, IIslandProtocol protocol) : IEventHandler<IslandExplored>
{
    public void Handle(IslandExplored @event)
    {
        stage.Update(@event.Island, protocol.Describe(@event.Island));
        foreach (PlayerSession session in sessions.All)
        {
            stage.Update(session.Player, protocol.DescribeDatabanks(session.Player));
        }
    }
}
