using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WorldsAdrift.Api.Requests.Social;
using WorldsAdrift.Api.Responses.Social;
using WorldsAdrift.Application.Social;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Api;

/// <summary>What only alliances have.</summary>
public static class AllianceEndpoints
{
    public static IEndpointRouteBuilder MapAlliances(this IEndpointRouteBuilder routes)
    {
        RouteGroupBuilder group = routes.MapGroup(string.Empty).AddEndpointFilter(SocialAnswer.Wrap);
        group.MapPost("/alliance", Create);
        group.MapGet("/alliances/{region}", List);
        group.MapGet("/alliance/search/{region}", Search);
        group.MapPost("/alliance/{region}/batch", FindMany);
        group.MapGet("/alliance/find/{region}/{character}", FindFor);
        group.MapGet("/alliance/{region}/{uid}", Find);
        group.MapPatch("/alliance/{region}/{uid}", Describe);
        group.MapDelete("/alliance/{region}/{uid}", Disband);
        group.MapGet("/ranks/{uid}", ListRanks);
        group.MapPost("/rank", AddRank);
        group.MapPut("/rank/{uid}", ChangeRank);
        group.MapDelete("/rank/{uid}", RemoveRank);
        return routes;
    }

    private static AllianceResponse Create(
        CharacterSession session, CreateAllianceRequest request, SocialService social, SocialResponses responses, TimeProvider clock) =>
        social.Change(register => responses.Of(register.FoundAlliance(
            session.Character,
            request.Name ?? string.Empty,
            request.Description ?? string.Empty,
            request.MessageOfTheDay ?? string.Empty,
            clock.GetUtcNow())));

    private static SocialItems<AllianceResponse> List(string region, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Read(register => new SocialItems<AllianceResponse>([.. register.Alliances.Select(responses.Of)]));

    private static IReadOnlyList<string> Search(string region, string term, CharacterSession session, SocialService social) =>
        social.Read(register => register.Alliances
            .Where(alliance => alliance.Name.Contains(term.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(alliance => alliance.Uid)
            .ToList());

    private static IReadOnlyList<AllianceResponse> FindMany(
        string region, AllianceBatchRequest request, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Read(register => register.Alliances.Where(alliance => request.Batch.Contains(alliance.Uid)).Select(responses.Of).ToList());

    private static AllianceResponse FindFor(
        string region, string character, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Read(register => register.AllianceOf(new CharacterUid(character)) is { } alliance
            ? responses.Of(alliance)
            : throw new SocialRefusedException(SocialRefusal.UnknownGroup));

    private static AllianceResponse Find(string region, string uid, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Read(register => responses.Of(register.Get<Alliance>(uid)));

    private static AllianceResponse Describe(
        string region, string uid, DescribeAllianceRequest request, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Change(register =>
        {
            Alliance alliance = register.Get<Alliance>(uid);
            alliance.Describe(session.Character, request.Description ?? alliance.Description, request.MessageOfTheDay ?? alliance.MessageOfTheDay);
            register.AnnounceChange(alliance, session.Character);
            return responses.Of(alliance);
        });

    private static bool Disband(string region, string uid, CharacterSession session, SocialService social) => social.Change(register =>
    {
        register.Disband(session.Character, uid);
        return true;
    });

    private static IReadOnlyList<RankResponse> ListRanks(string uid, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Read(register =>
        {
            Alliance alliance = register.Get<Alliance>(uid);
            return alliance.Ranks.Select(rank => responses.Of(alliance, rank)).ToList();
        });

    private static RankResponse AddRank(RankRequest request, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Change(register =>
        {
            Alliance alliance = register.Get<Alliance>(request.Target);
            return responses.Of(alliance, alliance.AddRank(session.Character, request.Name, SocialResponses.PermissionsIn(request.Permissions)));
        });

    private static RankResponse ChangeRank(
        string uid, RankRequest request, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Change(register =>
        {
            Alliance alliance = register.AllianceWithRank(uid);
            Rank rank = alliance.ChangeRank(session.Character, uid, request.Name, SocialResponses.PermissionsIn(request.Permissions));
            register.AnnounceChange(alliance, session.Character);
            return responses.Of(alliance, rank);
        });

    private static bool RemoveRank(string uid, CharacterSession session, SocialService social) => social.Change(register =>
    {
        Alliance alliance = register.AllianceWithRank(uid);
        alliance.RemoveRank(session.Character, uid);
        register.AnnounceChange(alliance, session.Character);
        return true;
    });
}
