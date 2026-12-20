using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class HullCatalog : IHullCatalog
{
    public IReadOnlyList<HullDesign> StandardDesigns { get; } =
        [.. CatalogueFile.Read<HullRecord>("hulls.json").Select(record => record.ToDesign())];
}
