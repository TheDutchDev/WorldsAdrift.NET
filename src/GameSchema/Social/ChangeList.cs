namespace WorldsAdrift.GameSchema.Social;

/// <summary>What a social message is about.</summary>
internal sealed record ChangeList(
    string TargetUid,
    string Name,
    NamedCharacter LeaderCharacter,
    NamedCharacter? PlayerRemoved,
    NamedCharacter? InvitedCharacter,
    NamedCharacter? InviterCharacter);
