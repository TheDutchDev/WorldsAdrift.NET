using WorldsAdrift.Api.Responses.Social;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Api;

/// <summary>Describes crews and alliances the way the client reads them.</summary>
public sealed class SocialResponses(CharacterService characters, DeploymentOptions deployment)
{
    private const string AllianceMembership = "alliance_member";
    private const string CrewMembership = "crew_member";

    private static readonly Dictionary<RankPermissions, string> PermissionNames = new()
    {
        [RankPermissions.EditGroup] = "edit_group",
        [RankPermissions.EditMessageOfTheDay] = "edit_message_of_the_day",
        [RankPermissions.LeaderChat] = "leader_chat",
        [RankPermissions.EditRanks] = "edit_ranks",
        [RankPermissions.EditMembers] = "edit_members",
        [RankPermissions.EditOfficerNote] = "edit_officer_note",
        [RankPermissions.ReadOfficerNote] = "read_officer_note",
    };

    public static RankPermissions PermissionsIn(IReadOnlyList<string> names) => PermissionNames
        .Where(permission => names.Contains(permission.Value))
        .Aggregate(RankPermissions.None, (all, permission) => all | permission.Key);

    public AllianceResponse Of(Alliance alliance) => new(
        alliance.Uid,
        deployment.Identifier,
        alliance.Name,
        alliance.Description,
        alliance.MessageOfTheDay,
        alliance.Leader.Value,
        Named(alliance.Leader),
        Time(alliance.Created),
        Time(alliance.Created),
        EmblemUrl: string.Empty,
        alliance.Members.Count);

    /// <param name="alliance">Where the character is a member.</param>
    /// <param name="member">Who it is about.</param>
    /// <param name="reader">Who asks. Not everyone may read the officers' notes.</param>
    public AllianceMemberResponse Of(Alliance alliance, AllianceMember member, CharacterUid reader) => new(
        member.Character.Value,
        alliance.Uid,
        member.RankUid,
        Time(member.Joined),
        Time(member.Joined),
        Named(member.Character),
        member.PublicNote,
        alliance.Allows(reader, RankPermissions.ReadOfficerNote) ? member.OfficerNote : string.Empty);

    public RankResponse Of(Alliance alliance, Rank rank) => new(
        alliance.Uid,
        rank.Uid,
        rank.Name,
        rank.IsEditable,
        rank.Kind == RankKind.Leader ? "leader" : "member",
        AllianceMembership,
        [.. PermissionNames.Where(permission => rank.Allows(permission.Key)).Select(permission => permission.Value)]);

    public CrewResponse Of(Crew crew) => new(
        crew.Uid,
        deployment.Identifier,
        crew.Name,
        $"Crew of {crew.Name}",
        crew.Leader.Value,
        Named(crew.Leader),
        Time(crew.Created),
        Time(crew.Created));

    public CrewMemberResponse Of(Crew crew, CrewMember member) =>
        new(member.Character.Value, crew.Uid, Time(member.Joined), Time(member.Joined), Named(member.Character));

    public MembershipsResponse MembershipsOf(SocialRegister register, CharacterUid character, CharacterUid reader) => new(
        character.Value,
        Named(character),
        register.AllianceOf(character) is { } alliance ? Of(alliance, alliance.MemberOf(character), reader) : null,
        register.CrewOf(character) is { } crew ? Of(crew, crew.Members.First(member => member.Character == character)) : null);

    public MembershipRequestResponse Of(SocialRegister register, MembershipRequest request) => new(
        request.Uid,
        request.GroupUid,
        register.Get<SocialGroup>(request.GroupUid).Name,
        request.Kind == GroupKind.Crew ? CrewMembership : AllianceMembership,
        Named(request.Character),
        request.Inviter is { } inviter ? Named(inviter) : null,
        request.Message,
        Status: "new",
        Time(request.Created),
        Time(request.Created));

    public SocialItems<MembershipRequestResponse> Of(SocialRegister register, IEnumerable<MembershipRequest> requests) =>
        new([.. requests.Select(request => Of(register, request))]);

    private static long Time(DateTimeOffset time) => time.ToUnixTimeMilliseconds();

    private NamedCharacter Named(CharacterUid character) => new(character.Value, characters.NameOf(character) ?? string.Empty);
}
