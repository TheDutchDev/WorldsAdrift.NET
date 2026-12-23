using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

public sealed class WorldOptions
{
    /// <summary>The id of the island where new characters begin, or null for the one that was made for that.</summary>
    public string? StartingIsland { get; init; }

    /// <summary>What a new character carries: item type ids with amounts. In the original, that was nothing.</summary>
    public IReadOnlyDictionary<string, int> StartingItems { get; init; } = new Dictionary<string, int>();

    /// <summary>How many times as much databanks teach as in the original.</summary>
    public int KnowledgeMultiplier { get; init; } = 1;

    /// <summary>Where players can fight each other.</summary>
    public WarRules WarRules { get; init; } = WarRules.Everywhere;

    public TimeSpan HeartbeatInterval { get; init; } = TimeSpan.FromSeconds(10);

    /// <summary>How long a player has to stand still before leaving.</summary>
    public TimeSpan LogoutCountdown { get; init; } = TimeSpan.FromSeconds(5);
}
