namespace WorldsAdrift.Api.Responses.Social;

public sealed record CharacterSearchResponse(bool Success, FoundCharacter? Screenname, string? Desc);
