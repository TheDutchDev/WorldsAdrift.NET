using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Scanning;

/// <param name="Target">What was scanned.</param>
/// <param name="Point">Where the scanner hit it.</param>
public sealed record Scan(EntityId Target, WorldPosition Point);
