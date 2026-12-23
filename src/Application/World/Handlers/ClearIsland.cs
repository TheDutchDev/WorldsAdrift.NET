using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>An island that is struck from below swallows the loose parts and the wrecks that lie on it.</summary>
public sealed class ClearIsland(GameWorld world, WorldStage stage, WorldSessions sessions, Shipwright shipwright, IEventBus events)
    : IEventHandler<IslandStruck>
{
    public void Handle(IslandStruck @event)
    {
        foreach (ShipPartEntity part in LyingOn<ShipPartEntity>(@event.Island).Where(part => part is { Attachment: null, Carrier: null }))
        {
            stage.Remove(part);
        }

        foreach (ShipEntity ship in LyingOn<ShipEntity>(@event.Island).Where(IsWreck))
        {
            shipwright.Dismantle(ship);
        }

        events.Publish(new ShipsChanged());
    }

    private TEntity[] LyingOn<TEntity>(IslandEntity island) where TEntity : WorldEntity =>
        [.. world.Entities.OfType<TEntity>().Where(entity => world.NearestIsland(entity.Position) == island)];

    private bool IsWreck(ShipEntity ship) =>
        ship is { IsOwned: false, Dock: null, CanFly: false } && !sessions.All.Any(session => ship.Carries(session.Player.Position));
}
