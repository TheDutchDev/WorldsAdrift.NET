using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.Crafting;

public sealed record ShipFrameProduct(HullDesign Design) : BulkyProduct("item_shipyard", "The frame of a skyship, with its decks.")
{
    protected override string Paint => Dye.PaintDrum;
}
