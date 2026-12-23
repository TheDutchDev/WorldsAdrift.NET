namespace WorldsAdrift.Domain.World.Turrets;

public interface ITurretCatalog
{
    IReadOnlyList<TurretType> All { get; }
}
