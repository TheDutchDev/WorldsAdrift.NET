using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Unit.Ships;

public sealed class PanelGridTests
{
    private static readonly CollisionPart Panel =
        new(CollisionShape.Box, Vector3.Zero, Quaternion.Identity, new Vector3(2.3f, 0.1f, 4.6f));

    [Fact]
    public void Tiles_fill_the_whole_panel()
    {
        IReadOnlyList<CollisionPart> tiles = new PanelGrid(Columns: 4, Rows: 3).TilesOf(Panel);

        Assert.Equal(12, tiles.Count);
        Near(new Vector3(-0.05f, -1.15f, -2.3f), tiles.Select(tile => tile.Position - (tile.Size / 2)).Aggregate(Vector3.Min));
        Near(new Vector3(0.05f, 1.15f, 2.3f), tiles.Select(tile => tile.Position + (tile.Size / 2)).Aggregate(Vector3.Max));
    }

    [Fact]
    public void Tiles_come_row_by_row()
    {
        IReadOnlyList<CollisionPart> tiles = new PanelGrid(Columns: 4, Rows: 3).TilesOf(Panel);

        Assert.Equal(tiles[0].Position.Y, tiles[3].Position.Y);
        Assert.True(tiles[1].Position.Z > tiles[0].Position.Z);
        Assert.True(tiles[4].Position.Y > tiles[0].Position.Y);
    }

    private static void Near(Vector3 expected, Vector3 actual) => Assert.True(Vector3.Distance(expected, actual) < 0.001f, $"{actual}");
}
