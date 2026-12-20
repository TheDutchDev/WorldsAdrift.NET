using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Something is ready that is too big for an inventory.</summary>
/// <param name="Place">Where it was built.</param>
/// <param name="Product">What was built.</param>
/// <param name="Design">What makes it different from others, or null when nothing does.</param>
/// <param name="Materials">What it is made of.</param>
public sealed record ProductBuilt(WorldEntity Place, BulkyProduct Product, Design? Design, IReadOnlyList<ItemStack> Materials);
