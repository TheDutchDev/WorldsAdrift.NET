namespace WorldsAdrift.Api.Responses.Social;

public sealed record RankResponse(
    string Target, string Uid, string Name, bool Editable, string RankType, string MembershipType, IReadOnlyList<string> Permissions);
