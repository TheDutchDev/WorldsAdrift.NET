using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Persistence;

internal sealed record SocialRecord(
    IReadOnlyList<CrewRecord> Crews, IReadOnlyList<AllianceRecord> Alliances, IReadOnlyList<MembershipRequestRecord> Requests)
{
    public static SocialRecord From(SocialRegister register) => new(
        [.. register.Crews.Select(CrewRecord.From)],
        [.. register.Alliances.Select(AllianceRecord.From)],
        [.. register.Requests.Select(MembershipRequestRecord.From)]);

    public SocialRegister ToRegister() => new(
        [.. Crews.Select(crew => crew.ToCrew()), .. Alliances.Select(alliance => alliance.ToAlliance())],
        Requests.Select(request => request.ToRequest()));
}
