namespace WorldsAdrift.Domain.World.Placed;

/// <summary>Remembers what players put down on an island.</summary>
public interface IPlacedItemRepository
{
    IReadOnlyList<PlacedItem> Load(Prefab island);

    void Save(Prefab island, IEnumerable<PlacedItem> items);
}
