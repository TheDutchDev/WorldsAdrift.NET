using System.Numerics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Placing;

/// <param name="ItemId">What the player puts down.</param>
/// <param name="Parent">What it is put on, or null when that is nothing.</param>
/// <param name="OnParent">Where it is on the parent.</param>
public sealed record PlaceRequest(int ItemId, WorldPosition Position, Quaternion Rotation, EntityId? Parent, LocalPlace OnParent);
