using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class ItemCatalog : IItemCatalog
{
    private readonly Dictionary<string, ItemType> _types =
        CatalogueFile.Read<ItemType>("items.json").ToDictionary(type => type.Id, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<ItemType> Types => _types.Values;

    public ItemType? Find(string id) => _types.GetValueOrDefault(id);
}
