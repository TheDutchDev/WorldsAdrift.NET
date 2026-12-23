using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Persistence;

internal sealed record MembershipRequestRecord(
    string Uid, GroupKind Kind, string GroupUid, string Character, string? Inviter, string Message, DateTimeOffset Created)
{
    public static MembershipRequestRecord From(MembershipRequest request) => new(
        request.Uid, request.Kind, request.GroupUid, request.Character.Value, request.Inviter?.Value, request.Message, request.Created);

    public MembershipRequest ToRequest() => new(
        Uid, Kind, GroupUid, new CharacterUid(Character), Inviter is null ? null : new CharacterUid(Inviter), Message, Created);
}
