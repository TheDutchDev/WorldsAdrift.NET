using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WorldsAdrift.Api.Responses.Social;
using WorldsAdrift.Application.Social;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Api;

/// <summary>What only crews have.</summary>
public static class CrewEndpoints
{
    public static IEndpointRouteBuilder MapCrews(this IEndpointRouteBuilder routes)
    {
        RouteGroupBuilder group = routes.MapGroup(string.Empty).AddEndpointFilter(SocialAnswer.Wrap);
        group.MapPost("/crews", Create);
        group.MapGet("/crew/{region}/{uid}", Find);
        group.MapDelete("/crew/{region}/{uid}", Disband);
        return routes;
    }

    private static CrewResponse Create(CharacterSession session, SocialService social, SocialResponses responses, TimeProvider clock) =>
        social.Change(register => responses.Of(register.FoundCrew(session.Character, clock.GetUtcNow())));

    private static CrewResponse Find(string region, string uid, CharacterSession session, SocialService social, SocialResponses responses) =>
        social.Read(register => responses.Of(register.Get<Crew>(uid)));

    private static bool Disband(string region, string uid, CharacterSession session, SocialService social) => social.Change(register =>
    {
        register.Disband(session.Character, uid);
        return true;
    });
}
