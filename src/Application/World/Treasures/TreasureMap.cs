using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Treasures;

/// <summary>Knows where the Marauders buried something: in one place on every island.</summary>
public sealed class TreasureMap(GameWorld world, Random random)
{
    /// <summary>In metres. A guess.</summary>
    private const double CloseEnough = 8;

    /// <summary>The island to which a compass points. A new compass gets one in the same kind of region.</summary>
    public IslandEntity GoalOf(ItemStack compass, WorldPosition position) =>
        world.Islands.FirstOrDefault(island => island.Island.Id == compass.Treasure) ?? Choose(position);

    /// <summary>The exact place is only known once somebody comes near. Until then the middle of the island will do.</summary>
    public WorldPosition PlaceOn(IslandEntity island) => island.Layout?.Treasure?.Position ?? island.Position;

    public bool IsAtTreasure(WorldPosition position, IslandEntity island) =>
        island.Layout?.Treasure is { } spot && (position - spot.Position).Length() <= CloseEnough;

    private IslandEntity Choose(WorldPosition position)
    {
        IslandEntity here = world.NearestIsland(position);
        IslandEntity[] options = [.. world.Islands.Where(island =>
            island != here && !island.Island.IsHaven && island.Island.Tier == here.Island.Tier)];
        return options.Length > 0 ? options[random.Next(options.Length)] : here;
    }
}
