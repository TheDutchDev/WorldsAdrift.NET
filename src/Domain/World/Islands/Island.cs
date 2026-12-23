namespace WorldsAdrift.Domain.World.Islands;

/// <summary>What the map tells about an island.</summary>
/// <param name="Id">The name of the game's files about it.</param>
/// <param name="Name">What its maker called it.</param>
/// <param name="Position">Where its middle is.</param>
/// <param name="Tier">The tier of its region.</param>
/// <param name="Culture">Who lived there.</param>
/// <param name="Databanks">How many databanks stand on it.</param>
/// <param name="Metals">The item types of the metals in its rocks, with their quality.</param>
/// <param name="Woods">The item types of the wood of its trees.</param>
public sealed record Island(
    string Id,
    string Name,
    WorldPosition Position,
    int Tier,
    Culture Culture,
    int Databanks,
    IReadOnlyDictionary<string, int> Metals,
    IReadOnlyList<string> Woods)
{
    public bool HasRevivalChamber { get; init; }

    public bool HasTurrets { get; init; }

    /// <summary>Whether this is where new players learn the game.</summary>
    public bool IsHaven { get; init; }

    public Prefab Prefab => new($"{Id}@Island");

    /// <summary>The quality of everything but metal. Nobody wrote down the real values.</summary>
    public int Quality => 2 * Tier;

    /// <summary>What every databank on it teaches.</summary>
    public int KnowledgePerDatabank => Tier switch
    {
        1 => 25,
        2 => 60,
        3 => 70,
        _ => 80,
    };
}
