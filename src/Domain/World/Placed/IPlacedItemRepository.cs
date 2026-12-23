namespace WorldsAdrift.Domain.World.Placed;

/// <summary>Remembers what players put down.</summary>
public interface IPlacedItemRepository
{
    IReadOnlyList<PlacedItem> Load();

    void Save(IEnumerable<PlacedItem> items);
}
