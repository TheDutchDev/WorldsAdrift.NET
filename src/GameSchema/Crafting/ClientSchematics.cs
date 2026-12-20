using System.Text.Json;
using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.GameSchema.Crafting;

/// <summary>
/// How the client refers to schematics. It only has a list of the fixed ones, so the reference to a design or a hull is the whole schematic.
/// </summary>
internal static class ClientSchematics
{
    public static string ReferenceTo(Schematic? schematic) => schematic switch
    {
        null => string.Empty,
        { Design: null, Product: not ShipFrameProduct } => schematic.Id,
        _ => JsonSerializer.Serialize(SchematicDescription.Of(schematic), JsonSerializerOptions.Web),
    };

    public static Improbable.Collections.List<string> ReferencesTo(IEnumerable<Schematic> schematics) =>
        [.. schematics.Select(ReferenceTo)];
}
