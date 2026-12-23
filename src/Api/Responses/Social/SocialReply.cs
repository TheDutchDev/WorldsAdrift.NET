namespace WorldsAdrift.Api.Responses.Social;

public sealed record SocialReply(bool Success)
{
    public object? Data { get; init; }

    /// <summary>The client looks up the text for it.</summary>
    public string? ErrorCode { get; init; }
}
