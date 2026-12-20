using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeInventoryRepository : IInventoryRepository
{
    public Dictionary<CharacterUid, IReadOnlyList<Item>> Saved { get; } = [];

    public Inventory? Find(CharacterUid character) =>
        Saved.TryGetValue(character, out IReadOnlyList<Item>? items) ? new Inventory(InventoryGrid.Personal, items) : null;

    public void Save(CharacterUid character, Inventory inventory) => Saved[character] = [.. inventory.Items];

    public void Delete(CharacterUid character) => Saved.Remove(character);
}
