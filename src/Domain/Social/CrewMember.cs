using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Social;

public sealed record CrewMember(CharacterUid Character, DateTimeOffset Joined);
