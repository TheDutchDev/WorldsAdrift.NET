using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Social;

/// <summary>An invite that waits for the player, or an application that waits for the alliance.</summary>
/// <param name="Uid">Identifies the request.</param>
/// <param name="Kind">What the group is.</param>
/// <param name="GroupUid">Identifies the group.</param>
/// <param name="Character">Who would join.</param>
/// <param name="Inviter">Who asked the character. Null when the character asked.</param>
/// <param name="Message">What was written with it.</param>
/// <param name="Created">When it was sent.</param>
public sealed record MembershipRequest(
    string Uid, GroupKind Kind, string GroupUid, CharacterUid Character, CharacterUid? Inviter, string Message, DateTimeOffset Created)
{
    public bool IsApplication => Inviter is null;

    /// <summary>Who hears what became of it.</summary>
    public CharacterUid Sender => Inviter ?? Character;
}
