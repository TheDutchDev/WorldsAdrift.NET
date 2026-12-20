using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Islands;

/// <summary>Gives islands their ground and everything on it when the first player or ship comes near.</summary>
public sealed class IslandExplorer(
    GameWorld world, IIslandTerrain terrain, IIslandLayouts layouts, IPhysicsEngine physics, IEventBus events)
    : IEventHandler<WorldStarted>, IEventHandler<SecondPassed>
{
    /// <summary>In metres. Further than players can see anything that stands on an island.</summary>
    private const float Reach = 1500;

    /// <summary>The island where players begin has to be there before the first of them.</summary>
    public void Handle(WorldStarted @event)
    {
        Explore(world.StartingIsland);
        ExploreAroundTravellers();
    }

    public void Handle(SecondPassed @event) => ExploreAroundTravellers();

    public void ExploreAround(WorldPosition position)
    {
        foreach (IslandEntity island in world.Islands.Where(island => position.HorizontalDistanceTo(island.Position) < Reach))
        {
            Explore(island);
        }
    }

    public void Explore(IslandEntity island)
    {
        if (island.Layout is null)
        {
            IslandSurface surface = terrain.SurfaceOf(island.Prefab);
            physics.AddGround(surface.Corners, island.Position);
            island.Explore(layouts.For(island.Island, surface));
            events.Publish(new IslandExplored(island, island.Layout!));
        }
    }

    private void ExploreAroundTravellers()
    {
        IEnumerable<WorldEntity> travellers =
            world.Entities.Where(entity => entity is PlayerEntity or ShipEntity or ShipPartEntity { Attachment: null });
        foreach (WorldEntity traveller in travellers.ToList())
        {
            ExploreAround(traveller.Position);
        }
    }
}
