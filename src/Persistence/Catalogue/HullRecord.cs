using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence.Catalogue;

/// <summary>A hull design in a file.</summary>
/// <param name="Data">The drawing as the game stores it.</param>
internal sealed record HullRecord(string Id, string Name, byte[] Data)
{
    public static HullRecord From(HullDesign design) => new(design.Id, design.Name, design.Hull.Data);

    public static Hull ToHull(byte[] data) => HullReader.Read(data) ?? throw new InvalidDataException("A stored hull cannot be read.");

    public HullDesign ToDesign() => new(Id, Name, ToHull(Data));
}
