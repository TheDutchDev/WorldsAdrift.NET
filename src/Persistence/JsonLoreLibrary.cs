using System.Text.Json;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Persistence;

/// <summary>Reads the writings from a file on this computer. They belong to the makers of the game, so this project does not contain them.</summary>
public sealed class JsonLoreLibrary(string file) : ILoreLibrary
{
    private static readonly JsonSerializerOptions Format = new(JsonSerializerDefaults.Web);

    private readonly Dictionary<LoreId, LorePiece> _pieces = Read(file).Select(record => record.ToPiece()).ToDictionary(piece => piece.Id);

    public IReadOnlyCollection<LorePiece> Pieces => _pieces.Values;

    public LorePiece? Find(LoreId id) => _pieces.GetValueOrDefault(id);

    private static IReadOnlyList<LoreRecord> Read(string file) => File.Exists(file)
        ? JsonSerializer.Deserialize<IReadOnlyList<LoreRecord>>(File.ReadAllText(file), Format) ?? []
        : [];
}
