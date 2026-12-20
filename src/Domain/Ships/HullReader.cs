using System.Numerics;

namespace WorldsAdrift.Domain.Ships;

/// <summary>Reads drawings of hulls as the game's hull editor makes them.</summary>
public static class HullReader
{
    private const int MostCells = 200;
    private const int FarthestPlace = 100;
    private const float DeckHeight = 1.7f;
    private const float SectionDistance = 2;

    /// <summary>The furthest that a corner can be from its place in the grid.</summary>
    private static readonly Vector3 CornerRange = new(16, 1.7f, 2);

    /// <summary>Returns null when it is not a drawing that the game can show.</summary>
    public static Hull? Read(byte[] data)
    {
        using BinaryReader reader = new(new MemoryStream(data));
        try
        {
            return ReadHull(data, reader);
        }
        catch (EndOfStreamException)
        {
            return null;
        }
    }

    private static Hull? ReadHull(byte[] data, BinaryReader reader)
    {
        int count = reader.ReadInt16();
        if (count is < 1 or > MostCells)
        {
            return null;
        }

        HashSet<HullPlace> cells = [];
        Dictionary<HullPlace, HullSection> sections = [];
        Dictionary<HullPlace, HullSection> backs = [];
        for (int index = 0; index < count; index++)
        {
            HullPlace cell = new(reader.ReadInt16(), reader.ReadInt16());
            if (Math.Abs(cell.Number) > FarthestPlace || Math.Abs(cell.Deck) > FarthestPlace || !cells.Add(cell))
            {
                return null;
            }

            sections[cell.Forward] = ReadSection(reader, cell.Forward);
            if (reader.ReadBoolean())
            {
                backs[cell] = ReadSection(reader, cell);
            }
        }

        // Cells share the section between them. It belongs to the one at the back.
        foreach ((HullPlace place, HullSection section) in backs)
        {
            sections.TryAdd(place, section);
        }

        return cells.All(sections.ContainsKey) ? new Hull(data, cells, sections) : null;
    }

    private static HullSection ReadSection(BinaryReader reader, HullPlace place)
    {
        Vector3 bottom = new(0, place.Deck * DeckHeight, (place.Number - 0.5f) * SectionDistance);
        Vector3 top = bottom + new Vector3(0, DeckHeight, 0);
        Vector3 topLeft = top + ReadCorner(reader);
        Vector3 topRight = top + ReadCorner(reader);
        Vector3 bottomLeft = bottom + ReadCorner(reader);
        Vector3 bottomRight = bottom + ReadCorner(reader);
        float lowerLeft = ReadFraction(reader);
        float lowerRight = ReadFraction(reader);
        float upperLeft = ReadFraction(reader);
        float upperRight = ReadFraction(reader);
        return new HullSection(Side(bottomLeft, topLeft, lowerLeft, upperLeft), Side(bottomRight, topRight, lowerRight, upperRight));
    }

    private static IReadOnlyList<Vector3> Side(Vector3 bottom, Vector3 top, float lowerCurve, float upperCurve) =>
    [
        bottom,
        Vector3.Lerp(bottom, top, 1 / 3f) + new Vector3(lowerCurve, 0, 0),
        Vector3.Lerp(bottom, top, 2 / 3f) + new Vector3(upperCurve, 0, 0),
        top,
    ];

    private static Vector3 ReadCorner(BinaryReader reader) =>
        new Vector3(ReadFraction(reader), ReadFraction(reader), ReadFraction(reader)) * CornerRange;

    private static float ReadFraction(BinaryReader reader) => reader.ReadSByte() / (float)sbyte.MaxValue;
}
