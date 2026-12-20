using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Persistence;

public sealed class JsonShipRepository(string file, IItemCatalog items, IShipPartCatalog parts) : IShipRepository
{
    private readonly JsonFile<FleetRecord> _file = new(file);
    private readonly Lock _gate = new();

    public StoredShips Load(Prefab island)
    {
        lock (_gate)
        {
            return _file.Records.GetValueOrDefault(island.Name)?.ToShips(items, parts) ?? StoredShips.None;
        }
    }

    public void Save(Prefab island, StoredShips ships)
    {
        lock (_gate)
        {
            _file.Records[island.Name] = FleetRecord.From(ships);
            _file.Save();
        }
    }
}
