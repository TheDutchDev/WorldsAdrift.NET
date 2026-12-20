using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Unit.Ships;

/// <summary>Draws hulls in the format of the game.</summary>
internal sealed class HullDrawing
{
    private const float WidestCorner = 16;
    private readonly List<(short Number, short Deck, float HalfWidth)> _cells = [];

    /// <summary>A hull with straight sides, from back to front.</summary>
    public static byte[] Straight(float halfWidth, int length)
    {
        HullDrawing drawing = new();
        for (int number = 0; number < length; number++)
        {
            drawing.Add(number, deck: 0, halfWidth);
        }

        return drawing.ToArray();
    }

    public HullDrawing Add(int number, int deck, float halfWidth)
    {
        _cells.Add(((short)number, (short)deck, halfWidth));
        return this;
    }

    public Hull ToHull() => HullReader.Read(ToArray())!;

    public byte[] ToArray()
    {
        MemoryStream stream = new();
        BinaryWriter writer = new(stream);
        writer.Write((short)_cells.Count);
        foreach ((short number, short deck, float halfWidth) in _cells)
        {
            writer.Write(number);
            writer.Write(deck);
            WriteSection(writer, halfWidth);
            bool hasBack = !_cells.Exists(other => other.Number == number - 1 && other.Deck == deck);
            writer.Write(hasBack);
            if (hasBack)
            {
                WriteSection(writer, halfWidth);
            }
        }

        return stream.ToArray();
    }

    private static void WriteSection(BinaryWriter writer, float halfWidth)
    {
        var x = (sbyte)MathF.Round(halfWidth / WidestCorner * sbyte.MaxValue);
        foreach (sbyte value in new sbyte[] { (sbyte)-x, 0, 0, x, 0, 0, (sbyte)-x, 0, 0, x, 0, 0, 0, 0, 0, 0 })
        {
            writer.Write(value);
        }
    }
}
