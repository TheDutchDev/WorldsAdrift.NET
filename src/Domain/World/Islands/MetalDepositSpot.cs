using System.Numerics;

namespace WorldsAdrift.Domain.World.Islands;

/// <param name="Variant">The shape of the rock.</param>
/// <param name="Metal">The item type of the metal inside.</param>
/// <param name="Position">Where it stands.</param>
/// <param name="Rotation">How it is turned.</param>
public sealed record MetalDepositSpot(string Variant, string Metal, WorldPosition Position, Quaternion Rotation) : Spot(Position, Rotation);
