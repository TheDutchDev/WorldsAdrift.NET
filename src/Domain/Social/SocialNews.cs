using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Social;

/// <param name="Kind">What happened.</param>
/// <param name="Group">Which crew or alliance it is about.</param>
/// <param name="Recipients">Who hears about it.</param>
public sealed record SocialNews(NewsKind Kind, SocialGroup Group, IReadOnlyList<CharacterUid> Recipients)
{
    /// <summary>The invite or application it is about.</summary>
    public MembershipRequest? Request { get; init; }

    /// <summary>Who does not belong to it any more.</summary>
    public CharacterUid? Removed { get; init; }
}
