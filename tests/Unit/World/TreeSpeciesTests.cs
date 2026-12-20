using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Unit.World;

/// <summary>
/// The tree: a stump (0) that carries the trunk 1-2-3, with a branch 4-5 on section 2.
/// </summary>
public sealed class TreeSpeciesTests
{
    private const int Whole = 0b111111;

    private readonly TreeSpecies _tree = new("tree", "oak", Sections: 6, Trunk: 1, [new(0, [1, 2, 3]), new(2, [4, 5])], Shapes: []);

    [Theory]
    [InlineData(1, 0b111110)]
    [InlineData(2, 0b111100)]
    [InlineData(3, 0b001000)]
    [InlineData(4, 0b110000)]
    [InlineData(5, 0b100000)]
    public void Everything_that_grows_from_the_cut_section_falls(int section, int fallen) =>
        Assert.Equal(fallen, _tree.CutOff(Whole, section, isUpperHalf: false));

    [Fact]
    public void A_cut_in_the_upper_half_goes_through_the_section_above() =>
        Assert.Equal(0b111100, _tree.CutOff(Whole, 1, isUpperHalf: true));

    [Fact]
    public void A_cut_in_the_upper_half_of_the_top_goes_through_the_top_itself() =>
        Assert.Equal(0b001000, _tree.CutOff(Whole, 3, isUpperHalf: true));

    [Fact]
    public void The_stump_cannot_be_cut_but_what_it_carries_can() =>
        Assert.Equal(0b111110, _tree.CutOff(Whole, 0, isUpperHalf: false));

    [Fact]
    public void The_lowest_section_of_a_loose_piece_is_not_cut_off_from_nothing() =>
        Assert.Equal(0b001000, _tree.CutOff(0b001100, 2, isUpperHalf: false));

    [Theory]
    [InlineData(0b000001, 0)]
    [InlineData(0b000010, 1)]
    [InlineData(0b000111, 5)]
    [InlineData(Whole, -1)]
    [InlineData(Whole, 6)]
    public void Nothing_falls_when_there_is_nothing_to_cut(int present, int section) =>
        Assert.Equal(0, _tree.CutOff(present, section, isUpperHalf: false));
}
