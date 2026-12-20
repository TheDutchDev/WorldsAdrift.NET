using System.Net;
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
    private const string PhysicsEngine = "UnityWorker";

    public static IEndpointRouteBuilder MapWorld(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/login", LogIn);
        return routes;
    }

    private static IResult LogIn(
        WorldLoginRequest request, HttpContext http, ISessionStore sessions, CharacterService characters, IWorldGate gate)
    {
        if (request.LinkProtocol != SupportedProtocol || !byte.TryParse(request.MultiplexLevel, out byte streamCount) || streamCount == 0)
        {
            return new UnchunkedJson<Refusal>(new Refusal($"Start the game with the {SupportedProtocol} link protocol."), StatusCodes.Status400BadRequest);
        }

        if (request.Engine == PhysicsEngine)
        {
            return IsLocal(http.Connection) ? Admit(gate.OpenForPhysics(streamCount)) : throw new UnknownSessionException();
        }

        WorldLoginMetadata? metadata = JsonSerializer.Deserialize<WorldLoginMetadata>(request.MetaData, JsonSerializerOptions.Web);
        AccountId account = sessions.Find(metadata?.BossaNetGameClientToken) ?? throw new UnknownSessionException();
        Character character = characters.Get(account, new CharacterUid(metadata?.CharacterUid ?? string.Empty));
        return Admit(gate.Open(character, streamCount));
    }

    private static UnchunkedJson<WorldLoginResponse> Admit(WorldEntrance entrance) =>
        new(new WorldLoginResponse(new ConnectionDetails(entrance.Host, entrance.Host, entrance.Port)));

    /// <summary>The physics program decides how everything moves and has no account, so only this computer may run it.</summary>
    private static bool IsLocal(ConnectionInfo connection) =>
        connection.RemoteIpAddress is not { } address || IPAddress.IsLoopback(address);
}
