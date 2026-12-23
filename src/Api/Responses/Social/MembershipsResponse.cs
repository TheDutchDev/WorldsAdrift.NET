namespace WorldsAdrift.Api.Responses.Social;

public sealed record MembershipsResponse(string Character, NamedCharacter Member, AllianceMemberResponse? Alliance, CrewMemberResponse? Crew);
