using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

public sealed class WorldOptions
{
    public string IslandPrefab { get; init; } = "949069116@Island";

    /// <summary>The default is two metres above the ground at the centre of the default island.</summary>
    public WorldPosition SpawnPoint { get; init; } = new(0, -29, 0);

    /// <summary>What a new character carries: item type ids with amounts.</summary>
    public IReadOnlyDictionary<string, int> StartingItems { get; init; } = new Dictionary<string, int>();

    /// <summary>What a databank teaches. In the first region of the original world, with its hundreds of islands, this was 25.</summary>
    public int KnowledgePerDatabank { get; init; } = 25;

    public TimeSpan HeartbeatInterval { get; init; } = TimeSpan.FromSeconds(10);

    /// <summary>How long a player has to stand still before leaving.</summary>
    public TimeSpan LogoutCountdown { get; init; } = TimeSpan.FromSeconds(5);
}
