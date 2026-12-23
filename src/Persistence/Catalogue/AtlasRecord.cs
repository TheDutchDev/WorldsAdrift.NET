using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Persistence.Catalogue;

internal sealed record AtlasRecord(
    int EdgeLength, IReadOnlyList<WeatherWall> Walls, IReadOnlyList<Region> Regions, IReadOnlyList<Island> Islands);
