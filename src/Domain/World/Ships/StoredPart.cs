using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>A part that is not attached to a ship.</summary>
public sealed record StoredPart(ShipPart Part, WorldPosition Position, Quaternion Rotation);
