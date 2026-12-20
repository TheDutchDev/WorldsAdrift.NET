using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Persistence.Catalogue;

/// <summary>Island prefabs are called "id@Island", and their layouts "id.json".</summary>
public sealed class IslandLayouts : IIslandLayouts
{
    public IslandLayout For(Prefab island) =>
        CatalogueFile.Find<IslandLayout>($"Islands.{island.Name.Split('@')[0]}.json") ?? IslandLayout.Empty;
}
