using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Conquering;

/// <summary>Knows which alliance has which island.</summary>
public sealed class LandRegistry(GameWorld world, TimeProvider clock)
{
    /// <summary>Returns null when the player cannot build a tower there.</summary>
    public Claim? Stake(PlayerEntity player, WorldPosition place) =>
        player.Affiliation is { Alliance: { } alliance, AllianceName: { } name }
        && world.NearestIsland(place) is { IsContested: true, Tower: null }
            ? new Claim(alliance, name, clock.GetUtcNow())
            : null;

    /// <summary>How many islands every alliance has.</summary>
    public IReadOnlyDictionary<string, int> Rank() => world.Islands
        .Select(island => island.Tower)
        .OfType<TowerEntity>()
        .Where(tower => tower.Condition.IsWorking)
        .GroupBy(tower => tower.Claim.AllianceName)
        .ToDictionary(towers => towers.Key, towers => towers.Count());
}
