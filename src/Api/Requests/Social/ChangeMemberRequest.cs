namespace WorldsAdrift.Api.Requests.Social;

/// <summary>The client sends one of these at a time.</summary>
public sealed record ChangeMemberRequest(string? RankUid, string? PublicOfficerNote, string? PrivateOfficerNote);
