using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorldsAdrift.Persistence.Catalogue;

/// <summary>Reads the game data that is built into this project.</summary>
internal static class CatalogueFile
{
    private static readonly JsonSerializerOptions Format = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
        IncludeFields = true,
    };

    public static IReadOnlyList<TRecord> Read<TRecord>(string name) => ReadOne<IReadOnlyList<TRecord>>(name);

    public static TContent ReadOne<TContent>(string name) =>
        Find<TContent>(name) ?? throw new FileNotFoundException("The catalogue file is missing.", name);

    private static TContent? Find<TContent>(string name)
    {
        using Stream? file = typeof(CatalogueFile).Assembly.GetManifestResourceStream(typeof(CatalogueFile), name);
        return file is null ? default : JsonSerializer.Deserialize<TContent>(file, Format);
    }
}
