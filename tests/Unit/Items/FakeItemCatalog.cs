using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Unit.Items;

internal sealed class FakeItemCatalog : IItemCatalog
{
    public IReadOnlyCollection<ItemType> Types { get; init; } =
        [TestItems.Iron, TestItems.Tin, TestItems.Oak, TestItems.Fuel, TestItems.AtlasShard, TestItems.Filler, TestItems.Torch, TestItems.Box, TestItems.Campfire, TestItems.Shipyard, TestItems.Shirt, TestItems.Jacket, TestItems.PlantFiber, TestItems.Berries, TestItems.Schematic, TestItems.EngineCipher, TestItems.Lore];

    public ItemType? Find(string id) => Types.FirstOrDefault(type => type.Id == id);
}
