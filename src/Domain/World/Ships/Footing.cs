namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Where on a ship a player is who steers it or fires one of its guns. The ship carries that player along.</summary>
public sealed record Footing(ShipEntity Ship, LocalPlace Place);
