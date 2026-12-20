using System.Numerics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>A player puts the part that is being moved on the ground.</summary>
public sealed record DropRequest(WorldPosition Position, Quaternion Rotation);
