using System.Text.Json;

namespace WorldsAdrift.Persistence;

/// <summary>Records by key in one JSON file. Suited to a local server with a handful of players.</summary>
internal sealed class JsonFile<TRecord>
{
    private static readonly JsonSerializerOptions Format = new() { WriteIndented = true };

    private readonly string _path;

    public JsonFile(string path)
    {
        _path = Path.GetFullPath(path);
        Records = File.Exists(_path) ? JsonSerializer.Deserialize<Dictionary<string, TRecord>>(File.ReadAllText(_path)) ?? [] : [];
    }

    public Dictionary<string, TRecord> Records { get; }

    /// <summary>Replaces the file in one step, so a crash never leaves half a file.</summary>
    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        string temporary = _path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(Records, Format));
        File.Move(temporary, _path, overwrite: true);
    }
}
