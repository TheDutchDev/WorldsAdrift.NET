namespace WorldsAdrift.Api.Requests.Social;

public sealed record RankRequest(string Target, string Name, IReadOnlyList<string> Permissions);
