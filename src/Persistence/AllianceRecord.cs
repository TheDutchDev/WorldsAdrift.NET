using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Persistence;

internal sealed record AllianceRecord(
    string Uid,
    string Name,
    string Description,
    string MessageOfTheDay,
    string Leader,
    DateTimeOffset Created,
    IReadOnlyList<AllianceMemberRecord> Members,
    IReadOnlyList<Rank> Ranks)
{
    public static AllianceRecord From(Alliance alliance) => new(
        alliance.Uid,
        alliance.Name,
        alliance.Description,
        alliance.MessageOfTheDay,
        alliance.Leader.Value,
        alliance.Created,
        [.. alliance.Members.Select(AllianceMemberRecord.From)],
        [.. alliance.Ranks]);

    public Alliance ToAlliance() => new(Uid, Name, new CharacterUid(Leader), Created, Members.Select(member => member.ToMember()), Ranks)
    {
        Description = Description,
        MessageOfTheDay = MessageOfTheDay,
    };
}
