using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Ships;

/// <summary>Who comes back to life at a personal reviver. That makes the ship theirs.</summary>
/// <param name="Character">The character.</param>
/// <param name="Name">What the reviver shows.</param>
public sealed record Registration(CharacterUid Character, string Name);
