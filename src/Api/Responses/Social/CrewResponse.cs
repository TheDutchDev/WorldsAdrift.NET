namespace WorldsAdrift.Api.Responses.Social;

public sealed record CrewResponse(
    string Uid,
    string Region,
    string Name,
    string Description,
    string LeaderCharacterUid,
    NamedCharacter LeaderCharacter,
    long Created,
    long LastUpdated);
