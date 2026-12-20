namespace WorldsAdrift.Domain.World.Ships;

public interface IShipRepository
{
    StoredShips Load(Prefab island);

    void Save(Prefab island, StoredShips ships);
}
