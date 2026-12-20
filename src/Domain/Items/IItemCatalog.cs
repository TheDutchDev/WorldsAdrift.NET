namespace WorldsAdrift.Domain.Items;

public interface IItemCatalog
{
    IReadOnlyCollection<ItemType> Types { get; }

    ItemType? Find(string id);
}
