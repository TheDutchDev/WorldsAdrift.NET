using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WorldsAdrift.Api.Requests;
using WorldsAdrift.Api.Responses;
using WorldsAdrift.Application.Accounts;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Api;

public static class CharacterEndpoints
{
    public static IEndpointRouteBuilder MapCharacters(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/characterList/{build}/{platform}/{appId}", List);
        routes.MapPost("/reserveCharacterSlot/{build}/{platform}/{appId}", ReserveSlot);
        routes.MapPost("/player/reserveName", ReserveName);
        routes.MapPost("/character/{build}/{platform}/{appId}/{uid}", Save);
        routes.MapDelete("/character/{build}/{platform}/{appId}/{uid}", Delete);
        routes.MapGet("/authorizeCharacter", Authorise);
        return routes;
    }

    private static CharacterListResponse List(BossaSession session, CharacterService characters) =>
        CharacterListResponse.From(characters.GetRoster(session.Account));

    private static CharacterListResponse ReserveSlot(BossaSession session, CharacterService characters) =>
        CharacterListResponse.From(characters.ReserveSlot(session.Account));

    private static CharacterListResponse ReserveName(BossaSession session, ReserveNameRequest request, CharacterService characters) =>
        CharacterListResponse.From(characters.ReserveName(session.Account, new CharacterUid(request.CharacterUid), request.ScreenName ?? string.Empty));

    private static CharacterListResponse Save(BossaSession session, string uid, ClientCharacter character, CharacterService characters) =>
        CharacterListResponse.From(characters.Save(session.Account, new CharacterUid(uid), character.ToDetails()));

    private static CharacterListResponse Delete(BossaSession session, string uid, CharacterService characters) =>
        CharacterListResponse.From(characters.Delete(session.Account, new CharacterUid(uid)));

    private static CharacterTokenResponse Authorise(
        BossaSession session, [FromHeader(Name = "characterUid")] string uid, CharacterService characters, ISessionStore sessions)
    {
        _ = characters.Get(session.Account, new CharacterUid(uid));
        return new CharacterTokenResponse(Success: true, sessions.Open(session.Account));
    }
}
