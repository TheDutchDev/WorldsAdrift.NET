using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Persistence;

public sealed class JsonPlacedItemRepository(string file, IItemCatalog catalog) : IPlacedItemRepository
{
    /// <summary>The only key in the file.</summary>
    private const string World = "world";

    private readonly JsonFile<IReadOnlyList<PlacedItemRecord>> _file = new(file);
    private readonly Lock _gate = new();

    public IReadOnlyList<PlacedItem> Load()
    {
        lock (_gate)
        {
            return [.. (_file.Records.GetValueOrDefault(World) ?? []).Select(record => record.ToPlacedItem(catalog))];
        }
    }

    public void Save(IEnumerable<PlacedItem> items)
    {
        lock (_gate)
        {
            _file.Records[World] = [.. items.Select(PlacedItemRecord.From)];
            _file.Save();
        }
    }
}
