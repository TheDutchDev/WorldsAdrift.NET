using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets lightning strike the explored islands from below now and then. Only time in which someone plays counts.</summary>
public sealed class BrewUnderstorms(
    GameWorld world, WorldSessions sessions, WorldStage stage, IIslandProtocol protocol, ResourceOptions options, Random random, IEventBus events)
    : IEventHandler<IslandExplored>, IEventHandler<SecondPassed>
{
    public void Handle(IslandExplored @event) => @event.Island.Storm = new Understorm(NextCalm());

    public void Handle(SecondPassed @event)
    {
        if (sessions.All.Count == 0)
        {
            return;
        }

        foreach (IslandEntity island in world.Islands)
        {
            if (island.Storm is { } storm)
            {
                Advance(island, storm, @event.Elapsed);
            }
        }
    }

    /// <summary>Clients count down by themselves. Once a minute they get the exact time.</summary>
    private void Advance(IslandEntity island, Understorm storm, TimeSpan elapsed)
    {
        (bool, int) before = MomentOf(storm);
        bool hasEnded = storm.Advance(elapsed, NextCalm());
        if (MomentOf(storm) != before)
        {
            stage.Update(island, protocol.DescribeStorm(storm));
        }

        if (hasEnded)
        {
            events.Publish(new IslandStruck(island));
        }
    }

    private static (bool IsRaging, int Minutes) MomentOf(Understorm storm) => (storm.IsRaging, (int)storm.UntilStart.TotalMinutes);

    private TimeSpan NextCalm() => options.ShortestCalm + ((options.LongestCalm - options.ShortestCalm) * random.NextDouble());
}
