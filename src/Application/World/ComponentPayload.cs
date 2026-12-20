using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>A component snapshot or update in the game's own binary format.</summary>
public sealed record ComponentPayload(ComponentId Id, byte[] Data);
