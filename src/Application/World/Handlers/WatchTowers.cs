using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Conquering;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Makes towers vulnerable at the time that their alliances chose.</summary>
public sealed class WatchTowers(GameWorld world, WorldStage stage, ITowerProtocol protocol, Herald herald, TimeProvider clock)
    : IEventHandler<SecondPassed>
{
    public void Handle(SecondPassed @event)
    {
        DateTimeOffset now = clock.GetUtcNow();
        foreach (TowerEntity tower in world.Islands.Select(island => island.Tower).OfType<TowerEntity>().Where(tower => tower.Follow(now)))
        {
            stage.Update(tower, protocol.Describe(tower));
            herald.Report(tower, tower.Vulnerability == Vulnerability.Invulnerable ? "is now invulnerable." : "is now vulnerable!");
        }
    }
}
