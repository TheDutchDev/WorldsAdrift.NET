using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Unit.Ships;

public sealed class HullReaderTests
{
    private const float DeckHeight = 1.7f;

    /// <summary>16 metres in 127 steps.</summary>
    private const float HalfWidth = 16 * 24 / 127f;

    [Fact]
    public void A_box_has_beams_along_every_edge()
    {
        Hull hull = new HullDrawing().Add(0, 0, HalfWidth).ToHull();

        float expected = (4 * 2) + (4 * DeckHeight) + (4 * 2 * HalfWidth);
        Assert.Equal(expected, hull.BeamsLength, tolerance: 0.01f);
    }

    [Fact]
    public void Cells_next_to_each_other_share_a_rib()
    {
        Hull hull = new HullDrawing().Add(0, 0, HalfWidth).Add(1, 0, HalfWidth).ToHull();

        float expected = (8 * 2) + (6 * DeckHeight) + (6 * 2 * HalfWidth);
        Assert.Equal(expected, hull.BeamsLength, tolerance: 0.01f);
    }

    [Fact]
    public void The_bottom_and_the_top_get_a_deck_in_strips()
    {
        Hull hull = new HullDrawing().Add(0, 0, HalfWidth).ToHull();

        Assert.Equal(6, hull.Decks.Count);
        Assert.Equal([0, 0, 0, DeckHeight, DeckHeight, DeckHeight], hull.Decks.Select(deck => deck.Centre.Y));
        Assert.Equal(2 * 2 * 2 * HalfWidth, hull.Decks.Sum(AreaOf), tolerance: 0.01f);
        Assert.All(hull.Decks, deck => Assert.Equal(0, deck.Corners.Aggregate(Vector3.Add).Length(), tolerance: 0.001f));
    }

    [Fact]
    public void A_narrow_upper_cell_leaves_ledges_beside_it()
    {
        Hull hull = new HullDrawing().Add(0, 0, HalfWidth).Add(0, 1, 1).ToHull();

        float middle = hull.Decks.Where(deck => Math.Abs(deck.Centre.Y - DeckHeight) < 0.01f).Sum(AreaOf);
        Assert.Equal(2 * 2 * HalfWidth, middle, tolerance: 0.01f);
    }

    [Fact]
    public void Its_size_is_twice_that_of_the_drawing()
    {
        Hull hull = new HullDrawing().Add(0, 0, HalfWidth).Add(1, 0, HalfWidth).ToHull();

        Vector3 size = hull.Highest - hull.Lowest;
        Assert.Equal(4 * HalfWidth, size.X, tolerance: 0.01f);
        Assert.Equal(2 * DeckHeight, size.Y, tolerance: 0.01f);
        Assert.Equal(8, size.Z, tolerance: 0.01f);
        Assert.All(hull.Blocks, block => Assert.Equal(CollisionShape.Box, block.Shape));
    }

    [Fact]
    public void Nonsense_is_not_a_hull()
    {
        byte[] good = HullDrawing.Straight(HalfWidth, length: 2);

        Assert.Null(HullReader.Read([]));
        Assert.Null(HullReader.Read([0, 0]));
        Assert.Null(HullReader.Read([0xFF, 0x7F]));
        Assert.Null(HullReader.Read(good[..^1]));
        Assert.Null(HullReader.Read([2, 0, .. good[2..39], .. good[2..39]]));
    }

    private static float AreaOf(HullDeck deck) => deck.Corners
        .Select((corner, index) => Vector3.Cross(corner, deck.Corners[(index + 1) % deck.Corners.Count]))
        .Aggregate(Vector3.Add).Length() / 2;
}
