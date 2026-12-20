using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WorldsAdrift.Api.Requests;
using WorldsAdrift.Api.Responses;
using WorldsAdrift.Application.Accounts;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Api;

public static class WorldEndpoints
{
    private const string SupportedProtocol = "Tcp";

    public static IEndpointRouteBuilder MapWorld(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/login", LogIn);
        return routes;
    }

    private static IResult LogIn(
        WorldLoginRequest request, ISessionStore sessions, CharacterService characters, IWorldGate gate)
    {
        if (request.LinkProtocol != SupportedProtocol || !byte.TryParse(request.MultiplexLevel, out byte streamCount) || streamCount == 0)
        {
            return new UnchunkedJson<Refusal>(new Refusal($"Start the game with the {SupportedProtocol} link protocol."), StatusCodes.Status400BadRequest);
        }

        WorldLoginMetadata? metadata = JsonSerializer.Deserialize<WorldLoginMetadata>(request.MetaData, JsonSerializerOptions.Web);
        AccountId account = sessions.Find(metadata?.BossaNetGameClientToken) ?? throw new UnknownSessionException();
        Character character = characters.Get(account, new CharacterUid(metadata?.CharacterUid ?? string.Empty));
        WorldEntrance entrance = gate.Open(character, streamCount);
        return new UnchunkedJson<WorldLoginResponse>(
            new WorldLoginResponse(new ConnectionDetails(entrance.Host, entrance.Host, entrance.Port)));
    }
}
