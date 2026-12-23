using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeBagRepository : IBagRepository
{
    public IReadOnlyList<StoredBag> Saved { get; set; } = [];

    public IReadOnlyList<StoredBag> Load() => Saved;

    public void Save(IEnumerable<StoredBag> bags) => Saved = [.. bags];
}
