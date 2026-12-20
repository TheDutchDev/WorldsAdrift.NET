namespace WorldsAdrift.Domain.Ships;

public interface IShipPartCatalog
{
    IReadOnlyCollection<ShipPartType> Parts { get; }

    ShipPartType? Find(string id);
}
