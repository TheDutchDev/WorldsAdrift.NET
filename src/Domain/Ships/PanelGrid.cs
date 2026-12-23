using System.Numerics;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.Ships;

/// <summary>The tiles of which a panel consists. They are all that a player can touch of it.</summary>
/// <param name="Columns">How many there are along its length.</param>
/// <param name="Rows">How many there are along its height.</param>
public sealed record PanelGrid(int Columns, int Rows)
{
    /// <summary>In metres.</summary>
    private const float Overlap = 0.05f;

    /// <param name="panel">The space that the whole panel takes. It lies flat: its height is along the X axis.</param>
    /// <returns>The tiles row by row, for a panel that stands upright: its height is along the Y axis.</returns>
    public IReadOnlyList<CollisionPart> TilesOf(CollisionPart panel)
    {
        Vector3 whole = new(panel.Size.Y, panel.Size.X, panel.Size.Z);
        Vector3 tile = new(whole.X, (whole.Y / Rows) + Overlap, (whole.Z / Columns) + Overlap);
        return
        [
            .. from row in Enumerable.Range(0, Rows)
               from column in Enumerable.Range(0, Columns)
               let place = new Vector3(0, Along(whole.Y - tile.Y, row, Rows), Along(whole.Z - tile.Z, column, Columns))
               select new CollisionPart(CollisionShape.Box, place, Quaternion.Identity, tile),
        ];
    }

    /// <summary>Divides the tiles evenly around the middle.</summary>
    private static float Along(float room, int index, int count) => count == 1 ? 0 : room * ((index / (count - 1f)) - 0.5f);
}
