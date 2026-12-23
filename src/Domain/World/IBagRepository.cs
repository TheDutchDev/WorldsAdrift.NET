namespace WorldsAdrift.Domain.World;

/// <summary>Remembers what players lost.</summary>
public interface IBagRepository
{
    IReadOnlyList<StoredBag> Load();

    void Save(IEnumerable<StoredBag> bags);
}
