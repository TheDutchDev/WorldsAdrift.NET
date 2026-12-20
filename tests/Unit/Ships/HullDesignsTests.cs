using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Unit.Ships;

public sealed class HullDesignsTests
{
    private static readonly Hull Small = new HullDrawing().Add(0, 0, 2).ToHull();
    private static readonly Hull Large = new HullDrawing().Add(0, 0, 4).Add(1, 0, 4).ToHull();

    private readonly HullDesigns _designs = new([new HullDesign("a", "Raft", Small), new HullDesign("b", "Boat", Small)]);

    [Fact]
    public void A_slot_can_be_redrawn()
    {
        Assert.True(_designs.Redraw(1, Large));

        Assert.Equal(("b", "Boat", Large), (_designs.Slots[1].Id, _designs.Slots[1].Name, _designs.Slots[1].Hull));
        Assert.False(_designs.Redraw(2, Large));
        Assert.False(_designs.Redraw(-1, Large));
    }

    [Theory]
    [InlineData("Ark", true)]
    [InlineData("Raft", true)]
    [InlineData("Boat", false)]
    [InlineData(" ", false)]
    public void Names_have_to_differ(string name, bool isAllowed) => Assert.Equal(isAllowed, _designs.Rename(0, name));

    [Fact]
    public void A_larger_hull_costs_more()
    {
        Schematic small = FrameRecipe.For(new HullDesign("a", "A", Small));
        Schematic large = FrameRecipe.For(new HullDesign("b", "B", Large));

        Assert.True(large.Requirements[0].Amount > small.Requirements[0].Amount);
        Assert.True(large.Requirements[1].Amount > small.Requirements[1].Amount);
        Assert.Equal(CraftingPlace.Shipyard, small.Place);
    }
}
