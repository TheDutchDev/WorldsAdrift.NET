using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Social;

public sealed record AllianceMember(CharacterUid Character, DateTimeOffset Joined, string RankUid)
{
    /// <summary>Everyone in the alliance can read it.</summary>
    public string PublicNote { get; init; } = string.Empty;

    /// <summary>Only for who may read officer notes.</summary>
    public string OfficerNote { get; init; } = string.Empty;
}
