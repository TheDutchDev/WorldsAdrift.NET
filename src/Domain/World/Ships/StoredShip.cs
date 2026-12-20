using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <param name="Parts">What is attached to it. A part comes after the one it stands on.</param>
public sealed record StoredShip(ShipFrame Frame, WorldPosition Position, Quaternion Rotation, IReadOnlyList<StoredAttachment> Parts);
