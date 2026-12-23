namespace WorldsAdrift.Application.World.Knowing;

/// <summary>A player wants to put a cipher in a schematic, or to get rid of one.</summary>
/// <param name="SchematicId">Which of the learned schematics.</param>
/// <param name="Slot">Which of its slots.</param>
/// <param name="ItemId">The cipher in the inventory, or null to clear the slot.</param>
public sealed record CipherChange(string SchematicId, int Slot, int? ItemId);
