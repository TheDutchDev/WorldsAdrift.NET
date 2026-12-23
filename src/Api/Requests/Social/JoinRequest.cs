namespace WorldsAdrift.Api.Requests.Social;

/// <summary>An invite or an application.</summary>
/// <param name="TargetId">The crew or alliance.</param>
/// <param name="Character">Who would join it.</param>
/// <param name="Message">What the player wrote with it.</param>
public sealed record JoinRequest(string TargetId, string Character, string? Message);
