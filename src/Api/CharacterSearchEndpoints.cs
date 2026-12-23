using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using WorldsAdrift.Api.Responses.Social;
using WorldsAdrift.Application.Characters;

namespace WorldsAdrift.Api;

public static class CharacterSearchEndpoints
{
    /// <summary>The client escapes the whole path, slashes included.</summary>
    private const string EscapedPrefix = "screenname%2Ffind%2F";

    public static IEndpointRouteBuilder MapCharacterSearch(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/screenname/find/{name}", Find);
        routes.MapGet($"/{{search:regex(^{EscapedPrefix})}}", FindEscaped);
        return routes;
    }

    private static CharacterSearchResponse FindEscaped(string search, CharacterSession session, CharacterService characters) =>
        Find(search[EscapedPrefix.Length..], session, characters);

    private static CharacterSearchResponse Find(string name, CharacterSession session, CharacterService characters) =>
        characters.FindByName(name) is { } character && characters.NameOf(character) is { } exact
            ? new CharacterSearchResponse(Success: true, new FoundCharacter(exact, exact, character.Value, Validated: true), Desc: null)
            : new CharacterSearchResponse(Success: false, Screenname: null, $"There is no player called {name}.");
}
