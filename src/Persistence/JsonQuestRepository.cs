using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Persistence;

public sealed class JsonQuestRepository(string file) : JsonCharacterRecords<QuestLog>(file), IQuestRepository;
