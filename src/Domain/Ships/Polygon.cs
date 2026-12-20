using System.Numerics;

namespace WorldsAdrift.Domain.Ships;

internal static class Polygon
{
    private const float SmallestDistance = 0.001f;

    /// <summary>Returns what is left of a polygon between two planes across the x axis.</summary>
    public static List<Vector3> Between(IReadOnlyList<Vector3> corners, float left, float right) =>
        Merge(Clip(Clip(corners, left, side: 1), right, side: -1));

    public static float AreaOf(IReadOnlyList<Vector3> corners)
    {
        Vector3 sum = Vector3.Zero;
        for (int index = 2; index < corners.Count; index++)
        {
            sum += Vector3.Cross(corners[index - 1] - corners[0], corners[index] - corners[0]);
        }

        return sum.Length() / 2;
    }

    /// <param name="corners">The polygon.</param>
    /// <param name="x">Where to cut.</param>
    /// <param name="side">1 to keep what is to the right, -1 to keep what is to the left.</param>
    private static List<Vector3> Clip(IReadOnlyList<Vector3> corners, float x, int side)
    {
        List<Vector3> kept = [];
        for (int index = 0; index < corners.Count; index++)
        {
            Vector3 current = corners[index];
            Vector3 next = corners[(index + 1) % corners.Count];
            bool isInside = (current.X - x) * side >= 0;
            if (isInside)
            {
                kept.Add(current);
            }

            if (isInside != (next.X - x) * side >= 0)
            {
                kept.Add(Vector3.Lerp(current, next, (x - current.X) / (next.X - current.X)));
            }
        }

        return kept;
    }

    private static List<Vector3> Merge(List<Vector3> corners)
    {
        List<Vector3> merged = [];
        foreach (Vector3 corner in corners)
        {
            if (merged.TrueForAll(other => Vector3.Distance(other, corner) > SmallestDistance))
            {
                merged.Add(corner);
            }
        }

        return merged;
    }
}
