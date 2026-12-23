namespace WorldsAdrift.Api.Responses.Social;

public sealed record MembershipRequestResponse(
    string Id,
    string TargetId,
    string TargetName,
    string TargetType,
    NamedCharacter Character,
    NamedCharacter? Inviter,
    string Message,
    string Status,
    long Created,
    long LastUpdated);
