namespace WorldsAdrift.Api.Responses.Social;

public sealed record AllianceMemberResponse(
    string MemberId,
    string TargetId,
    string RankId,
    long Created,
    long LastUpdated,
    NamedCharacter Member,
    string OfficerNote,
    string PrivateOfficerNote);
