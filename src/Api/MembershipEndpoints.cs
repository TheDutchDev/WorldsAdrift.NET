using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WorldsAdrift.Api.Requests.Social;
using WorldsAdrift.Api.Responses.Social;
using WorldsAdrift.Application.Social;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Api;

/// <summary>Who belongs to which crew or alliance, and who wants to.</summary>
public static class MembershipEndpoints
{
    public static IEndpointRouteBuilder MapMemberships(this IEndpointRouteBuilder routes)
    {
        RouteGroupBuilder group = routes.MapGroup("/memberships").AddEndpointFilter(SocialAnswer.Wrap);
        group.MapGet("/character/{character}", Of);
        group.MapPatch("/character/{character}/{uid}", Change);
        group.MapGet("/alliance/{uid}", ListAlliance);
        group.MapGet("/crew/{uid}", ListCrew);
        group.MapDelete("/alliance/{uid}/{character}", Remove);
        group.MapDelete("/crew/{uid}/{character}", Remove);
        group.MapGet("/invites/character/{character}", ListRequestsOf);
        group.MapGet("/invites/alliance/{uid}", ListRequestsFor);
        group.MapGet("/invites/crew/{uid}", ListRequestsFor);
        group.MapPost("/invite", Invite);
        group.MapPost("/join", Join);
        group.MapPut("/invite/accept/{uid}/{character}/{region}", Accept);
        group.MapPut("/invite/reject/{uid}/{character}", Reject);
        group.MapPut("/invite/cancel/{uid}/{character}/{region}", Cancel);
        return routes;
    }

    private static MembershipsResponse Of(string character, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Read(register => responses.MembershipsOf(register, new CharacterUid(character), session.Character));

    private static AllianceMemberResponse Change(
        string character, string uid, ChangeMemberRequest request, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Change(register =>
        {
            Alliance alliance = register.Get<Alliance>(uid);
            AllianceMember member = Apply(request, alliance, new CharacterUid(character), session.Character);
            register.AnnounceChange(alliance, session.Character);
            return responses.Of(alliance, member, session.Character);
        });

    private static AllianceMember Apply(ChangeMemberRequest request, Alliance alliance, CharacterUid character, CharacterUid by) => request switch
    {
        { RankUid: { } rank } => alliance.Promote(by, character, rank),
        { PublicOfficerNote: { } note } => alliance.NotePublicly(by, character, note),
        { PrivateOfficerNote: { } note } => alliance.NoteForOfficers(by, character, note),
        _ => alliance.MemberOf(character),
    };

    private static SocialItems<AllianceMemberResponse> ListAlliance(
        string uid, CharacterSession session, SocialService social, SocialResponses responses) => social.Read(register =>
    {
        Alliance alliance = register.Get<Alliance>(uid);
        return new SocialItems<AllianceMemberResponse>([.. alliance.Members.Select(member => responses.Of(alliance, member, session.Character))]);
    });

    private static IReadOnlyList<CrewMemberResponse> ListCrew(
        string uid, CharacterSession session, SocialService social, SocialResponses responses) => social.Read(register =>
    {
        Crew crew = register.Get<Crew>(uid);
        return crew.Members.Select(member => responses.Of(crew, member)).ToList();
    });

    private static bool Remove(string uid, string character, CharacterSession session, SocialService social) => social.Change(register =>
    {
        register.Remove(session.Character, uid, new CharacterUid(character));
        return true;
    });

    private static SocialItems<MembershipRequestResponse> ListRequestsOf(
        string character, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Read(register => responses.Of(register, register.RequestsFor(new CharacterUid(character))));

    private static SocialItems<MembershipRequestResponse> ListRequestsFor(
        string uid, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Read(register => responses.Of(register, register.RequestsFor(register.Get<SocialGroup>(uid))));

    private static MembershipRequestResponse Invite(
        JoinRequest request, CharacterSession session, SocialService social, SocialResponses responses, TimeProvider clock) =>
        social.Change(register => responses.Of(register, register.Invite(
            session.Character, request.TargetId, new CharacterUid(request.Character), request.Message ?? string.Empty, clock.GetUtcNow())));

    private static MembershipRequestResponse Join(
        JoinRequest request, CharacterSession session, SocialService social, SocialResponses responses, TimeProvider clock) =>
        social.Change(register => responses.Of(register, register.Apply(
            session.Character, request.TargetId, request.Message ?? string.Empty, clock.GetUtcNow())));

    private static bool Accept(string uid, string character, string region, CharacterSession session, SocialService social, TimeProvider clock) =>
        social.Change(register =>
        {
            register.Accept(session.Character, uid, clock.GetUtcNow());
            return true;
        });

    private static bool Reject(string uid, string character, CharacterSession session, SocialService social) => social.Change(register =>
    {
        register.Reject(session.Character, uid);
        return true;
    });

    private static bool Cancel(string uid, string character, string region, CharacterSession session, SocialService social) =>
        social.Change(register =>
        {
            register.Cancel(session.Character, uid);
            return true;
        });
}
