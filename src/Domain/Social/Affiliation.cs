namespace WorldsAdrift.Domain.Social;

/// <summary>Where a player belongs.</summary>
/// <param name="Crew">Identifies the crew.</param>
/// <param name="CrewLeader">Identifies the character who leads the crew.</param>
/// <param name="Alliance">Identifies the alliance.</param>
/// <param name="AllianceName">What others see below the player's name.</param>
public sealed record Affiliation(string? Crew, string? CrewLeader, string? Alliance, string? AllianceName)
{
    public static Affiliation None { get; } = new(null, null, null, null);

    public bool SharesCrewWith(Affiliation other) => Crew is not null && Crew == other.Crew;

    public bool SharesAllianceWith(Affiliation other) => Alliance is not null && Alliance == other.Alliance;
}
