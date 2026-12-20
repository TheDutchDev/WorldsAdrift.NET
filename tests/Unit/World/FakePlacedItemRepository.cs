using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Unit.World;

internal sealed class FakePlacedItemRepository : IPlacedItemRepository
{
    public IReadOnlyList<PlacedItem> Saved { get; set; } = [];

    public IReadOnlyList<PlacedItem> Load(Prefab island) => Saved;

    public void Save(Prefab island, IEnumerable<PlacedItem> items) => Saved = [.. items];
}
