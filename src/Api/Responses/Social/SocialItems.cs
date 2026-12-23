namespace WorldsAdrift.Api.Responses.Social;

public sealed record SocialItems<TItem>(IReadOnlyList<TItem> Items);
