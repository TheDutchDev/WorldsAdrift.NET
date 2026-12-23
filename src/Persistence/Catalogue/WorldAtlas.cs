using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Persistence.Catalogue;

/// <summary>The last map of the original world, which its makers gave to the players.</summary>
public sealed class WorldAtlas : IWorldAtlas
{
    private readonly AtlasRecord _record = CatalogueFile.ReadOne<AtlasRecord>("world.json");

    public int EdgeLength => _record.EdgeLength;

    public IReadOnlyList<WeatherWall> Walls => _record.Walls;

    public IReadOnlyList<Region> Regions => _record.Regions;

    public IReadOnlyList<Island> Islands => _record.Islands;
}
