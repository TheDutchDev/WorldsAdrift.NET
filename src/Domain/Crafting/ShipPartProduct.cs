using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.Crafting;

public sealed record ShipPartProduct(ShipPartType Part) : BulkyProduct(Part.Icon, Part.Description);
