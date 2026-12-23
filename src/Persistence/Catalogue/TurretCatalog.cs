using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class TurretCatalog : ITurretCatalog
{
    public IReadOnlyList<TurretType> All { get; } = CatalogueFile.Read<TurretType>("turrets.json");
}
