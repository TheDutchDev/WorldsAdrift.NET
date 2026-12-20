using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Unit.Items;

internal sealed class FakeItemCatalog : IItemCatalog
{
    public IReadOnlyCollection<ItemType> Types { get; } =
        [TestItems.Iron, TestItems.Tin, TestItems.Oak, TestItems.Fuel, TestItems.AtlasShard, TestItems.Filler, TestItems.Torch, TestItems.Box, TestItems.Campfire, TestItems.Shipyard, TestItems.Shirt, TestItems.Jacket];

    public ItemType? Find(string id) => Types.FirstOrDefault(type => type.Id == id);
}
