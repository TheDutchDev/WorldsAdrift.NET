using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Persistence;

public sealed class JsonShipRepository(string file, IItemCatalog items, IShipPartCatalog parts) : IShipRepository
{
    /// <summary>The only key in the file.</summary>
    private const string World = "world";

    private readonly JsonFile<FleetRecord> _file = new(file);
    private readonly Lock _gate = new();

    public StoredShips Load()
    {
        lock (_gate)
        {
            return _file.Records.GetValueOrDefault(World)?.ToShips(items, parts) ?? StoredShips.None;
        }
    }

    public void Save(StoredShips ships)
    {
        lock (_gate)
        {
            _file.Records[World] = FleetRecord.From(ships);
            _file.Save();
        }
    }
}
