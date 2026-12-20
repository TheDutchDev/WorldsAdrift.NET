using WorldsAdrift.Application.Characters;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Api.Responses;

public sealed record CharacterListResponse(
    IReadOnlyList<ClientCharacter> CharacterList,
    int UnlockedSlots,
    bool HasMainCharacter,
    bool HavenFinished)
{
    public static CharacterListResponse From(CharacterRoster roster) => new(
        [.. roster.Characters.Select(ClientCharacter.From)],
        roster.UnlockedSlots,
        roster.HasMainCharacter,
        HavenFinished: false);
}
