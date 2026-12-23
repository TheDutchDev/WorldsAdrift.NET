namespace WorldsAdrift.Domain.World.Resources;

public interface ITreeCatalog
{
    IReadOnlyCollection<TreeSpecies> All { get; }

    TreeSpecies Get(string id);
}
