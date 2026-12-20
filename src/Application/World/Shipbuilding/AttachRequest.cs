using System.Numerics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>A player puts the part that is being moved on a ship.</summary>
/// <param name="Parent">What it is put on.</param>
/// <param name="OnParent">Where it is on the parent.</param>
/// <param name="OnShip">Where it is on the ship.</param>
/// <param name="Corners">The new shape of a deck, or nothing for other parts.</param>
public sealed record AttachRequest(EntityId Parent, LocalPlace OnParent, LocalPlace OnShip, IReadOnlyList<Vector3> Corners);
