namespace WorldsAdrift.Domain.World.Creatures;

public interface ISpeciesCatalog
{
    IReadOnlyList<Species> All { get; }
}
