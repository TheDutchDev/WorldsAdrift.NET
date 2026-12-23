using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Events;

/// <summary>The character no longer exists, and has no use for a reviver.</summary>
public sealed record RegistrationLapsed(CharacterUid Character);
