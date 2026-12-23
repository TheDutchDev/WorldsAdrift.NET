using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.Crafting;

public sealed record ShipPartProduct(ShipPartType Part) : BulkyProduct(Part.Icon, Part.Description)
{
    protected override string Paint => Dye.PaintCan;
}
