using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Persistence.Catalogue;

internal sealed record AtlasRecord(int EdgeLength, IReadOnlyList<Region> Regions, IReadOnlyList<Island> Islands);
