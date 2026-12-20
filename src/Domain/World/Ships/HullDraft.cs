using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>The hull that a shipyard shows.</summary>
/// <param name="Owner">Whose design it is.</param>
/// <param name="Slot">Which of the owner's designs it is.</param>
/// <param name="Hull">What it looks like now.</param>
/// <param name="IsModified">Whether it differs from the saved design.</param>
public sealed record HullDraft(PlayerEntity Owner, int Slot, Hull Hull, bool IsModified);
