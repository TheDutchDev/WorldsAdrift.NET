using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using WorldsAdrift.Api.Requests;
using WorldsAdrift.Api.Responses;
using WorldsAdrift.Application.Accounts;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Api;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccounts(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/authenticate", Authenticate);
        return routes;
    }

    private static AuthenticateResponse Authenticate(AuthenticateRequest request, ISessionStore sessions, CharacterService characters)
    {
        AccountId account = new(request.SteamCredential.UserKey);
        return new AuthenticateResponse(
            Success: true,
            Token: sessions.Open(account),
            PlayerId: account.Value,
            BossaId: account.Value,
            ScreenName: characters.GetRoster(account).MainCharacterName ?? string.Empty);
    }
}
