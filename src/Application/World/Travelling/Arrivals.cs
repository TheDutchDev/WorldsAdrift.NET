using System.Numerics;
using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Travelling;

/// <summary>Decides where players appear.</summary>
public sealed class Arrivals(GameWorld world, IslandExplorer explorer, IPhysicsEngine physics, Random random)
{
    private const int FirstTier = 1;

    /// <summary>How far below a player there has to be something to stand on, in metres.</summary>
    private static readonly Vector3 DeepestStep = new(0, -30, 0);

    /// <summary>Where a player enters the world. Without ground under the old place, that is where the dead come back.</summary>
    public WorldPosition Resume(Whereabouts? last)
    {
        if (last is null)
        {
            return Explored(world.StartingIsland).Arrival;
        }

        explorer.ExploreAround(last.Position);
        bool isSafe = physics.IsBlocked(last.Position + Vector3.UnitY, last.Position + DeepestStep);
        return isSafe ? last.Position : Near(last.Position, last.HasLeftHaven).Arrival;
    }

    /// <summary>The nearest island where a player can be revived.</summary>
    public IslandEntity Near(WorldPosition position, bool hasLeftHaven) =>
        Explored(hasLeftHaven ? ByDistance(position).FirstOrDefault() ?? world.StartingIsland : world.StartingIsland);

    /// <summary>Some other island in the same region, if there is one where a player can be revived.</summary>
    public IslandEntity Far(WorldPosition position, bool hasLeftHaven)
    {
        IslandEntity[] candidates =
            [.. ByDistance(position).Skip(1).Where(island => world.RegionOf(island.Position) == world.RegionOf(position))];
        return hasLeftHaven && candidates.Length > 0 ? Explored(Any(candidates)) : Near(position, hasLeftHaven);
    }

    /// <summary>Where players begin after the island for new players.</summary>
    public IslandEntity Beyond() => ByDistance(world.StartingIsland.Position)
        .Where(island => island.Island.Tier == FirstTier)
        .ToArray() is { Length: > 0 } islands ? Explored(Any(islands)) : Explored(world.StartingIsland);

    private IEnumerable<IslandEntity> ByDistance(WorldPosition position) => world.Islands
        .Where(island => island.Island.HasRevivalChamber)
        .OrderBy(island => position.HorizontalDistanceTo(island.Position));

    private IslandEntity Any(IslandEntity[] islands) => random.GetItems(islands, 1)[0];

    private IslandEntity Explored(IslandEntity island)
    {
        explorer.Explore(island);
        return island;
    }
}
