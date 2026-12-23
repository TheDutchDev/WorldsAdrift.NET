namespace WorldsAdrift.Api.Responses.Social;

public sealed record CrewMemberResponse(string MemberId, string TargetId, long Created, long LastUpdated, NamedCharacter Member);
