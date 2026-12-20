using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Persistence;

public sealed class JsonPlacedItemRepository(string file, IItemCatalog catalog) : IPlacedItemRepository
{
    private readonly JsonFile<IReadOnlyList<PlacedItemRecord>> _file = new(file);
    private readonly Lock _gate = new();

    public IReadOnlyList<PlacedItem> Load(Prefab island)
    {
        lock (_gate)
        {
            return [.. (_file.Records.GetValueOrDefault(island.Name) ?? []).Select(record => record.ToPlacedItem(catalog))];
        }
    }

    public void Save(Prefab island, IEnumerable<PlacedItem> items)
    {
        lock (_gate)
        {
            _file.Records[island.Name] = [.. items.Select(PlacedItemRecord.From)];
            _file.Save();
        }
    }
}
