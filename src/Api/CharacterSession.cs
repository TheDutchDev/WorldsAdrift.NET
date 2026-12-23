using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Api;

/// <summary>The character behind the client's "CharacterUid" header, which has to belong to the account that is logged in.</summary>
public sealed record CharacterSession(CharacterUid Character)
{
    public static async ValueTask<CharacterSession> BindAsync(HttpContext context, ParameterInfo parameter)
    {
        BossaSession session = await BossaSession.BindAsync(context, parameter);
        CharacterUid character = new(context.Request.Headers["CharacterUid"].ToString());
        CharacterService characters = context.RequestServices.GetRequiredService<CharacterService>();
        return new CharacterSession(characters.Get(session.Account, character).Uid);
    }
}
