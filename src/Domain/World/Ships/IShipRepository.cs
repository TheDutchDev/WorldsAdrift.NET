namespace WorldsAdrift.Domain.World.Ships;

public interface IShipRepository
{
    StoredShips Load();

    void Save(StoredShips ships);
}
