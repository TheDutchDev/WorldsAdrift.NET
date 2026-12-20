using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Crafting;

/// <param name="Place">Where the player crafts, or null for the place the player chose last.</param>
/// <param name="Change">What the player asks for.</param>
public sealed record WorkbenchRequest(EntityId? Place, WorkbenchChange Change);
