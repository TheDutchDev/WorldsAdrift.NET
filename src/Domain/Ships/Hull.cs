using System.Numerics;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.Ships;

/// <summary>
/// The shape of a ship frame. It consists of cells: each lies between two ribs, and they are next to or on top of each other.
/// </summary>
public sealed class Hull
{
    /// <summary>How many metres one unit of the drawing is.</summary>
    public const float Scale = 2;

    private const float SmallestDeck = 0.0001f;
    private const float LargestSlope = 0.001f;

    private readonly IReadOnlySet<HullPlace> _cells;
    private readonly IReadOnlyDictionary<HullPlace, HullSection> _sections;

    /// <param name="data">The drawing as the game stores it.</param>
    /// <param name="cells">Where there are cells. Each has a section at its own place and one at the next place forward.</param>
    /// <param name="sections">The ribs.</param>
    internal Hull(byte[] data, IReadOnlySet<HullPlace> cells, IReadOnlyDictionary<HullPlace, HullSection> sections)
    {
        _cells = cells;
        _sections = sections;
        Data = data;
        BeamsLength = cells.Sum(BeamsAlong) + sections.Sum(section => BeamsAround(section.Key, section.Value));
        Decks = [.. cells.SelectMany(FloorsOf).Where(IsDeck).SelectMany(HullDeck.Cut)];
        Blocks = [.. cells.Select(BlockAround)];
        Lowest = Blocks.Select(block => block.Position - (block.Size / 2)).Aggregate(Vector3.Min);
        Highest = Blocks.Select(block => block.Position + (block.Size / 2)).Aggregate(Vector3.Max);
    }

    public byte[] Data { get; }

    /// <summary>In units of the drawing, as the game shows it.</summary>
    public float BeamsLength { get; }

    public IReadOnlyList<HullDeck> Decks { get; }

    /// <summary>Roughly the space that the frame takes, in metres.</summary>
    public IReadOnlyList<CollisionPart> Blocks { get; }

    /// <summary>The lowest coordinates of the frame, in metres.</summary>
    public Vector3 Lowest { get; }

    /// <summary>The highest coordinates of the frame, in metres.</summary>
    public Vector3 Highest { get; }

    private static bool IsDeck(IReadOnlyList<Vector3> floor) =>
        floor.Max(corner => corner.Y) - floor.Min(corner => corner.Y) < LargestSlope && Polygon.AreaOf(floor) > SmallestDeck;

    private static float LengthOf(IReadOnlyList<Vector3> points) => points.Zip(points.Skip(1), Vector3.Distance).Sum();

    private float BeamsAlong(HullPlace cell)
    {
        (HullSection back, HullSection front) = SectionsOf(cell);
        return Between(HullSection.Bottom) + Between(HullSection.Top);

        float Between(int point) =>
            Vector3.Distance(back.Left[point], front.Left[point]) + Vector3.Distance(back.Right[point], front.Right[point]);
    }

    private float BeamsAround(HullPlace place, HullSection section)
    {
        float top = _sections.TryGetValue(place.Above, out HullSection? above)
            ? Vector3.Distance(section.Left[HullSection.Top], above.Left[HullSection.Bottom])
                + Vector3.Distance(section.Right[HullSection.Top], above.Right[HullSection.Bottom])
            : Vector3.Distance(section.Left[HullSection.Top], section.Right[HullSection.Top]);
        return LengthOf(section.Left) + LengthOf(section.Right) + top
            + Vector3.Distance(section.Left[HullSection.Bottom], section.Right[HullSection.Bottom]);
    }

    /// <summary>A cell that is narrower than the one below it leaves a ledge on both sides.</summary>
    private IEnumerable<IReadOnlyList<Vector3>> FloorsOf(HullPlace cell)
    {
        (HullSection back, HullSection front) = SectionsOf(cell);
        yield return Across(back, front, HullSection.Bottom);
        if (!_cells.Contains(cell.Above))
        {
            yield return Across(back, front, HullSection.Top);
            yield break;
        }

        (HullSection upperBack, HullSection upperFront) = SectionsOf(cell.Above);
        yield return [front.Left[HullSection.Top], back.Left[HullSection.Top], upperBack.Left[HullSection.Bottom], upperFront.Left[HullSection.Bottom]];
        yield return [front.Right[HullSection.Top], back.Right[HullSection.Top], upperBack.Right[HullSection.Bottom], upperFront.Right[HullSection.Bottom]];
    }

    private static IReadOnlyList<Vector3> Across(HullSection back, HullSection front, int point) =>
        [front.Left[point], back.Left[point], back.Right[point], front.Right[point]];

    private CollisionPart BlockAround(HullPlace cell)
    {
        (HullSection back, HullSection front) = SectionsOf(cell);
        Vector3[] points = [.. back.Left, .. back.Right, .. front.Left, .. front.Right];
        Vector3 lowest = points.Aggregate(Vector3.Min) * Scale;
        Vector3 highest = points.Aggregate(Vector3.Max) * Scale;
        return new CollisionPart(CollisionShape.Box, (lowest + highest) / 2, Quaternion.Identity, highest - lowest);
    }

    private (HullSection Back, HullSection Front) SectionsOf(HullPlace cell) => (_sections[cell], _sections[cell.Forward]);
}
