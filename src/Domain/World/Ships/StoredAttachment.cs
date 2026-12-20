using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <param name="Part">What is attached.</param>
/// <param name="Parent">The index of the part it stands on, or null when that is the ship itself.</param>
/// <param name="OnParent">Where it is on the parent.</param>
/// <param name="OnShip">Where it is on the ship.</param>
public sealed record StoredAttachment(ShipPart Part, int? Parent, LocalPlace OnParent, LocalPlace OnShip);
