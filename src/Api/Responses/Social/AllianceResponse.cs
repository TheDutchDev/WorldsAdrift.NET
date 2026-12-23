namespace WorldsAdrift.Api.Responses.Social;

public sealed record AllianceResponse(
    string Uid,
    string Region,
    string Name,
    string Description,
    string MessageOfTheDay,
    string LeaderCharacterUid,
    NamedCharacter LeaderCharacter,
    long Created,
    long LastUpdated,
    string EmblemUrl,
    int MemberCount);
