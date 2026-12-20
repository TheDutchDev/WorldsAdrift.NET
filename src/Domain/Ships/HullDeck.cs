using System.Numerics;

namespace WorldsAdrift.Domain.Ships;

/// <summary>A floor between the beams of a hull. A wide floor consists of several of these, side by side.</summary>
/// <param name="Centre">Seen from the origin of the drawing.</param>
/// <param name="Corners">Seen from the centre.</param>
public sealed record HullDeck(Vector3 Centre, IReadOnlyList<Vector3> Corners)
{
    private const float NarrowestPiece = 1;

    /// <summary>Cuts a floor lengthwise along the odd coordinates, without leaving narrow strips at the sides.</summary>
    public static IEnumerable<HullDeck> Cut(IReadOnlyList<Vector3> floor)
    {
        float from = floor.Min(corner => corner.X);
        float right = floor.Max(corner => corner.X);
        while (from < right)
        {
            float to = (2 * MathF.Ceiling(from / 2)) + 1;
            to = right - to < NarrowestPiece ? right : to;
            List<Vector3> piece = Polygon.Between(floor, from, to);
            if (piece.Count > 2)
            {
                yield return Around(piece);
            }

            from = to;
        }
    }

    private static HullDeck Around(List<Vector3> corners)
    {
        Vector3 centre = corners.Aggregate(Vector3.Add) / corners.Count;
        return new HullDeck(centre, [.. corners.Select(corner => corner - centre)]);
    }
}
