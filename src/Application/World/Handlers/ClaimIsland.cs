using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>An island belongs to the alliance whose tower stands on it.</summary>
public sealed class ClaimIsland(GameWorld world, WorldStage stage, IIslandProtocol protocol)
    : IEventHandler<ItemPlaced>, IEventHandler<EntityRemoved>
{
    public void Handle(ItemPlaced @event)
    {
        if (@event.Item is TowerEntity tower)
        {
            Assign(world.NearestIsland(tower.Position), tower);
        }
    }

    public void Handle(EntityRemoved @event)
    {
        if (world.Islands.FirstOrDefault(island => island.Tower?.Id == @event.Entity) is { } island)
        {
            Assign(island, tower: null);
        }
    }

    private void Assign(IslandEntity island, TowerEntity? tower)
    {
        island.Tower = tower;
        stage.Update(island, protocol.Describe(island));
    }
}
