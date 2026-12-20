using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeShipRepository : IShipRepository
{
    public StoredShips Saved { get; set; } = StoredShips.None;

    public StoredShips Load() => Saved;

    public void Save(StoredShips ships) => Saved = ships;
}
