using WorldsAdrift.Application.World.Questing;

namespace WorldsAdrift.Persistence;

public sealed class JsonNoteRepository(string file) : JsonCharacterRecords<IReadOnlyDictionary<string, string>>(file), INoteRepository;
