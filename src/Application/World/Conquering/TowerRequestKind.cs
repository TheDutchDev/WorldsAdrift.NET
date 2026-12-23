namespace WorldsAdrift.Application.World.Conquering;

/// <summary>What a player can ask a tower.</summary>
public enum TowerRequestKind
{
    /// <summary>What is around it.</summary>
    Scan,

    /// <summary>Which alliances have how many islands.</summary>
    Rank,

    Rename,
    Schedule,
    Broadcast,
}
