using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Persistence;

public sealed class JsonInventoryRepository(string file, IItemCatalog catalog) : IInventoryRepository
{
    private readonly JsonFile<IReadOnlyList<ItemRecord>> _file = new(file);
    private readonly Lock _gate = new();

    public Inventory? Find(CharacterUid character)
    {
        lock (_gate)
        {
            return _file.Records.TryGetValue(character.Value, out IReadOnlyList<ItemRecord>? items)
                ? new Inventory(InventoryGrid.Personal, items.Select(item => item.ToItem(catalog)).ToList())
                : null;
        }
    }

    public void Save(CharacterUid character, Inventory inventory)
    {
        lock (_gate)
        {
            _file.Records[character.Value] = [.. inventory.Items.Select(ItemRecord.From)];
            _file.Save();
        }
    }

    public void Delete(CharacterUid character)
    {
        lock (_gate)
        {
            if (_file.Records.Remove(character.Value))
            {
                _file.Save();
            }
        }
    }
}
