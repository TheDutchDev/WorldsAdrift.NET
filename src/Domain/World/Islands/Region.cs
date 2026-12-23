namespace WorldsAdrift.Domain.World.Islands;

/// <summary>A part of the world between weather walls.</summary>
/// <param name="Centre">A place belongs to the region with the nearest centre.</param>
/// <param name="Tier">How dangerous and how rich it is, from 1 for the Wilderness to 4 for the Badlands.</param>
/// <param name="Culture">Who lived there.</param>
public sealed record Region(WorldPosition Centre, int Tier, Culture Culture);
