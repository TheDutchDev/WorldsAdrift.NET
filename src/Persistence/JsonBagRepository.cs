using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Persistence;

public sealed class JsonBagRepository(string file, ItemReader items) : IBagRepository
{
    /// <summary>The only key in the file.</summary>
    private const string World = "world";

    private readonly JsonFile<IReadOnlyList<BagRecord>> _file = new(file);
    private readonly Lock _gate = new();

    public IReadOnlyList<StoredBag> Load()
    {
        lock (_gate)
        {
            return [.. (_file.Records.GetValueOrDefault(World) ?? []).Select(record => record.ToBag(items))];
        }
    }

    public void Save(IEnumerable<StoredBag> bags)
    {
        lock (_gate)
        {
            _file.Records[World] = [.. bags.Select(BagRecord.From)];
            _file.Save();
        }
    }
}
