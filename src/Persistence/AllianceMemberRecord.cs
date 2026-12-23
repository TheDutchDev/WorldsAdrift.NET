using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Persistence;

internal sealed record AllianceMemberRecord(string Character, DateTimeOffset Joined, string RankUid, string PublicNote, string OfficerNote)
{
    public static AllianceMemberRecord From(AllianceMember member) =>
        new(member.Character.Value, member.Joined, member.RankUid, member.PublicNote, member.OfficerNote);

    public AllianceMember ToMember() => new(new CharacterUid(Character), Joined, RankUid) { PublicNote = PublicNote, OfficerNote = OfficerNote };
}
