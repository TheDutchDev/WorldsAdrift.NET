using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Unit.World;

internal sealed class FakePlacedItemRepository : IPlacedItemRepository
{
    public IReadOnlyList<PlacedItem> Saved { get; set; } = [];

    public IReadOnlyList<PlacedItem> Load() => Saved;

    public void Save(IEnumerable<PlacedItem> items) => Saved = [.. items];
}
