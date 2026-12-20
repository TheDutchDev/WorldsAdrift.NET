namespace WorldsAdrift.Domain.World.Ships;

/// <summary>How a part is attached to a ship.</summary>
/// <param name="Ship">The ship.</param>
/// <param name="Parent">What it stands on: the ship itself, or another part such as a deck.</param>
/// <param name="OnParent">Where it is on the parent.</param>
/// <param name="OnShip">Where it is on the ship.</param>
public sealed record Attachment(ShipEntity Ship, WorldEntity Parent, LocalPlace OnParent, LocalPlace OnShip);
